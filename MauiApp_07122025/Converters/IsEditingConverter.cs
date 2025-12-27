using System;
using System.Globalization;
using MauiApp_07122025.Model;
using Microsoft.Maui.Controls;

namespace MauiApp_07122025.Converters
{
    public class IsEditingConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Если value (EditingTask) равен parameter (текущей задаче из списка)
            if (value is TaskItem editingTask && parameter is TaskItem currentTask)
            {
                return editingTask == currentTask;
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}