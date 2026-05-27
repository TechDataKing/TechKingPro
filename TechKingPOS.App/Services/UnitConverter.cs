namespace TechKingPOS.App.Services
{
    public static class UnitConverter
    {
        /// <summary>
        /// Converts any supported input unit into BASE units:
        /// pieces, kg, l, m, m², m³
        /// </summary>
        public static bool TryToBase(
            string inputUnit,
            decimal quantity,
            decimal unitValue,
            out string baseUnit,
            out decimal baseQty,
            out string error
        )
        {
            baseUnit = null!;
            baseQty = 0;
            error = null!;

            if (string.IsNullOrWhiteSpace(inputUnit))
            {
                error = "Unit type is required";
                return false;
            }

            if (quantity <= 0)
            {
                error = "Quantity must be greater than zero";
                return false;
            }

            inputUnit = inputUnit.Trim().ToLower();

            decimal factor;

            switch (inputUnit)
            {
                // ================= COUNT =================
                case "piece":
                case "pieces":
                case "pc":
                case "pcs":
                    baseUnit = "pieces";
                    factor = 1m;
                    break;

                // ================= WEIGHT =================
                case "g":
                case "gram":
                case "grams":
                    baseUnit = "kg";
                    factor = 0.001m;
                    break;

                case "kg":
                case "kilogram":
                case "kilograms":
                case "kgs":
                    baseUnit = "kg";
                    factor = 1m;
                    break;

                // ================= VOLUME (LIQUID) =================
                case "ml":
                case "millilitre":
                case "millilitres":
                    baseUnit = "l";
                    factor = 0.001m;
                    break;

                case "l":
                case "litre":
                case "litres":
                case "ltr":
                case "ltrs":
                    baseUnit = "l";
                    factor = 1m;
                    break;

                // ================= LENGTH (METRIC) =================
                case "mm":
                case "millimeter":
                case "millimeters":
                    baseUnit = "m";
                    factor = 0.001m;
                    break;

                case "cm":
                case "centimeter":
                case "centimeters":
                    baseUnit = "m";
                    factor = 0.01m;
                    break;

                case "m":
                case "meter":
                case "meters":
                    baseUnit = "m";
                    factor = 1m;
                    break;

                // ================= LENGTH (IMPERIAL) =================
                case "ft":
                case "foot":
                case "feet":
                case "fts":
                    baseUnit = "m";
                    factor = 0.3048m;
                    break;

                case "inch":
                case "in":
                case "inches":
                    baseUnit = "m";
                    factor = 0.0254m;
                    break;

                // ================= AREA =================
                case "mm2":
                case "mm²":
                    baseUnit = "m²";
                    factor = 0.000001m; // (0.001)^2
                    break;

                case "cm2":
                case "cm²":
                    baseUnit = "m²";
                    factor = 0.0001m; // (0.01)^2
                    break;

                case "m2":
                case "m²":
                    baseUnit = "m²";
                    factor = 1m;
                    break;

                case "ft2":
                case "ft²":
                    baseUnit = "m²";
                    factor = 0.092903m;
                    break;

                // ================= VOLUME (SOLID) =================
                case "mm3":
                case "mm³":
                    baseUnit = "m³";
                    factor = 0.000000001m; // (0.001)^3
                    break;

                case "cm3":
                case "cm³":
                    baseUnit = "m³";
                    factor = 0.000001m; // (0.01)^3
                    break;

                case "m3":
                case "m³":
                    baseUnit = "m³";
                    factor = 1m;
                    break;

                case "ft3":
                case "ft³":
                    baseUnit = "m³";
                    factor = 0.0283168m;
                    break;

                case "mg":
                    baseUnit = "kg";
                    factor = 0.000001m;
                    break;

                case "ton":
                    baseUnit = "kg";
                    factor = 1000m;
                    break;

                case "oz":
                    baseUnit = "kg";
                    factor = 0.0283495m;
                    break;

                case "lb":
                    baseUnit = "kg";
                    factor = 0.453592m;
                    break;

                    case "cl":
                        baseUnit = "l";
                        factor = 0.01m;
                        break;

                    case "gal":
                        baseUnit = "l";
                        factor = 3.78541m;
                        break;

                    case "fl oz":
                        baseUnit = "l";
                        factor = 0.0295735m;
                        break;

                    case "km":
                        baseUnit = "m";
                        factor = 1000m;
                        break;

                    case "yd":
                        baseUnit = "m";
                        factor = 0.9144m;
                        break;
                        
                     case "yd2":
                    case "yd²":
                        baseUnit = "m²";
                        factor = 0.836127m;
                        break;   

                default:
                    error = $"Unsupported unit: {inputUnit}";
                    return false;
            }

            // ✅ SINGLE CONSISTENT FORMULA
            baseQty = quantity * unitValue * factor;

            return true;
        }
public static decimal ConvertLength(
    decimal value,
    string fromUnit)
{
    fromUnit = fromUnit.ToLower();

    return fromUnit switch
    {
        "mm" => value * 0.001m,
        "cm" => value * 0.01m,
        "m" => value,
        "ft" => value * 0.3048m,
        "inch" => value * 0.0254m,
        "in" => value * 0.0254m,
        _ => throw new Exception($"Unsupported length unit: {fromUnit}")
    };
}
public static decimal CalculateArea(
    decimal length,
    decimal width,
    string unit)
{
    decimal l = ConvertLength(length, unit);

    decimal w = ConvertLength(width, unit);

    return l * w;
}
public static decimal CalculateVolume(
    decimal length,
    decimal width,
    decimal height,
    string unit)
{
    decimal l = ConvertLength(length, unit);

    decimal w = ConvertLength(width, unit);

    decimal h = ConvertLength(height, unit);

    return l * w * h;
}
    }
}