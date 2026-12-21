namespace Shopping_List.Views;

using Shopping_List.Models;
using Shopping_List.ViewModels;

public partial class AddProductsPage : ContentPage
{
    public AddProductsPage()
    {
        InitializeComponent();
        BindingContext = new AddProductViewModel(App.ShoppingList);
    }

    private void AddProductBtn_Clicked(object sender, EventArgs e)
    {
        if (this.BindingContext is Product product)
        {

        }
    }
}