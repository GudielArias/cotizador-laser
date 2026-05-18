using System.ComponentModel.DataAnnotations;

namespace CotizadorLaser.Api.Models;

public class Material
{
    public int Id { get; set; }

    [MaxLength(120)]
    public required string Name { get; set; }

    public MaterialKind Kind { get; set; }

    [MaxLength(30)]
    public string Unit { get; set; } = "pieza";

    public decimal UnitCost { get; set; }

    public decimal ThicknessMm { get; set; }

    public decimal LengthMm { get; set; }

    public decimal WidthMm { get; set; }

    public decimal WastePercentage { get; set; }

    public bool IsActive { get; set; } = true;
}