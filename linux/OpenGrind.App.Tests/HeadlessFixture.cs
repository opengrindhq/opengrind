using Avalonia;
using Avalonia.Headless;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Xunit;

namespace OpenGrind.App.Tests;

/// Shared `Avalonia.Headless` + Skia fixture bootstrapped once per test run for UI control layout, font, and rendering tests.
public sealed class HeadlessFixture
{
    private static readonly Lock initGate = new();
    private static bool initialized;

    public HeadlessFixture()
    {
        EnsureInitialized();
    }

    public static void EnsureInitialized()
    {
        lock (initGate)
        {
            if (initialized) return;
            AppBuilder.Configure<HeadlessTestApp>()
                .UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions
                {
                    UseHeadlessDrawing = false,
                })
                .SetupWithoutStarting();
            initialized = true;
        }
    }

    /// Runs UI assertions synchronously on Avalonia's UI thread.
    public static void OnUi(Action action)
    {
        EnsureInitialized();
        if (Dispatcher.UIThread.CheckAccess())
        {
            action();
            return;
        }
        Dispatcher.UIThread.Invoke(action);
    }

    /// Mounts `content` inside a real headless Avalonia `Window`, runs a full template + layout pass, and returns the window (caller disposes/closes).
    public static Avalonia.Controls.Window Mount(Avalonia.Controls.Control content, double width = 900, double height = 700)
    {
        EnsureInitialized();
        var window = new Avalonia.Controls.Window
        {
            Width = width,
            Height = height,
            Content = content,
        };
        window.Show();
        window.UpdateLayout();
        return window;
    }

    private sealed class HeadlessTestApp : Application
    {
        public override void Initialize()
        {
            RequestedThemeVariant = ThemeVariant.Light;
            Styles.Add(new FluentTheme());
        }
    }
}

[CollectionDefinition("AvaloniaHeadless")]
public sealed class AvaloniaHeadlessCollection : ICollectionFixture<HeadlessFixture>;
