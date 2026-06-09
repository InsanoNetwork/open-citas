using Microsoft.EntityFrameworkCore;
using CitasAPI.Data;
using CitasAPI.DTOs;
using CitasAPI.Models;

namespace CitasAPI.Services;

public class PricingService
{
    private readonly AppDbContext _db;
    private const decimal TaxRate = 0.16m; // IVA Mexico

    public PricingService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<QuoteResponseDto> CalculateQuoteAsync(int businessId, QuoteRequestDto dto)
    {
        var service = await _db.Services.FindAsync(dto.ServiceId)
            ?? throw new InvalidOperationException("Servicio no encontrado.");

        var staff = await _db.Staff.FindAsync(dto.StaffId)
            ?? throw new InvalidOperationException("Empleado no encontrado.");

        var rules = await _db.PriceRules
            .Where(r => r.BusinessId == businessId && r.IsActive)
            .ToListAsync();

        var breakdown = new List<PriceLineDto>();
        var basePrice = service.BasePrice;
        breakdown.Add(new PriceLineDto($"Servicio: {service.Name}", basePrice));

        // Staff multiplier
        var staffMultiplier = staff.PriceMultiplier;
        var subTotal = basePrice * staffMultiplier;
        if (staffMultiplier != 1.0m)
        {
            var diff = subTotal - basePrice;
            breakdown.Add(new PriceLineDto($"Multiplicador empleado ({staffMultiplier:F2}x)", diff));
        }

        // Apply rules
        decimal totalDiscounts = 0;
        decimal totalSurcharges = 0;
        var dayOfWeek = (int)dto.StartTime.DayOfWeek == 0 ? 7 : (int)dto.StartTime.DayOfWeek;
        var timeOfDay = dto.StartTime.TimeOfDay;

        foreach (var rule in rules)
        {
            if (!IsRuleApplicable(rule, dayOfWeek, timeOfDay))
                continue;

            var amount = rule.IsPercentage ? subTotal * rule.Value : rule.Value;

            switch (rule.Type)
            {
                case PriceRuleType.Surcharge:
                    totalSurcharges += amount;
                    breakdown.Add(new PriceLineDto($"Recargo: {rule.Name}", amount));
                    break;
                case PriceRuleType.Discount:
                case PriceRuleType.PackageDiscount:
                    totalDiscounts += amount;
                    breakdown.Add(new PriceLineDto($"Descuento: {rule.Name}", -amount));
                    break;
            }
        }

        var afterRules = subTotal + totalSurcharges - totalDiscounts;
        var tax = afterRules * TaxRate;
        var total = afterRules + tax;

        breakdown.Add(new PriceLineDto($"IVA ({TaxRate:P0})", tax));
        breakdown.Add(new PriceLineDto("Total", total));

        return new QuoteResponseDto(
            BasePrice: basePrice,
            StaffMultiplier: staffMultiplier,
            SubTotal: subTotal,
            Discounts: totalDiscounts,
            Surcharges: totalSurcharges,
            Tax: tax,
            Total: total,
            Breakdown: breakdown
        );
    }

    private static bool IsRuleApplicable(PriceRule rule, int dayOfWeek, TimeSpan timeOfDay)
    {
        if (rule.ApplicableDays != null)
        {
            var days = rule.ApplicableDays.Split(',').Select(int.Parse).ToList();
            if (!days.Contains(dayOfWeek)) return false;
        }

        if (rule.ApplicableFrom.HasValue && timeOfDay < rule.ApplicableFrom.Value)
            return false;

        if (rule.ApplicableTo.HasValue && timeOfDay > rule.ApplicableTo.Value)
            return false;

        return true;
    }
}
