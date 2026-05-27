namespace TechKingPOS.App.Models
{
    public class ConsumptionResult
    {
        public decimal RequiredQty { get; set; }

        public decimal WastageQty { get; set; }

        public decimal FinalQty { get; set; }

        public decimal InventoryEquivalentQty { get; set; }

        public string BaseUnit { get; set; } = "";
    }
}