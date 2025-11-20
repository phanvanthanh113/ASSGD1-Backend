namespace Minecraft.Models
{
    public class MonsterKill
    {
        public int MonsterKillId { get; set; }

        public int PlayerId { get; set; }
        public Player? Player { get; set; }

        public int MonsterId { get; set; }
        public Monster? Monster { get; set; }

        public int Quantity { get; set; }   // 🔥 QUAN TRỌNG: phải có thuộc tính này
    }
}
