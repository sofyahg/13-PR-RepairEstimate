using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace RepairEstimate.Converters;

public sealed class ReserveConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is true ? "+10%" : "—";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => DependencyProperty.UnsetValue;
}
