using Microsoft.EntityFrameworkCore;
using CitasAPI.Data;
using CitasAPI.DTOs;
using CitasAPI.Models;

namespace CitasAPI.Services;

public class AppointmentService
{
    private readonly AppDbContext _db;
    private readonly PricingService _pricing;

    public AppointmentService(AppDbContext db, PricingService pricing)
    {
        _db = db;
        _pricing = pricing;
    }

    public async Task<AppointmentResponseDto> CreateAsync(int businessId, CreateAppointmentDto dto)
    {
        var business = await _db.Businesses.FindAsync(businessId)
            ?? throw new InvalidOperationException("Negocio no encontrado.");

        var service = await _db.Services.FindAsync(dto.ServiceId)
            ?? throw new InvalidOperationException("Servicio no encontrado.");

        var staff = await _db.Staff.FindAsync(dto.StaffId)
            ?? throw new InvalidOperationException("Empleado no encontrado.");

        var customer = await _db.Customers.FindAsync(dto.CustomerId)
            ?? throw new InvalidOperationException("Cliente no encontrado.");

        var endTime = dto.StartTime.AddMinutes(service.DurationMinutes);

        ValidateBusinessHours(business, dto.StartTime, endTime);
        ValidateStaffAvailability(staff, dto.StartTime, endTime);
        await ValidateNoConflict(dto.StaffId, dto.StartTime, endTime, null);

        var quote = await _pricing.CalculateQuoteAsync(businessId, new QuoteRequestDto(
            dto.ServiceId, dto.StaffId, dto.StartTime));

        var appointment = new Appointment
        {
            BusinessId = businessId,
            CustomerId = dto.CustomerId,
            StaffId = dto.StaffId,
            ServiceId = dto.ServiceId,
            StartTime = dto.StartTime,
            EndTime = endTime,
            Status = AppointmentStatus.Pending,
            Notes = dto.Notes ?? string.Empty,
            TotalPrice = quote.SubTotal,
            Discount = quote.Discounts,
            Tax = quote.Tax,
            FinalPrice = quote.Total
        };

        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync();

        return MapToDto(appointment, customer.Name, staff.Name, service.Name);
    }

    public async Task<AppointmentResponseDto> RescheduleAsync(int businessId, int appointmentId, RescheduleAppointmentDto dto)
    {
        var appointment = await _db.Appointments
            .Include(a => a.Customer)
            .Include(a => a.Staff)
            .Include(a => a.Service)
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.BusinessId == businessId)
            ?? throw new InvalidOperationException("Cita no encontrada.");

        if (appointment.Status == AppointmentStatus.Cancelled || appointment.Status == AppointmentStatus.Completed)
            throw new InvalidOperationException("No se puede reprogramar una cita cancelada o completada.");

        var business = await _db.Businesses.FindAsync(businessId)!;
        var endTime = dto.NewStartTime.AddMinutes(appointment.Service.DurationMinutes);

        ValidateBusinessHours(business!, dto.NewStartTime, endTime);
        ValidateStaffAvailability(appointment.Staff, dto.NewStartTime, endTime);
        await ValidateNoConflict(appointment.StaffId, dto.NewStartTime, endTime, appointmentId);

        // Mark original as rescheduled
        appointment.Status = AppointmentStatus.Rescheduled;
        appointment.UpdatedAt = DateTime.UtcNow;

        // Create new appointment linked to original
        var quote = await _pricing.CalculateQuoteAsync(businessId, new QuoteRequestDto(
            appointment.ServiceId, appointment.StaffId, dto.NewStartTime));

        var newAppointment = new Appointment
        {
            BusinessId = businessId,
            CustomerId = appointment.CustomerId,
            StaffId = appointment.StaffId,
            ServiceId = appointment.ServiceId,
            StartTime = dto.NewStartTime,
            EndTime = endTime,
            Status = AppointmentStatus.Pending,
            Notes = dto.Reason ?? appointment.Notes,
            TotalPrice = quote.SubTotal,
            Discount = quote.Discounts,
            Tax = quote.Tax,
            FinalPrice = quote.Total,
            RescheduledFromId = appointment.Id
        };

