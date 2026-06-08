namespace CitasAPI.DTOs;

public record CreateBusinessDto(
    string Name,
    string Address,
    string Phone,
    string? TimeZone,
    TimeSpan? OpenTime,
    TimeSpan? CloseTime,
    int? MinAdvanceMinutes,
    int? MaxAdvanceDays
);

public record CreateStaffDto(
    string Name,
    string Email,
    string Phone,
    TimeSpan? WorkStart,
    TimeSpan? WorkEnd,
    string? WorkDays,
    decimal? PriceMultiplier,
    List<int>? ServiceIds
);

public record CreateServiceDto(
    string Name,
    string? Description,
    int DurationMinutes,
    decimal BasePrice,
    string? Category
);

public record CreateCustomerDto(
    string Name,
    string Email,
    string Phone,
    string? Notes
);
