namespace CotizadorLaser.Api.Models;

public class OperatingSettings
{
    public int Id { get; set; } = 1;
    public decimal LaserPowerWatts { get; set; } = 20m;
    public decimal ElectricityRatePerKwh { get; set; } = 0.20m;
    public decimal HourlyWage { get; set; } = 7.50m;
    public decimal DefaultMarginPercentage { get; set; } = 30m;
}