namespace CitasAPI.DTOs;

public record QuoteRequestDto(
    int ServiceId,
    int StaffId,
    DateTime StartTime
);

public record QuoteResponseDto(
    decimal BasePrice,
    decimal StaffMultiplier,
    decimal SubTotal,
    decimal Discounts,
    decimal Surcharges,
    decimal Tax,
    decimal Total,
    List<PriceLineDto> Breakdown
);

public record PriceLineDto(
    string Description,
    decimal Amount
);

public record CreatePriceRuleDto(
    string Name,
    string Type, // "surcharge" | "discount" | "package_discount"
    bool IsPercentage,
    decimal Value,
    string? ApplicableDays,
    TimeSpan? ApplicableFrom,
    TimeSpan? ApplicableTo,
    int? MinAppointments,
    bool IsActive
);
