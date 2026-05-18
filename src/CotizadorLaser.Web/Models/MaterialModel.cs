namespace CotizadorLaser.Web.Models;

public sealed class MaterialModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal UnitCost { get; set; }
    public decimal ThicknessMm { get; set; }
    public decimal LengthMm { get; set; }
    public decimal WidthMm { get; set; }
    public decimal WastePercentage { get; set; }
    public bool IsActive { get; set; }
    public string KindLabel => Kind switch
    {
        "Wood" => "Madera",
        "Leather" => "Cuero",
        _ => Kind
    };
}