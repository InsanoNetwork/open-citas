namespace CitasAPI.Models;

public class Staff
{
    public int Id { get; set; }
    public int BusinessId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public TimeSpan WorkStart { get; set; } = new(9, 0, 0);
    public TimeSpan WorkEnd { get; set; } = new(18, 0, 0);
    public string WorkDays { get; set; } = "1,2,3,4,5"; // ISO days: 1=Mon..7=Sun
    public decimal PriceMultiplier { get; set; } = 1.0m;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Business Business { get; set; } = null!;
    public ICollection<StaffService> StaffServices { get; set; } = new List<StaffService>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
