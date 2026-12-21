using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace Shopping_List.Models
{
    public class ProductCategoryListModel : INotifyPropertyChanged
    {
        public static string saveFileName = "Products.xml";
        public static string saveFilePath = Path.Combine(FileSystem.AppDataDirectory, saveFileName);

        public static string configFilePath = Path.Combine(FileSystem.AppDataDirectory, "Config.xml");

        public ObservableCollection<CategoryModel> AllCategoriesCollection { get; set; } = new();
        public ObservableCollection<ShopModel> AllShopsCollection { get; } = new();
        public ObservableCollection<RecipeModel> AllRecipesCollection { get; } = new();
        public ObservableCollection<ShopModel> ShopFilterList { get; } = new();
        public ObservableCollection<Product> DisplayedProducts { get; } = new();

        private bool isSortedAscending;

        public bool IsSortedAscending
        {
            get => isSortedAscending;
            set
            {
                if (isSortedAscending == value) return;
                isSortedAscending = value;
                OnPropertyChanged(nameof(IsSortedAscending));
                RefreshDisplayedProducts();
            }
        }

        private int selectedSortingId;

        public int SelectedSortingId
        {
            get => selectedSortingId;
            set
            {
                if (selectedSortingId == value) return;
                selectedSortingId = value;
                OnPropertyChanged();
                RefreshDisplayedProducts();
            }
        }

        public ObservableCollection<SortingOption> SortingOptions { get; set; } = new()
        {
            new SortingOption(1, "Name"),
            new SortingOption(2, "Quantity"),
            new SortingOption(3, "Category")
        };



        private ShopModel selectedShop;
        public ShopModel SelectedShop
        {
            get => selectedShop;
            set
            {
                selectedShop = value;
                OnPropertyChanged(nameof(SelectedShop));
            }
        }

        public ProductCategoryListModel()
        {
            System.Diagnostics.Debug.WriteLine($"AppDataDirectory: {FileSystem.AppDataDirectory}");
            LoadConfig();
            AddDefaultRecipes();
        }

        private IEnumerable<Product> SortProducts(IEnumerable<Product> products)
        {
            switch (SelectedSortingId)
            {
                case 1:
                    if (IsSortedAscending)
                        return products.OrderBy(p => p.ProductName);
                    else
                        return products.OrderByDescending(p => p.ProductName);

                case 2:
                    if (IsSortedAscending)
                        return products.OrderBy(p => p.ProductQuantity).ThenBy(p => p.ProductName);
                    else
                        return products.OrderByDescending(p => p.ProductQuantity).ThenBy(p => p.ProductName);

                case 3:
                    if (IsSortedAscending)
                        return products.OrderBy(p => p.CategoryName).ThenBy(p => p.ProductName);
                    else
                        return products.OrderByDescending(p => p.CategoryName).ThenBy(p => p.ProductName);

                default:
                    return products;
            }
        }

        public void RefreshDisplayedProducts()
        {
            if (selectedShop != null)
            {
                DisplayProductsByShop(SelectedShop.ShopId);
            }
            else
            {
                DisplayProductsByShop(0);
            }

        }

        public void DisplayProductsByShop(int shopId)
        {
            DisplayedProducts.Clear();

            var products = AllCategoriesCollection.SelectMany(c => c.ProductsCollection).Where(p => !p.IsSelected && (shopId == 0 || p.ShopId == shopId));

            foreach (var product in SortProducts(products))
            {
                DisplayedProducts.Add(product);
            }
        }

        public void SaveConfig()
        {
            XDocument document = new(
                new XElement("Config",
                    new XElement("SaveFilePath", saveFilePath)
                )
            );

            document.Save(configFilePath);
        }

        public void LoadConfig()
        {
            if (!File.Exists(configFilePath))
            {
                return;
            }

            XDocument document = XDocument.Load(configFilePath);
            string path = (string)document.Root.Element("SaveFilePath");

            if (!string.IsNullOrEmpty(path))
            {
                saveFilePath = path;
            }
        }


        public void SaveToXml()
        {
            XDocument document = new(
                new XElement("Root",

                    new XElement("Shops",
                        from shop in AllShopsCollection
                        select new XElement("Shop",
                            new XElement("Id", shop.ShopId),
                            new XElement("Name", shop.ShopName)
                        )
                    ),

                    new XElement("Recipes",
                        from recipe in AllRecipesCollection
                        select new XElement("Recipe",
                            new XElement("Id", recipe.RecipeId),
                            new XElement("Name", recipe.RecipeName),
                            new XElement("Products",
                                from item in recipe.ProductsCollection
                                select ProductToXml(item)
                            )
                        )
                    ),

                    from category in AllCategoriesCollection
                    select new XElement("Category",
                        new XElement("Id", category.CategoryId),
                        new XElement("Name", category.CategoryName),
                        new XElement("Products",
                            from item in category.ProductsCollection
                            select ProductToXml(item)
                        )
                    )
                )
            );

            document.Save(saveFilePath);
        }

        public void SaveAllShops() => SaveToXml();

        private static XElement ProductToXml(Product item)
        {
            return new XElement("Product",
                new XElement("Id", item.ProductId),
                new XElement("Name", item.ProductName),
                new XElement("Unit", item.ProductUnit),
                new XElement("Quantity", item.ProductQuantity),
                new XElement("PricePerUnit", item.ProductPricePerUnit),
                new XElement("IsSelected", item.IsSelected),
                new XElement("IsOptional", item.IsOptional),
                new XElement("ShopId", item.ShopId),
                new XElement("CategoryId", item.CategoryId)
            );
        }

        private static Product ProductFromXml(XElement product)
        {
            int shopId = 0;
            if (product.Element("ShopId") != null)
            {
                shopId = (int)product.Element("ShopId");
            }

            return new Product(
                (int)product.Element("Id"),
                (string)product.Element("Name"),
                (string)product.Element("Unit"),
                (double)product.Element("Quantity"),
                (double)product.Element("PricePerUnit"),
                (bool)product.Element("IsSelected"),
                (bool)product.Element("IsOptional"),
                shopId,
                (int)product.Element("CategoryId")
            );
        }


        public void LoadFromXml()
        {
            AllCategoriesCollection.Clear();
            AllShopsCollection.Clear();
            AllRecipesCollection.Clear();

            if (File.Exists(saveFilePath))
            {
                XDocument document = XDocument.Load(saveFilePath);

                XElement shopsElement = document.Root.Element("Shops");
                if (shopsElement != null)
                {
                    foreach (var shop in shopsElement.Elements("Shop"))
                    {
                        ShopModel newShop = new((string)shop.Element("Name"));

                        if (shop.Element("Id") != null)
                        {
                            newShop.ShopId = (int)shop.Element("Id");
                        }

                        AllShopsCollection.Add(newShop);
                    }
                }

                foreach (var category in document.Root.Elements("Category"))
                {
                    CategoryModel newCategory = new((string)category.Element("Name"));

                    if (category.Element("Id") != null)
                    {
                        newCategory.CategoryId = (int)category.Element("Id");
                    }

                    XElement productsElement = category.Element("Products");
                    if (productsElement != null)
                    {
                        foreach (var product in productsElement.Elements("Product"))
                        {
                            Product newProduct = ProductFromXml(product);

                            if (newProduct.CategoryId == 0)
                            {
                                newProduct.CategoryId = newCategory.CategoryId;
                            }

                            newProduct.CategoryName = newCategory.CategoryName;
                            newCategory.ProductsCollection.Add(newProduct);
                        }
                    }

                    AllCategoriesCollection.Add(newCategory);
                }

                XElement recipesElement = document.Root.Element("Recipes");
                if (recipesElement != null)
                {
                    foreach (var recipe in recipesElement.Elements("Recipe"))
                    {
                        RecipeModel newRecipe = new((string)recipe.Element("Name"));

                        if (recipe.Element("Id") != null)
                        {
                            newRecipe.RecipeId = (int)recipe.Element("Id");
                        }

                        XElement recipeProductsElement = recipe.Element("Products");
                        if (recipeProductsElement != null)
                        {
                            foreach (var product in recipeProductsElement.Elements("Product"))
                            {
                                Product newProduct = ProductFromXml(product);

                                CategoryModel productCategory = AllCategoriesCollection.FirstOrDefault(c => c.CategoryId == newProduct.CategoryId);
                                if (productCategory != null)
                                {
                                    newProduct.CategoryName = productCategory.CategoryName;
                                }

                                newRecipe.ProductsCollection.Add(newProduct);
                            }
                        }

                        AllRecipesCollection.Add(newRecipe);
                    }
                }
            }

            RefreshDisplayedProducts();
        }

        public void DeleteCategory(int categoryId)
        {
            var category = AllCategoriesCollection.FirstOrDefault(c => c.CategoryId == categoryId);
            if (category != null)
            {
                AllCategoriesCollection.Remove(category);
                SaveToXml();
                RefreshDisplayedProducts();
            }
        }

        public void addCategory(CategoryModel category)
        {
            AllCategoriesCollection.Add(category);
            SaveToXml();
            RefreshDisplayedProducts();
        }

        public void AddRecipe(RecipeModel recipe)
        {
            AllRecipesCollection.Add(recipe);
            SaveToXml();
            RefreshDisplayedProducts();
        }

        public void DeleteRecipe(int recipeId)
        {
            var recipe = AllRecipesCollection.FirstOrDefault(r => r.RecipeId == recipeId);
            if (recipe != null)
            {
                AllRecipesCollection.Remove(recipe);
                SaveToXml();
                RefreshDisplayedProducts();
            }
        }

        public void DeleteShop(int shopId)
        {
            var shop = AllShopsCollection.FirstOrDefault(s => s.ShopId == shopId);
            if (shop != null)
            {
                AllShopsCollection.Remove(shop);
                SaveAllShops();
                RefreshDisplayedProducts();
            }
        }

        public void AddShop(ShopModel shop)
        {
            shop.ShopId = AllShopsCollection.Select(s => s.ShopId).DefaultIfEmpty(0).Max() + 1;
            AllShopsCollection.Add(shop);
            SaveAllShops();
        }

        public void AddProductToCategory(Product product, int categoryId)
        {
            var category = AllCategoriesCollection.FirstOrDefault(c => c.CategoryId == categoryId);
            if (category != null)
            {
                product.CategoryId = category.CategoryId;
                product.CategoryName = category.CategoryName;
                category.ProductsCollection.Add(product);
                SaveToXml();
                RefreshDisplayedProducts();
            }
        }

        public void AddProductToRecipe(Product product, int recipeId, int categoryId)
        {
            var recipe = AllRecipesCollection.FirstOrDefault(r => r.RecipeId == recipeId);
            var category = AllCategoriesCollection.FirstOrDefault(c => c.CategoryId == categoryId);

            if (recipe != null)
            {
                product.CategoryId = category.CategoryId;
                product.CategoryName = category.CategoryName;
                recipe.ProductsCollection.Add(product);
                SaveToXml();
                RefreshDisplayedProducts();
            }
        }

        public void DeleteProductFromRecipe(int productId, int recipeId)
        {
            var recipe = AllRecipesCollection.FirstOrDefault(r => r.RecipeId == recipeId);
            if (recipe != null)
            {
                var product = recipe.ProductsCollection.FirstOrDefault(p => p.ProductId == productId);
                if (product != null)
                {
                    recipe.ProductsCollection.Remove(product);
                    SaveToXml();
                    RefreshDisplayedProducts();
                }
            }
        }

        public void DeleteProductFromCategory(int productId, int categoryId)
        {
            var category = AllCategoriesCollection.FirstOrDefault(c => c.CategoryId == categoryId);
            if (category != null)
            {
                var product = category.ProductsCollection.FirstOrDefault(p => p.ProductId == productId);
                if (product != null)
                {
                    category.ProductsCollection.Remove(product);
                    SaveToXml();
                    RefreshDisplayedProducts();
                }
            }
        }

        public void AddRecipeProductsToList(int recipeId)
        {
            var recipe = AllRecipesCollection.FirstOrDefault(r => r.RecipeId == recipeId);
            if (recipe != null)
            {
                foreach (var product in recipe.ProductsCollection)
                {
                    var category = AllCategoriesCollection.FirstOrDefault(c => c.CategoryId == product.CategoryId);
                    if (category != null)
                    {
                        var existingProduct = category.ProductsCollection.FirstOrDefault(p => p.ProductName == product.ProductName);
                        if (existingProduct == null)
                        {
                            
                            category.ProductsCollection.Add(product);
                        }
                    }
                }

                SaveToXml();
                RefreshDisplayedProducts();
            }
        }

        public void ExportToFile(string path)
        {
            SaveToXml();

            if (path != saveFilePath)
            {
                File.WriteAllText(path, File.ReadAllText(saveFilePath));
            }
        }

        public bool ImportFromFile(string path)
        {
            string oldPath = saveFilePath;
            saveFilePath = path;

            LoadFromXml();
            RefreshDisplayedProducts();
            SaveConfig();
            return true;
        }

        private void AddDefaultRecipes()
        {
            if (AllRecipesCollection.Count > 0)
                return;

            CategoryModel eggsCategory = new("Jajka");
            eggsCategory.CategoryId = 1;

            CategoryModel fantasyCategory = new("Fantastyczne");
            fantasyCategory.CategoryId = 2;

            CategoryModel vegetablesCategory = new("Warzywa");
            vegetablesCategory.CategoryId = 3;

            AllCategoriesCollection.Add(eggsCategory);
            AllCategoriesCollection.Add(fantasyCategory);
            AllCategoriesCollection.Add(vegetablesCategory);


            RecipeModel scrambledEggs = new("Jajecznica z 20 jaj");
            scrambledEggs.RecipeId = 1;

            Product eggs = new(
                1,
                "Jajka",
                "szt.",
                20,
                0.80,
                false,
                false,
                0,
                eggsCategory.CategoryId
            );

            eggs.CategoryName = eggsCategory.CategoryName;

            scrambledEggs.ProductsCollection.Add(eggs);


            RecipeModel elfSoup = new("Zupa z elfa i cebuli");
            elfSoup.RecipeId = 2;

            Product elf = new(
                2,
                "Elf",
                "szt.",
                1,
                10000,
                false,
                false,
                0,
                fantasyCategory.CategoryId
            );

            elf.CategoryName = fantasyCategory.CategoryName;

            Product onion = new(
                3,
                "Cebula",
                "kg",
                10,
                1,
                false,
                false,
                0,
                vegetablesCategory.CategoryId
            );

            onion.CategoryName = vegetablesCategory.CategoryName;

            elfSoup.ProductsCollection.Add(elf);
            elfSoup.ProductsCollection.Add(onion);

            AllRecipesCollection.Add(scrambledEggs);
            AllRecipesCollection.Add(elfSoup);

            SaveToXml();
        }


        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
