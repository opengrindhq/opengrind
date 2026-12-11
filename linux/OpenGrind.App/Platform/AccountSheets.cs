using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Serializes modal account/onboarding/voice sheets and confirmation alerts one at a time over `RootView`'s overlay layer.
public static class AccountSheets
{
    private static bool running;
    private static SheetDialog? onboarding;
    internal static SheetDialog? StartSheet { get; set; }

    /// Sheet factories wired by default for M2 and extensible by M5.
    internal static Func<AppModel, Action, Control>? MakeOnboarding { get; set; } = (app, close) => new OnboardingView(app, close);
    internal static Func<AppModel, Action, Control>? MakeSignIn { get; set; } = (app, close) => new SignInSheet(app, close);
    internal static Func<AppModel, PlanBuyRequest, Action, Control>? MakePlanBuy { get; set; } = (app, req, close) => new PlanBuySheet(app, req, close);
    internal static Func<AppModel, PlanSheetRequest, Action, Control>? MakePlanChoice { get; set; } = (app, req, close) => new PlanChoiceSheetView(app, req, close);
    internal static Func<AppModel, Action, Control>? MakeKeySheet { get; set; } = (app, close) => new KeySheetView(app, close);
    internal static Func<AppModel, AddVoiceModel, Action, Control>? MakeAddVoice { get; set; } = (app, model, close) => new AddVoiceSheet(app, model, close);

    private static SheetDialog? Host(AppModel app) =>
        onboarding is { IsOpen: true } ? onboarding
        : StartSheet is { IsOpen: true } && app.Setup is { IsHelp: false } ? StartSheet
        : null;

    public static Control? Showing { get; private set; }
    private static Action? hide;

    public static void Close() => hide?.Invoke();

    public static async Task ShowPending(AppModel app, Panel host)
    {
        if (Host(app) is { } nested)
        {
            ShowOver(app, nested);
            return;
        }
        if (running) return;
        running = true;
        try
        {
            while (true)
            {
                if (app.IsOnboardingPresented && MakeOnboarding is { } makeOnboarding)
                {
                    await Show(host, close => makeOnboarding(app, close), () =>
                    {
                        app.IsOnboardingPresented = false;
                        app.OnboardingDismissed();
                    }, onboardingSheet: true);
                }
                else if (Account(app) is var (make, closed))
                {
                    await Show(host, make, closed);
                }
                else if (app.AddVoice is { } voice && MakeAddVoice is { } makeVoice)
                {
                    await Show(host, close => makeVoice(app, voice, close), () =>
                    {
                        _ = app.AddVoice?.Cancel();
                        app.CloseAddVoice(null);
                    });
                }
                else if (app.IsSignOutConfirmPresented || app.LinkConflict is not null)
                {
                    await Alerts(app, host);
                }
                else
                {
                    break;
                }
            }
        }
        finally { running = false; }
    }

    private static (Func<Action, Control> Make, Action Closed)? Account(AppModel app)
    {
        if (app.IsSignInPresented && MakeSignIn is { } signIn)
            return (close => signIn(app, close), () => app.IsSignInPresented = false);
        if (app.PlanBuy is { } buy && MakePlanBuy is { } planBuy)
            return (close => planBuy(app, buy, close), () => app.PlanBuy = null);
        if (app.PlanSheet is { } request && MakePlanChoice is { } planChoice)
            return (close => planChoice(app, request, close), () =>
            {
                app.PlanSheet = null;
                app.PlanSheetDismissed();
            });
        if (app.IsKeySheetPresented && MakeKeySheet is { } keySheet)
            return (close => keySheet(app, close), () => app.IsKeySheetPresented = false);
        return null;
    }

