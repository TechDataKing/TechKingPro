namespace TechKingPOS.App.Models
{
    public class ItemAnchor
    {
        public int Id { get; set; }

        public int BranchId { get; set; }

        public int ItemId { get; set; }

        public string InventoryUnit { get; set; } = "";

        public string ConsumptionUnit { get; set; } = "";

        public ConsumptionType ConsumptionType { get; set; }

        public decimal QtyPerInventoryUnit { get; set; }

        // DIMENSIONS
        public decimal? Length { get; set; }

        public decimal? Width { get; set; }

        public decimal? Height { get; set; }

        // DIMENSION UNITS
        public string? LengthUnit { get; set; }

        public string? WidthUnit { get; set; }

        public string? HeightUnit { get; set; }

        public string? Notes { get; set; }
        public string? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}