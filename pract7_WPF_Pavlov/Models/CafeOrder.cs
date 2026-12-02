using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace pract7_WPF_Pavlov.Models
{
    public class CafeOrder : INotifyPropertyChanged
    {
        private string _dishName = string.Empty;
        public string DishName
        {
            get => _dishName;
            set
            {
                if (_dishName != value)
                {
                    _dishName = value;
                    OnPropertyChanged();
                }
            }
        }

        private decimal _unitPrice;
        public decimal UnitPrice
        {
            get => _unitPrice;
            set
            {
                if (_unitPrice != value)
                {
                    _unitPrice = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TotalPrice));
                }
            }
        }

        private int _quantity;
        public int Quantity
        {
            get => _quantity;
            set
            {
                if (_quantity != value)
                {
                    _quantity = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TotalPrice));
                }
            }
        }

        private decimal _servicePercent;
        public decimal ServicePercent
        {
            get => _servicePercent;
            set
            {
                if (_servicePercent != value)
                {
                    _servicePercent = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TotalPrice));
                }
            }
        }

 
        public decimal TotalPrice => UnitPrice * Quantity * (1 + ServicePercent);

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
