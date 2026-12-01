using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private readonly List<string> _history = new();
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
        if (!TimerDurationParser.TryParse(
                input.Text,
                label,
                CultureInfo.CurrentCulture,
                out duration,
                out var error))
        {
            StatusText.Text = error;
            return false;
        }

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
            _history.Add($"{DateTime.Now:HH:mm} — cykl {_cycles}");
            HistoryList.ItemsSource = _history.ToArray();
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
