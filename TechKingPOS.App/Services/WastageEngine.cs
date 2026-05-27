using TechKingPOS.App.Models;

namespace TechKingPOS.App.Services
{
    public static class WastageEngine
    {
        public static WastageResult Apply(
            decimal qty,
            WastageType type,
            decimal value)
        {
            decimal waste = 0;

            switch (type)
            {
                case WastageType.None:

                    waste = 0;
                    break;

                case WastageType.Percentage:

                    waste = qty * (value / 100m);
                    break;

                case WastageType.Fixed:

                    waste = value;
                    break;
            }

            return new WastageResult
            {
                OriginalQty = qty,

                WastageQty = waste,

                FinalQty = qty + waste
            };
        }
    }
}
