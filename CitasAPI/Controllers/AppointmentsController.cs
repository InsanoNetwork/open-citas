using Microsoft.AspNetCore.Mvc;
using CitasAPI.DTOs;
using CitasAPI.Services;

namespace CitasAPI.Controllers;

[ApiController]
[Route("api/businesses/{businessId}/appointments")]
public class AppointmentsController : ControllerBase
{
    private readonly AppointmentService _service;

    public AppointmentsController(AppointmentService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(int businessId, [FromBody] CreateAppointmentDto dto)
    {
        try
        {
            var result = await _service.CreateAsync(businessId, dto);
            return CreatedAtAction(nameof(GetById), new { businessId, id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int businessId, int id)
    {
        try
        {
            var result = await _service.GetByIdAsync(businessId, id);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetByDateRange(int businessId, [FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var results = await _service.GetByDateRangeAsync(businessId, from, to);
        return Ok(results);
    }

    [HttpPost("availability")]
    public async Task<IActionResult> GetAvailability(int businessId, [FromBody] AvailabilityRequestDto dto)
    {
        try
        {
            var slots = await _service.GetAvailabilityAsync(businessId, dto);
            return Ok(slots);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id}/reschedule")]
    public async Task<IActionResult> Reschedule(int businessId, int id, [FromBody] RescheduleAppointmentDto dto)
    {
        try
        {
            var result = await _service.RescheduleAsync(businessId, id, dto);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> Cancel(int businessId, int id, [FromBody] CancelAppointmentDto dto)
    {
        try
        {
            var result = await _service.CancelAsync(businessId, id, dto);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id}/confirm")]
    public async Task<IActionResult> Confirm(int businessId, int id)
    {
        try
        {
            var result = await _service.ConfirmAsync(businessId, id);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id}/complete")]
    public async Task<IActionResult> Complete(int businessId, int id)
    {
        try
        {
            var result = await _service.CompleteAsync(businessId, id);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id}/noshow")]
    public async Task<IActionResult> NoShow(int businessId, int id)
    {
        try
        {
            var result = await _service.MarkNoShowAsync(businessId, id);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
