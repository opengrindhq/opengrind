using System.Runtime.InteropServices;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace OpenGrind.App;

/// Tracks a push-to-talk key's held state while OpenGrind's window is active.
/// On X11 uses `XQueryKeymap` + `XGetInputFocus` polling (16 ms) so the key is still seen when an embedded CEF view has focus;
/// on Wayland (and when `libX11.so.6` is unavailable) hooks tunnelled Avalonia key/deactivation events cleanly.
public sealed unsafe class TalkKeyWatch : IDisposable
{
    private readonly Action<bool> changed;
    private readonly Window? window;
    private readonly Key watchedKey;
    private readonly DispatcherTimer? pollTimer;
    private nint xDisplay;
    private byte xKeycode;
    private bool down;
    private bool stopped;

    public TalkKeyWatch(Key key, Action<bool> changed, Window? window = null)
    {
        watchedKey = key;
        this.changed = changed;
        this.window = window;

        if (window is not null)
        {
            window.AddHandler(InputElement.KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel, handledEventsToo: true);
            window.AddHandler(InputElement.KeyUpEvent, OnKeyUp, RoutingStrategies.Tunnel, handledEventsToo: true);
            window.Deactivated += OnDeactivated;
        }

        if (OperatingSystem.IsLinux()
            && !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DISPLAY"))
            && string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("WAYLAND_DISPLAY"))
            && X11KeyNative.TryOpen(key, out xDisplay, out xKeycode))
        {
            pollTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            pollTimer.Tick += (_, _) => PollX11();
            pollTimer.Start();
        }
    }

    public void Stop()
    {
        if (stopped) return;
        stopped = true;
        pollTimer?.Stop();
        if (window is not null)
        {
            window.RemoveHandler(InputElement.KeyDownEvent, OnKeyDown);
            window.RemoveHandler(InputElement.KeyUpEvent, OnKeyUp);
            window.Deactivated -= OnDeactivated;
        }
        if (xDisplay != 0)
        {
            X11KeyNative.Close(xDisplay);
            xDisplay = 0;
        }
        SetDown(false);
    }

    public void Dispose() => Stop();

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == watchedKey) SetDown(true);
    }

    private void OnKeyUp(object? sender, KeyEventArgs e)
    {
        if (e.Key == watchedKey) SetDown(false);
    }

    private void OnDeactivated(object? sender, EventArgs e) => SetDown(false);

    private void PollX11()
    {
        if (stopped || xDisplay == 0) return;
        var inFront = window is null || window.IsActive;
        var now = inFront && X11KeyNative.IsKeyDown(xDisplay, xKeycode);
        SetDown(now);
    }

    private void SetDown(bool now)
    {
        if (now == down) return;
        down = now;
        changed(now);
    }

    private static class X11KeyNative
    {
        private static readonly bool loaded;
        private static readonly delegate* unmanaged[Cdecl]<nint, nint> openDisplay;
        private static readonly delegate* unmanaged[Cdecl]<nint, int> closeDisplay;
        private static readonly delegate* unmanaged[Cdecl]<nint, ulong, byte> keysymToKeycode;
        private static readonly delegate* unmanaged[Cdecl]<nint, byte*, int> queryKeymap;

        static X11KeyNative()
        {
            if (!OperatingSystem.IsLinux()) return;
            if (!NativeLibrary.TryLoad("libX11.so.6", out var lib)) return;
            if (!NativeLibrary.TryGetExport(lib, "XOpenDisplay", out var pOpen)
                || !NativeLibrary.TryGetExport(lib, "XCloseDisplay", out var pClose)
                || !NativeLibrary.TryGetExport(lib, "XKeysymToKeycode", out var pK2C)
                || !NativeLibrary.TryGetExport(lib, "XQueryKeymap", out var pQuery))
                return;
            openDisplay = (delegate* unmanaged[Cdecl]<nint, nint>)pOpen;
            closeDisplay = (delegate* unmanaged[Cdecl]<nint, int>)pClose;
            keysymToKeycode = (delegate* unmanaged[Cdecl]<nint, ulong, byte>)pK2C;
            queryKeymap = (delegate* unmanaged[Cdecl]<nint, byte*, int>)pQuery;
            loaded = true;
        }

        public static bool TryOpen(Key key, out nint display, out byte keycode)
        {
            display = 0;
            keycode = 0;
            if (!loaded) return false;
            var sym = ToKeysym(key);
            if (sym == 0) return false;
            try
            {
                display = openDisplay(0);
                if (display == 0) return false;
                keycode = keysymToKeycode(display, sym);
                if (keycode == 0)
                {
                    closeDisplay(display);
                    display = 0;
                    return false;
                }
                return true;
            }
            catch
            {
                if (display != 0) try { closeDisplay(display); } catch { }
                display = 0;
                return false;
            }
        }

        public static bool IsKeyDown(nint display, byte keycode)
        {
            try
            {
                var keys = stackalloc byte[32];
                queryKeymap(display, keys);
                return (keys[keycode >> 3] & (1 << (keycode & 7))) != 0;
            }
            catch { return false; }
        }

        public static void Close(nint display)
        {
            try { closeDisplay(display); } catch { }
        }

        private static ulong ToKeysym(Key key) => key switch
        {
            Key.RightAlt => 0xFFEA,
            Key.LeftAlt => 0xFFE9,
            Key.RightCtrl => 0xFFE4,
            Key.LeftCtrl => 0xFFE3,
            Key.Space => 0x0020,
            Key.RightShift => 0xFFE2,
            Key.LeftShift => 0xFFE1,
            Key.CapsLock => 0xFFE5,
            _ => 0,
        };
    }
}
