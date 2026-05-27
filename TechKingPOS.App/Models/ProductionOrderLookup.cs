namespace TechKingPOS.App.Models
{
    public class ProductionOrderLookup
    {
        public int Id { get; set; }

        public string OrderNo { get; set; } = "";

        public string ProductName { get; set; } = "";

        public string Status { get; set; } = "";
    }
}