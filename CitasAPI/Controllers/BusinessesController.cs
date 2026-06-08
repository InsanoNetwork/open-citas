using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CitasAPI.Data;
using CitasAPI.DTOs;
using CitasAPI.Models;

namespace CitasAPI.Controllers;

[ApiController]
[Route("api/businesses")]
public class BusinessesController : ControllerBase
{
    private readonly AppDbContext _db;

    public BusinessesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBusinessDto dto)
    {
        var business = new Business
        {
            Name = dto.Name,
            Address = dto.Address,
            Phone = dto.Phone,
            TimeZone = dto.TimeZone ?? "America/Mexico_City",
            OpenTime = dto.OpenTime ?? new TimeSpan(9, 0, 0),
            CloseTime = dto.CloseTime ?? new TimeSpan(18, 0, 0),
            MinAdvanceMinutes = dto.MinAdvanceMinutes ?? 60,
            MaxAdvanceDays = dto.MaxAdvanceDays ?? 30
        };

        _db.Businesses.Add(business);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = business.Id }, business);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var businesses = await _db.Businesses.Where(b => b.IsActive).ToListAsync();
        return Ok(businesses);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var business = await _db.Businesses.FindAsync(id);
        if (business == null) return NotFound(new { error = "Negocio no encontrado." });
        return Ok(business);
    }

    [HttpGet("{businessId}/staff")]
    public async Task<IActionResult> GetStaff(int businessId)
    {
        var staff = await _db.Staff
            .Include(s => s.StaffServices).ThenInclude(ss => ss.Service)
            .Where(s => s.BusinessId == businessId && s.IsActive)
            .ToListAsync();
        return Ok(staff);
    }

    [HttpPost("{businessId}/staff")]
    public async Task<IActionResult> CreateStaff(int businessId, [FromBody] CreateStaffDto dto)
    {
        var staff = new Staff
        {
            BusinessId = businessId,
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            WorkStart = dto.WorkStart ?? new TimeSpan(9, 0, 0),
            WorkEnd = dto.WorkEnd ?? new TimeSpan(18, 0, 0),
            WorkDays = dto.WorkDays ?? "1,2,3,4,5",
            PriceMultiplier = dto.PriceMultiplier ?? 1.0m
        };

        _db.Staff.Add(staff);
        await _db.SaveChangesAsync();

        if (dto.ServiceIds?.Any() == true)
        {
            foreach (var serviceId in dto.ServiceIds)
            {
                _db.StaffServices.Add(new StaffService { StaffId = staff.Id, ServiceId = serviceId });
            }
            await _db.SaveChangesAsync();
        }

        return CreatedAtAction(nameof(GetStaff), new { businessId }, staff);
    }

    [HttpGet("{businessId}/services")]
    public async Task<IActionResult> GetServices(int businessId)
    {
        var services = await _db.Services
            .Where(s => s.BusinessId == businessId && s.IsActive)
            .ToListAsync();
        return Ok(services);
    }

    [HttpPost("{businessId}/services")]
    public async Task<IActionResult> CreateService(int businessId, [FromBody] CreateServiceDto dto)
    {
        var service = new Service
        {
            BusinessId = businessId,
            Name = dto.Name,
            Description = dto.Description ?? string.Empty,
            DurationMinutes = dto.DurationMinutes,
            BasePrice = dto.BasePrice,
            Category = dto.Category ?? string.Empty
        };

        _db.Services.Add(service);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetServices), new { businessId }, service);
    }

    [HttpGet("{businessId}/customers")]
    public async Task<IActionResult> GetCustomers(int businessId)
    {
        var customers = await _db.Customers
            .Where(c => c.BusinessId == businessId)
            .ToListAsync();
        return Ok(customers);
    }

    [HttpPost("{businessId}/customers")]
    public async Task<IActionResult> CreateCustomer(int businessId, [FromBody] CreateCustomerDto dto)
    {
        var customer = new Customer
        {
            BusinessId = businessId,
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            Notes = dto.Notes ?? string.Empty
        };

        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetCustomers), new { businessId }, customer);
    }
}
