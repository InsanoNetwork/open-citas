using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CitasAPI.Data;
using CitasAPI.DTOs;
using CitasAPI.Models;
using CitasAPI.Services;

namespace CitasAPI.Controllers;

[ApiController]
[Route("api/businesses/{businessId}/pricing")]
public class PricingController : ControllerBase
{
    private readonly PricingService _pricing;
    private readonly AppDbContext _db;

    public PricingController(PricingService pricing, AppDbContext db)
    {
        _pricing = pricing;
        _db = db;
    }

    [HttpPost("quote")]
    public async Task<IActionResult> GetQuote(int businessId, [FromBody] QuoteRequestDto dto)
    {
        try
        {
            var result = await _pricing.CalculateQuoteAsync(businessId, dto);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("rules")]
    public async Task<IActionResult> GetRules(int businessId)
    {
        var rules = await _db.PriceRules
            .Where(r => r.BusinessId == businessId)
            .ToListAsync();
        return Ok(rules);
    }

    [HttpPost("rules")]
    public async Task<IActionResult> CreateRule(int businessId, [FromBody] CreatePriceRuleDto dto)
    {
        var rule = new PriceRule
        {
            BusinessId = businessId,
            Name = dto.Name,
            Type = Enum.Parse<PriceRuleType>(dto.Type, ignoreCase: true),
            IsPercentage = dto.IsPercentage,
            Value = dto.Value,
            ApplicableDays = dto.ApplicableDays,
            ApplicableFrom = dto.ApplicableFrom,
            ApplicableTo = dto.ApplicableTo,
            MinAppointments = dto.MinAppointments,
            IsActive = dto.IsActive
        };

        _db.PriceRules.Add(rule);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetRules), new { businessId }, rule);
    }

    [HttpPut("rules/{ruleId}")]
    public async Task<IActionResult> UpdateRule(int businessId, int ruleId, [FromBody] CreatePriceRuleDto dto)
    {
        var rule = await _db.PriceRules
            .FirstOrDefaultAsync(r => r.Id == ruleId && r.BusinessId == businessId);

        if (rule == null) return NotFound(new { error = "Regla no encontrada." });

        rule.Name = dto.Name;
        rule.Type = Enum.Parse<PriceRuleType>(dto.Type, ignoreCase: true);
        rule.IsPercentage = dto.IsPercentage;
        rule.Value = dto.Value;
        rule.ApplicableDays = dto.ApplicableDays;
        rule.ApplicableFrom = dto.ApplicableFrom;
        rule.ApplicableTo = dto.ApplicableTo;
        rule.MinAppointments = dto.MinAppointments;
        rule.IsActive = dto.IsActive;

        await _db.SaveChangesAsync();
        return Ok(rule);
    }

    [HttpDelete("rules/{ruleId}")]
    public async Task<IActionResult> DeleteRule(int businessId, int ruleId)
    {
        var rule = await _db.PriceRules
            .FirstOrDefaultAsync(r => r.Id == ruleId && r.BusinessId == businessId);

        if (rule == null) return NotFound(new { error = "Regla no encontrada." });

        _db.PriceRules.Remove(rule);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
