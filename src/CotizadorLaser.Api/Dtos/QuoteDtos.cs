using System.ComponentModel.DataAnnotations;

namespace CotizadorLaser.Api.Dtos;

public sealed class QuoteRequest
{
    [Required]
    [MaxLength(150)]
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

public sealed record QuoteResponse(
    int Id,
    string ProductName,
    int MaterialId,
    string MaterialName,
    decimal MaterialQuantity,
    decimal PieceLengthMm,
    decimal PieceWidthMm,
    decimal LaserMinutes,
    decimal WorkMinutes,
    decimal JewelryCost,
    decimal PaintCost,
    decimal VarnishCost,
    decimal AdditionalSupplyCost,
    decimal EnergyCost,
    decimal MaterialCost,
    decimal LaborCost,
    decimal SuppliesCost,
    decimal TotalCost,
    decimal MarginPercentage,
    decimal SuggestedPrice,
    DateTime CreatedAtUtc);