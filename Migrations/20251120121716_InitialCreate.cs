using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Minecraft.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GameModes",
                columns: table => new
                {
                    GameModeId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameModes", x => x.GameModeId);
                });

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<int>(type: "INTEGER", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.ItemId);
                });

            migrationBuilder.CreateTable(
                name: "Monsters",
                columns: table => new
                {
                    MonsterId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    HP = table.Column<int>(type: "INTEGER", nullable: false),
                    Damage = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Monsters", x => x.MonsterId);
                });

            migrationBuilder.CreateTable(
                name: "PlayerQuests",
                columns: table => new
                {
                    PlayerQuestId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: false),
                    QuestId = table.Column<int>(type: "INTEGER", nullable: false),
                    IsCompleted = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerQuests", x => x.PlayerQuestId);
                });

            migrationBuilder.CreateTable(
                name: "Players",
                columns: table => new
                {
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Password = table.Column<string>(type: "TEXT", nullable: false),
                    Experience = table.Column<int>(type: "INTEGER", nullable: false),
                    Health = table.Column<int>(type: "INTEGER", nullable: false),
                    GameModeId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.PlayerId);
                });

            migrationBuilder.CreateTable(
                name: "Purchases",
                columns: table => new
                {
                    PurchaseId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: false),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    VehicleId = table.Column<int>(type: "INTEGER", nullable: false),
                    Price = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Purchases", x => x.PurchaseId);
                });

            migrationBuilder.CreateTable(
                name: "Quests",
                columns: table => new
                {
                    QuestId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Reward = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quests", x => x.QuestId);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    VehicleId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Speed = table.Column<int>(type: "INTEGER", nullable: false),
                    Price = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.VehicleId);
                });

            migrationBuilder.CreateTable(
                name: "MonsterKills",
                columns: table => new
                {
                    MonsterKillId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: false),
                    MonsterId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonsterKills", x => x.MonsterKillId);
                    table.ForeignKey(
                        name: "FK_MonsterKills_Monsters_MonsterId",
                        column: x => x.MonsterId,
                        principalTable: "Monsters",
                        principalColumn: "MonsterId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MonsterKills_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "PlayerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "GameModes",
                columns: new[] { "GameModeId", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Chế độ sinh tồn – thu thập tài nguyên và chiến đấu với quái vật", "Survival" },
                    { 2, "Chế độ sáng tạo – xây dựng tự do không giới hạn", "Creative" },
                    { 3, "Chế độ phiêu lưu – khám phá bản đồ và nhiệm vụ", "Adventure" },
                    { 4, "Chế độ quan sát – không tương tác với thế giới", "Spectator" },
                    { 5, "Chế độ siêu khó – chỉ có một mạng sống", "Hardcore" }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "ItemId", "Description", "ImageUrl", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "Vũ khí cận chiến cơ bản", "sword.png", "Sword", 50 },
                    { 2, "Vũ khí tầm xa", "bow.png", "Bow", 70 },
                    { 3, "Dụng cụ khai thác", "pickaxe.png", "Pickaxe", 40 },
                    { 4, "Giáp cơ bản", "armor.png", "Armor", 90 },
                    { 5, "Bình hồi phục phép", "potion.png", "Magic Potion", 120 }
                });

            migrationBuilder.InsertData(
                table: "Monsters",
                columns: new[] { "MonsterId", "Damage", "Description", "HP", "Name" },
                values: new object[,]
                {
                    { 1, 10, "Quái ban đêm", 50, "Zombie" },
                    { 2, 12, "Quái dùng cung tên", 40, "Skeleton" },
                    { 3, 50, "Nổ sát thương lớn", 30, "Creeper" },
                    { 4, 8, "Leo tường và tấn công nhanh", 25, "Spider" },
                    { 5, 20, "Dịch chuyển nhanh", 80, "Enderman" }
                });

            migrationBuilder.InsertData(
                table: "Players",
                columns: new[] { "PlayerId", "Email", "Experience", "GameModeId", "Health", "Password" },
                values: new object[,]
                {
                    { 1, "player1@gmail.com", 100, 1, 100, "123456" },
                    { 2, "player2@gmail.com", 250, 2, 100, "123456" },
                    { 3, "player3@gmail.com", 400, 3, 100, "123456" },
                    { 4, "player4@gmail.com", 500, 4, 100, "123456" },
                    { 5, "player5@gmail.com", 800, 5, 100, "123456" }
                });

            migrationBuilder.InsertData(
                table: "Quests",
                columns: new[] { "QuestId", "Description", "Name", "Reward" },
                values: new object[,]
                {
                    { 1, "Nhiệm vụ thu thập cơ bản", "Thu thập 10 gỗ", 50 },
                    { 2, "Nhiệm vụ chiến đấu", "Tiêu diệt 5 Zombie", 100 },
                    { 3, "Nhiệm vụ khai thác", "Đào 3 quặng sắt", 80 },
                    { 4, "Nhiệm vụ xây dựng", "Xây 1 căn nhà", 120 },
                    { 5, "Nhiệm vụ phiêu lưu", "Khám phá đền cổ", 200 }
                });

            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "VehicleId", "Description", "Name", "Price", "Speed" },
                values: new object[,]
                {
                    { 1, "Ngựa – di chuyển nhanh", "Horse", 150, 40 },
                    { 2, "Thuyền – đi biển", "Boat", 100, 30 },
                    { 3, "Xe đường ray", "Minecart", 200, 50 },
                    { 4, "Cưỡi heo", "Pig Ride", 80, 20 },
                    { 5, "Cánh – bay trên trời", "Elytra", 500, 80 }
                });

            migrationBuilder.InsertData(
                table: "MonsterKills",
                columns: new[] { "MonsterKillId", "MonsterId", "PlayerId", "Quantity" },
                values: new object[,]
                {
                    { 1, 1, 1, 3 },
                    { 2, 2, 1, 1 },
                    { 3, 3, 2, 4 },
                    { 4, 1, 3, 2 },
                    { 5, 5, 4, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MonsterKills_MonsterId",
                table: "MonsterKills",
                column: "MonsterId");

            migrationBuilder.CreateIndex(
                name: "IX_MonsterKills_PlayerId",
                table: "MonsterKills",
                column: "PlayerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GameModes");

            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "MonsterKills");

            migrationBuilder.DropTable(
                name: "PlayerQuests");

            migrationBuilder.DropTable(
                name: "Purchases");

            migrationBuilder.DropTable(
                name: "Quests");

            migrationBuilder.DropTable(
                name: "Vehicles");

            migrationBuilder.DropTable(
                name: "Monsters");

            migrationBuilder.DropTable(
                name: "Players");
        }
    }
}
