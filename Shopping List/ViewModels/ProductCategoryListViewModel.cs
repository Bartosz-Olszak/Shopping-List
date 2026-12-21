using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Shopping_List.Models;
using Shopping_List.Views;

namespace Shopping_List.ViewModels
{
    public class ProductCategoryListViewModel : INotifyPropertyChanged
    {
        public ProductCategoryListModel listModel;
        private string newCategoryName = "";
        private string newRecipeName = "";

        public ObservableCollection<ShopModel> AllShopsCollection => listModel.AllShopsCollection;
        public ObservableCollection<Product> DisplayedProducts => listModel.DisplayedProducts;
        public ObservableCollection<CategoryModel> Categories => listModel.AllCategoriesCollection;
        public ObservableCollection<CategoryModel> VisibleCategories { get; } = new();
        public ObservableCollection<RecipeModel> RecipesCollection => listModel.AllRecipesCollection;
        public ObservableCollection<SortingOption> SortingOptions => listModel.SortingOptions;



        public bool IsSortedAscending
        {
            get => listModel.IsSortedAscending;
            set
            {
                if (listModel.IsSortedAscending == value) return;
                listModel.IsSortedAscending = value;
                OnPropertyChanged(nameof(IsSortedAscending));
            }
        }

        private SortingOption selectedSortingOption;

        public SortingOption SelectedSortingOption { 
            get => selectedSortingOption;
            set 
            {
                if (selectedSortingOption == value) return;
                selectedSortingOption = value;
                OnPropertyChanged(nameof(SelectedSortingOption));
                if (value != null)
                {
                    listModel.SelectedSortingId = value.OptionId;
                };
            } 
        }
        private string newShopName = "";

        public string NewShopName { get => newShopName; set => newShopName = value; }

        private ShopModel selectedShop;
        public ShopModel SelectedShop
        {
            get => selectedShop;
            set
            {
                if (selectedShop == value) return;
                selectedShop = value;
                OnPropertyChanged();
                DisplayProudctsByShop(value.ShopId);
            }
        }

        public string NewCategoryName
        {
            get => newCategoryName;
            set
            {
                newCategoryName = value;
                OnPropertyChanged(nameof(NewCategoryName));
            }
        }

        public string NewRecipeName { get => newRecipeName; set
            {
                newRecipeName = value;
                OnPropertyChanged(nameof(NewRecipeName));
            }
        }

        public ICommand AddCategoryCommand { get; }
        public ICommand ToggleCategoryCommand { get; }
        public ICommand ToggleRecipeCommand { get; }
        public ICommand IncreaseQuantityCommand { get; }
        public ICommand DecreaseQuantityCommand { get; }
        public ICommand DeleteProductCommand { get; }
        public ICommand GoToAddProductCommand { get; }
        public ICommand GoToProductsListCommand { get; }
        public ICommand GoToProductsListForShopCommand { get; }
        public ICommand ImportFileCommand { get; }
        public ICommand ExportFileCommand { get; }
        public ICommand DisplayProudctsByShopCommand { get; }
        public ICommand AddShopCommand { get; }
        public ICommand AddRecipeCommand { get; }
        public ICommand DeleteRecipeCommand { get; }
        public ICommand DeleteCategoryCommand { get; }
        public ICommand AddRecipeToListCommand { get; }
        public ICommand GoToRecipesCommand { get; }


