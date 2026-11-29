using BuildingFees.Services;
using BuildingFees.ViewModels;
using System.Windows;

namespace BuildingFees.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;

    public MainWindow()
    {
        InitializeComponent();
        _vm = new MainViewModel();
        DataContext = _vm;
    }

    // Language toggle buttons
    private void OnLanguageEN(object sender, RoutedEventArgs e) => SwitchLanguage("en");
    private void OnLanguageGR(object sender, RoutedEventArgs e) => SwitchLanguage("gr");

    private void SwitchLanguage(string code)
    {
        Loc.SetLanguage(code);
        // Force all DynamicResource bindings to refresh
        // (WPF handles this automatically for DynamicResource — just trigger a layout pass)
        InvalidateVisual();
    }
}
