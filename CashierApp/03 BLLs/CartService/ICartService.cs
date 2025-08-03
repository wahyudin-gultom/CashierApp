using CashierApp._05_Models;
using System.Collections.ObjectModel;

namespace CashierApp._03_BLLs.CartService
{
    public interface ICartService
    {
        public ObservableCollection<CartItem> CartItems { get;}
        public double GetTotalPrice();
    }
}
