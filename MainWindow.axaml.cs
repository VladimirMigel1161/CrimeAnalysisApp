using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace CrimeAnalysisApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        string region = RegionTextBox.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(region))
        {
            ResultTextBlock.Text = "Ошибка: укажите название области.";
            return;
        }

        if (!TryParseDouble(PopulationTextBox.Text, out double population) || population <= 0)
        {
            ResultTextBlock.Text = "Ошибка: введите корректное положительное значение населения (тыс. чел.).";
            return;
        }

        if (!TryParseDouble(CrimesTextBox.Text, out double crimes) || crimes < 0)
        {
            ResultTextBlock.Text = "Ошибка: введите корректное число преступлений (не меньше 0).";
            return;
        }

        if (!TryParseDouble(ThresholdTextBox.Text, out double threshold) || threshold <= 0)
        {
            ResultTextBlock.Text = "Ошибка: введите положительный контрольный порог (на 1000 чел.).";
            return;
        }

        // Расчёт коэффициента на 1000 жителей (население введено в тыс. чел.)
        double per1000 = crimes / population;
        double percent = (crimes / (population * 1000.0)) * 100.0;

        string mainResult;
        if (RadioPer1000.IsChecked == true)
        {
            mainResult = $"Область: {region}.\nУровень преступности: {per1000:F2} преступлений на 1000 жителей.";
        }
        else if (RadioPercent.IsChecked == true)
        {
            mainResult = $"Область: {region}.\nУровень преступности: {percent:F3}% от общей численности населения.";
        }
        else
        {
            double diff = per1000 - threshold;
            string status = diff > 0
                ? $"превышает контрольный порог ({threshold:F2}) на {diff:F2} на 1000 чел."
                : $"ниже контрольного порога ({threshold:F2}) на {Math.Abs(diff):F2} на 1000 чел.";
            mainResult = $"Область: {region}.\nФактический показатель ({per1000:F2}) {status}";
        }

        if (CheckRecommendation.IsChecked == true)
        {
            string rec = per1000 > threshold
                ? "\nРекомендация: уровень выше контрольного — требуется усиление профилактических мер и патрулирования."
                : "\nРекомендация: обстановка в пределах нормы — продолжать плановый мониторинг.";
            mainResult += rec;
        }

        ResultTextBlock.Text = mainResult;
    }

    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
        RegionTextBox.Text = "";
        PopulationTextBox.Text = "";
        CrimesTextBox.Text = "";
        ThresholdTextBox.Text = "15,0";
        RadioPer1000.IsChecked = true;
        CheckRecommendation.IsChecked = false;
        ResultTextBlock.Text = "Результат: введите данные и нажмите «Выполнить расчёт».";
    }

    private void ToggleToolbar_Click(object? sender, RoutedEventArgs e)
    {
        MainToolBar.IsVisible = !MainToolBar.IsVisible;
        MenuToggleToolbar.Header = MainToolBar.IsVisible
            ? "Скрыть панель инструментов"
            : "Показать панель инструментов";
    }

    private async void MenuSettings_Click(object? sender, RoutedEventArgs e)
    {
        string currentColor = this.Background?.ToString() ?? "#F0F9FF";
        var settingsWindow = new SettingsWindow((int)this.Width, currentColor);
        await settingsWindow.ShowDialog(this);

        if (settingsWindow.IsApplied)
        {
            this.Width = settingsWindow.SelectedWidth;
            this.Background = Brush.Parse(settingsWindow.SelectedBgHex);
        }
    }

    private async void MenuAbout_Click(object? sender, RoutedEventArgs e)
    {
        var aboutWindow = new AboutWindow();
        await aboutWindow.ShowDialog(this);
    }

    private void Exit_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private static bool TryParseDouble(string? input, out double result)
    {
        result = 0;
        if (string.IsNullOrWhiteSpace(input)) return false;
        string normalized = input.Trim().Replace(',', '.');
        return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
    }
}