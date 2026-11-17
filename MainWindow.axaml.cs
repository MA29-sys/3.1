using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private TimeSpan _workDuration = TimeSpan.FromMinutes(25);
    private TimeSpan _breakDuration = TimeSpan.FromMinutes(5);
    private TimeSpan _remainingTime = TimeSpan.FromMinutes(25);
    private bool _isWorkSession = true;
    private bool _isRunning;
    private bool _hasSession;
    private int _cycles;

    public MainWindow()
    {
        InitializeComponent();
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += OnTimerTick;
        UpdateDisplay();
    }

    private void OnStartPauseClick(object? sender, RoutedEventArgs e)
    {
        if (_isRunning)
        {
            PauseTimer();
            return;
        }

        if (!_hasSession && !TryStartNewSession())
        {
            return;
        }

        StartTimer();
    }

    private bool TryStartNewSession()
    {
        if (!TryReadDurations(out var workDuration, out var breakDuration))
        {
            return false;
        }

        _workDuration = workDuration;
        _breakDuration = breakDuration;
        _remainingTime = _workDuration;
        _isWorkSession = true;
        _hasSession = true;
        return true;
    }

    private bool TryReadDurations(out TimeSpan workDuration, out TimeSpan breakDuration)
    {
        workDuration = TimeSpan.Zero;
        breakDuration = TimeSpan.Zero;
        return TryReadDuration(WorkMinutesInput, "pracy", out workDuration) &&
               TryReadDuration(BreakMinutesInput, "przerwy", out breakDuration);
    }

    private bool TryReadDuration(TextBox input, string label, out TimeSpan duration)
    {
        duration = TimeSpan.Zero;
        const NumberStyles styles = NumberStyles.AllowDecimalPoint |
                                    NumberStyles.AllowLeadingWhite |
                                    NumberStyles.AllowTrailingWhite;
        if (!decimal.TryParse(input.Text, styles, CultureInfo.CurrentCulture, out var minutes) ||
            minutes <= 0 ||
            minutes > 600)
        {
            var separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            StatusText.Text = $"Wpisz długość {label} większą od 0 i nie większą niż 600 minut. " +
                              $"Separator dziesiętny: „{separator}”.";
            return false;
        }

        var seconds = decimal.ToInt32(decimal.Round(minutes * 60, 0, MidpointRounding.AwayFromZero));
        if (seconds < 1)
        {
            StatusText.Text = "Długość musi wynosić co najmniej jedną sekundę.";
            return false;
        }

        duration = TimeSpan.FromSeconds(seconds);
        return true;
    }

    private void StartTimer()
    {
        _timer.Start();
        _isRunning = true;
        SetDurationInputsEnabled(false);
        StartPauseButton.Content = "Pauza";
        StatusText.Text = "Minutnik działa.";
    }

    private void PauseTimer()
    {
        _timer.Stop();
        _isRunning = false;
        StartPauseButton.Content = "Wznów";
        StatusText.Text = "Minutnik wstrzymany.";
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        _timer.Stop();
        _isRunning = false;
        _hasSession = false;
        _isWorkSession = true;
        _remainingTime = _workDuration;
        SetDurationInputsEnabled(true);
        StartPauseButton.Content = "Start";
        StatusText.Text = "Minutnik zresetowany. Historia ukończonych cykli pozostaje bez zmian.";
        UpdateDisplay();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (_remainingTime > TimeSpan.FromSeconds(1))
        {
            _remainingTime -= TimeSpan.FromSeconds(1);
        }
        else
        {
            _remainingTime = TimeSpan.Zero;
            CompleteCurrentPhase();
        }

        UpdateDisplay();
    }

    private void CompleteCurrentPhase()
    {
        if (_isWorkSession)
        {
            _cycles++;
            CycleCountText.Text = $"Ukończone cykle: {_cycles}";
            _isWorkSession = false;
            _remainingTime = _breakDuration;
            StatusText.Text = "Praca skończona. Zaczyna się przerwa.";
            return;
        }

        _isWorkSession = true;
        _remainingTime = _workDuration;
        StatusText.Text = "Przerwa skończona. Zaczyna się kolejny cykl pracy.";
    }

    private void UpdateDisplay()
    {
        var minutes = (int)_remainingTime.TotalMinutes;
        TimerText.Text = $"{minutes:00}:{_remainingTime.Seconds:00}";
        PhaseText.Text = _isWorkSession ? "Praca" : "Przerwa";
        CycleCountText.Text = $"Ukończone cykle: {_cycles}";
    }

    private void SetDurationInputsEnabled(bool isEnabled)
    {
        WorkMinutesInput.IsEnabled = isEnabled;
        BreakMinutesInput.IsEnabled = isEnabled;
    }
}
