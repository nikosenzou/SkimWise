using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ResultsGenerator.Converters
{
    public class StringToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return Visibility.Collapsed;

            bool invert = parameter != null && parameter.ToString().ToLower() == "invert";
            bool hasValue = !string.IsNullOrWhiteSpace(value.ToString());

            if (invert)
                return hasValue ? Visibility.Collapsed : Visibility.Visible;
            else
                return hasValue ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 