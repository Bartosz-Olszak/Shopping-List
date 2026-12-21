using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Shopping_List.Models;

namespace Shopping_List.ViewModels
{
    public class AddProductViewModel : INotifyPropertyChanged
    {
        private ProductCategoryListViewModel shoppingList;
        private CategoryModel selectedCategory;
        private ShopModel selectedShop;
        private RecipeModel selectedRecipe;
        private string productName = "";
        private string productUnit = "";
        private double productQuantity = 1;
        private double productPricePerUnit;

        public ObservableCollection<ShopModel> AllShopsCollection => shoppingList.AllShopsCollection;
        public ObservableCollection<CategoryModel> Categories => shoppingList.Categories;
        public ObservableCollection<RecipeModel> RecipesCollection => shoppingList.RecipesCollection;

        public RecipeModel SelectedRecipe
        {
            get => selectedRecipe;
            set
            {
                selectedRecipe = value;
                OnPropertyChanged(nameof(SelectedRecipe));
            }
        }

        public CategoryModel SelectedCategory
        {
            get => selectedCategory;
            set
            {
                selectedCategory = value;
                OnPropertyChanged(nameof(SelectedCategory));
            }
        }

        public string ProductName
        {
            get => productName;
            set
            {
                productName = value;
                OnPropertyChanged(nameof(ProductName));
            }
        }

        public string ProductUnit
        {
            get => productUnit;
            set
            {
                productUnit = value;
                OnPropertyChanged(nameof(ProductUnit));
            }
        }

        public double ProductQuantity
        {
            get => productQuantity;
            set
            {
                productQuantity = value;
                OnPropertyChanged(nameof(ProductQuantity));
            }
        }

        public double ProductPricePerUnit
        {
            get => productPricePerUnit;
            set
            {
                productPricePerUnit = value;
                OnPropertyChanged(nameof(ProductPricePerUnit));
            }
        }

        public ICommand AddProductCommand { get; }
        public ShopModel SelectedShop { get => selectedShop; set => selectedShop = value; }

        public AddProductViewModel(ProductCategoryListViewModel shoppingList)
        {
            this.shoppingList = shoppingList;
            AddProductCommand = new Command(async () => await AddProduct());
        }

        private async Task AddProduct()
        {
            if (SelectedCategory == null || string.IsNullOrWhiteSpace(ProductName))
            {
                return;
            }

            int shopId = 0;
            if (SelectedShop != null)
            {
                shopId = SelectedShop.ShopId;
            }

            Product product = new(0, ProductName, ProductUnit, ProductQuantity, ProductPricePerUnit, false, false, shopId, SelectedCategory.CategoryId);

            if (SelectedRecipe != null)
            {
                shoppingList.listModel.AddProductToRecipe(product ,SelectedRecipe.RecipeId, SelectedCategory.CategoryId);
            }
            else
            {
                shoppingList.AddProduct(SelectedCategory, product);
            }

            ProductName = "";
            ProductUnit = "";
            ProductQuantity = 1;
            ProductPricePerUnit = 0;
            SelectedRecipe = null;

            await Shell.Current.GoToAsync("..");
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}