using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Pr32_Pract7trpo_Bodrov.Models
{
    public class Product : INotifyPropertyChanged
    {

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));



        private string name;

        public string Name
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged();
                }
            }
        }
        private float price;
        public float Price
        {
            get => price;
            set
            {
                if (price != value)
                {
                    price = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FinalPrice));


                }
            }
        }


        private float? discount;
        public float? Discount
        {
            get => discount;
            set
            {
                if (discount != value)
                {
                    discount = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FinalPrice));
                }
            }
        }


        public float FinalPrice
        {
            get
            {
                var discoutAmount = Price * (Discount ?? 0);
                return discoutAmount == 0 ? 0 : Price - discoutAmount;
            }

        }








    }
}
