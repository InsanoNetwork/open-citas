namespace CitasAPI.DTOs;

public record CreateAppointmentDto(
    int CustomerId,
    int StaffId,
    int ServiceId,
    DateTime StartTime,
    string? Notes
);

public record RescheduleAppointmentDto(
    DateTime NewStartTime,
    string? Reason
);

public record CancelAppointmentDto(
    string Reason,
    string CancelledBy // "client" | "business"
);

public record AppointmentResponseDto(
    int Id,
    int CustomerId,
    string CustomerName,
    int StaffId,
    string StaffName,
    int ServiceId,
    string ServiceName,
    DateTime StartTime,
    DateTime EndTime,
    string Status,
    decimal TotalPrice,
    decimal Discount,
    decimal Tax,
    decimal FinalPrice,
    string? Notes,
    int? RescheduledFromId,
    DateTime CreatedAt
);

public record AvailabilityRequestDto(
    int ServiceId,
    int? StaffId,
    DateTime Date
);

public record TimeSlotDto(
    DateTime Start,
    DateTime End,
    int StaffId,
    string StaffName
);
