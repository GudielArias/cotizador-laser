using CotizadorLaser.Api.Data;
using CotizadorLaser.Api.Dtos;
using CotizadorLaser.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CotizadorLaser.Api.Endpoints;

public static class MaterialEndpoints
{
    public static IEndpointRouteBuilder MapMaterialEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/materials").WithTags("Materials");

        group.MapGet("/", async (AppDbContext dbContext) =>
        {
            var materials = await dbContext.Materials
                .OrderBy(material => material.Name)
                .Select(material => material.ToDto())
                .ToListAsync();

            return Results.Ok(materials);
        });

        group.MapGet("/{id:int}", async (int id, AppDbContext dbContext) =>
        {
            var material = await dbContext.Materials
                .Where(existing => existing.Id == id)
                .Select(existing => existing.ToDto())
                .FirstOrDefaultAsync();

            return material is null ? Results.NotFound() : Results.Ok(material);
        });

        group.MapPost("/", async (SaveMaterialRequest request, AppDbContext dbContext) =>
        {
            var material = new Material
            {
                Name = request.Name.Trim(),
                Kind = request.Kind,
                Unit = request.Unit.Trim(),
                UnitCost = request.UnitCost,
                ThicknessMm = request.ThicknessMm,
                LengthMm = request.LengthMm,
                WidthMm = request.WidthMm,
                WastePercentage = request.WastePercentage,
                IsActive = request.IsActive
            };

            dbContext.Materials.Add(material);
            await dbContext.SaveChangesAsync();

            return Results.Created($"/api/materials/{material.Id}", material.ToDto());
        });

        group.MapPut("/{id:int}", async (int id, SaveMaterialRequest request, AppDbContext dbContext) =>
        {
            var material = await dbContext.Materials.FindAsync(id);
            if (material is null)
            {
                return Results.NotFound();
            }

            material.Name = request.Name.Trim();
            material.Kind = request.Kind;
            material.Unit = request.Unit.Trim();
            material.UnitCost = request.UnitCost;
            material.ThicknessMm = request.ThicknessMm;
            material.LengthMm = request.LengthMm;
            material.WidthMm = request.WidthMm;
            material.WastePercentage = request.WastePercentage;
            material.IsActive = request.IsActive;

            await dbContext.SaveChangesAsync();
            return Results.Ok(material.ToDto());
        });

        group.MapDelete("/{id:int}", async (int id, AppDbContext dbContext) =>
        {
            var material = await dbContext.Materials.FindAsync(id);
            if (material is null)
            {
                return Results.NotFound();
            }

            var hasQuotes = await dbContext.Quotes.AnyAsync(quote => quote.MaterialId == id);
            if (hasQuotes)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    [nameof(id)] = ["No puedes eliminar un material que ya fue usado en cotizaciones. Desactivalo o editalo."]
                });
            }

            dbContext.Materials.Remove(material);
            await dbContext.SaveChangesAsync();
            return Results.NoContent();
        });

        return routes;
    }

    private static MaterialDto ToDto(this Material material) =>
        new(
            material.Id,
            material.Name,
            material.Kind.ToString(),
            material.Unit,
            material.UnitCost,
            material.ThicknessMm,
            material.LengthMm,
            material.WidthMm,
            material.WastePercentage,
            material.IsActive);
}