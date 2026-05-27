using TechKingPOS.App.Models;

namespace TechKingPOS.App.Services
{
    public static class ToleranceEngine
    {
        public static ToleranceResult Calculate(
            decimal value,
            decimal tolerance)
        {
            return new ToleranceResult
            {
                Value = value,

                Min = value - tolerance,

                Max = value + tolerance
            };
        }
    }
}