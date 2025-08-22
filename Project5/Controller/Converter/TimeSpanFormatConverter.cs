using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Data;
using Project5.Controller.Utils;

namespace Project5.Controller.Converter
{
    public class TimeSpanFormatConverter : IValueConverter
    {
        public static readonly TimeSpanFormatConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if ((value is int || value is long) && parameter is string format && typeof(string).IsAssignableFrom(targetType))
            {
                int i = value is int ? (int)value : (int)(long)value;
                return format switch
                {
                    "0" => TimeFormatter.Format(i, TimeUnit.Seconds),
                    _ => throw new NotImplementedException(),
                };
            }
            return new BindingNotification(new InvalidCastException("Invalid value or parameter for TimeSpanFormatConverter."), BindingErrorType.Error);
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}