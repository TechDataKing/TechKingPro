using TechKingPOS.App.Models;

namespace TechKingPOS.App.Services
{
    public static class ConsumptionEngine
    {
        // =========================================
        // DIRECT COUNT
        // =========================================

        public static decimal CalculateDirectCount(
            decimal qty)
        {
            return qty;
        }

        // =========================================
        // WEIGHT
        // =========================================

        public static decimal CalculateWeight(
            decimal qty,
            string unit)
        {
            if (unit.ToLower() == "g")
                return qty * 0.001m;

            return qty;
        }

        // =========================================
        // LIQUID
        // =========================================

        public static decimal CalculateLiquid(
            decimal qty,
            string unit)
        {
            if (unit.ToLower() == "ml")
                return qty * 0.001m;

            return qty;
        }

        // =========================================
        // LINEAR
        // =========================================

        public static decimal CalculateLinear(
            decimal length,
            string unit,
            decimal qty)
        {
            decimal meters =
                UnitConverter.ConvertLength(
                    length,
                    unit);

            return meters * qty;
        }

        // =========================================
        // AREA
        // =========================================

        public static decimal CalculateArea(
            decimal length,
            decimal width,
            string unit,
            decimal qty)
        {
            decimal area =
                UnitConverter.CalculateArea(
                    length,
                    width,
                    unit);

            return area * qty;
        }

        // =========================================
        // VOLUME
        // =========================================

        public static decimal CalculateVolume(
            decimal length,
            decimal width,
            decimal height,
            string unit,
            decimal qty)
        {
            decimal volume =
                UnitConverter.CalculateVolume(
                    length,
                    width,
                    height,
                    unit);

            return volume * qty;
        }
    }
}