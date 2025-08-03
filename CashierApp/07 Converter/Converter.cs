using System.Globalization;
namespace CashierApp._07_Converter
{
    public class TypeConverter<T> : IValueConverter
    {
        public object Convert(
            object value, 
            Type targetType, 
            object parameter, 
            CultureInfo culture) => value?.ToString() ?? "";

        public object ConvertBack(
            object value, 
            Type targetType, 
            object parameter, 
            CultureInfo culture)
        {
            if (int.TryParse(value?.ToString(), out int result)) return result;

            return BindableProperty.UnsetValue;
        }
    }

}
