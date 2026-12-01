using System;
using System.Globalization;

namespace minutnik;

public static class TimerDurationParser
{
    public static bool TryParse(
        string? text,
        string label,
        CultureInfo culture,
        out TimeSpan duration,
        out string error)
    {
        duration = TimeSpan.Zero;
        const NumberStyles styles = NumberStyles.AllowDecimalPoint |
                                    NumberStyles.AllowLeadingWhite |
                                    NumberStyles.AllowTrailingWhite;
        if (!decimal.TryParse(text, styles, culture, out var minutes) ||
            minutes <= 0 ||
            minutes > 600)
        {
            var separator = culture.NumberFormat.NumberDecimalSeparator;
            error = $"Wpisz długość {label} większą od 0 i nie większą niż 600 minut. " +
                    $"Separator dziesiętny: „{separator}”.";
            return false;
        }

        var seconds = decimal.ToInt32(decimal.Round(minutes * 60, 0, MidpointRounding.AwayFromZero));
        if (seconds < 1)
        {
            error = "Długość musi wynosić co najmniej jedną sekundę.";
            return false;
        }

        duration = TimeSpan.FromSeconds(seconds);
        error = string.Empty;
        return true;
    }
}
