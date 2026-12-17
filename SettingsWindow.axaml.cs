using Avalonia.Controls;
using Avalonia.Interactivity;

namespace CrimeAnalysisApp;

public partial class SettingsWindow : Window
{
    public int SelectedWidth { get; private set; } = 680;
    public string SelectedBgHex { get; private set; } = "#F4F6F9";
    public bool IsApplied { get; private set; } = false;

    public SettingsWindow()
    {
        InitializeComponent();
    }

    public SettingsWindow(int currentWidth, string currentBgHex) : this()
    {
        if (currentWidth <= 620) WidthSmallRadio.IsChecked = true;
        else if (currentWidth >= 780) WidthLargeRadio.IsChecked = true;
        else WidthMediumRadio.IsChecked = true;

        if (currentBgHex == "#E0F2FE") BgLightBlueRadio.IsChecked = true;
        else if (currentBgHex == "#FEF9C3") BgLightYellowRadio.IsChecked = true;
        else BgLightGrayRadio.IsChecked = true;
    }

    private void Apply_Click(object? sender, RoutedEventArgs e)
    {
        if (WidthSmallRadio.IsChecked == true) SelectedWidth = 600;
        else if (WidthLargeRadio.IsChecked == true) SelectedWidth = 820;
        else SelectedWidth = 680;

        if (BgLightBlueRadio.IsChecked == true) SelectedBgHex = "#E0F2FE";
        else if (BgLightYellowRadio.IsChecked == true) SelectedBgHex = "#FEF9C3";
        else SelectedBgHex = "#F4F6F9";

        IsApplied = true;
        Close();
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        IsApplied = false;
        Close();
    }
}
