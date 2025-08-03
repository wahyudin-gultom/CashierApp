using CashierApp._06_Views;

namespace CashierApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            //register route for navigation page
            Routing.RegisterRoute(nameof(CartPage), typeof(CartPage));
            Routing.RegisterRoute(nameof(CartSummary), typeof(CartSummary));
        }
    }
}
