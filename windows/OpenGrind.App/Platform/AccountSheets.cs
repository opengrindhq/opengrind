using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The sign-in, buy, plan and key sheets, the account's alerts, and the welcome and Add a voice. A window shows one sheet at a time and keeps a second
/// waiting until the first closes, so they come up in turn: the welcome first, then sign-in, buying, the plan's, the key sheet and Add a voice (the Mac's
/// `AccountSheets` modifier and its siblings on `RootView`). While the welcome sheet or the start sheet is up, the account's sheets open over it, inside its
/// dialog (the Mac's `AccountSheetHost`), and Cancel leaves it as it was.
public static class AccountSheets
{
    private static bool running;
    /// The welcome sheet's dialog while it is up.
    private static SheetDialog? onboarding;
    /// The start sheet's dialog while it is up (`RootView`); Help's start sheet isn't one of these.
    internal static SheetDialog? StartSheet { get; set; }

    /// The dialog the account's sheets open over now: the welcome sheet's while it is up, then the start sheet's; null for the window.
    private static SheetDialog? Host(AppModel app) =>
        onboarding is { IsOpen: true } ? onboarding
        : StartSheet is { IsOpen: true } && app.Setup is { IsHelp: false } ? StartSheet
        : null;

    /// The sheet on screen, for the tour's picture of it.
    public static UIElement? Showing { get; private set; }
    private static Action? hide;

    /// Closes the sheet on screen (the tour, after its pictures).
    public static void Close() => hide?.Invoke();

    /// Shows whatever the app is asking for, in turn, until nothing is.
    public static async Task ShowPending(AppModel app, XamlRoot root)
    {
        if (Host(app) is { } host)
        {
            ShowOver(app, host, root);
            return;
        }
        if (running) return;
        running = true;
        try
        {
            while (true)
            {
                if (app.IsOnboardingPresented) await Show(app, root, close => new OnboardingView(app, close), () =>
                {
                    app.IsOnboardingPresented = false;
                    app.OnboardingDismissed();
                }, onboardingSheet: true);
                else if (Account(app) is var (make, closed)) await Show(app, root, make, closed);
                else if (app.AddVoice is not null) await Show(app, root, close => new AddVoiceSheet(app, app.AddVoice!, close), () =>
                {
                    _ = app.AddVoice?.Cancel();
                    app.CloseAddVoice(null);
                });
                else if (app.IsSignOutConfirmPresented || app.LinkConflict is not null) await Alerts(app, root);
                else break;
            }
        }
        finally { running = false; }
    }

    /// The account's sheet the app asks for now, in turn: sign-in, buying, the plan's, the key sheet.
    private static (Func<Action, UIElement> Make, Action Closed)? Account(AppModel app)
    {
        if (app.IsSignInPresented) return (close => new SignInSheet(app, close), () => app.IsSignInPresented = false);
        if (app.PlanBuy is { } buy) return (close => new PlanBuySheet(app, buy, close), () => app.PlanBuy = null);
        if (app.PlanSheet is { } request) return (close => new PlanChoiceSheetView(app, request, close), () =>
        {
            app.PlanSheet = null;
            app.PlanSheetDismissed();
        });
        if (app.IsKeySheetPresented) return (close => new KeySheetView(app, close), () => app.IsKeySheetPresented = false);
        return null;
    }

    /// The account's sheet over the welcome or the start sheet, one at a time: the next comes when it has gone. The alerts are dialogs of their own, and
    /// wait for the window.
    private static void ShowOver(AppModel app, SheetDialog host, XamlRoot root)
    {
        if (host.OverSheet is not null || Account(app) is not var (make, closed)) return;
        var view = make(host.CloseOver);
        Showing = view;
        hide = host.CloseOver;
        host.Over(view, () =>
        {
            Showing = null;
            hide = null;
            closed();
            if (host.IsOpen) ShowOver(app, host, root);
        });
    }

    private static async Task Show(AppModel app, XamlRoot root, Func<Action, UIElement> make, Action closed, bool onboardingSheet = false)
    {
        var dialog = new SheetDialog(root);
        var view = make(dialog.Hide);
        Showing = view;
        hide = dialog.Hide;
        dialog.Present(view);
        if (onboardingSheet) onboarding = dialog;
        try { await dialog.ShowAsync(); }
        finally
        {
            if (onboardingSheet) onboarding = null;
            Showing = null;
            hide = null;
            // Whatever way it closed, what asked for it is answered, so the next one can come.
            closed();
        }
    }

    /// "Sign out on this computer?" and a login that already has its own account: asked once no sheet is up.
    private static async Task Alerts(AppModel app, XamlRoot root)
    {
        if (app.IsSignOutConfirmPresented)
        {
            var dialog = new ContentDialog
            {
                XamlRoot = root, Title = "Sign out on this computer?", PrimaryButtonText = "Sign out", CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Primary, Content = SignOutWords.Message(app),
                RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light,
            };
            try { if (await dialog.ShowAsync() == ContentDialogResult.Primary) app.SignOut(); }
            catch (Exception e) { Log.Error($"Sign out couldn't be asked: {e.Message}"); }
            finally { app.IsSignOutConfirmPresented = false; }
        }
        if (app.LinkConflict is { } login)
        {
            var dialog = new ContentDialog
            {
                XamlRoot = root, Title = $"That {login.DisplayName} account already has its own OpenGrind account", CloseButtonText = "OK",
                DefaultButton = ContentDialogButton.Close, Content = $"Sign out and sign in with {login.DisplayName} to use that one.",
                RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light,
            };
            try { await dialog.ShowAsync(); }
            catch (Exception e) { Log.Error($"The sign-in's conflict couldn't be said: {e.Message}"); }
            finally { app.LinkConflict = null; }
        }
    }
}
