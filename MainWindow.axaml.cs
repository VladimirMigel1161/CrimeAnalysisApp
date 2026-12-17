using System;
using System.Globalization;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace CrimeAnalysisApp;

public partial class MainWindow : Window
{
    private const string SettingsFile = "settings.txt";
    private string _currentBgHex = "#F4F6F9";

    public MainWindow()
    {
        InitializeComponent();
        LoadSettings();
    }

    private void LoadSettings()
    {
        if (!File.Exists(SettingsFile))
            return;

        try
        {
            string[] lines = File.ReadAllLines(SettingsFile);
            if (lines.Length >= 2 && double.TryParse(lines[0], out double savedWidth) && savedWidth >= 550 && savedWidth <= 1400)
            {
                this.Width = savedWidth;
                _currentBgHex = lines[1].Trim();
                this.Background = new SolidColorBrush(Color.Parse(_currentBgHex));
            }
        }
        catch
        {
            // При повреждении файла оставляем значения по умолчанию
        }
    }

    private void SaveSettings(double width, string bgHex)
    {
        try
        {
            using var writer = new StreamWriter(SettingsFile, append: false);
            writer.WriteLine(width.ToString(CultureInfo.InvariantCulture));
            writer.WriteLine(bgHex);
        }
        catch
        {
            // Игнорируем ошибки записи при отсутствии прав
        }
    }

    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        ResultTextBlock.Foreground = Brushes.Black;

        string? region = RegionTextBox.Text;
        if (string.IsNullOrWhiteSpace(region))
        {
            ShowError("Ошибка: введите название области.");
            return;
        }

        if (!TryParseDoubleFlexible(PopulationTextBox.Text, out double popThousands) || popThousands <= 0)
        {
            ShowError("Ошибка: введите корректную численность населения (> 0 тыс. чел.).");
            return;
        }

        if (string.IsNullOrWhiteSpace(CrimesTextBox.Text) || !int.TryParse(CrimesTextBox.Text.Trim(), out int crimes) || crimes < 0)
        {
            ShowError("Ошибка: число преступлений должно быть целым неотрицательным числом (>= 0).");
            return;
        }

        double totalPeople = popThousands * 1000.0;
        double ratePer1000 = (crimes / totalPeople) * 1000.0;
        double ratePercent = (crimes / totalPeople) * 100.0;

        string output = $"Область: {region.Trim()}\n";

        if (RadioPer1000.IsChecked == true)
        {
            output += $"Уровень преступности на 1000 жителей: {ratePer1000:F2} случаев.";
        }
        else if (RadioPercent.IsChecked == true)
        {
            output += $"Уровень преступности в процентах: {ratePercent:F4} %.";
        }
        else if (RadioCompare.IsChecked == true)
        {
            if (!TryParseDoubleFlexible(ThresholdTextBox.Text, out double threshold) || threshold < 0)
            {
                ShowError("Ошибка: введите корректный контрольный порог (>= 0).");
                return;
            }

            double diff = ratePer1000 - threshold;
            string status = diff > 0
                ? $"ПРЕВЫШАЕТ порог ({threshold:F2}) на {diff:F2} на 1000 жит."
                : $"НЕ ПРЕВЫШАЕТ порог ({threshold:F2}), запас {-diff:F2} на 1000 жит.";

            output += $"Показатель: {ratePer1000:F2} на 1000 жит. Результат: {status}";
        }

        if (CheckRecommendation.IsChecked == true)
        {
            if (!TryParseDoubleFlexible(ThresholdTextBox.Text, out double threshold) || threshold < 0)
            {
                ShowError("Ошибка: для вывода рекомендации укажите корректный контрольный порог (>= 0).");
                return;
            }

            if (ratePer1000 > threshold)
                output += "\nРекомендация: требуется усиление профилактических мер и патрулирования в регионе.";
            else
                output += "\nРекомендация: обстановка стабильная, рекомендуется сохранять текущий уровень профилактики.";
        }

        ResultTextBlock.Text = output;
    }

    private void ShowError(string message)
    {
        ResultTextBlock.Foreground = Brushes.DarkRed;
        ResultTextBlock.Text = message;
    }

    private static bool TryParseDoubleFlexible(string? text, out double result)
    {
        result = 0;
        if (string.IsNullOrWhiteSpace(text))
            return false;

        string normalized = text.Trim().Replace(',', '.');
        return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out result) && double.IsFinite(result);
    }

    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
        RegionTextBox.Text = string.Empty;
        PopulationTextBox.Text = string.Empty;
        CrimesTextBox.Text = string.Empty;
        ThresholdTextBox.Text = "15,0";
        RadioPer1000.IsChecked = true;
        CheckRecommendation.IsChecked = false;
        ResultTextBlock.Foreground = Brushes.Black;
        ResultTextBlock.Text = "Результат: поля очищены.";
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
        var settingsWin = new SettingsWindow((int)this.Width, _currentBgHex);
        await settingsWin.ShowDialog(this);

        if (settingsWin.IsApplied)
        {
            this.Width = settingsWin.SelectedWidth;
            _currentBgHex = settingsWin.SelectedBgHex;
            this.Background = new SolidColorBrush(Color.Parse(_currentBgHex));
            SaveSettings(this.Width, _currentBgHex);
        }
    }

    private async void MenuAbout_Click(object? sender, RoutedEventArgs e)
    {
        var aboutWin = new AboutWindow();
        await aboutWin.ShowDialog(this);
    }

    private void Exit_Click(object? sender, RoutedEventArgs e)
    {
        this.Close();
    }
}
