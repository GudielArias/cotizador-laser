using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CotizadorLaser.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameDimensionsToMm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PieceWidthCm",
                table: "Quotes",
                newName: "PieceWidthMm");

            migrationBuilder.RenameColumn(
                name: "PieceLengthCm",
                table: "Quotes",
                newName: "PieceLengthMm");

            migrationBuilder.RenameColumn(
                name: "WidthCm",
                table: "Materials",
                newName: "WidthMm");

            migrationBuilder.RenameColumn(
                name: "LengthCm",
                table: "Materials",
                newName: "LengthMm");

            migrationBuilder.Sql("""
                UPDATE Materials
                SET LengthMm = LengthMm * 10,
                    WidthMm = WidthMm * 10;
                """);

            migrationBuilder.Sql("""
                UPDATE Quotes
                SET PieceLengthMm = PieceLengthMm * 10,
                    PieceWidthMm = PieceWidthMm * 10;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE Materials
                SET LengthMm = LengthMm / 10.0,
                    WidthMm = WidthMm / 10.0;
                """);

            migrationBuilder.Sql("""
                UPDATE Quotes
                SET PieceLengthMm = PieceLengthMm / 10.0,
                    PieceWidthMm = PieceWidthMm / 10.0;
                """);

            migrationBuilder.RenameColumn(
                name: "PieceWidthMm",
                table: "Quotes",
                newName: "PieceWidthCm");

            migrationBuilder.RenameColumn(
                name: "PieceLengthMm",
                table: "Quotes",
                newName: "PieceLengthCm");

            migrationBuilder.RenameColumn(
                name: "WidthMm",
                table: "Materials",
                newName: "WidthCm");

            migrationBuilder.RenameColumn(
                name: "LengthMm",
                table: "Materials",
                newName: "LengthCm");
        }
    }
}
