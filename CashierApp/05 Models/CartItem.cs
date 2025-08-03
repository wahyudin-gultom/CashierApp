using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CashierApp._05_Models
{
    public partial class CartItem : ObservableValidator
    {
        [ObservableProperty] 
        [NotifyDataErrorInfo] 
        [Required(ErrorMessage = "Name is required")]
        private string name;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Range(1, double.MaxValue, ErrorMessage = "Quantity must be numeric and greater than 0")]
        private double quantity;
            
        [ObservableProperty] 
        [NotifyDataErrorInfo]
        [Range(1.0, double.MaxValue, ErrorMessage =("Price must be numeric and greater than 0"))]
        private double price;

        public string? GetError(string propertyName)
        {
            var error = GetErrors(propertyName).Cast<ValidationResult>().FirstOrDefault();
            if (error == null) return null;

            return error.ErrorMessage;
        }

        public void ValidateAll() => ValidateAllProperties();
    }
}
