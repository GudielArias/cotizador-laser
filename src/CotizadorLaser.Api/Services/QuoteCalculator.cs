using CotizadorLaser.Api.Dtos;
using CotizadorLaser.Api.Models;

namespace CotizadorLaser.Api.Services;

public class QuoteCalculator
{
    private const decimal PieceSpacingMm = 5m;

    public QuoteBreakdown Calculate(QuoteRequest request, Material material, OperatingSettings settings)
    {
        var margin = request.MarginPercentage ?? settings.DefaultMarginPercentage;
        var effectiveMaterialQuantity = request.MaterialQuantity * (1 + (material.WastePercentage / 100m));
        var materialUsageUnits = CalculateMaterialUsageUnits(request, material, effectiveMaterialQuantity);
        var materialCost = RoundCurrency(materialUsageUnits * material.UnitCost);
        var energyCost = RoundCurrency((settings.LaserPowerWatts / 1000m) * (request.LaserMinutes / 60m) * settings.ElectricityRatePerKwh);
        var laborCost = RoundCurrency((request.WorkMinutes / 60m) * settings.HourlyWage);
        var suppliesCost = RoundCurrency(request.JewelryCost + request.PaintCost + request.VarnishCost + request.AdditionalSupplyCost);
        var totalCost = RoundCurrency(materialCost + energyCost + laborCost + suppliesCost);
        var suggestedPrice = RoundCurrency(totalCost * (1 + (margin / 100m)));

        return new QuoteBreakdown(
            EnergyCost: energyCost,
            MaterialCost: materialCost,
            LaborCost: laborCost,
            SuppliesCost: suppliesCost,
            TotalCost: totalCost,
            MarginPercentage: margin,
            SuggestedPrice: suggestedPrice);
    }

    private static decimal CalculateMaterialUsageUnits(QuoteRequest request, Material material, decimal effectiveMaterialQuantity)
    {
        var stockArea = material.LengthMm * material.WidthMm;
        var pieceArea = CalculatePieceAreaWithSpacing(request.PieceLengthMm, request.PieceWidthMm);

        if (stockArea <= 0 || pieceArea <= 0)
        {
            return effectiveMaterialQuantity;
        }

        return effectiveMaterialQuantity * (pieceArea / stockArea);
    }

    private static decimal CalculatePieceAreaWithSpacing(decimal pieceLengthMm, decimal pieceWidthMm)
    {
        var effectiveLengthMm = pieceLengthMm + PieceSpacingMm;
        var effectiveWidthMm = pieceWidthMm + PieceSpacingMm;

        return effectiveLengthMm * effectiveWidthMm;
    }

    private static decimal RoundCurrency(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}

public sealed record QuoteBreakdown(
    decimal EnergyCost,
    decimal MaterialCost,
    decimal LaborCost,
    decimal SuppliesCost,
    decimal TotalCost,
    decimal MarginPercentage,
    decimal SuggestedPrice);