using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Shopping_List.Models
{
    public class CategoryModel : INotifyPropertyChanged
    {
        private int categoryId;
        private string categoryName;
        private bool isExpanded;
        private ObservableCollection<Product> productsCollection = new ObservableCollection<Product>();
        public ObservableCollection<Product> DisplayedProducts;

        public string CategoryName { get => categoryName; set => categoryName = value; }
        public int CategoryId { get => categoryId; set => categoryId = value; }

        public ObservableCollection<Product> ProductsCollection
        {
            get => productsCollection;
            set
            {
                productsCollection = value;
                sortItemsBySelected();
            }
        }

        public bool IsExpanded
        {
            get => isExpanded;
            set
            {
                isExpanded = value;
                OnPropertyChanged();
            }
        }

        public CategoryModel(string categoryName)
        {
            this.CategoryName = categoryName;
        }

        public void DeleteProduct(Product product)
        {
            productsCollection.Remove(product);
            sortItemsBySelected();
        }

        public void AddProduct(Product product)
        {
            productsCollection.Add(product);
            sortItemsBySelected();
        }

        public async Task sortItemsBySelected()
        {
            if (productsCollection == null) return;

            var sortedProductsCollection = new ObservableCollection<Product>(productsCollection.OrderBy(p => p.IsSelected));

            for (int i = 0; i < productsCollection.Count; i++)
            {
                productsCollection.Move(productsCollection.IndexOf(productsCollection[i]), sortedProductsCollection.IndexOf(productsCollection[i]));
            }

            OnPropertyChanged(nameof(ProductsCollection));
        }

        public void DisplayProducts()
        {
            OnPropertyChanged(nameof(DisplayedProducts));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
