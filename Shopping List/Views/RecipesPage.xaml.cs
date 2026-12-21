namespace Shopping_List.Views;

public partial class RecipesPage : ContentPage
{
	public RecipesPage()
	{
		InitializeComponent();
        BindingContext = App.ShoppingList;
    }
}