namespace Shopping_List.Views;

public partial class ProductsListForShopPage : ContentPage
{
	public ProductsListForShopPage()
	{
		InitializeComponent();
        BindingContext = App.ShoppingList;
    }
}