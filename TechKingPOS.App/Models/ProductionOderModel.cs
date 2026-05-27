namespace TechKingPOS.App.Models
{
    public class ProductionOrderModel
    {
        public int Id { get; set; }

        public string OrderNo { get; set; } = "";

        public DateTime OrderDate { get; set; }

        public int BOMId { get; set; }

        public string ProductName { get; set; } = "";

        public decimal PlannedQty { get; set; }

        public decimal ActualQty { get; set; }

        public string Unit { get; set; } = "";

        public string Warehouse { get; set; } = "";

        public string Status { get; set; } = "";

        public string Remarks { get; set; } = "";
    }
}