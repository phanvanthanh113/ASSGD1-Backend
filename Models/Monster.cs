namespace Minecraft.Models
{
    public class Monster
    {
        public int MonsterId { get; set; }
        public string Name { get; set; } = "";
        public int HP { get; set; }
        public int Damage { get; set; }
        public string Description { get; set; } = "";
    }
}
