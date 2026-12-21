namespace Shopping_List
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(Views.AddProductsPage), typeof(Views.AddProductsPage));
            Routing.RegisterRoute(nameof(Views.ProductsListForShopPage), typeof(Views.ProductsListForShopPage));
            Routing.RegisterRoute(nameof(Views.RecipesPage), typeof(Views.RecipesPage));
        }
    }
}
