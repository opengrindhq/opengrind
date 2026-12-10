using System.Diagnostics;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Platform;

namespace OpenGrind.App;

/// Freedesktop desktop appearance preference (`org.freedesktop.portal.Settings` `color-scheme`).
public enum DesktopColorScheme
{
    NoPreference = 0,
    Dark = 1,
    Light = 2,
}

/// Reads Linux desktop color-scheme and reduce-motion settings from Avalonia's platform portal, GTK `settings.ini`,
/// and (when available) `org.freedesktop.portal.Settings`, with safe non-blocking fallbacks in headless sessions.
public static class DesktopSettings
{
    private static readonly Lazy<bool> gtkAnimationsEnabled = new(ReadGtkAnimationsEnabled);

    /// Whether the desktop allows UI animations (false when `OPENGRIND_REDUCE_MOTION=1` or GTK `gtk-enable-animations=0`).
    public static bool AnimationsEnabled
    {
        get
        {
            if (Environment.GetEnvironmentVariable("OPENGRIND_REDUCE_MOTION") is "1" or "true" or "TRUE")
                return false;
            return gtkAnimationsEnabled.Value;
        }
    }

    /// Best-effort dark/light desktop preference: Avalonia's XDG portal first, then `GTK_THEME`, then GTK `settings.ini`.
    public static DesktopColorScheme ColorScheme()
    {
        try
        {
            if (Application.Current?.PlatformSettings?.GetColorValues() is { } values)
            {
                return values.ThemeVariant switch
                {
                    PlatformThemeVariant.Dark => DesktopColorScheme.Dark,
                    PlatformThemeVariant.Light => DesktopColorScheme.Light,
                    _ => DesktopColorScheme.NoPreference,
                };
            }
        }
        catch { }

        if (Environment.GetEnvironmentVariable("GTK_THEME") is { Length: > 0 } gtkTheme
            && gtkTheme.Contains(":dark", StringComparison.OrdinalIgnoreCase))
            return DesktopColorScheme.Dark;

        if (ReadGtkSettingsIni() is { } ini)
        {
            if (ParseGtkPreferDark(ini)) return DesktopColorScheme.Dark;
        }

        if (QueryPortalColorScheme() is { } portal && portal != DesktopColorScheme.NoPreference)
            return portal;

        return DesktopColorScheme.NoPreference;
    }

    /// Parses `gdbus call` / `dbus-send` output for `org.freedesktop.appearance` `color-scheme` (`1` = Dark, `2` = Light, `0` = NoPreference).
    public static DesktopColorScheme ParsePortalColorScheme(string? output)
    {
        if (string.IsNullOrWhiteSpace(output)) return DesktopColorScheme.NoPreference;
        var match = Regex.Match(output, @"uint32\s+(\d+)", RegexOptions.IgnoreCase);
        if (!match.Success || !int.TryParse(match.Groups[1].Value, out var value)) return DesktopColorScheme.NoPreference;
        return value switch
        {
            1 => DesktopColorScheme.Dark,
            2 => DesktopColorScheme.Light,
            _ => DesktopColorScheme.NoPreference,
        };
    }

    /// Parses `gtk-enable-animations` from GTK 3/4 `settings.ini`. Defaults to `true` when absent.
    public static bool ParseGtkEnableAnimations(string? ini)
    {
        if (string.IsNullOrWhiteSpace(ini)) return true;
        foreach (var raw in ini.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line[0] is '#' or ';' or '[') continue;
            var eq = line.IndexOf('=');
            if (eq <= 0) continue;
            var key = line[..eq].Trim();
            if (!key.Equals("gtk-enable-animations", StringComparison.OrdinalIgnoreCase)) continue;
            var val = line[(eq + 1)..].Trim();
            if (val.Equals("0", StringComparison.Ordinal) || val.Equals("false", StringComparison.OrdinalIgnoreCase))
                return false;
            return true;
        }
        return true;
    }

    internal static bool ParseGtkPreferDark(string? ini)
    {
        if (string.IsNullOrWhiteSpace(ini)) return false;
        foreach (var raw in ini.Split('\n'))
        {
            var line = raw.Trim();
            var eq = line.IndexOf('=');
            if (eq <= 0) continue;
            if (!line[..eq].Trim().Equals("gtk-application-prefer-dark-theme", StringComparison.OrdinalIgnoreCase)) continue;
            var val = line[(eq + 1)..].Trim();
            return val.Equals("1", StringComparison.Ordinal) || val.Equals("true", StringComparison.OrdinalIgnoreCase);
        }
        return false;
    }

    internal static string? ReadGtkSettingsIni()
    {
        var configHome = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
        if (string.IsNullOrWhiteSpace(configHome))
            configHome = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config");
        foreach (var sub in new[] { "gtk-4.0/settings.ini", "gtk-3.0/settings.ini" })
        {
            var file = Path.Combine(configHome, sub);
            if (File.Exists(file))
            {
                try { return File.ReadAllText(file); } catch { }
            }
        }
        return null;
    }

    private static bool ReadGtkAnimationsEnabled() => ParseGtkEnableAnimations(ReadGtkSettingsIni());

    private static DesktopColorScheme? QueryPortalColorScheme()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DBUS_SESSION_BUS_ADDRESS"))) return null;
        try
        {
            var psi = new ProcessStartInfo("gdbus")
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            };
            foreach (var arg in new[]
            {
                "call", "--session",
                "--dest", "org.freedesktop.portal.Desktop",
                "--object-path", "/org/freedesktop/portal/desktop",
                "--method", "org.freedesktop.portal.Settings.Read",
                "org.freedesktop.appearance", "color-scheme",
            })
                psi.ArgumentList.Add(arg);

            using var proc = Process.Start(psi);
            if (proc is null) return null;
            if (!proc.WaitForExit(350))
            {
                try { proc.Kill(entireProcessTree: true); } catch { }
                return null;
            }
            if (proc.ExitCode != 0) return null;
            return ParsePortalColorScheme(proc.StandardOutput.ReadToEnd());
        }
        catch { return null; }
    }
}
