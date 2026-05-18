using System.ComponentModel.DataAnnotations;

namespace CotizadorLaser.Api.Models;

public class Quote
{
    public int Id { get; set; }

    [MaxLength(150)]
    public required string ProductName { get; set; }

    public int MaterialId { get; set; }

    public Material Material { get; set; } = default!;

    public decimal MaterialQuantity { get; set; }

    public decimal PieceLengthMm { get; set; }

    public decimal PieceWidthMm { get; set; }

    public decimal LaserMinutes { get; set; }

    public decimal WorkMinutes { get; set; }

    public decimal JewelryCost { get; set; }

    public decimal PaintCost { get; set; }

    public decimal VarnishCost { get; set; }

    public decimal AdditionalSupplyCost { get; set; }

    public decimal MarginPercentage { get; set; }

    public decimal EnergyCost { get; set; }

    public decimal MaterialCost { get; set; }

    public decimal LaborCost { get; set; }

    public decimal SuppliesCost { get; set; }

    public decimal TotalCost { get; set; }

    public decimal SuggestedPrice { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}