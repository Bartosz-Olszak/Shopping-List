using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Shopping_List.Models
{
    public class Product : INotifyPropertyChanged
    {
        private int productId;
        private string productName;
        private string productUnit;
        private double productQuantity;
        private double productPricePerUnit;
        private bool isOptional;
        private bool isSelected;
        private int shopId;
        private string categoryName;
        private int categoryId;

        public string CategoryName { get => categoryName; set 
            {
                categoryName = value;
                OnPropertyChanged(nameof(CategoryName));
            } 
        }


        public string ProductName { get => productName; set 
            { 
                productName = value; 
                OnPropertyChanged(nameof(ProductName)); 
            } 
        }
        public string ProductUnit { get => productUnit; set 
            { 
                productUnit = value; 
                OnPropertyChanged(nameof(ProductUnit)); 
            } 
        }
        public event Action<Product> SelectionChanged;

        public bool IsSelected
        {
            get => isSelected; 
            set
            {

                if (isSelected == value)
                {

                    return;
                }


                isSelected = value;
                OnPropertyChanged(nameof(IsSelected));
                SelectionChanged?.Invoke(this);
                OnPropertyChanged(nameof(BackgroundColor));
            }
        }
        public double ProductQuantity { get => productQuantity; set 
            { 
                productQuantity = value; 
                OnPropertyChanged(nameof(ProductQuantity)); 
            } 
        }
        public int ProductId { get => productId; set 
            { 
                productId = value; 
                OnPropertyChanged(nameof(ProductId)); 
            } 
        }

        public double ProductPricePerUnit { get => productPricePerUnit; set 
            {
                productPricePerUnit = value;
                OnPropertyChanged(nameof(ProductPricePerUnit));
            } 
        }

        public Color BackgroundColor => IsSelected ? Colors.Gray : Colors.Transparent;
        public string IsOptionalText => IsOptional ? "Optional" : "";
        

        public bool IsOptional { get => isOptional; set 
            {
                isOptional = value;
                OnPropertyChanged(nameof(IsOptional));
                OnPropertyChanged(nameof(IsOptionalText));
            }
        }

        public int ShopId { get => shopId; set => shopId = value; }
        public int CategoryId { get => categoryId; set => categoryId = value; }

        public Product(int productId, string productName, string productUnit, double productQuantity, double productPricePerUnit, bool isSelected, bool isOptional, int shopId, int categoryId)
        {
            this.ProductId = productId;
            this.productName = productName;
            this.productUnit = productUnit;
            this.productQuantity = productQuantity;
            this.productPricePerUnit = productPricePerUnit;
            this.IsSelected = isSelected;
            this.isOptional = isOptional;
            this.ShopId = shopId;
            this.CategoryId = categoryId;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
