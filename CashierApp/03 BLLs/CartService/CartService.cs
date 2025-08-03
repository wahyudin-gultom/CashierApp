using CashierApp._05_Models;
using System.Collections.ObjectModel;

namespace CashierApp._03_BLLs.CartService
{
    public class CartService : ICartService
    {
        private readonly ObservableCollection<CartItem> cartItems = new();
        public ObservableCollection<CartItem> CartItems
        {
            get { return cartItems; }
        }

        public double GetTotalPrice() => cartItems.Sum(x => x.Quantity * x.Price);
    }
}
