using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Data;

namespace Project5.Controller.Converter
{
    public class VolumeDisplayConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is int i && typeof(string).IsAssignableFrom(targetType))
            {
                return string.Format((string)(string.IsNullOrEmpty(parameter as string) ? "{0}%" : parameter), i);
            }
            return new BindingNotification(new InvalidCastException("Invalid value or parameter for TimeSpanFormatConverter."), BindingErrorType.Error);
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}