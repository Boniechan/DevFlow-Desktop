using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace DevFlow_Desktop
{
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status switch
                {
                    "In Progress" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FB923C")),
                    "Completed" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#34D399")),
                    "On Hold" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F87171")),
                    "Archived" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#7A8696")),
                    _ => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8B7CF6"))
                };
            }
            return new SolidColorBrush(Colors.Gray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class ProgressToWidthConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int progress && progress > 0 && progress <= 100)
            {
                return progress;
            }
            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}