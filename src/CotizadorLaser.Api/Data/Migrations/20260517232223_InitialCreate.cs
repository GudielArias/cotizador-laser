using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CotizadorLaser.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Materials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Kind = table.Column<int>(type: "INTEGER", nullable: false),
                    Unit = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    UnitCost = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    WastePercentage = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Materials", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OperatingSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    LaserPowerWatts = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    ElectricityRatePerKwh = table.Column<decimal>(type: "TEXT", precision: 10, scale: 4, nullable: false),
                    HourlyWage = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    DefaultMarginPercentage = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperatingSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Quotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductName = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    MaterialId = table.Column<int>(type: "INTEGER", nullable: false),
                    MaterialQuantity = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    LaserMinutes = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    WorkMinutes = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    JewelryCost = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    PaintCost = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    VarnishCost = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    AdditionalSupplyCost = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    MarginPercentage = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    EnergyCost = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    MaterialCost = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    LaborCost = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    SuppliesCost = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    TotalCost = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    SuggestedPrice = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Quotes_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Quotes_MaterialId",
                table: "Quotes",
                column: "MaterialId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OperatingSettings");

            migrationBuilder.DropTable(
                name: "Quotes");

            migrationBuilder.DropTable(
                name: "Materials");
        }
    }
}
