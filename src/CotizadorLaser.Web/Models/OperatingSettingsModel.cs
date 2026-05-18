namespace CotizadorLaser.Web.Models;

public sealed class OperatingSettingsModel
{
    public decimal LaserPowerWatts { get; set; }
    public decimal ElectricityRatePerKwh { get; set; }
    public decimal HourlyWage { get; set; }
    public decimal DefaultMarginPercentage { get; set; }
}