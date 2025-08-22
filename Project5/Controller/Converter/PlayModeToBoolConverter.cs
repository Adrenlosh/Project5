using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace Project5.Controller.Converter
{
    public class PlayModeToBoolConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Project5App.PlayMode playMode && parameter is string paramStr && int.TryParse(paramStr, out int param))
            {
                return (int)playMode == param;
            }
            return false;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isChecked && isChecked && parameter is string paramStr && int.TryParse(paramStr, out int param))
            {
                return (Project5App.PlayMode)param;
            }
            return Avalonia.Data.BindingOperations.DoNothing;
        }
    }
}