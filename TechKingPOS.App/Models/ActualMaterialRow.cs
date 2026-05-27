
using System.ComponentModel;

namespace TechKingPOS.App.Models
{
    public class ActualMaterialRow : INotifyPropertyChanged
    {
        private decimal _qty;

        public string Material { get; set; }
        public int ItemId { get; set; }

        public string Unit { get; set; }

        public decimal Cost { get; set; }

        public decimal Qty
        {
            get => _qty;
            set
            {
                _qty = value;

                OnPropertyChanged(nameof(Qty));
                OnPropertyChanged(nameof(Total));
            }
        }

        public decimal Total =>
            Qty * Cost;

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(name));
        }
    }
}