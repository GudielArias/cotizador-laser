using System.ComponentModel.DataAnnotations;

namespace CotizadorLaser.Web.Models;

public sealed class SaveMaterialModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Kind { get; set; } = "Wood";

    [Required]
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