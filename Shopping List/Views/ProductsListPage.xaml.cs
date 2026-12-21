namespace Shopping_List.Views;

public partial class ProductsListPage : ContentPage
{
    public ProductsListPage()
    {
        InitializeComponent();
        BindingContext = App.ShoppingList;
    }
}