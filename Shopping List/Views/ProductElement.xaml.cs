using Shopping_List.Models;

namespace Shopping_List.Views;

public partial class ProductElement : ContentView
{
	public ProductElement()
	{
		InitializeComponent();
	}

    private void DecreaseCountBtn_Clicked(object sender, EventArgs e)
    {
        if (this.BindingContext is Product product)
        {
            product.ProductQuantity--;
        }
    }

    private void IncreaseCountBtn_Clicked(object sender, EventArgs e)
    {
        if (this.BindingContext is Product product)
        {
            product.ProductQuantity++;
        }
    }

    private void DeleteProductBtn_Clicked(object sender, EventArgs e)
    {
        if (this.BindingContext is Product product)
        {
            product.ProductQuantity++;
        }
    }
}