using CashierApp._03_BLLs.CartService;
using CashierApp._05_Models;
using CashierApp._06_Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace CashierApp._04_ViewModels
{
    public partial class CartSummaryViewModel(ICartService cartService):ObservableObject
    {
        public ObservableCollection<CartItem> CartItems => cartService.CartItems;
        public double TotalPrice => cartService.GetTotalPrice();

        [RelayCommand]
        private void GoBack()
        {
            Shell.Current.GoToAsync(nameof(CartPage));
        }
    }
}