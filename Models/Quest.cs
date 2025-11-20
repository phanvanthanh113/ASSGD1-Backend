namespace Minecraft.Models
{
    public class Quest
    {
        public int QuestId { get; set; }
        public string Name { get; set; } = "";
        public int Reward { get; set; }
        public string Description { get; set; } = "";
    }
}
