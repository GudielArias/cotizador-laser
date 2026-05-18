using System.ComponentModel.DataAnnotations;

namespace CotizadorLaser.Web.Models;

public sealed class QuoteRequestModel
{
    [Required]
    public string ProductName { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int MaterialId { get; set; }

    [Range(0.0001, double.MaxValue)]
    public decimal MaterialQuantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal PieceLengthMm { get; set; }

    [Range(0, double.MaxValue)]
    public decimal PieceWidthMm { get; set; }

    [Range(0, double.MaxValue)]
    public decimal LaserMinutes { get; set; }

    [Range(0, double.MaxValue)]
    public decimal WorkMinutes { get; set; }

    [Range(0, double.MaxValue)]
    public decimal JewelryCost { get; set; }

    [Range(0, double.MaxValue)]
    public decimal PaintCost { get; set; }

    [Range(0, double.MaxValue)]
    public decimal VarnishCost { get; set; }

    [Range(0, double.MaxValue)]
    public decimal AdditionalSupplyCost { get; set; }

    [Range(0, 500)]
    public decimal? MarginPercentage { get; set; }
}