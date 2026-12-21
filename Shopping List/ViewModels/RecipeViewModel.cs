using Shopping_List.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;

namespace Shopping_List.ViewModels
{
    internal class RecipeViewModel : INotifyPropertyChanged
    {
        public RecipeModel RecipeModel { get; }
        public string RecipeName => RecipeModel.RecipeName;
        public int RecipeId => RecipeModel.RecipeId;
        public ObservableCollection<Product> ProductsCollection => RecipeModel.ProductsCollection;

        public ICommand ToggleRecipeCommand => new Command<RecipeModel>(ToggleRecipe);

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

        public RecipeViewModel(RecipeModel recipeModel)
        {
            RecipeModel = recipeModel;
        }

        private void ToggleRecipe(RecipeModel recipe)
        {
            recipe.IsExpanded = !recipe.IsExpanded;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
