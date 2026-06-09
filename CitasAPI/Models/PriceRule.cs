namespace CitasAPI.Models;

public enum PriceRuleType
{
    Surcharge = 0,       // recargo (ej. fin de semana)
    Discount = 1,        // descuento (ej. cliente frecuente)
    PackageDiscount = 2  // descuento por paquete de servicios
}

public class PriceRule
{
    public int Id { get; set; }
    public int BusinessId { get; set; }
    public string Name { get; set; } = string.Empty;
    public PriceRuleType Type { get; set; }
    public bool IsPercentage { get; set; } = true;
    public decimal Value { get; set; } // porcentaje (0.10 = 10%) o monto fijo
    public string? ApplicableDays { get; set; } // "6,7" = sáb/dom
    public TimeSpan? ApplicableFrom { get; set; }
    public TimeSpan? ApplicableTo { get; set; }
    public int? MinAppointments { get; set; } // para descuento por frecuencia
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Business Business { get; set; } = null!;
}
