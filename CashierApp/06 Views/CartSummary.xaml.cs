using CashierApp._04_ViewModels;

namespace CashierApp._06_Views;

public partial class CartSummary : ContentPage
{
	public CartSummary(CartSummaryViewModel cartSummaryViewModel)
	{
		InitializeComponent();
		BindingContext = cartSummaryViewModel;
	}

    public CartSummary():this(App.Services.GetService<CartSummaryViewModel>() ?? 
		throw new InvalidOperationException($"{nameof(CartSummaryViewModel)} not found"))
    {
        
    }
}