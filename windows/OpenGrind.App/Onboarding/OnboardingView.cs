// Ported in part: both pages. Missing: the microphone level check the Mac shows once the microphone is allowed.
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// First run: what OpenGrind is (the questions first, Learn and Interview after), then what each kind of session needs (Practice nothing, Learn and Interview a key, talking out loud the voice and the
/// microphone), then the languages found for running code. Nothing here is needed to start, so nothing is gated: Continue, Done and Escape all close it.
public sealed partial class OnboardingView : UserControl, ISheetView
{
    private readonly AppModel app;
    private readonly OnboardingModel model = new();
    private readonly Action close;
    private readonly ContentPresenter page = new();
    private readonly StackPanel footerButtons = new() { Orientation = Orientation.Horizontal, Spacing = 10 };
    private APIKeyEntry? keyEntry;
    private readonly Grid footer = new() { Padding = new Thickness(24, 14, 24, 14), Background = Palette.Sunken };

    /// The welcome's own size.
    public const double SheetWidth = 640, SheetHeight = 780;

    public OnboardingView(AppModel app, Action close)
    {
        this.app = app;
        this.close = close;
        var scroller = new ScrollViewer { Content = new Border { Padding = new Thickness(36, 30, 36, 20), Child = page }, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(footerButtons, 1);
        footer.Children.Add(footerButtons);
        var grid = new Grid { Width = SheetWidth, Height = SheetHeight, Background = Palette.Panel };
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var bottom = new StackPanel();
        bottom.Children.Add(Hairline.Make());
        bottom.Children.Add(footer);
        Grid.SetRow(bottom, 1);
        grid.Children.Add(scroller);
        grid.Children.Add(bottom);
        Content = grid;
        IsTabStop = false;
        Show();
        app.PropertyChanged += Changed;
        app.ClaudeKey.PropertyChanged += KeyChanged;
        Unloaded += (_, _) =>
        {
            app.PropertyChanged -= Changed;
            app.ClaudeKey.PropertyChanged -= KeyChanged;
            model.Stop();
        };
    }

    private void KeyChanged(object? sender, PropertyChangedEventArgs e)
    {
        // The status mark of the key row follows the key; what is being typed is not a change.
        if (e.PropertyName != nameof(APIKeyController.Draft) && model.Page == OnboardingModel.PageType.Checks) Show();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.SpeechDownloads) or nameof(AppModel.Microphone) or nameof(AppModel.Plan) or nameof(AppModel.PlanFailure) or nameof(AppModel.IsPlanBusy) or nameof(AppModel.Account) or nameof(AppModel.Toolchains)
            or nameof(AppModel.IsCheckingToolchains) or nameof(AppModel.OffersPlan) or nameof(AppModel.PlanBase)) Show();
    }

    private void Show()
    {
        page.Content = model.Page == OnboardingModel.PageType.Checks ? Checks() : Toolchains();
        footerButtons.Children.Clear();
        if (model.Page == OnboardingModel.PageType.Toolchains)
        {
            var back = new OpenGrindButton(OpenGrindButton.Words("Back"), OpenGrindButton.Kind.Secondary);
            back.Click += (_, _) => { model.Page = OnboardingModel.PageType.Checks; Show(); };
            footerButtons.Children.Add(back);
        }
        var next = new OpenGrindButton(OpenGrindButton.Words(model.Page == OnboardingModel.PageType.Checks ? "Continue" : "Done", OpenGrindButton.Kind.Primary), OpenGrindButton.Kind.Primary);
        next.Click += (_, _) => Confirm();
        footerButtons.Children.Add(next);
    }

    /// Escape closes it from either page: there is always a way out.
    public void Cancel() => Finish();

    /// Return: Continue, or Done.
    public void Confirm()
    {
        // Return in the key's field saves the key; it doesn't move on.
        if (keyEntry is not null && XamlRoot is not null && Microsoft.UI.Xaml.Input.FocusManager.GetFocusedElement(XamlRoot) is PasswordBox)
        {
            keyEntry.Submit();
            return;
        }
        if (model.Page == OnboardingModel.PageType.Checks) { model.Page = OnboardingModel.PageType.Toolchains; Show(); }
        else Finish();
    }

    public void Opened() { }

    private void Finish()
    {
        model.Stop();
        app.CompleteOnboarding();
        close();
    }

    // MARK: - The checks

    private FrameworkElement Checks()
    {
        // The app's mark, not Sam's orb: the questions are what OpenGrind is, Sam is one feature.
        var mark = new BrandMark(44) { HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 18) };
        var title = new TextBlock { Text = "Welcome to OpenGrind", Foreground = Palette.Label };
        Font.Display(title, 28, FontWeights.Bold);
        var lead = Ui.Text("Thousands of interview questions, the companies that ask them, and real tests to practise on. A teacher and mock interviews are there when you want them. Practice is ready now: set up the rest now or later.", 14, Palette.Label2);
        lead.TextWrapping = TextWrapping.Wrap;
        lead.LineHeight = 14 * 1.19 + 4;
        lead.Margin = new Thickness(0, 8, 0, 14);
        var column = new StackPanel();
        column.Children.Add(mark);
        column.Children.Add(title);
        column.Children.Add(lead);
        column.Children.Add(CheckRow("Practice", null, SessionKindTiles.Symbol(SessionKind.Practice), true, Note("Ready now. Write code and run the tests, no setup.")));
        column.Children.Add(Hairline.Make());
        if (app.OffersPlan)
        {
            column.Children.Add(CheckRow("Learn and Interview", "need the OpenGrind plan or your own key", "sparkles",
                app.UsesPlan ? app.PlanStartCheck == PlanStartCheck.Ready : app.ClaudeKey.LooksGood, PlanOrKeyChoice()));
        }
        else
        {
            column.Children.Add(CheckRow("Learn and Interview", "need a Claude API key", "key", app.ClaudeKey.LooksGood, KeyEntryWithServer()));
        }
        column.Children.Add(Hairline.Make());
        var voiceReady = VoiceDownloaded && app.Microphone == MicrophoneAuthorization.Authorized;
        // The voice models stand out until they're on disk: without them a spoken session sounds robotic or can't start.
        column.Children.Add(CheckRow("Talking out loud", "voice models and microphone", "waveform", voiceReady,
            Ui.Column(8, new OnboardingVoice(app), MicrophoneControl()), standsOut: !VoiceDownloaded));
        return column;
    }

    /// Every voice model is on disk and none is being fetched.
    private bool VoiceDownloaded => app.SpeechDownloads.Voice is not SpeechDownloads.VoiceState.Downloading && app.MissingVoiceModels(IOMode.Voice).Count == 0;

    /// The microphone permission, asked for here, with a way to the system's settings once it has been refused.
    private FrameworkElement MicrophoneControl()
    {
        OpenGrindButton Make(string text, Action action)
        {
            var button = new OpenGrindButton(OpenGrindButton.Words(text, OpenGrindButton.Kind.Secondary), OpenGrindButton.Kind.Secondary);
            button.Click += (_, _) => action();
            return button;
        }
        switch (app.Microphone)
        {
            case MicrophoneAuthorization.Authorized:
                var allowed = Ui.Row(6, Ui.Image("checkmark.circle.fill", 13, Palette.Positive), Ui.Text("Microphone allowed", 12.5, Palette.Label2));
                foreach (var child in allowed.Children.OfType<FrameworkElement>()) child.VerticalAlignment = VerticalAlignment.Center;
                return allowed;
            case MicrophoneAuthorization.NotDetermined:
                return ControlLine(Make("Allow microphone", () => _ = app.RequestMicrophone()), Note("To hear your answers. Sound stays on this PC."));
            default:
                return ControlLine(Make("Open privacy settings", BeforeYouStart.OpenMicrophonePrivacy),
                    Note("The microphone is turned off for OpenGrind. Turn it on in Windows Settings, or type instead.", Palette.Warning));
        }
    }

    /// The key field, and the way to a model server on this PC instead.
    private FrameworkElement KeyEntryWithServer()
    {
        var column = new StackPanel { Spacing = 8 };
        keyEntry = new APIKeyEntry(app.ClaudeKey);
        column.Children.Add(keyEntry);
        // Settings is a page of this window, under the sheet: close the sheet to show it.
        column.Children.Add(new TextLink("Or use a model server on this computer", () =>
        {
            Finish();
            app.ShowSettings(SettingsPane.Models);
        }, 12.5, regular: true));
        return column;
    }

    /// With the plan offered, Learn and Interview have two equal ways in: the plan, or your own key. The choice is Settings → Models' own (`UsesPlan`), so what is
    /// picked here is what a session runs on. The plan side says where it stands and offers its next step; signing in and buying open over this sheet and
    /// come back to it (`AccountSheets`).
    private FrameworkElement PlanOrKeyChoice()
    {
        var column = new StackPanel { Spacing = 8 };
        var track = ChoiceTrack.Make<bool>([true, false], app.UsesPlan, onPlan =>
        {
            app.ChoosePlan(onPlan);
            Show();
            if (onPlan) _ = app.RefreshPlan();
        }, onPlan => onPlan ? "OpenGrind plan" : "My own key");
        track.HorizontalAlignment = HorizontalAlignment.Left;
        column.Children.Add(track);
        column.Children.Add(app.UsesPlan ? PlanState() : KeyEntryWithServer());
        return column;
    }

    private FrameworkElement PlanState()
    {
        OpenGrindButton Make(string text, OpenGrindButton.Kind kind, Action action)
        {
            var button = new OpenGrindButton(OpenGrindButton.Words(text, kind), kind);
            button.Click += (_, _) => action();
            return button;
        }
        PlanPageButton Page(string text, PlanChoiceSheet.Choice choice, Action action) => new(app, text, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium, choice, action);
        switch (app.PlanStartCheck)
        {
            case PlanStartCheck.SignIn:
                return Ui.Column(8, Note(PlanOffer.WelcomeLine), Ui.Row(14, Make("Sign in", OpenGrindButton.Kind.Primary, () => app.RequestSignIn(null)), WhatsIncluded()));
            case PlanStartCheck.Ready:
                return Note(PlanUse.StartNote(PlanUse.Kind.Interview, app.Plan) is { } use ? $"Your plan is ready. {use}" : "Your plan is ready.");
            case PlanStartCheck.Buy:
                // The offers and their prices, in the buy sheet over this one.
                return Ui.Column(8, Note(PlanOffer.WelcomeLine), Ui.Row(14, Make("Choose a plan", OpenGrindButton.Kind.Primary, () => app.OpenPlanBuy()), WhatsIncluded()));
            case PlanStartCheck.FixPayment:
                return ControlLine(Page("Fix the payment", PlanChoiceSheet.Choice.FixPayment, () => _ = app.ManagePlan()), Note(PlanWords.OnHoldTitle + ".", Palette.Warning));
            case PlanStartCheck.UsedUp:
                return ControlLine(Page("Buy a pack", PlanChoiceSheet.Choice.BuyPack, () => _ = app.BuyPack()), Note(PlanWords.UsedUpTitle(app.Plan) + ".", Palette.Warning));
            case PlanStartCheck.Checking:
                return Note("Checking your plan…");
            case PlanStartCheck.Unknown:
                return ControlLine(Make("Try again", OpenGrindButton.Kind.Secondary, () => _ = app.RefreshPlan()), Note(PlanWords.CouldntCheckTitle + ".", Palette.Warning));
            case PlanStartCheck.SignInAgain:
                return ControlLine(Make("Sign in again", OpenGrindButton.Kind.Primary, app.SignInAgainForPlan), Note(PlanWords.SignInAgainTitle + ".", Palette.Warning));
            case PlanStartCheck.UpdateRequired:
            {
                var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                if (app.Updater.CanUpdate) buttons.Children.Add(Make("Update the app", OpenGrindButton.Kind.Primary, app.Updater.CheckNow));
                buttons.Children.Add(Make(PlanFailureFix.OwnKeyTitle(app), app.Updater.CanUpdate ? OpenGrindButton.Kind.Secondary : OpenGrindButton.Kind.Primary, app.UseOwnKey));
                return ControlLine(buttons, Note(PlanWords.UpdateRequiredTitle + ".", Palette.Warning));
            }
            default:
                return Note(PlanWords.RefusedTitle + ". Your own key still works.", Palette.Warning);
        }
    }

    /// "What's included": the two offers with their prices and what both include, in a flyout beside the link.
    private static TextLink WhatsIncluded()
    {
        TextLink? link = null;
        link = new TextLink("What's included", () =>
        {
            var included = Ui.Text(PlanOffer.IncludedLine, 11.5, Palette.Label3);
            included.TextWrapping = TextWrapping.Wrap;
            var column = Ui.Column(12, new PlanChoiceTiles(PlanChoiceTiles.Buttons.None), included);
            column.Width = 520;
            var flyout = new Flyout { Content = column, Placement = Microsoft.UI.Xaml.Controls.Primitives.FlyoutPlacementMode.Bottom };
            flyout.ShowAt(link!);
        }, 12.5);
        return link;
    }

    /// A button at its full size with its explanation beside it; the words wrap, the button never shrinks.
    private static FrameworkElement ControlLine(UIElement button, FrameworkElement text)
    {
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        if (button is FrameworkElement b) b.VerticalAlignment = VerticalAlignment.Center;
        if (text is FrameworkElement t) t.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(text, 1);
        row.Children.Add(button);
        row.Children.Add(text);
        return row;
    }

    /// A short line of explanation under a row's title. Wraps rather than truncating.
    private static TextBlock Note(string text, Brush? color = null)
    {
        var note = Ui.Text(text, 12.5, color ?? Palette.Label2);
        note.TextWrapping = TextWrapping.Wrap;
        return note;
    }

    /// A check: a status mark, the title (and what it needs, beside it), then what to do about it. No box around it, unless it `standsOut`:
    /// boxed in the accent colour, the one check worth doing before anything else.
    private static FrameworkElement CheckRow(string title, string? subtitle, string systemImage, bool done, UIElement content, bool standsOut = false)
    {
        var mark = Ui.Image(done ? "checkmark" : systemImage, 14, done ? Palette.Positive : Palette.Label2);
        if (done) mark.FontWeight = FontWeights.Bold;
        var chip = new Border
        {
            Width = 32, Height = 32, CornerRadius = new CornerRadius(9), Background = done ? Palette.PositiveFill : Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1),
            Child = mark, VerticalAlignment = VerticalAlignment.Top,
        };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(chip, done ? "Ready" : "Not set up");
        var head = Ui.Row(8, Ui.Text(title, 15, Palette.Label, FontWeights.SemiBold));
        ((FrameworkElement)head.Children[0]).VerticalAlignment = VerticalAlignment.Center;
        if (subtitle is not null)
        {
            var quiet = Ui.Text(subtitle, 12.5, Palette.Label3);
            quiet.VerticalAlignment = VerticalAlignment.Center;
            head.Children.Add(quiet);
        }
        head.MinHeight = 32;
        var column = new StackPanel { Spacing = 8 };
        column.Children.Add(head);
        column.Children.Add(content);
        var row = new Grid { ColumnSpacing = 14, Padding = new Thickness(0, 14, 0, 14) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(column, 1);
        row.Children.Add(chip);
        row.Children.Add(column);
        if (!standsOut) return row;
        return new Border
        {
            Child = row, Padding = new Thickness(14, 0, 14, 0), Margin = new Thickness(0, 6, 0, 6), CornerRadius = new CornerRadius(12),
            Background = Palette.AccentTint, BorderBrush = Palette.AccentRing, BorderThickness = new Thickness(1.5),
        };
    }

    // MARK: - The languages

    private FrameworkElement Toolchains()
    {
        var title = new TextBlock { Text = "Languages", Foreground = Palette.Label };
        Font.Display(title, 28, FontWeights.Bold);
        var lead = Ui.Text("The interviewer runs your code against the problem's tests on this PC. These are the languages OpenGrind found.", 14, Palette.Label2);
        lead.TextWrapping = TextWrapping.Wrap;
        lead.LineHeight = 14 * 1.19 + 4;
        lead.Margin = new Thickness(0, 8, 0, 22);
        var column = new StackPanel();
        column.Children.Add(title);
        column.Children.Add(lead);
        if (app.Toolchains is { } report)
        {
            foreach (var row in report.Rows)
            {
                var icon = Ui.Image(row.IsInstalled ? "checkmark.circle.fill" : "circle", 14, row.IsInstalled ? Palette.Positive : Palette.Glyph3);
                var name = Ui.Text(row.Language.DisplayName, 14, Palette.Label, FontWeights.SemiBold);
                name.VerticalAlignment = VerticalAlignment.Center;
                FrameworkElement detail;
                if (row.InstallCommand is { Length: > 0 } command)
                {
                    var text = Ui.Text(command, 12.5, Palette.Label, mono: true);
                    text.IsTextSelectionEnabled = true;
                    text.VerticalAlignment = VerticalAlignment.Center;
                    var copy = new IconButton("doc.on.doc", "Copy the command", () =>
                    {
                        var package = new Windows.ApplicationModel.DataTransfer.DataPackage();
                        package.SetText(command);
                        Windows.ApplicationModel.DataTransfer.Clipboard.SetContent(package);
                    }, help: "Copy the command", size: 24, iconSize: 12);
                    detail = Ui.Row(6, text, copy);
                }
                else detail = Ui.Text(row.Unchecked && app.IsCheckingToolchains ? "Checking…" : row.Detail, 13, Palette.Label2);
                detail.VerticalAlignment = VerticalAlignment.Center;
                var line = new Grid { Height = 44, ColumnSpacing = 12 };
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                Grid.SetColumn(name, 1);
                Grid.SetColumn(detail, 2);
                line.Children.Add(icon);
                line.Children.Add(name);
                line.Children.Add(detail);
                column.Children.Add(line);
                column.Children.Add(Hairline.Make());
            }
        }
        else
        {
            column.Children.Add(Ui.Row(8, new Microsoft.UI.Xaml.Controls.ProgressRing { IsActive = true, Width = 14, Height = 14 }, Ui.Text("Looking for languages…", 13, Palette.Label)));
        }
        var check = new ToolchainCheck(app, buttonFirst: true) { Margin = new Thickness(0, 18, 0, 0) };
        column.Children.Add(check);
        return column;
    }
}

