using System.Collections.Generic;
using TechKingPOS.App.Models;

namespace TechKingPOS.App.Services
{
    public static class UnitDefinitionService
    {
        public static List<string> GetUnits(
            ConsumptionType type)
        {
            return type switch
            {
                ConsumptionType.DirectCount =>
                    new List<string>
                    {
                        "pieces",
                        "pcs",
                        "units",
                        "boxes",
                        "packs",
                        "rolls",
                        "bags",
                        "cartons",
                        "pairs",
                        "sets"
                    },

                ConsumptionType.Weight =>
                    new List<string>
                    {
                        "mg",
                        "g",
                        "kg",
                        "ton",
                        "oz",
                        "lb"
                    },

                ConsumptionType.Liquid =>
                    new List<string>
                    {
                        "ml",
                        "cl",
                        "l",
                        "fl oz",
                        "gal"
                    },

                ConsumptionType.Linear =>
                    new List<string>
                    {
                        "mm",
                        "cm",
                        "m",
                        "km",
                        "inch",
                        "ft",
                        "yd"
                    },

                ConsumptionType.Area =>
                    new List<string>
                    {
                        "mm²",
                        "cm²",
                        "m²",
                        "ft²",
                        "yd²"
                    },

                ConsumptionType.Volume =>
                    new List<string>
                    {
                        "cm³",
                        "m³",
                        "ft³"
                    },

                _ => new List<string>()
            };
        }
    }
}