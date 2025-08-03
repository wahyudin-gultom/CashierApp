using CashierApp._04_ViewModels;

namespace CashierApp._06_Views;

public partial class CartPage : ContentPage
{
	public CartPage(CartPageViewModel cartPageViewModel)
	{
		InitializeComponent();
		BindingContext = cartPageViewModel; 
	}

	public CartPage() : this(App.Services.GetService<CartPageViewModel>() ?? 
		throw new InvalidOperationException($"{nameof(CartPageViewModel)} not found"))
    {
        
    }
}