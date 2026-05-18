using CotizadorLaser.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CotizadorLaser.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<OperatingSettings> OperatingSettings => Set<OperatingSettings>();
    public DbSet<Quote> Quotes => Set<Quote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Material>()
            .Property(material => material.UnitCost)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Material>()
            .Property(material => material.ThicknessMm)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Material>()
            .Property(material => material.LengthMm)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Material>()
            .Property(material => material.WidthMm)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Material>()
            .Property(material => material.WastePercentage)
            .HasPrecision(5, 2);

        modelBuilder.Entity<OperatingSettings>()
            .Property(settings => settings.LaserPowerWatts)
            .HasPrecision(10, 2);

        modelBuilder.Entity<OperatingSettings>()
            .Property(settings => settings.ElectricityRatePerKwh)
            .HasPrecision(10, 4);

        modelBuilder.Entity<OperatingSettings>()
            .Property(settings => settings.HourlyWage)
            .HasPrecision(10, 2);

        modelBuilder.Entity<OperatingSettings>()
            .Property(settings => settings.DefaultMarginPercentage)
            .HasPrecision(5, 2);

        modelBuilder.Entity<Quote>()
            .HasOne(quote => quote.Material)
            .WithMany()
            .HasForeignKey(quote => quote.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);

        foreach (var propertyName in new[]
                 {
                     nameof(Quote.MaterialQuantity),
                     nameof(Quote.PieceLengthMm),
                     nameof(Quote.PieceWidthMm),
                     nameof(Quote.LaserMinutes),
                     nameof(Quote.WorkMinutes),
                     nameof(Quote.JewelryCost),
                     nameof(Quote.PaintCost),
                     nameof(Quote.VarnishCost),
                     nameof(Quote.AdditionalSupplyCost),
                     nameof(Quote.MarginPercentage),
                     nameof(Quote.EnergyCost),
                     nameof(Quote.MaterialCost),
                     nameof(Quote.LaborCost),
                     nameof(Quote.SuppliesCost),
                     nameof(Quote.TotalCost),
                     nameof(Quote.SuggestedPrice)
                 })
        {
            modelBuilder.Entity<Quote>()
                .Property(propertyName)
                .HasPrecision(10, 2);
        }
    }
}