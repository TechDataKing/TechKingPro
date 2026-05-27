using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TechKingPOS.App.Models
{
    public class BOMItem : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private int _itemId;
        public int ItemId
        {
            get => _itemId;
            set => SetField(ref _itemId, value);
        }

        private string _material = "";
        public string Material
        {
            get => _material;
            set => SetField(ref _material, value);
        }

        private string _unit = "";
        public string Unit
        {
            get => _unit;
            set => SetField(ref _unit, value);
        }

        private decimal? _qty;
        public decimal? Qty
        {
            get => _qty;
            set
            {
                if (SetField(ref _qty, value))
                {
                    UpdateTolerance();
                    Notify(nameof(Total));
                }
            }
        }

        private decimal? _tolerance;
        public decimal? Tolerance
        {
            get => _tolerance;
            set
            {
                if (SetField(ref _tolerance, value))
                {
                    UpdateTolerance();
                }
            }
        }

        private string? _toleranceUnit;
        public string? ToleranceUnit
        {
            get => _toleranceUnit;
            set => SetField(ref _toleranceUnit, value);
        }

        private decimal? _min;
        public decimal? Min
        {
            get => _min;
            set => SetField(ref _min, value);
        }

        private decimal? _max;
        public decimal? Max
        {
            get => _max;
            set => SetField(ref _max, value);
        }

        private decimal? _cost;
        public decimal? Cost
        {
            get => _cost;
            set
            {
                if (SetField(ref _cost, value))
                {
                    Notify(nameof(Total));
                }
            }
        }

        // 🔥 AUTO TOTAL
        public decimal Total =>
            (Qty ?? 0) * (Cost ?? 0);

        // 🔥 AUTO MIN/MAX
        private void UpdateTolerance()
        {
            var qty = Qty ?? 0;
            var tol = Tolerance ?? 0;

            Min = qty - tol;
            Max = qty + tol;
        }

        protected void Notify([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(name));
        }

        protected bool SetField<T>(
            ref T field,
            T value,
            [CallerMemberName] string? name = null)
        {
            if (Equals(field, value))
                return false;

            field = value;

            Notify(name);

            return true;
        }
        
// =============================
// MANUFACTURING
// =============================

public ConsumptionType ConsumptionType { get; set; }

public string? ConsumptionUnit { get; set; }

public int? AnchorId { get; set; }

// =============================
// DIMENSIONS
// =============================

public decimal? Length { get; set; }

public decimal? Width { get; set; }

public decimal? Height { get; set; }

public string? DimensionUnit { get; set; }

// =============================
// WASTAGE
// =============================

public WastageType WastageType { get; set; }

public decimal WastageValue { get; set; }

// =============================
// TOLERANCE
// =============================

public ToleranceType ToleranceType { get; set; }
    }
}