        _db.Appointments.Add(newAppointment);
        await _db.SaveChangesAsync();

        return MapToDto(newAppointment, appointment.Customer.Name, appointment.Staff.Name, appointment.Service.Name);
    }

    public async Task<AppointmentResponseDto> CancelAsync(int businessId, int appointmentId, CancelAppointmentDto dto)
    {
        var appointment = await _db.Appointments
            .Include(a => a.Customer)
            .Include(a => a.Staff)
            .Include(a => a.Service)
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.BusinessId == businessId)
            ?? throw new InvalidOperationException("Cita no encontrada.");

        if (appointment.Status == AppointmentStatus.Cancelled)
            throw new InvalidOperationException("La cita ya está cancelada.");

        appointment.Status = AppointmentStatus.Cancelled;
        appointment.CancellationReason = $"[{dto.CancelledBy}] {dto.Reason}";
        appointment.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return MapToDto(appointment, appointment.Customer.Name, appointment.Staff.Name, appointment.Service.Name);
    }

    public async Task<AppointmentResponseDto> ConfirmAsync(int businessId, int appointmentId)
    {
        var appointment = await GetAppointmentWithIncludes(businessId, appointmentId);
        if (appointment.Status != AppointmentStatus.Pending)
            throw new InvalidOperationException("Solo se pueden confirmar citas pendientes.");

        appointment.Status = AppointmentStatus.Confirmed;
        appointment.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return MapToDto(appointment, appointment.Customer.Name, appointment.Staff.Name, appointment.Service.Name);
    }

    public async Task<AppointmentResponseDto> CompleteAsync(int businessId, int appointmentId)
    {
        var appointment = await GetAppointmentWithIncludes(businessId, appointmentId);
        if (appointment.Status != AppointmentStatus.Confirmed)
            throw new InvalidOperationException("Solo se pueden completar citas confirmadas.");

        appointment.Status = AppointmentStatus.Completed;
        appointment.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return MapToDto(appointment, appointment.Customer.Name, appointment.Staff.Name, appointment.Service.Name);
    }

    public async Task<AppointmentResponseDto> MarkNoShowAsync(int businessId, int appointmentId)
    {
        var appointment = await GetAppointmentWithIncludes(businessId, appointmentId);
        appointment.Status = AppointmentStatus.NoShow;
        appointment.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return MapToDto(appointment, appointment.Customer.Name, appointment.Staff.Name, appointment.Service.Name);
    }

    public async Task<List<TimeSlotDto>> GetAvailabilityAsync(int businessId, AvailabilityRequestDto dto)
    {
        var business = await _db.Businesses.FindAsync(businessId)
            ?? throw new InvalidOperationException("Negocio no encontrado.");

        var service = await _db.Services.FindAsync(dto.ServiceId)
            ?? throw new InvalidOperationException("Servicio no encontrado.");

        var staffQuery = _db.Staff
            .Where(s => s.BusinessId == businessId && s.IsActive)
            .Where(s => s.StaffServices.Any(ss => ss.ServiceId == dto.ServiceId));

        if (dto.StaffId.HasValue)
            staffQuery = staffQuery.Where(s => s.Id == dto.StaffId.Value);

        var staffList = await staffQuery.ToListAsync();
        var slots = new List<TimeSlotDto>();
        var date = dto.Date.Date;
        var dayOfWeek = (int)date.DayOfWeek == 0 ? 7 : (int)date.DayOfWeek;

        foreach (var staff in staffList)
        {
            var workDays = staff.WorkDays.Split(',').Select(int.Parse).ToList();
            if (!workDays.Contains(dayOfWeek)) continue;

            var start = date.Add(staff.WorkStart > business.OpenTime ? staff.WorkStart : business.OpenTime);
            var end = date.Add(staff.WorkEnd < business.CloseTime ? staff.WorkEnd : business.CloseTime);

            var existingAppointments = await _db.Appointments
                .Where(a => a.StaffId == staff.Id
                    && a.StartTime.Date == date
                    && a.Status != AppointmentStatus.Cancelled
                    && a.Status != AppointmentStatus.Rescheduled)
                .OrderBy(a => a.StartTime)
                .ToListAsync();

            var current = start;
            while (current.AddMinutes(service.DurationMinutes) <= end)
            {
                var slotEnd = current.AddMinutes(service.DurationMinutes);
                var hasConflict = existingAppointments.Any(a =>
                    current < a.EndTime && slotEnd > a.StartTime);

                if (!hasConflict)
                {
                    slots.Add(new TimeSlotDto(current, slotEnd, staff.Id, staff.Name));
                }

                current = current.AddMinutes(15); // slots every 15 min
            }
        }

        return slots;
    }

    public async Task<List<AppointmentResponseDto>> GetByDateRangeAsync(int businessId, DateTime from, DateTime to)
    {
        var appointments = await _db.Appointments
            .Include(a => a.Customer)
            .Include(a => a.Staff)
            .Include(a => a.Service)
            .Where(a => a.BusinessId == businessId && a.StartTime >= from && a.StartTime <= to)
            .OrderBy(a => a.StartTime)
            .ToListAsync();

        return appointments.Select(a =>
            MapToDto(a, a.Customer.Name, a.Staff.Name, a.Service.Name)).ToList();
    }

    public async Task<AppointmentResponseDto> GetByIdAsync(int businessId, int appointmentId)
    {
        var a = await GetAppointmentWithIncludes(businessId, appointmentId);
        return MapToDto(a, a.Customer.Name, a.Staff.Name, a.Service.Name);
    }

    private async Task<Appointment> GetAppointmentWithIncludes(int businessId, int appointmentId)
    {
        return await _db.Appointments
            .Include(a => a.Customer)
            .Include(a => a.Staff)
            .Include(a => a.Service)
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.BusinessId == businessId)
            ?? throw new InvalidOperationException("Cita no encontrada.");
    }

    private void ValidateBusinessHours(Business business, DateTime start, DateTime end)
    {
        if (start.TimeOfDay < business.OpenTime || end.TimeOfDay > business.CloseTime)
            throw new InvalidOperationException("La cita está fuera del horario del negocio.");
    }

    private void ValidateStaffAvailability(Staff staff, DateTime start, DateTime end)
    {
        var dayOfWeek = (int)start.DayOfWeek == 0 ? 7 : (int)start.DayOfWeek;
        var workDays = staff.WorkDays.Split(',').Select(int.Parse).ToList();

        if (!workDays.Contains(dayOfWeek))
            throw new InvalidOperationException("El empleado no trabaja ese día.");

        if (start.TimeOfDay < staff.WorkStart || end.TimeOfDay > staff.WorkEnd)
            throw new InvalidOperationException("La cita está fuera del horario del empleado.");
    }

    private async Task ValidateNoConflict(int staffId, DateTime start, DateTime end, int? excludeId)
    {
        var conflict = await _db.Appointments
            .AnyAsync(a => a.StaffId == staffId
                && a.Id != (excludeId ?? 0)
                && a.Status != AppointmentStatus.Cancelled
                && a.Status != AppointmentStatus.Rescheduled
                && start < a.EndTime && end > a.StartTime);

        if (conflict)
            throw new InvalidOperationException("El horario entra en conflicto con otra cita del empleado.");
    }

    private static AppointmentResponseDto MapToDto(Appointment a, string customerName, string staffName, string serviceName)
    {
        return new AppointmentResponseDto(
            a.Id, a.CustomerId, customerName, a.StaffId, staffName,
            a.ServiceId, serviceName, a.StartTime, a.EndTime,
            a.Status.ToString(), a.TotalPrice, a.Discount, a.Tax, a.FinalPrice,
            a.Notes, a.RescheduledFromId, a.CreatedAt);
    }
}
