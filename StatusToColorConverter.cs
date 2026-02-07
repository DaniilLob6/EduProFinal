using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace EduProFinal.Converters
{
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                string lowerStatus = status.ToLower();

                if (lowerStatus == "новая")
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3498db"));

                if (lowerStatus == "подтверждена")
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2ecc71"));

                if (lowerStatus == "отменена")
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#e74c3c"));

                return Brushes.Gray;
            }
            return Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}