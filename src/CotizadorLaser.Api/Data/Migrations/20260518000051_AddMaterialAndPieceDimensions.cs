using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CotizadorLaser.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMaterialAndPieceDimensions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PieceLengthCm",
                table: "Quotes",
                type: "TEXT",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PieceWidthCm",
                table: "Quotes",
                type: "TEXT",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LengthCm",
                table: "Materials",
                type: "TEXT",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ThicknessMm",
                table: "Materials",
                type: "TEXT",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "WidthCm",
                table: "Materials",
                type: "TEXT",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.Sql("""
                UPDATE Materials
                SET ThicknessMm = 3.0,
                    LengthCm = 60.0,
                    WidthCm = 30.0
                WHERE Name = 'Madera MDF 3mm'
                  AND ThicknessMm = 0
                  AND LengthCm = 0
                  AND WidthCm = 0;
                """);

            migrationBuilder.Sql("""
                UPDATE Materials
                SET ThicknessMm = 1.5,
                    LengthCm = 30.0,
                    WidthCm = 20.0
                WHERE Name = 'Cuero sintetico'
                  AND ThicknessMm = 0
                  AND LengthCm = 0
                  AND WidthCm = 0;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PieceLengthCm",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "PieceWidthCm",
                table: "Quotes");

            migrationBuilder.DropColumn(
                name: "LengthCm",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "ThicknessMm",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "WidthCm",
                table: "Materials");
        }
    }
}
