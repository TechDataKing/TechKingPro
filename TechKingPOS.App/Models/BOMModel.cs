namespace TechKingPOS.App.Models
{
    public class BOMModel
    {
        public string ProductName { get; set; }
        public int Id { get; set; }

        public string? Description { get; set; }

        public string OutputUnit { get; set; }

        public decimal OutputQuantity { get; set; }

        public string Version { get; set; }

        public DateTime EffectiveDate { get; set; }

        public string Status { get; set; }

        public string? Notes { get; set; }

        public string? AttachmentPath { get; set; }

        public decimal TotalCost { get; set; }

        public List<BOMItem> Materials { get; set; } = new();
    }
}