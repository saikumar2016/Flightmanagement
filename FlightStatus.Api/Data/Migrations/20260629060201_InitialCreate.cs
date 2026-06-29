using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlightStatus.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FlightQueryLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FlightNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    FlightDate = table.Column<DateOnly>(type: "date", nullable: false),
                    QueriedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResultStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ProviderUsed = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AeroTrackResponded = table.Column<bool>(type: "bit", nullable: false),
                    QuickFlightResponded = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FlightQueryLogs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FlightQueryLogs_FlightNumber_FlightDate",
                table: "FlightQueryLogs",
                columns: new[] { "FlightNumber", "FlightDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FlightQueryLogs");
        }
    }
}
