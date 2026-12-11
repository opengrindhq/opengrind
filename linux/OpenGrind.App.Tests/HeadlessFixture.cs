using System.Runtime.ExceptionServices;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Xunit;

namespace OpenGrind.App.Tests;

/// Shared `Avalonia.Headless` + Skia fixture running on a single dedicated UI thread with a live
/// `Dispatcher.UIThread.MainLoop` so `OnUi` never deadlocks when xUnit schedules tests across ThreadPool threads.
public sealed class HeadlessFixture
{
    private static readonly Lock initGate = new();
    private static bool initialized;
    private static Exception? initFailure;

    public HeadlessFixture()
    {
        EnsureInitialized();
    }

    public static void EnsureInitialized()
    {
        lock (initGate)
        {
            if (initialized)
            {
                if (initFailure is not null) ExceptionDispatchInfo.Capture(initFailure).Throw();
                return;
            }
            using var ready = new ManualResetEventSlim(false);
            var thread = new Thread(() =>
            {
                try
                {
                    AppBuilder.Configure<HeadlessTestApp>()
                        .UseSkia()
                        .UseHeadless(new AvaloniaHeadlessPlatformOptions
                        {
                            UseHeadlessDrawing = false,
                        })
                        .SetupWithoutStarting();
                }
                catch (Exception ex)
                {
                    initFailure = ex;
                    ready.Set();
                    return;
                }
                ready.Set();
                Dispatcher.UIThread.MainLoop(CancellationToken.None);
            })
            {
                IsBackground = true,
                Name = "AvaloniaHeadlessUI",
            };
            thread.Start();
            ready.Wait();
            initialized = true;
            if (initFailure is not null) ExceptionDispatchInfo.Capture(initFailure).Throw();
        }
    }

    /// Runs UI assertions synchronously on the dedicated Avalonia UI thread.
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

    /// Runs async UI assertions on the dedicated Avalonia UI thread without blocking its dispatcher.
    public static Task OnUiAsync(Func<Task> action)
    {
        EnsureInitialized();
        if (Dispatcher.UIThread.CheckAccess()) return action();
        return Dispatcher.UIThread.InvokeAsync(action);
    }

    /// Mounts `content` inside a real headless Avalonia `Window`, runs a full template + layout pass, and returns the window (caller closes).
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