/// The voice models as one thing: download them, how far it got, why it stopped, or done. The state is the app's download, so it is live when the sheet is
/// opened again mid-way; it listens to the downloads itself, so the sheet is not drawn again for every tick.
internal sealed partial class OnboardingVoice : UserControl
{
    private readonly AppModel app;

    public OnboardingVoice(AppModel app)
    {
        this.app = app;
        IsTabStop = false;
        Show();
        Loaded += (_, _) =>
        {
            app.SpeechDownloads.PropertyChanged -= Changed;
            app.SpeechDownloads.PropertyChanged += Changed;
            Show();
        };
        Unloaded += (_, _) => app.SpeechDownloads.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SpeechDownloads.Voice)) Show();
    }

    private static TextBlock Note(string text, Brush? color = null)
    {
        var note = Ui.Text(text, 12.5, color ?? Palette.Label2);
        note.TextWrapping = TextWrapping.Wrap;
        return note;
    }

    /// "What's included": the two offers with their prices and what both include, in a flyout beside the link.
    private static TextLink WhatsIncluded()
    {
        TextLink? link = null;
        link = new TextLink("What's included", () =>
        {
            var included = Ui.Text(PlanOffer.IncludedLine, 11.5, Palette.Label3);
            included.TextWrapping = TextWrapping.Wrap;
            var column = Ui.Column(12, new PlanChoiceTiles(PlanChoiceTiles.Buttons.None), included);
            column.Width = 520;
            var flyout = new Flyout { Content = column, Placement = Microsoft.UI.Xaml.Controls.Primitives.FlyoutPlacementMode.Bottom };
            flyout.ShowAt(link!);
        }, 12.5);
        return link;
    }

    /// A button at its full size with its explanation beside it; the words wrap, the button never shrinks.
    private static FrameworkElement Line(OpenGrindButton button, TextBlock text)
    {
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        button.VerticalAlignment = VerticalAlignment.Center;
        text.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(text, 1);
        row.Children.Add(button);
        row.Children.Add(text);
        return row;
    }

    private void Show()
    {
        switch (app.SpeechDownloads.Voice)
        {
            case SpeechDownloads.VoiceState.Downloading downloading:
                var bar = new FillBar(downloading.Progress.Fraction, 4) { MaxWidth = 300, HorizontalAlignment = HorizontalAlignment.Left };
                var words = Note(downloading.Progress.BytesTotal > 0
                    ? $"Downloading {downloading.Progress.BytesText}. It keeps going if you close this."
                    : "Starting the download. It keeps going if you close this.");
                var progress = Ui.Column(7, bar, words);
                Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(progress, $"Voice download, {downloading.Progress.PercentText}, {downloading.Progress.BytesText}");
                Content = progress;
                break;
            case SpeechDownloads.VoiceState.Failed failed:
                var retry = new OpenGrindButton(OpenGrindButton.Words("Retry", OpenGrindButton.Kind.Secondary), OpenGrindButton.Kind.Secondary);
                retry.Help(failed.Problem.Detail);
                retry.Click += (_, _) => app.SpeechDownloads.RetryVoice();
                Content = Line(retry, Note(failed.Problem.Message, Palette.Warning));
                break;
            default:
                var missing = app.MissingVoiceModels(IOMode.Voice);
                if (missing.Count == 0)
                {
                    Content = Note("Voice downloaded.");
                    break;
                }
                var size = SpeechDownloads.ByteText(missing.Sum(m => m.ApproximateBytes));
                var download = new OpenGrindButton(OpenGrindButton.Words($"Download voice models · {size}", OpenGrindButton.Kind.Primary), OpenGrindButton.Kind.Primary)
                {
                    HorizontalAlignment = HorizontalAlignment.Left,
                };
                download.Click += (_, _) => app.StartVoiceDownload(IOMode.Voice);
                Content = Ui.Column(9,
                    Note("Voices and listening run on your PC. Download them once for a natural voice and accurate listening."),
                    download,
                    Note("Without them you type, or speak with the Windows built-in voice, which sounds flat and robotic."));
                break;
        }
    }
}
