using CashierApp._05_Models;
using CashierApp._06_Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace CashierApp._04_ViewModels
{
    public partial class MainPageViewModel:ObservableObject
    {
        [ObservableProperty]
        private MainPageModel mainPageModel = new();

        [RelayCommand]
        private void SayHello()
        {
            if (string.IsNullOrWhiteSpace(MainPageModel.Name)) MainPageModel.Statement = "Nama is empty!";
            else MainPageModel.Statement = $"Hi, Welcome {MainPageModel.Name}";
        }

        [RelayCommand]
        private async Task GotoCart()
        {
            try
            {
                await Shell.Current.GoToAsync(nameof(CartPage));
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
            }
        }
    }
}
