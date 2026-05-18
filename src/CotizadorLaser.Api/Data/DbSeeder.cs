using CotizadorLaser.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CotizadorLaser.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext)
    {
        if (!await dbContext.OperatingSettings.AnyAsync())
        {
            dbContext.OperatingSettings.Add(new OperatingSettings());
        }

        if (!await dbContext.Materials.AnyAsync())
        {
            dbContext.Materials.AddRange(
                new Material
                {
                    Name = "Madera MDF 3mm",
                    Kind = MaterialKind.Wood,
                    Unit = "pieza",
                    UnitCost = 2.50m,
                    ThicknessMm = 3m,
                    LengthMm = 600m,
                    WidthMm = 300m,
                    WastePercentage = 10m,
                    IsActive = true
                },
                new Material
                {
                    Name = "Cuero sintetico",
                    Kind = MaterialKind.Leather,
                    Unit = "pieza",
                    UnitCost = 3.20m,
                    ThicknessMm = 1.5m,
                    LengthMm = 300m,
                    WidthMm = 200m,
                    WastePercentage = 8m,
                    IsActive = true
                });
        }
        else
        {
            var mdf = await dbContext.Materials.FirstOrDefaultAsync(material => material.Name == "Madera MDF 3mm");
            if (mdf is not null && mdf.ThicknessMm == 0 && mdf.LengthMm == 0 && mdf.WidthMm == 0)
            {
                mdf.ThicknessMm = 3m;
                mdf.LengthMm = 600m;
                mdf.WidthMm = 300m;
            }

            var leather = await dbContext.Materials.FirstOrDefaultAsync(material => material.Name == "Cuero sintetico");
            if (leather is not null && leather.ThicknessMm == 0 && leather.LengthMm == 0 && leather.WidthMm == 0)
            {
                leather.ThicknessMm = 1.5m;
                leather.LengthMm = 300m;
                leather.WidthMm = 200m;
            }
        }

        await dbContext.SaveChangesAsync();
    }
}