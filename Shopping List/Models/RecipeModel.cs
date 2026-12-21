using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;

namespace Shopping_List.Models
{
    public class RecipeModel : INotifyPropertyChanged
    {
        public int RecipeId { get; set; }

        private string recipeName;
        public string RecipeName { get => recipeName;
            set 
            {
                recipeName = value;
                OnPropertyChanged(nameof(RecipeName));
            }
        }
        private bool isExpanded;
        public bool IsExpanded
        {
            get => isExpanded;
            set
            {
                isExpanded = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<Product> ProductsCollection { get => productsCollection; set => productsCollection = value; }

        public RecipeModel(string name)
        {
            RecipeName = name;
            IsExpanded = false;
        }

        private ObservableCollection<Product> productsCollection = new ObservableCollection<Product>();

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
