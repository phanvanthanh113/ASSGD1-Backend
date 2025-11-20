using Microsoft.EntityFrameworkCore;
using Minecraft.Models;

namespace Minecraft.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet
        public DbSet<GameMode> GameModes { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Monster> Monsters { get; set; }
        public DbSet<MonsterKill> MonsterKills { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<PlayerQuest> PlayerQuests { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<Quest> Quests { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------------------------
            // GAME MODES
            // ---------------------------
            modelBuilder.Entity<GameMode>().HasData(
                new GameMode { GameModeId = 1, Name = "Survival", Description = "Chế độ sinh tồn – thu thập tài nguyên và chiến đấu với quái vật" },
                new GameMode { GameModeId = 2, Name = "Creative", Description = "Chế độ sáng tạo – xây dựng tự do không giới hạn" },
                new GameMode { GameModeId = 3, Name = "Adventure", Description = "Chế độ phiêu lưu – khám phá bản đồ và nhiệm vụ" },
                new GameMode { GameModeId = 4, Name = "Spectator", Description = "Chế độ quan sát – không tương tác với thế giới" },
                new GameMode { GameModeId = 5, Name = "Hardcore", Description = "Chế độ siêu khó – chỉ có một mạng sống" }
            );

            // ---------------------------
            // ITEMS
            // ---------------------------
            modelBuilder.Entity<Item>().HasData(
                new Item { ItemId = 1, Name = "Sword", Price = 50, ImageUrl = "sword.png", Description = "Vũ khí cận chiến cơ bản" },
                new Item { ItemId = 2, Name = "Bow", Price = 70, ImageUrl = "bow.png", Description = "Vũ khí tầm xa" },
                new Item { ItemId = 3, Name = "Pickaxe", Price = 40, ImageUrl = "pickaxe.png", Description = "Dụng cụ khai thác" },
                new Item { ItemId = 4, Name = "Armor", Price = 90, ImageUrl = "armor.png", Description = "Giáp cơ bản" },
                new Item { ItemId = 5, Name = "Magic Potion", Price = 120, ImageUrl = "potion.png", Description = "Bình hồi phục phép" }
            );

            // ---------------------------
            // MONSTERS
            // ---------------------------
            modelBuilder.Entity<Monster>().HasData(
                new Monster { MonsterId = 1, Name = "Zombie", HP = 50, Damage = 10, Description = "Quái ban đêm" },
                new Monster { MonsterId = 2, Name = "Skeleton", HP = 40, Damage = 12, Description = "Quái dùng cung tên" },
                new Monster { MonsterId = 3, Name = "Creeper", HP = 30, Damage = 50, Description = "Nổ sát thương lớn" },
                new Monster { MonsterId = 4, Name = "Spider", HP = 25, Damage = 8, Description = "Leo tường và tấn công nhanh" },
                new Monster { MonsterId = 5, Name = "Enderman", HP = 80, Damage = 20, Description = "Dịch chuyển nhanh" }
            );

            // ---------------------------
            // PLAYERS
            // ---------------------------
            modelBuilder.Entity<Player>().HasData(
                new Player { PlayerId = 1, Email = "player1@gmail.com", Password = "123456", Experience = 100, Health = 100, GameModeId = 1 },
                new Player { PlayerId = 2, Email = "player2@gmail.com", Password = "123456", Experience = 250, Health = 100, GameModeId = 2 },
                new Player { PlayerId = 3, Email = "player3@gmail.com", Password = "123456", Experience = 400, Health = 100, GameModeId = 3 },
                new Player { PlayerId = 4, Email = "player4@gmail.com", Password = "123456", Experience = 500, Health = 100, GameModeId = 4 },
                new Player { PlayerId = 5, Email = "player5@gmail.com", Password = "123456", Experience = 800, Health = 100, GameModeId = 5 }
            );

            // ---------------------------
            // QUESTS
            // ---------------------------
            modelBuilder.Entity<Quest>().HasData(
                new Quest { QuestId = 1, Name = "Thu thập 10 gỗ", Reward = 50, Description = "Nhiệm vụ thu thập cơ bản" },
                new Quest { QuestId = 2, Name = "Tiêu diệt 5 Zombie", Reward = 100, Description = "Nhiệm vụ chiến đấu" },
                new Quest { QuestId = 3, Name = "Đào 3 quặng sắt", Reward = 80, Description = "Nhiệm vụ khai thác" },
                new Quest { QuestId = 4, Name = "Xây 1 căn nhà", Reward = 120, Description = "Nhiệm vụ xây dựng" },
                new Quest { QuestId = 5, Name = "Khám phá đền cổ", Reward = 200, Description = "Nhiệm vụ phiêu lưu" }
            );

            // ---------------------------
            // VEHICLES
            // ---------------------------
            modelBuilder.Entity<Vehicle>().HasData(
                new Vehicle { VehicleId = 1, Name = "Horse", Speed = 40, Price = 150, Description = "Ngựa – di chuyển nhanh" },
                new Vehicle { VehicleId = 2, Name = "Boat", Speed = 30, Price = 100, Description = "Thuyền – đi biển" },
                new Vehicle { VehicleId = 3, Name = "Minecart", Speed = 50, Price = 200, Description = "Xe đường ray" },
                new Vehicle { VehicleId = 4, Name = "Pig Ride", Speed = 20, Price = 80, Description = "Cưỡi heo" },
                new Vehicle { VehicleId = 5, Name = "Elytra", Speed = 80, Price = 500, Description = "Cánh – bay trên trời" }
            );

            // ---------------------------
            // MONSTER KILLS
            // ---------------------------
            modelBuilder.Entity<MonsterKill>().HasData(
                new MonsterKill { MonsterKillId = 1, PlayerId = 1, MonsterId = 1, Quantity = 3 },
                new MonsterKill { MonsterKillId = 2, PlayerId = 1, MonsterId = 2, Quantity = 1 },
                new MonsterKill { MonsterKillId = 3, PlayerId = 2, MonsterId = 3, Quantity = 4 },
                new MonsterKill { MonsterKillId = 4, PlayerId = 3, MonsterId = 1, Quantity = 2 },
                new MonsterKill { MonsterKillId = 5, PlayerId = 4, MonsterId = 5, Quantity = 1 }
            );
            modelBuilder.Entity<PlayerQuest>().HasData(
                new PlayerQuest { PlayerQuestId = 1, PlayerId = 1, QuestId = 1 },
                new PlayerQuest { PlayerQuestId = 2, PlayerId = 1, QuestId = 2 },
                new PlayerQuest { PlayerQuestId = 3, PlayerId = 2, QuestId = 3 },
                new PlayerQuest { PlayerQuestId = 4, PlayerId = 3, QuestId = 4 },
                new PlayerQuest { PlayerQuestId = 5, PlayerId = 4, QuestId = 5 }
            );
            modelBuilder.Entity<Purchase>().HasData(
                new Purchase { PurchaseId = 1, PlayerId = 1, ItemId = 1, Price = 50 },
                new Purchase { PurchaseId = 2, PlayerId = 1, ItemId = 2, Price = 70 },
                new Purchase { PurchaseId = 3, PlayerId = 2, ItemId = 4, Price = 90 },
                new Purchase { PurchaseId = 4, PlayerId = 3, ItemId = 5, Price = 120 },
                new Purchase { PurchaseId = 5, PlayerId = 4, ItemId = 3, Price = 40 }
            );

        }
    }
}
