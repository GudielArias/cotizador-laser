using System.ComponentModel.DataAnnotations;

namespace CotizadorLaser.Api.Dtos;

public sealed record OperatingSettingsDto(
    decimal LaserPowerWatts,
    decimal ElectricityRatePerKwh,
    decimal HourlyWage,
    decimal DefaultMarginPercentage);

public sealed class UpdateOperatingSettingsRequest
{
    [Range(1, double.MaxValue)]
    public decimal LaserPowerWatts { get; set; } = 20m;

    [Range(0, double.MaxValue)]
    public decimal ElectricityRatePerKwh { get; set; } = 0.20m;

    [Range(0, double.MaxValue)]
    public decimal HourlyWage { get; set; } = 7.50m;

    [Range(0, 500)]
    public decimal DefaultMarginPercentage { get; set; } = 30m;
}