using Microsoft.EntityFrameworkCore;
using CitasAPI.Models;

namespace CitasAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Business> Businesses => Set<Business>();
    public DbSet<Staff> Staff => Set<Staff>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<StaffService> StaffServices => Set<StaffService>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<PriceRule> PriceRules => Set<PriceRule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StaffService>()
            .HasKey(ss => new { ss.StaffId, ss.ServiceId });

        modelBuilder.Entity<StaffService>()
            .HasOne(ss => ss.Staff)
            .WithMany(s => s.StaffServices)
            .HasForeignKey(ss => ss.StaffId);

        modelBuilder.Entity<StaffService>()
            .HasOne(ss => ss.Service)
            .WithMany(s => s.StaffServices)
            .HasForeignKey(ss => ss.ServiceId);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.RescheduledFrom)
            .WithMany()
            .HasForeignKey(a => a.RescheduledFromId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Business)
            .WithMany()
            .HasForeignKey(a => a.BusinessId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Customer)
            .WithMany(c => c.Appointments)
            .HasForeignKey(a => a.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Staff)
            .WithMany(s => s.Appointments)
            .HasForeignKey(a => a.StaffId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Service)
            .WithMany()
            .HasForeignKey(a => a.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PriceRule>()
            .HasOne(p => p.Business)
            .WithMany()
            .HasForeignKey(p => p.BusinessId);

        modelBuilder.Entity<Appointment>()
            .Property(a => a.TotalPrice).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<Appointment>()
            .Property(a => a.Discount).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<Appointment>()
            .Property(a => a.Tax).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<Appointment>()
            .Property(a => a.FinalPrice).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<Service>()
            .Property(s => s.BasePrice).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<Staff>()
            .Property(s => s.PriceMultiplier).HasColumnType("decimal(5,2)");
        modelBuilder.Entity<PriceRule>()
            .Property(p => p.Value).HasColumnType("decimal(18,4)");
    }
}
