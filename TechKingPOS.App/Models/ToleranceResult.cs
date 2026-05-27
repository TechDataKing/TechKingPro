namespace TechKingPOS.App.Models
{
    public class ToleranceResult
    {
        public decimal Min { get; set; }

        public decimal Max { get; set; }

        public decimal Value { get; set; }

        public string Unit { get; set; } = "";
    }
}