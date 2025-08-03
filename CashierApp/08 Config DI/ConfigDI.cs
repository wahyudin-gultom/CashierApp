using CashierApp._03_BLLs.CartService;
using CashierApp._04_ViewModels;
using System.Globalization;
namespace CashierApp._08_Config_DI
{
    public static class ConfigDI
    {
        public static void SetupDI(this IServiceCollection services)
        {
            services.SetupViewModel();
            services.SetupService();
            services.SetupBLLs();
            services.SetupDLLs();

            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("id-ID");
            CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("id-ID");
        }

        public static void SetupViewModel(this IServiceCollection services)
        {
            services.AddTransient<CartPageViewModel>();
            services.AddTransient<CartSummaryViewModel>();
        }

        public static void SetupService(this IServiceCollection services)
        {
            services.AddSingleton<ICartService, CartService>();
        }

        public static void SetupBLLs(this IServiceCollection services)
        {
            //TO DO
        }

        public static void SetupDLLs(this IServiceCollection services)
        {
            //TO DO
        }
    }
}
