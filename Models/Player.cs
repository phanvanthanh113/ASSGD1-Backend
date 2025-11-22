namespace Minecraft.Models
{
    public class Player
    {
        public int PlayerId { get; set; }
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public int Experience { get; set; }
        public int Health { get; set; }
        public int GameModeId { get; set; }
        public int? VehicleId { get; set; }
        public Vehicle? Vehicle { get; set; }

    }
}
