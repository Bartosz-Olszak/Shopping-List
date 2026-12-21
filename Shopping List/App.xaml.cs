using Microsoft.Extensions.DependencyInjection;
using Shopping_List.ViewModels;

namespace Shopping_List
{
    public partial class App : Application
    {
        private static ProductCategoryListViewModel shoppingList = new();

        public App()
        {
            InitializeComponent();
        }

        public static ProductCategoryListViewModel ShoppingList { get => shoppingList; set => shoppingList = value; }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}