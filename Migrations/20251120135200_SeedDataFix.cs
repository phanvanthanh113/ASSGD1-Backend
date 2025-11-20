using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Minecraft.Migrations
{
    /// <inheritdoc />
    public partial class SeedDataFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "PlayerQuests",
                columns: new[] { "PlayerQuestId", "IsCompleted", "PlayerId", "QuestId" },
                values: new object[,]
                {
                    { 1, false, 1, 1 },
                    { 2, false, 1, 2 },
                    { 3, false, 2, 3 },
                    { 4, false, 3, 4 },
                    { 5, false, 4, 5 }
                });

            migrationBuilder.InsertData(
                table: "Purchases",
                columns: new[] { "PurchaseId", "CreatedAt", "ItemId", "PlayerId", "Price", "VehicleId" },
                values: new object[,]
                {
                    { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 50, 0 },
                    { 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, 70, 0 },
                    { 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 2, 90, 0 },
                    { 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 3, 120, 0 },
                    { 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 4, 40, 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PlayerQuests",
                keyColumn: "PlayerQuestId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PlayerQuests",
                keyColumn: "PlayerQuestId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PlayerQuests",
                keyColumn: "PlayerQuestId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "PlayerQuests",
                keyColumn: "PlayerQuestId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "PlayerQuests",
                keyColumn: "PlayerQuestId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Purchases",
                keyColumn: "PurchaseId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Purchases",
                keyColumn: "PurchaseId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Purchases",
                keyColumn: "PurchaseId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Purchases",
                keyColumn: "PurchaseId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Purchases",
                keyColumn: "PurchaseId",
                keyValue: 5);
        }
    }
}
