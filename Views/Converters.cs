using BuildingFees.ViewModels;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace BuildingFees.Views;

/// <summary>Converts MessageKind → foreground Brush for the status bar.</summary>
[ValueConversion(typeof(MessageKind), typeof(Brush))]
public class MessageKindToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => (MessageKind)value switch
        {
            MessageKind.Success => new SolidColorBrush(Color.FromRgb(22, 163, 74)),   // green
            MessageKind.Error   => new SolidColorBrush(Color.FromRgb(220, 38, 38)),   // red
            _                   => new SolidColorBrush(Color.FromRgb(100, 116, 139))  // slate
        };

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Converts MessageKind → FontWeight (errors bold).</summary>
[ValueConversion(typeof(MessageKind), typeof(FontWeight))]
public class MessageKindToFontWeightConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => (MessageKind)value == MessageKind.Error ? FontWeights.SemiBold : FontWeights.Normal;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
