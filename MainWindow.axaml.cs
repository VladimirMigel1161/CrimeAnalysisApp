using System;
using System.ComponentModel;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace CrimeAnalysisApp;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    private bool _isModePer1000 = true;
    public bool IsModePer1000
    {
        get => _isModePer1000;
        set
        {
            if (_isModePer1000 != value)
            {
                _isModePer1000 = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsModePer1000)));
                if (value) Recalculate();
            }
        }
    }

    private bool _isModePercent;
    public bool IsModePercent
    {
        get => _isModePercent;
        set
        {
            if (_isModePercent != value)
            {
                _isModePercent = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsModePercent)));
                if (value) Recalculate();
            }
        }
    }

    private bool _isModeThreshold;
    public bool IsModeThreshold
    {
        get => _isModeThreshold;
        set
        {
            if (_isModeThreshold != value)
            {
                _isModeThreshold = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsModeThreshold)));
                if (value) Recalculate();
            }
        }
    }

    private bool _isAddRecommendation;
    public bool IsAddRecommendation
    {
        get => _isAddRecommendation;
        set
        {
            if (_isAddRecommendation != value)
            {
                _isAddRecommendation = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsAddRecommendation)));
                Recalculate();
            }
        }
    }

    private string _resultText = "Укажите название области.";
    public string ResultText
    {
        get => _resultText;
        set
        {
            if (_resultText != value)
            {
                _resultText = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ResultText)));
            }
        }
    }

    private bool _isResultReady;
    public bool IsResultReady
    {
        get => _isResultReady;
        set
        {
            if (_isResultReady != value)
            {
                _isResultReady = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsResultReady)));
            }
        }
    }

    public new event PropertyChangedEventHandler? PropertyChanged;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
    }

    private void Input_Changed(object? sender, RoutedEventArgs e)
    {
        Recalculate();
    }

    private void Recalculate()
    {
        var regionBox = this.FindControl<TextBox>("RegionTextBox");
        var popBox = this.FindControl<TextBox>("PopulationTextBox");
        var crimesBox = this.FindControl<TextBox>("CrimesTextBox");
        var thresholdBox = this.FindControl<TextBox>("ThresholdTextBox");

        if (regionBox == null || popBox == null || crimesBox == null || thresholdBox == null)
            return;

        string region = regionBox.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(region))
        {
            IsResultReady = false;
            ResultText = "Укажите название области.";
            return;
        }

        string popRaw = popBox.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(popRaw))
        {
            IsResultReady = false;
            ResultText = "Укажите население (тыс. чел.).";
            return;
        }
        if (!TryParseDouble(popRaw, out double population) || population <= 0)
        {
            IsResultReady = false;
            ResultText = "Введите корректное положительное значение населения (тыс. чел.).";
            return;
        }

        string crimesRaw = crimesBox.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(crimesRaw))
        {
            IsResultReady = false;
            ResultText = "Укажите количество преступлений.";
            return;
        }
        if (!TryParseDouble(crimesRaw, out double crimes) || crimes < 0)
        {
            IsResultReady = false;
            ResultText = "Введите корректное число преступлений (не меньше 0).";
            return;
        }

        string thresholdRaw = thresholdBox.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(thresholdRaw))
        {
            IsResultReady = false;
            ResultText = "Укажите контрольный порог (на 1000 чел.).";
            return;
        }
        if (!TryParseDouble(thresholdRaw, out double threshold) || threshold <= 0)
        {
            IsResultReady = false;
            ResultText = "Введите положительный контрольный порог (на 1000 чел.).";
            return;
        }

        double per1000 = crimes / population;
        double percent = (crimes / (population * 1000.0)) * 100.0;

        string mainResult;
        if (IsModePer1000)
        {
            mainResult = $"Область: {region}.\nУровень преступности: {per1000:F2} преступлений на 1000 жителей.";
        }
        else if (IsModePercent)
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

        if (IsAddRecommendation)
        {
            string rec = per1000 > threshold
            ? "\nРекомендация: уровень выше контрольного — требуется усиление профилактических мер и патрулирования."
            : "\nРекомендация: обстановка в пределах нормы — продолжать плановый мониторинг.";
            mainResult += rec;
        }

        IsResultReady = true;
        ResultText = mainResult;
    }

    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
        var regionBox = this.FindControl<TextBox>("RegionTextBox");
        var popBox = this.FindControl<TextBox>("PopulationTextBox");
        var crimesBox = this.FindControl<TextBox>("CrimesTextBox");
        var thresholdBox = this.FindControl<TextBox>("ThresholdTextBox");

        if (regionBox != null) regionBox.Text = string.Empty;
        if (popBox != null) popBox.Text = string.Empty;
        if (crimesBox != null) crimesBox.Text = string.Empty;
        if (thresholdBox != null) thresholdBox.Text = "15,0";

        IsModePer1000 = true;
        IsModePercent = false;
        IsModeThreshold = false;
        IsAddRecommendation = false;

        IsResultReady = false;
        ResultText = "Укажите название области.";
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