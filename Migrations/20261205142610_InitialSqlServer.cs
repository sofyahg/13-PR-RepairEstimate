using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RepairEstimate.Migrations
{
    /// <inheritdoc />
    public partial class InitialSqlServer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Materials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(28,18)", precision: 28, scale: 18, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(28,18)", precision: 28, scale: 18, nullable: false),
                    IncludeReserve = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Materials", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Materials",
                columns: new[] { "Id", "IncludeReserve", "Name", "Quantity", "Unit", "UnitPrice" },
                values: new object[,]
                {
                    { 1, true, "Ламинат", 18m, "м²", 950m },
                    { 2, false, "Краска для стен", 7.5m, "л", 520m },
                    { 3, true, "Плинтус", 16m, "м", 180m },
                    { 4, false, "Розетка", 5m, "шт.", 340m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Materials");
        }
    }
}
