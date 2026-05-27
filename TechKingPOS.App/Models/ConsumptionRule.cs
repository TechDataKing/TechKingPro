namespace TechKingPOS.App.Models
{
    public class ConsumptionRule
    {
        public ConsumptionType ConsumptionType { get; set; }

        public bool RequiresQuantity { get; set; }

        public bool RequiresLength { get; set; }

        public bool RequiresWidth { get; set; }

        public bool RequiresHeight { get; set; }

        public bool AllowsTolerance { get; set; }

        public bool AllowsWastage { get; set; }

        public string BaseUnit { get; set; } = "";
    }
}