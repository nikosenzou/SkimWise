using System;
using System.Globalization;
using System.Windows.Data;

namespace ResultsGenerator.Converters
{
    public class ResponseFormatConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string format)
            {
                return format == "json_object" ? 0 : 1;
            }
            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int index)
            {
                return index == 0 ? "json_object" : "text";
            }
            return "json_object";
        }
    }
} 