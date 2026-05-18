using CotizadorLaser.Api.Data;
using CotizadorLaser.Api.Dtos;
using CotizadorLaser.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CotizadorLaser.Api.Endpoints;

public static class SettingsEndpoints
{
    public static IEndpointRouteBuilder MapSettingsEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/settings").WithTags("Settings");

        group.MapGet("/", async (AppDbContext dbContext) =>
        {
            var settings = await GetSettingsAsync(dbContext);
            return Results.Ok(settings.ToDto());
        });

        group.MapPut("/", async (UpdateOperatingSettingsRequest request, AppDbContext dbContext) =>
        {
            var settings = await GetSettingsAsync(dbContext);
            settings.LaserPowerWatts = request.LaserPowerWatts;
            settings.ElectricityRatePerKwh = request.ElectricityRatePerKwh;
            settings.HourlyWage = request.HourlyWage;
            settings.DefaultMarginPercentage = request.DefaultMarginPercentage;

            await dbContext.SaveChangesAsync();
            return Results.Ok(settings.ToDto());
        });

        return routes;
    }

    private static async Task<OperatingSettings> GetSettingsAsync(AppDbContext dbContext) =>
        await dbContext.OperatingSettings.FirstAsync();

    private static OperatingSettingsDto ToDto(this OperatingSettings settings) =>
        new(
            settings.LaserPowerWatts,
            settings.ElectricityRatePerKwh,
            settings.HourlyWage,
            settings.DefaultMarginPercentage);
}