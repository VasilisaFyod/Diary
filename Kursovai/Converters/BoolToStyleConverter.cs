using System;
using System.Windows;
using System.Windows.Data;
using System.Globalization;

namespace Kursovai.Converters
{
    public class BoolToStyleConverter : IValueConverter
    {
        public Style DefaultStyle { get; set; }
        public Style TrueStyle { get; set; }
        public Style EmptyStyle { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isToday && isToday)
                return TrueStyle;

            if (value is bool isEmpty && isEmpty)
                return EmptyStyle;

            return DefaultStyle;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}