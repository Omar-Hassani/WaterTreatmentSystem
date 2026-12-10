using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WaterTreatmentSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class HardenSchemaAndIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WaterQualityAnalyses_PlantId",
                table: "WaterQualityAnalyses");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceLogs_PlantId",
                table: "MaintenanceLogs");

            migrationBuilder.AlterColumn<string>(
                name: "PlantType",
                table: "Plants",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "Plants",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "TechnicianName",
                table: "MaintenanceLogs",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "MaintenanceLogs",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_WaterQualityAnalyses_PlantId_AnalysisDate",
                table: "WaterQualityAnalyses",
                columns: new[] { "PlantId", "AnalysisDate" });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceLogs_PlantId_MaintenanceDate",
                table: "MaintenanceLogs",
                columns: new[] { "PlantId", "MaintenanceDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WaterQualityAnalyses_PlantId_AnalysisDate",
                table: "WaterQualityAnalyses");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceLogs_PlantId_MaintenanceDate",
                table: "MaintenanceLogs");

            migrationBuilder.AlterColumn<string>(
                name: "PlantType",
                table: "Plants",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "Plants",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "TechnicianName",
                table: "MaintenanceLogs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "MaintenanceLogs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.CreateIndex(
                name: "IX_WaterQualityAnalyses_PlantId",
                table: "WaterQualityAnalyses",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceLogs_PlantId",
                table: "MaintenanceLogs",
                column: "PlantId");
        }
    }
}
