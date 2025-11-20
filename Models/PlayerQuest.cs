namespace Minecraft.Models
{
    public class PlayerQuest
    {
        public int PlayerQuestId { get; set; }
        public int PlayerId { get; set; }
        public int QuestId { get; set; }
        public bool IsCompleted { get; set; }
    }
}
