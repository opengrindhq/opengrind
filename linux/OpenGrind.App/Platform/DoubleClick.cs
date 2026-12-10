namespace OpenGrind.App;

/// Linux double-click threshold in milliseconds, read from GTK `settings.ini` (`gtk-double-click-time`) or 400 ms by default.
public static class DoubleClick
{
    private static readonly Lazy<long> cached = new(() => ParseGtkDoubleClickTime(DesktopSettings.ReadGtkSettingsIni()));

    public static long Milliseconds => cached.Value;

    internal static long ParseGtkDoubleClickTime(string? ini)
    {
        if (string.IsNullOrWhiteSpace(ini)) return 400;
        foreach (var raw in ini.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line[0] is '#' or ';' or '[') continue;
            var eq = line.IndexOf('=');
            if (eq <= 0) continue;
            if (!line[..eq].Trim().Equals("gtk-double-click-time", StringComparison.OrdinalIgnoreCase)) continue;
            if (long.TryParse(line[(eq + 1)..].Trim(), out var ms))
                return Math.Clamp(ms, 200, 1000);
        }
        return 400;
    }
}

/// Drops the second click of a double-click on a row or button that changes in place after the first click.
public static class RowClick
{
    private static long lastTicks;

    public static bool IsSecond()
    {
        var now = Environment.TickCount64;
        var second = lastTicks > 0 && now - lastTicks <= DoubleClick.Milliseconds;
        lastTicks = second ? 0 : now;
        return second;
    }

    public static void OnFirst(Action action)
    {
        if (!IsSecond()) action();
    }
}