        public ProductCategoryListViewModel()
        {
            AddCategoryCommand = new Command(AddCategory);
            AddRecipeCommand = new Command(AddRecipe);
            ToggleCategoryCommand = new Command<CategoryModel>(ToggleCategory);
            ToggleRecipeCommand = new Command<RecipeModel>(ToggleRecipe);
            IncreaseQuantityCommand = new Command<Product>(IncreaseQuantity);
            DecreaseQuantityCommand = new Command<Product>(DecreaseQuantity);
            DeleteProductCommand = new Command<Product>(DeleteProduct);
            GoToAddProductCommand = new Command(async () => await GoToAddProduct());
            DisplayProudctsByShopCommand = new Command<int>(DisplayProudctsByShop);
            ImportFileCommand = new Command(ImportFile);
            ExportFileCommand = new Command(ExportFile);
            AddShopCommand = new Command(AddShop);
            GoToProductsListForShopCommand = new Command(async () => await GoToProductsListForShop());
            GoToProductsListCommand = new Command(async () => await GoToProductsList());
            GoToRecipesCommand = new Command(async () => await GoToRecipes());
            DeleteRecipeCommand = new Command<RecipeModel>(recipe => listModel.DeleteRecipe(recipe.RecipeId));
            DeleteCategoryCommand = new Command<CategoryModel>(category => listModel.DeleteCategory(category.CategoryId));
            AddRecipeToListCommand = new Command<RecipeModel>(recipe => listModel.AddRecipeProductsToList(recipe.RecipeId));


            listModel = new ProductCategoryListModel();
            listModel.LoadFromXml();

            foreach (var category in Categories)
            {
                foreach (var product in category.ProductsCollection)
                {
                    product.SelectionChanged += ProductSelectionChanged;
                }
            }

        }
        private async void AddRecipe()
        {
            if (string.IsNullOrEmpty(NewRecipeName))
            { 
                return; 
            }
                

            RecipeModel recipe = new(NewRecipeName);
            recipe.RecipeId = RecipesCollection.Select(r => r.RecipeId).DefaultIfEmpty(0).Max() + 1;
            listModel.AddRecipe(recipe);
            NewRecipeName = "";
        }

        private async Task GoToRecipes()
        {
            await Shell.Current.GoToAsync(nameof(RecipesPage));
        }

        private async Task GoToProductsList()
        {
            await Shell.Current.GoToAsync($"///{nameof(ProductsListPage)}");
        }

        private async Task GoToProductsListForShop()
        {
            await Shell.Current.GoToAsync(nameof(ProductsListForShopPage));
        }

        private async void ProductSelectionChanged(Product product)
        {
            foreach (var category in Categories)
            {
                if (category.ProductsCollection.Contains(product))
                {
                    await category.sortItemsBySelected();
                    listModel.RefreshDisplayedProducts();
                    listModel.SaveToXml();
                    return;
                }
            }
        }

        private void AddCategory()
        {
            if (string.IsNullOrEmpty(NewCategoryName))
            { 
                return; 
            }
                

            CategoryModel category = new(NewCategoryName);
            category.CategoryId = Categories.Select(c => c.CategoryId).DefaultIfEmpty(0).Max() + 1;
            listModel.addCategory(category);
            NewCategoryName = "";
        }

        private void ToggleRecipe(RecipeModel recipe)
        {
            recipe.IsExpanded = !recipe.IsExpanded;
        }

        private void ToggleCategory(CategoryModel category)
        {
            category.IsExpanded = !category.IsExpanded;
        }

        private void IncreaseQuantity(Product product)
        {
            product.ProductQuantity++;
            listModel.SaveToXml();
        }

        private void DecreaseQuantity(Product product)
        {
            if (product.ProductQuantity > 0)
            {
                product.ProductQuantity--;
            }
            listModel.SaveToXml();
        }

        private void DeleteProduct(Product product)
        {
            foreach (var category in Categories)
            {
                if (category.ProductsCollection.Contains(product))
                {
                    listModel.DeleteProductFromCategory(product.ProductId, category.CategoryId);
                    listModel.SaveToXml();
                    return;
                }
            }
        }

        private Task GoToAddProduct()
        {
            return Shell.Current.GoToAsync(nameof(AddProductsPage));
        }

        public void AddProduct(CategoryModel category, Product product)
        {
            int maxId = 0;
            foreach (var _category in Categories)
            {
                foreach (var _product in _category.ProductsCollection)
                {
                    if (_product.ProductId > maxId)
                        maxId = _product.ProductId;
                }
            }

            product.ProductId = maxId + 1;
            listModel.AddProductToCategory(product, category.CategoryId);
        }

        private async void ImportFile()
        {
            var result = await FilePicker.Default.PickAsync();
            if (result != null)
            {
                listModel.ImportFromFile(result.FullPath);
            }
            OnPropertyChanged(nameof(Categories));
        }

        private async void ExportFile()
        {
            var result = await FilePicker.Default.PickAsync();
            if (result != null)
            {
                listModel.ExportToFile(result.FullPath);
            }
        }

        private void DisplayProudctsByShop(int shopId)
        {
            listModel.DisplayProductsByShop(shopId);
            OnPropertyChanged(nameof(DisplayedProducts));
        }

        private void AddShop()
        {
            if (string.IsNullOrEmpty(newShopName))
            {
                return;
            }
            ShopModel shop = new(newShopName);
            listModel.AddShop(shop);
            OnPropertyChanged(nameof(AllShopsCollection));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}