    private static void ShowOver(AppModel app, SheetDialog host)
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
            if (host.IsOpen) ShowOver(app, host);
        });
    }

    private static async Task Show(Panel host, Func<Action, Control> make, Action closed, bool onboardingSheet = false)
    {
        var dialog = new SheetDialog(host);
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
            closed();
        }
    }

    private static async Task Alerts(AppModel app, Panel host)
    {
        if (app.IsSignOutConfirmPresented)
        {
            try
            {
                if (await ConfirmDialog(host, "Sign out on this computer?", SignOutWords.Message(app), "Sign out", "Cancel", primaryIsDefault: true))
                    app.SignOut();
            }
            catch (Exception e) { Log.Error($"Sign out couldn't be asked: {e.Message}"); }
            finally { app.IsSignOutConfirmPresented = false; }
        }
        if (app.LinkConflict is { } login)
        {
            try
            {
                await ConfirmDialog(
                    host,
                    $"That {login.DisplayName} account already has its own OpenGrind account",
                    $"Sign out and sign in with {login.DisplayName} to use that one.",
                    primaryText: null,
                    closeText: "OK",
                    primaryIsDefault: false);
            }
            catch (Exception e) { Log.Error($"The sign-in's conflict couldn't be said: {e.Message}"); }
            finally { app.LinkConflict = null; }
        }
    }

    /// Presents a Signal-styled confirmation or alert sheet over `host` and returns `true` when the primary action is chosen.
    public static async Task<bool> ConfirmDialog(
        Panel host, string title, string message, string? primaryText, string closeText, bool primaryIsDefault = false, Action<SheetDialog?>? shown = null, bool danger = false)
    {
        var dialog = new SheetDialog(host);
        var confirmed = false;
        var view = new AlertSheetView(
            title,
            message,
            primaryText,
            closeText,
            primaryIsDefault,
            danger,
            onPrimary: () => { confirmed = true; dialog.Hide(); },
            onClose: dialog.Hide);
        var prevShowing = Showing;
        var prevHide = hide;
        Showing = view;
        hide = dialog.Hide;
        dialog.Present(view);
        shown?.Invoke(dialog);
        try { await dialog.ShowAsync(); }
        finally
        {
            shown?.Invoke(null);
            Showing = prevShowing;
            hide = prevHide;
        }
        return confirmed;
    }

    /// Presents a Signal-styled informational alert sheet with a single OK button.
    public static Task InfoDialog(Panel host, string title, string message) =>
        ConfirmDialog(host, title, message, primaryText: null, closeText: "OK");

    private sealed class AlertSheetView : UserControl, ISheetView
    {
        private readonly Action confirmAction;
        private readonly Action cancelAction;

        public AlertSheetView(string title, string message, string? primaryText, string closeText, bool primaryIsDefault, bool danger, Action onPrimary, Action onClose)
        {
            cancelAction = onClose;
            confirmAction = primaryIsDefault && primaryText is not null ? onPrimary : onClose;

            var head = Ui.Text(title, 16, Palette.Label, FontWeight.SemiBold);
            head.TextWrapping = TextWrapping.Wrap;
            var body = Ui.Text(message, 13, Palette.Label2);
            body.TextWrapping = TextWrapping.Wrap;

            var buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 8, 0, 0),
            };
            var closeBtn = new OpenGrindButton(OpenGrindButton.Words(closeText, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium);
            closeBtn.Click += (_, _) => onClose();
            buttons.Children.Add(closeBtn);
            if (primaryText is not null)
            {
                var kind = danger ? OpenGrindButton.Kind.Danger : OpenGrindButton.Kind.Primary;
                var primaryBtn = new OpenGrindButton(OpenGrindButton.Words(primaryText, kind, OpenGrindButton.Size.Medium), kind, OpenGrindButton.Size.Medium);
                primaryBtn.Click += (_, _) => onPrimary();
                buttons.Children.Add(primaryBtn);
            }

            Content = new Border
            {
                Width = 420,
                Padding = new Thickness(24, 22, 24, 22),
                Background = Palette.Panel,
                Child = Ui.Column(10, head, body, buttons),
            };
            Focusable = false;
        }

        public void Cancel() => cancelAction();
        public void Confirm() => confirmAction();
        public void Opened() { }
    }

    /// Presents a Signal-styled single-field prompt sheet over `host` and returns the submitted string, or null when cancelled.
    public static async Task<string?> PromptDialog(
        Panel host, string title, string initialText, string placeholder, string primaryText, string closeText)
    {
        var dialog = new SheetDialog(host);
        string? result = null;
        var view = new PromptSheetView(
            title,
            initialText,
            placeholder,
            primaryText,
            closeText,
            onConfirm: text => { result = text; dialog.Hide(); },
            onClose: dialog.Hide);
        var prevShowing = Showing;
        var prevHide = hide;
        Showing = view;
        hide = dialog.Hide;
        dialog.Present(view);
        try { await dialog.ShowAsync(); }
        finally { Showing = prevShowing; hide = prevHide; }
        return result;
    }

    private sealed class PromptSheetView : UserControl, ISheetView
    {
        private readonly PromptedField field;
        private readonly Action<string> onConfirm;
        private readonly Action onClose;

        public PromptSheetView(string title, string initialText, string placeholder, string primaryText, string closeText, Action<string> onConfirm, Action onClose)
        {
            this.onConfirm = onConfirm;
            this.onClose = onClose;

            var head = Ui.Text(title, 16, Palette.Label, FontWeight.SemiBold);
            field = new PromptedField(title, placeholder);
            field.Box.Text = initialText;
            field.Box.KeyDown += (_, e) =>
            {
                if (e.Key != Avalonia.Input.Key.Enter) return;
                e.Handled = true;
                Confirm();
            };

            var buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 8, 0, 0),
            };
            var closeBtn = new OpenGrindButton(OpenGrindButton.Words(closeText, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium);
            closeBtn.Click += (_, _) => onClose();
            var primaryBtn = new OpenGrindButton(OpenGrindButton.Words(primaryText, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium);
            primaryBtn.Click += (_, _) => Confirm();
            buttons.Children.Add(closeBtn);
            buttons.Children.Add(primaryBtn);

            Content = new Border
            {
                Width = 380,
                Padding = new Thickness(24, 22, 24, 22),
                Background = Palette.Panel,
                Child = Ui.Column(12, head, field, buttons),
            };
            Focusable = false;
        }

        public void Cancel() => onClose();
        public void Confirm() => onConfirm(field.Box.Text ?? "");
        public void Opened() => field.Box.Focus();
    }
}
