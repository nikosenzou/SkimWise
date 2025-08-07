using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Collections;

namespace ResultsGenerator.Converters
{
    public class CountToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Check for the nonZero parameter
            bool checkNonZero = parameter != null && parameter.ToString() == "nonZero";

            if (value is int count)
            {
                if (checkNonZero)
                {
                    return count > 0 ? Visibility.Visible : Visibility.Collapsed;
                }
                return count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            else if (value is ICollection collection)
            {
                if (checkNonZero)
                {
                    return collection.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
                }
                return collection.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
} 