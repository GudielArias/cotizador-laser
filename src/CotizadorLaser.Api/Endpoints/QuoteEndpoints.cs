using CotizadorLaser.Api.Data;
using CotizadorLaser.Api.Dtos;
using CotizadorLaser.Api.Models;
using CotizadorLaser.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace CotizadorLaser.Api.Endpoints;

public static class QuoteEndpoints
{
    public static IEndpointRouteBuilder MapQuoteEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/quotes").WithTags("Quotes");

        group.MapGet("/", async (AppDbContext dbContext) =>
        {
            var quotes = await dbContext.Quotes
                .Include(quote => quote.Material)
                .OrderByDescending(quote => quote.CreatedAtUtc)
                .Select(quote => quote.ToDto())
                .ToListAsync();

            return Results.Ok(quotes);
        });

        group.MapGet("/{id:int}", async (int id, AppDbContext dbContext) =>
        {
            var quote = await dbContext.Quotes
                .Include(existing => existing.Material)
                .FirstOrDefaultAsync(existing => existing.Id == id);

            return quote is null ? Results.NotFound() : Results.Ok(quote.ToDto());
        });

        group.MapPost("/calculate", async (QuoteRequest request, AppDbContext dbContext, QuoteCalculator calculator) =>
        {
            var material = await dbContext.Materials.FirstOrDefaultAsync(existing => existing.Id == request.MaterialId && existing.IsActive);
            if (material is null)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    [nameof(request.MaterialId)] = ["Selecciona un material activo."]
                });
            }

            var settings = await dbContext.OperatingSettings.FirstAsync();
            var breakdown = calculator.Calculate(request, material, settings);

            return Results.Ok(new QuoteResponse(
                0,
                request.ProductName,
                material.Id,
                material.Name,
                request.MaterialQuantity,
                request.PieceLengthMm,
                request.PieceWidthMm,
                request.LaserMinutes,
                request.WorkMinutes,
                request.JewelryCost,
                request.PaintCost,
                request.VarnishCost,
                request.AdditionalSupplyCost,
                breakdown.EnergyCost,
                breakdown.MaterialCost,
                breakdown.LaborCost,
                breakdown.SuppliesCost,
                breakdown.TotalCost,
                breakdown.MarginPercentage,
                breakdown.SuggestedPrice,
                DateTime.UtcNow));
        });

        group.MapPost("/", async (QuoteRequest request, AppDbContext dbContext, QuoteCalculator calculator) =>
        {
            var material = await dbContext.Materials.FirstOrDefaultAsync(existing => existing.Id == request.MaterialId && existing.IsActive);
            if (material is null)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    [nameof(request.MaterialId)] = ["Selecciona un material activo."]
                });
            }

            var settings = await dbContext.OperatingSettings.FirstAsync();
            var breakdown = calculator.Calculate(request, material, settings);

            var quote = new Quote
            {
                ProductName = request.ProductName.Trim(),
                MaterialId = material.Id,
                MaterialQuantity = request.MaterialQuantity,
                PieceLengthMm = request.PieceLengthMm,
                PieceWidthMm = request.PieceWidthMm,
                LaserMinutes = request.LaserMinutes,
                WorkMinutes = request.WorkMinutes,
                JewelryCost = request.JewelryCost,
                PaintCost = request.PaintCost,
                VarnishCost = request.VarnishCost,
                AdditionalSupplyCost = request.AdditionalSupplyCost,
                MarginPercentage = breakdown.MarginPercentage,
                EnergyCost = breakdown.EnergyCost,
                MaterialCost = breakdown.MaterialCost,
                LaborCost = breakdown.LaborCost,
                SuppliesCost = breakdown.SuppliesCost,
                TotalCost = breakdown.TotalCost,
                SuggestedPrice = breakdown.SuggestedPrice,
                CreatedAtUtc = DateTime.UtcNow
            };

            dbContext.Quotes.Add(quote);
            await dbContext.SaveChangesAsync();
            await dbContext.Entry(quote).Reference(existing => existing.Material).LoadAsync();

            return Results.Created($"/api/quotes/{quote.Id}", quote.ToDto());
        });

        group.MapPut("/{id:int}", async (int id, QuoteRequest request, AppDbContext dbContext, QuoteCalculator calculator) =>
        {
            var quote = await dbContext.Quotes.FirstOrDefaultAsync(existing => existing.Id == id);
            if (quote is null)
            {
                return Results.NotFound();
            }

            var material = await dbContext.Materials.FirstOrDefaultAsync(existing => existing.Id == request.MaterialId && existing.IsActive);
            if (material is null)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    [nameof(request.MaterialId)] = ["Selecciona un material activo."]
                });
            }

            var settings = await dbContext.OperatingSettings.FirstAsync();
            var breakdown = calculator.Calculate(request, material, settings);

            quote.ProductName = request.ProductName.Trim();
            quote.MaterialId = material.Id;
            quote.MaterialQuantity = request.MaterialQuantity;
            quote.PieceLengthMm = request.PieceLengthMm;
            quote.PieceWidthMm = request.PieceWidthMm;
            quote.LaserMinutes = request.LaserMinutes;
            quote.WorkMinutes = request.WorkMinutes;
            quote.JewelryCost = request.JewelryCost;
            quote.PaintCost = request.PaintCost;
            quote.VarnishCost = request.VarnishCost;
            quote.AdditionalSupplyCost = request.AdditionalSupplyCost;
            quote.MarginPercentage = breakdown.MarginPercentage;
            quote.EnergyCost = breakdown.EnergyCost;
            quote.MaterialCost = breakdown.MaterialCost;
            quote.LaborCost = breakdown.LaborCost;
            quote.SuppliesCost = breakdown.SuppliesCost;
            quote.TotalCost = breakdown.TotalCost;
            quote.SuggestedPrice = breakdown.SuggestedPrice;

            await dbContext.SaveChangesAsync();
            await dbContext.Entry(quote).Reference(existing => existing.Material).LoadAsync();

            return Results.Ok(quote.ToDto());
        });

        group.MapDelete("/{id:int}", async (int id, AppDbContext dbContext) =>
        {
            var quote = await dbContext.Quotes.FindAsync(id);
            if (quote is null)
            {
                return Results.NotFound();
            }

            dbContext.Quotes.Remove(quote);
            await dbContext.SaveChangesAsync();
            return Results.NoContent();
        });

        return routes;
    }

    private static QuoteResponse ToDto(this Quote quote) =>
        new(
            quote.Id,
            quote.ProductName,
            quote.MaterialId,
            quote.Material.Name,
            quote.MaterialQuantity,
            quote.PieceLengthMm,
            quote.PieceWidthMm,
            quote.LaserMinutes,
            quote.WorkMinutes,
            quote.JewelryCost,
            quote.PaintCost,
            quote.VarnishCost,
            quote.AdditionalSupplyCost,
            quote.EnergyCost,
            quote.MaterialCost,
            quote.LaborCost,
            quote.SuppliesCost,
            quote.TotalCost,
            quote.MarginPercentage,
            quote.SuggestedPrice,
            quote.CreatedAtUtc);
}