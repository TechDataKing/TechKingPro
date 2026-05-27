using TechKingPOS.App.Models;

namespace TechKingPOS.App.Services
{
    public static class ConsumptionRuleService
    {
        public static ConsumptionRule GetRule(
            ConsumptionType type)
        {
            switch (type)
            {
                case ConsumptionType.DirectCount:

                    return new ConsumptionRule
                    {
                        ConsumptionType = type,

                        RequiresQuantity = true,

                        RequiresLength = false,
                        RequiresWidth = false,
                        RequiresHeight = false,

                        AllowsTolerance = true,
                        AllowsWastage = false,

                        BaseUnit = "pieces"
                    };

                case ConsumptionType.Weight:

                    return new ConsumptionRule
                    {
                        ConsumptionType = type,

                        RequiresQuantity = true,

                        RequiresLength = false,
                        RequiresWidth = false,
                        RequiresHeight = false,

                        AllowsTolerance = true,
                        AllowsWastage = true,

                        BaseUnit = "kg"
                    };

                case ConsumptionType.Liquid:

                    return new ConsumptionRule
                    {
                        ConsumptionType = type,

                        RequiresQuantity = true,

                        RequiresLength = false,
                        RequiresWidth = false,
                        RequiresHeight = false,

                        AllowsTolerance = true,
                        AllowsWastage = true,

                        BaseUnit = "l"
                    };

                case ConsumptionType.Linear:

                    return new ConsumptionRule
                    {
                        ConsumptionType = type,

                        RequiresQuantity = true,

                        RequiresLength = true,

                        RequiresWidth = false,
                        RequiresHeight = false,

                        AllowsTolerance = true,
                        AllowsWastage = true,

                        BaseUnit = "m"
                    };

                case ConsumptionType.Area:

                    return new ConsumptionRule
                    {
                        ConsumptionType = type,

                        RequiresQuantity = true,

                        RequiresLength = true,
                        RequiresWidth = true,

                        RequiresHeight = false,

                        AllowsTolerance = true,
                        AllowsWastage = true,

                        BaseUnit = "m²"
                    };

                case ConsumptionType.Volume:

                    return new ConsumptionRule
                    {
                        ConsumptionType = type,

                        RequiresQuantity = true,

                        RequiresLength = true,
                        RequiresWidth = true,
                        RequiresHeight = true,

                        AllowsTolerance = true,
                        AllowsWastage = true,

                        BaseUnit = "m³"
                    };

                default:
                    throw new Exception(
                        $"Unsupported consumption type: {type}");
            }
        }
    }
}