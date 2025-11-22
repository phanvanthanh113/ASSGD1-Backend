using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Minecraft.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VehicleId",
                table: "Players",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Players",
                keyColumn: "PlayerId",
                keyValue: 1,
                column: "VehicleId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Players",
                keyColumn: "PlayerId",
                keyValue: 2,
                column: "VehicleId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Players",
                keyColumn: "PlayerId",
                keyValue: 3,
                column: "VehicleId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Players",
                keyColumn: "PlayerId",
                keyValue: 4,
                column: "VehicleId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Players",
                keyColumn: "PlayerId",
                keyValue: 5,
                column: "VehicleId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Players_VehicleId",
                table: "Players",
                column: "VehicleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Players_Vehicles_VehicleId",
                table: "Players",
                column: "VehicleId",
                principalTable: "Vehicles",
                principalColumn: "VehicleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Players_Vehicles_VehicleId",
                table: "Players");

            migrationBuilder.DropIndex(
                name: "IX_Players_VehicleId",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "VehicleId",
                table: "Players");
        }
    }
}
