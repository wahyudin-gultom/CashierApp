using CommunityToolkit.Mvvm.ComponentModel;

namespace CashierApp._05_Models
{
    public partial class MainPageModel : ObservableObject
    {
        [ObservableProperty]
        public string? name;

        [ObservableProperty]
        public string? statement;
    }
}