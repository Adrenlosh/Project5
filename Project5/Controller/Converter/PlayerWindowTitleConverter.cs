using Avalonia.Data;
using Avalonia.Data.Converters;
using System;
using System.Globalization;
using Un4seen.Bass;

namespace Project5.Controller.Converter
{
    public class PlayerWindowTitleConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if(value is BASSActive status  && typeof(string).IsAssignableFrom(targetType))
            {
                switch (status)
                {
                    case BASSActive.BASS_ACTIVE_STOPPED:
                        return string.Format(Language.Language.PlayerTitle, Project5App.Player.DisplayTitle, Language.Language.Stop);
                    case BASSActive.BASS_ACTIVE_PAUSED:
                        return string.Format(Language.Language.PlayerTitle, Project5App.Player.DisplayTitle, Language.Language.Pause);
                    case BASSActive.BASS_ACTIVE_PLAYING:
                        return string.Format(Language.Language.PlayerTitle, Project5App.Player.DisplayTitle, Language.Language.Play);
                }
            }
            return Language.Language.AppName;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}