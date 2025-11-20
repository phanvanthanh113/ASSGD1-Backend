namespace Minecraft.Models
{
    public class Purchase
    {
        public int PurchaseId { get; set; }
        public int PlayerId { get; set; }
        public int ItemId { get; set; }
        public int VehicleId { get; set; }
        public int Price { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
