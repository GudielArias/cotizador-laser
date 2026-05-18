using CotizadorLaser.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace CotizadorLaser.Api.Dtos;

public sealed record MaterialDto(
    int Id,
    string Name,
    string Kind,
    string Unit,
    decimal UnitCost,
    decimal ThicknessMm,
    decimal LengthMm,
    decimal WidthMm,
    decimal WastePercentage,
    bool IsActive);

public sealed class SaveMaterialRequest
{
    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    public MaterialKind Kind { get; set; }

    [MaxLength(30)]
    public string Unit { get; set; } = "pieza";

    [Range(0, double.MaxValue)]
    public decimal UnitCost { get; set; }

    [Range(0, double.MaxValue)]
    public decimal ThicknessMm { get; set; }

    [Range(0, double.MaxValue)]
    public decimal LengthMm { get; set; }

    [Range(0, double.MaxValue)]
    public decimal WidthMm { get; set; }

    [Range(0, 100)]
    public decimal WastePercentage { get; set; }

    public bool IsActive { get; set; } = true;
}