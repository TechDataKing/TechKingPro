namespace TechKingPOS.App.Models
{
    public class BatchInfoModel
    {
        public int Id { get; set; }

        public string BatchNo { get; set; } = "";

        public DateTime BatchDate { get; set; }

        public decimal PlannedQty { get; set; }

        public string Unit { get; set; } = "";

        public string Status { get; set; } = "";
    }
}