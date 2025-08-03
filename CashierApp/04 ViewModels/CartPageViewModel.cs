using CashierApp._03_BLLs.CartService;
using CashierApp._05_Models;
using CashierApp._06_Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.ComponentModel.DataAnnotations;

namespace CashierApp._04_ViewModels
{
    public partial class CartPageViewModel : ObservableObject
    {
        private readonly ICartService _cartService;

        [ObservableProperty]
        private CartItem currentItem = new();

        public string? NameError => CurrentItem.GetError(nameof(CartItem.Name));
        public string? QuantityError => CurrentItem.GetError(nameof(CartItem.Quantity));
        public string? PriceError => CurrentItem.GetError(nameof(CartItem.Price));

        public CartPageViewModel(ICartService cartService)
        {
            _cartService = cartService;

            HookValidationEvents(CurrentItem);
        }

        [RelayCommand]
        public void AddCart()
        {
            CurrentItem.ValidateAll();

            if (CurrentItem.HasErrors) return;

            _cartService.CartItems.Add(new CartItem
            {
                Name = CurrentItem.Name,
                Price = CurrentItem.Price,
                Quantity = CurrentItem.Quantity
            });

            //let's set cart to empty again!!!
            CurrentItem = new CartItem();
            HookValidationEvents(CurrentItem);
        }

        [RelayCommand]
        private async Task GoToSummaryPage()
        {
            await Shell.Current.GoToAsync(nameof(CartSummary));
        }

        private void HookValidationEvents(CartItem item)
        {
            item.ErrorsChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(NameError));
                OnPropertyChanged(nameof(QuantityError));
                OnPropertyChanged(nameof(PriceError));
            };
        }
    }
}