using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A row of the setup card: the label in a 118 pt column (104 compact), the control after it.
public sealed class ChoiceRow : UserControl
{
    public ChoiceRow(string label, Control content, bool compact = false, bool top = false)
    {
        var words = Ui.Text(label, 13, Palette.Label2, FontWeight.Medium);
        words.Width = compact ? 104 : 118;
        words.VerticalAlignment = top ? VerticalAlignment.Top : VerticalAlignment.Center;
        if (top) words.Margin = new Thickness(0, 4, 0, 0);
        var vertical = compact ? 8 : top ? 14 : 12;
        var row = new Grid { MinHeight = compact ? 48 : 58 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.Children.Add(words);
        content.VerticalAlignment = top ? VerticalAlignment.Top : VerticalAlignment.Center;
        if (content.HorizontalAlignment != HorizontalAlignment.Stretch) content.HorizontalAlignment = HorizontalAlignment.Left;
        Grid.SetColumn(content, 1);
        row.Children.Add(content);
        Content = new Border { Padding = new Thickness(compact ? 16 : 18, vertical, compact ? 16 : 18, vertical), Child = row };
        Focusable = false;
    }
}

/// How to talk, as tiles: symbol, name, detail, and optional "Needs download" badge.
public sealed class ModeTiles : UserControl
{
    public ModeTiles(IReadOnlyList<IOMode> options, IReadOnlyList<IOMode> available, HashSet<IOMode> needsDownload, IOMode selection,
        Action<IOMode> choose, string interviewer)
    {
        var row = new Grid { ColumnSpacing = 8, HorizontalAlignment = HorizontalAlignment.Stretch };
        for (var i = 0; i < options.Count; i++)
        {
            var mode = options[i];
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            var tile = Tile(mode, mode == selection, available.Contains(mode), needsDownload.Contains(mode), interviewer, () => choose(mode));
            Grid.SetColumn(tile, i);
            row.Children.Add(tile);
        }
        Content = row;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        Focusable = false;
    }

    private static Control Tile(IOMode mode, bool selected, bool enabled, bool needsDownload, string interviewer, Action action)
    {
        var symbol = Ui.Image(Format.ModeSymbol(mode), 16, selected ? Palette.AccentText : Palette.Label2);
        symbol.HorizontalAlignment = HorizontalAlignment.Left;
        var glyph = new Grid { Height = 20, Margin = new Thickness(0, 0, 0, 8), HorizontalAlignment = HorizontalAlignment.Left };
        glyph.Children.Add(symbol);
        var name = Ui.Text(Format.Mode(mode), 12.5, Palette.Label, FontWeight.SemiBold);
        name.TextWrapping = TextWrapping.Wrap;
        name.MaxLines = 2;
        var detail = Ui.Text(Format.ModeDetail(mode, interviewer), 11.5, Palette.Label3);
        detail.TextWrapping = TextWrapping.Wrap;
        detail.MaxLines = 2;
        detail.TextTrimming = TextTrimming.CharacterEllipsis;
        var content = Ui.Column(2, glyph, name, detail);
        if (needsDownload)
        {
            var icon = Ui.Image("arrow.down.circle", 11, Palette.Warning);
            var words = Ui.Text("Needs download", 11, Palette.Warning, FontWeight.Medium);
            words.TextWrapping = TextWrapping.Wrap;
            words.MaxLines = 2;
            icon.VerticalAlignment = VerticalAlignment.Top;
            icon.Margin = new Thickness(0, 2, 0, 0);
            var label = new Grid { ColumnSpacing = 4, Margin = new Thickness(0, 6, 0, 0) };
            label.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            label.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            Grid.SetColumn(words, 1);
            label.Children.Add(icon);
            label.Children.Add(words);
            content.Children.Add(label);
        }
        var tile = ChoiceTile.Make(content, selected, enabled ? null : "The demo has no audio: text only.", action, Format.Mode(mode), new Thickness(14, 12, 14, 12));
        if (enabled) tile.Help(needsDownload ? "Its speech models aren't on this PC yet. They download once, above Start." : Format.Mode(mode));
        return tile;
    }
}

/// The interviewer's voice: engine, voice dropdown, sample player, and notes.
public sealed class VoicePicker : UserControl
{
    public VoicePicker(VoiceSettings voice, Action<VoiceSettings> changed, AppModel app, string interviewer, bool offersDownload)
    {
        var clones = app.Settings.ClonedVoices;
        var engine = MenuPicker.Make("Engine", voice.Engine, Enum.GetValues<VoiceEngine>(), e => e.DisplayName,
            picked => changed(VoiceCatalog.KeepingVoice(voice with { Engine = picked }, clones)));
        var chooser = new VoiceDropdown(voice, clones, id => changed(voice with { Voice = id }));
        var sample = new VoiceSampleButton(app.VoiceSample, voice, interviewer, app.CanPlayVoiceSample, "Not during an interview") { HorizontalAlignment = HorizontalAlignment.Right };
        var line = new Grid { ColumnSpacing = 8 };
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        line.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        line.Children.Add(engine);
        Grid.SetColumn(chooser, 1);
        line.Children.Add(chooser);
        Grid.SetColumn(sample, 2);
        line.Children.Add(sample);
        Content = Ui.Column(7, line, new VoiceSampleNotes(app.VoiceSample, app.SpeechDownloads, voice, offersDownload));
        HorizontalAlignment = HorizontalAlignment.Stretch;
        Focusable = false;
    }
}

/// Where audio goes, with barge-in advice and microphone check (voice mode).
public sealed class AudioCheck : UserControl
{
    public AudioCheck(SetupModel model)
    {
        var route = model.Route.Route;
        var icon = Ui.Image(route == OutputRoute.Headphones ? "headphones" : "speaker.wave.2", 13, Palette.Label2);
        var name = Ui.Text(Format.Route(route), 13, Palette.Label, FontWeight.Medium);
        var advice = Ui.Text(OutputRouteWatcher.ShortAdvice(route), 12,
            model.Mode == IOMode.Voice && route != OutputRoute.Headphones ? Palette.Warning : Palette.Label3);
        advice.MaxLines = 1;
        advice.TextTrimming = TextTrimming.CharacterEllipsis;
        foreach (var part in new Control[] { icon, name, advice }) part.VerticalAlignment = VerticalAlignment.Center;
        var where = Ui.Row(8, icon, name, advice);
        where.Help(OutputRouteWatcher.Advice(route));
        var row = new Grid { ColumnSpacing = 16 };
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.Children.Add(where);
        if (model.Mode == IOMode.Voice)
        {
            var check = new MicrophoneCheck(model.Meter, model.AllowsAudioCheck, model.CheckMicrophone) { VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(check, 1);
            row.Children.Add(check);
        }
        Content = row;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        Focusable = false;
    }
}

/// "Check microphone" -> live level meter ("Say something"). Opens the microphone only on click.
public sealed class MicrophoneCheck : UserControl
{
    private readonly MicrophoneLevelMeter meter;
    private readonly bool allowed;
    private readonly Func<Task>? start;

    public MicrophoneCheck(MicrophoneLevelMeter meter, bool allowed = true, Func<Task>? start = null)
    {
        this.meter = meter;
        this.allowed = allowed;
        this.start = start;
        Focusable = false;
        Show();
        AttachedToVisualTree += (_, _) => { meter.PropertyChanged -= Changed; meter.PropertyChanged += Changed; Show(); };
        DetachedFromVisualTree += (_, _) => meter.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Show();

    private void Show()
    {
        var row = Ui.Row(12);
        if (meter.IsRunning)
        {
            var bars = new LevelMeterBars(meter.Level, Palette.AccentText) { VerticalAlignment = VerticalAlignment.Center };
            var say = Ui.Text("Say something", 12.5, Palette.Label2);
            say.VerticalAlignment = VerticalAlignment.Center;
            var stop = new OpenGrindButton(OpenGrindButton.Words("Stop", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            stop.Click += (_, _) => meter.Stop();
            row.Children.Add(bars);
            row.Children.Add(say);
            row.Children.Add(stop);
        }
        else
        {
            var check = new OpenGrindButton(OpenGrindButton.Label("mic", "Check microphone", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            Sheet.Enable(check, allowed);
            check.Click += async (_, _) =>
            {
                try
                {
                    if (start is not null) await start(); else await meter.Start();
                }
                catch (Exception ex) { Log.Error($"Microphone check failed: {ex.Message}"); }
            };
            row.Children.Add(check);
        }
        var column = Ui.Column(6, row);
        if (meter.Problem is { } problem)
        {
            var words = Ui.Text(problem, 12, Palette.Negative);
            words.TextWrapping = TextWrapping.Wrap;
            words.MaxWidth = 260;
            column.Children.Add(words);
        }
        Content = column;
    }
}

/// Start button, readiness checklist, and Connecting card in one place (used by HelpStartSheet).
public sealed class StartArea : UserControl
{
    private readonly SetupModel model;
    private readonly AppModel app;
    private readonly SessionReadiness readiness;
    private static readonly ConditionalWeakTable<SetupModel, StrongBox<bool>> planLooked = [];

    private bool CanStart => SetupModel.CanStart(model.Kind, readiness);

    public StartArea(SetupModel model, AppModel app, SessionReadiness readiness)
    {
        this.model = model;
        this.app = app;
        this.readiness = readiness;
        Focusable = false;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        switch (model.Stage)
        {
            case SetupModel.StageType.Choosing:
                Content = StartBlock(StartTitle(model.Kind));
                break;
            case SetupModel.StageType.Failed failed:
                var glyph = Ui.Image("exclamationmark.triangle.fill", 13, Palette.Negative);
                glyph.VerticalAlignment = VerticalAlignment.Top;
                glyph.Margin = new Thickness(0, 2, 0, 0);
                var words = new SelectableTextBlock
                {
                    Text = failed.Message,
                    FontSize = 13,
                    Foreground = Palette.Negative,
                    FontFamily = Typefaces.Ui(13),
                    TextWrapping = TextWrapping.Wrap,
                };
                var label = new Grid { ColumnSpacing = 6 };
                label.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                label.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
                label.Children.Add(glyph);
                Grid.SetColumn(words, 1);
                label.Children.Add(words);
                Content = Ui.Column(14, label, StartBlock("Try again"));
                break;
            default:
                Content = new Border
                {
                    Background = Palette.Panel,
                    BorderBrush = Palette.Line2,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(14),
                    BoxShadow = new BoxShadows(new BoxShadow { Blur = 18, OffsetY = 8, Color = Palette.DropShadow.Color }),
                    Child = new ConnectingCard(model, app),
                    HorizontalAlignment = HorizontalAlignment.Left,
                };
                break;
        }
    }

    public static string StartTitle(SessionKind kind) => kind switch
    {
        SessionKind.Learn => "Start learning",
        SessionKind.Practice => "Start practice",
        SessionKind.Interview => "Start interview",
        _ => "Start help",
    };

    private Control StartBlock(string title)
    {
        if (CanStart)
        {
            var column = Ui.Column(8, StartRow(title));
            if (app.PlanStartNote(model.Kind) is { } note)
            {
                var words = Ui.Text(note, 12, Palette.Label3);
                words.TextWrapping = TextWrapping.Wrap;
                words.VerticalAlignment = VerticalAlignment.Center;
                words.MaxWidth = 420;
                column.Children.Add(Ui.Row(8, words, new TextLink("Use my own key", app.UseOwnKey)));
            }
            var looking = app.UsesPlan && model.Kind != SessionKind.Practice;
            var looked = planLooked.GetValue(model, _ => new StrongBox<bool>(false));
            if (looking && !looked.Value) _ = app.RefreshPlan();
            looked.Value = looking;
            return column;
        }
        var row = Ui.Row(14, StartRow(title));
        if (SetupModel.WaitingLine(readiness, downloading: false) is { } line)
        {
            var words = Ui.Text(line, 12.5, Palette.Label2);
            words.TextWrapping = TextWrapping.Wrap;
            words.MaxWidth = 360;
            words.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(words);
        }
        return Ui.Column(18, new BeforeYouStart(model, app, readiness), row);
    }

    private OpenGrindButton StartRow(string title)
    {
        var kind = CanStart ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary;
        var label = Ui.Row(10, OpenGrindButton.Words(title, kind, OpenGrindButton.Size.Large));
        if (CanStart) label.Children.Add(new KeyHint(KeyHint.Windows("⌘↩"), KeyHint.StyleKind.OnAccent));
        var button = new OpenGrindButton(label, kind, OpenGrindButton.Size.Large) { HorizontalAlignment = HorizontalAlignment.Left };
        Sheet.Enable(button, CanStart);
        button.Click += (_, _) =>
        {
            if (CanStart) _ = model.Start();
        };
        return button;
    }
}

/// "Before you start": readiness checklist with inline fixes for keys, plan, speech downloads, runtimes, and mic privacy.
public sealed class BeforeYouStart : UserControl
{
    private readonly SetupModel? model;
    private readonly AppModel app;

    public BeforeYouStart(SetupModel? model, AppModel app, SessionReadiness readiness)
    {
        this.model = model;
        this.app = app;
        Focusable = false;
        if (readiness.Items.Count > 0 && readiness.Items.All(item => item.Fix.IsPlanChoice))
        {
            var rows = new StackPanel { Spacing = 10 };
            foreach (var item in readiness.Items)
                rows.Children.Add(item.Fix is SessionReadiness.Fix.PlanSignIn ? new PlanOrKeyStartChoice(app) : new PlanUsedUpStartLine(app));
            Content = rows;
            return;
        }
        var heading = Ui.Text("Before you start", 13, Palette.Label, FontWeight.SemiBold);
        heading.Margin = new Thickness(18, 14, 18, 0);
        var list = Ui.Column(0, heading);
        for (var i = 0; i < readiness.Items.Count; i++)
        {
            if (i > 0) list.Children.Add(Hairline.Make());
            list.Children.Add(Row(readiness.Items[i]));
        }
        var asksForVoice = readiness.ItemWith("voiceDownload") is not null;
        Content = new Border
        {
            Background = Palette.Raised,
            BorderBrush = asksForVoice ? Palette.AccentRing : Palette.Line,
            BorderThickness = new Thickness(asksForVoice ? 1.5 : 1),
            CornerRadius = new CornerRadius(12),
            Child = list,
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
    }

    private Control Row(SessionReadiness.Item item)
    {
        var voice = item.Id == "voiceDownload";
        var glyph = Ui.Image(voice ? "arrow.down.circle.fill" : "exclamationmark.triangle.fill", 11.5, voice ? Palette.AccentColor : Palette.Warning);
        glyph.FontWeight = FontWeight.SemiBold;
        glyph.Width = 16;
        glyph.VerticalAlignment = VerticalAlignment.Top;
        glyph.Margin = new Thickness(0, 2, 0, 0);
        var title = Ui.Text(item.Title, 13, Palette.Label, FontWeight.Medium);
        title.TextWrapping = TextWrapping.Wrap;
        var reason = Ui.Text(Reason(item), 12, Palette.Label2);
        reason.TextWrapping = TextWrapping.Wrap;
        var fix = Fix(item);
        fix.Margin = new Thickness(0, 8, 0, 0);
        var words = Ui.Column(4, title, reason, fix);
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.Children.Add(glyph);
        Grid.SetColumn(words, 1);
        row.Children.Add(words);
        return new Border { Padding = new Thickness(18, 14, 18, 14), Child = row };
    }

    private string Reason(SessionReadiness.Item item)
    {
        if (item.Fix is not SessionReadiness.Fix.VoiceDownload download) return item.Reason;
        var total = app.SpeechDownloads.Voice is SpeechDownloads.VoiceState.Downloading { Progress.BytesTotal: > 0 } running ? running.Progress.BytesTotal : download.Bytes;
        var size = SpeechDownloads.ByteText(total);
        if (model is null) return item.Reason;
        return SessionReadiness.DownloadWhy(model.Mode, model.SpeaksWithTeacher ? "teacher" : "interviewer", size);
    }

    private Control Fix(SessionReadiness.Item item)
    {
        switch (item.Fix)
        {
            case SessionReadiness.Fix.ChatKey key:
                var entry = new Grid();
                entry.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star) { MaxWidth = 440 });
                entry.Children.Add(new APIKeyEntry(app.KeyController(key.Account)));
                var ways = Ui.Row(14);
                if (app.OffersPlan)
                    ways.Children.Add(Button("Use the OpenGrind plan", OpenGrindButton.Kind.Secondary, () => app.ChoosePlan(true)));
                ways.Children.Add(new TextLink("Use a model server instead", () => OpenSettings(SettingsPane.Models)));
                return Ui.Column(8, entry, ways);
            case SessionReadiness.Fix.PlanSignIn:
                return PlanFix([new PlanFixButton("Sign in", OpenGrindButton.Kind.Primary, null, () => app.RequestSignIn("to use your plan"))]);
            case SessionReadiness.Fix.PlanBuy:
                return PlanFix([new PlanFixButton("Choose a plan", OpenGrindButton.Kind.Primary, null, () => app.OpenPlanBuy())]);
            case SessionReadiness.Fix.PlanFixPayment:
                return PlanFix([
                    new PlanFixButton("Fix the payment", OpenGrindButton.Kind.Primary, PlanChoiceSheet.Choice.FixPayment, () => _ = app.ManagePlan()),
                    new PlanFixButton("Buy a pack", OpenGrindButton.Kind.Secondary, null, () => app.OpenPlanBuy(PlanCheckoutKind.Pack)),
                ]);
            case SessionReadiness.Fix.PlanUsedUp:
                return PlanFix([new PlanFixButton("Buy a pack", OpenGrindButton.Kind.Primary, null, () => app.OpenPlanBuy(PlanCheckoutKind.Pack))]);
            case SessionReadiness.Fix.PlanSignInAgain:
                return PlanFix([new PlanFixButton("Sign in again", OpenGrindButton.Kind.Primary, null, app.SignInAgainForPlan)], showsProblem: false);
            case SessionReadiness.Fix.PlanRefused or SessionReadiness.Fix.PlanNoAssistant:
                return PlanFix([], showsProblem: false);
            case SessionReadiness.Fix.PlanUpdateRequired:
                return PlanFix(app.Updater.CanUpdate ? [new PlanFixButton("Update the app", OpenGrindButton.Kind.Primary, null, app.Updater.CheckNow)] : [], showsProblem: false);
            case SessionReadiness.Fix.PlanUnknown unknown:
                return PlanFix(unknown.Checking ? [] : [new PlanFixButton("Try again", OpenGrindButton.Kind.Primary, null, () => _ = app.RefreshPlan())], showsProblem: false);
            case SessionReadiness.Fix.ModelSettings:
                return Flow(Button("Open model settings", OpenGrindButton.Kind.Secondary, () => OpenSettings(SettingsPane.Models)));
            case SessionReadiness.Fix.VoiceDownload download:
                return new VoiceDownloadFix(app, model, download.Bytes, SwitchToText);
            case SessionReadiness.Fix.FrameworkRuntime:
                return Flow(Button("Open language settings", OpenGrindButton.Kind.Secondary, () => OpenSettings(SettingsPane.Languages)),
                    Button("Check again", OpenGrindButton.Kind.Ghost, () => _ = CheckRuntimeAgain()));
            case SessionReadiness.Fix.FrameworkPackages packages:
                return FrameworkPackages(packages.Packages);
            case SessionReadiness.Fix.Toolchain:
                return Flow(Button("Open language settings", OpenGrindButton.Kind.Secondary, () => OpenSettings(SettingsPane.Languages)),
                    Button("Check again", OpenGrindButton.Kind.Ghost, () => _ = app.DetectToolchains()));
            case SessionReadiness.Fix.AssessmentTests tests:
                return tests.Checking ? new StackPanel()
                    : Flow(Button("Try again", OpenGrindButton.Kind.Secondary, () => { if (model is { } sheet) _ = app.LoadAssessmentRun(sheet); }));
            default:
                return Flow(Button("Open sound settings", OpenGrindButton.Kind.Secondary, OpenMicrophonePrivacy), SwitchToText());
        }
    }

    private async Task CheckRuntimeAgain()
    {
        await app.DetectToolchains();
        if (model?.Codebase is { } codebase) await app.RefreshFramework(codebase);
    }

    private Control FrameworkPackages(SessionReadiness.Framework.PackagesType packages)
    {
        void Download()
        {
            if (model?.Codebase is { } sheet) app.DownloadFrameworkPackages(sheet);
        }
        switch (packages)
        {
            case SessionReadiness.Framework.PackagesType.Downloading d:
                var bar = new FillBar(d.Total > 0 ? (double)d.Received / d.Total : 0, 4) { MaxWidth = 320, HorizontalAlignment = HorizontalAlignment.Left };
                return Ui.Column(6, bar, Ui.Text("Keeps going if you leave this page.", 12, Palette.Label3));
            case SessionReadiness.Framework.PackagesType.Missing m:
                return Flow(Button($"Download {SpeechDownloads.ByteText(m.Bytes)}", OpenGrindButton.Kind.Primary, Download));
            case SessionReadiness.Framework.PackagesType.Failed:
                return Flow(Button("Retry", OpenGrindButton.Kind.Secondary, Download));
            default:
                return new Grid();
        }
    }

    private sealed record PlanFixButton(string Title, OpenGrindButton.Kind Kind, PlanChoiceSheet.Choice? Page, Action Action);

    private Control PlanFix(List<PlanFixButton> fixes, bool showsProblem = true)
    {
        var flow = new ChipFlow(8);
        foreach (var fix in fixes) flow.Children.Add(new PlanPageButton(app, fix.Title, fix.Kind, OpenGrindButton.Size.Small, fix.Page, fix.Action));
        flow.Children.Add(Button(PlanFailureFix.OwnKeyTitle(app), fixes.Count == 0 ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary, app.UseOwnKey));
        var column = Ui.Column(8, flow);
        if (showsProblem && app.PlanProblem is { } problem)
        {
            var words = Ui.Text(problem, 12, Palette.Warning);
            words.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(words);
        }
        return column;
    }

    private OpenGrindButton SwitchToText() => Button("Switch to Text mode", OpenGrindButton.Kind.Secondary, () =>
    {
        if (model is not null) model.Mode = IOMode.Text;
    });

    private static ChipFlow Flow(params Control[] buttons)
    {
        var flow = new ChipFlow(8);
        foreach (var button in buttons) flow.Children.Add(button);
        return flow;
    }

    private static OpenGrindButton Button(string title, OpenGrindButton.Kind kind, Action action)
    {
        var button = new OpenGrindButton(OpenGrindButton.Words(title, kind, OpenGrindButton.Size.Small), kind, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Left };
        button.Click += (_, _) => action();
        return button;
    }

    private void OpenSettings(SettingsPane pane) => StartSheetAway.Then(app, model, () => app.ShowSettings(pane));

    /// Opens the desktop's sound/microphone settings tool on Linux without blocking the UI thread.
    public static void OpenMicrophonePrivacy()
    {
        string[][] candidates =
        [
            ["gnome-control-center", "sound"],
            ["systemsettings", "kcm_pulseaudio"],
            ["pavucontrol"],
        ];
        foreach (var cmd in candidates)
        {
            try
            {
                var info = new ProcessStartInfo(cmd[0]) { UseShellExecute = false };
                for (var i = 1; i < cmd.Length; i++) info.ArgumentList.Add(cmd[i]);
                using var proc = Process.Start(info);
                if (proc is not null) return;
            }
            catch { }
        }
    }
}

/// Inline voice download button/progress/retry inside BeforeYouStart.
public sealed class VoiceDownloadFix : UserControl
{
    private readonly AppModel app;
    private readonly SetupModel? model;
    private readonly long bytes;
    private readonly Func<OpenGrindButton> switchToText;

    public VoiceDownloadFix(AppModel app, SetupModel? model, long bytes, Func<OpenGrindButton> switchToText)
    {
        this.app = app;
        this.model = model;
        this.bytes = bytes;
        this.switchToText = switchToText;
        Focusable = false;
        Show();
        AttachedToVisualTree += (_, _) =>
        {
            app.SpeechDownloads.PropertyChanged -= Changed;
            app.SpeechDownloads.PropertyChanged += Changed;
            Show();
        };
        DetachedFromVisualTree += (_, _) => app.SpeechDownloads.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SpeechDownloads.Voice)) Show();
    }

    private void Show()
    {
        switch (app.SpeechDownloads.Voice)
        {
            case SpeechDownloads.VoiceState.Downloading downloading:
                var words = Ui.Text($"{downloading.Progress.BytesText}. Keeps going if you leave this page.", 12, Palette.Label3);
                words.TextWrapping = TextWrapping.Wrap;
                var bar = new FillBar(downloading.Progress.Fraction, 4) { MaxWidth = 320, HorizontalAlignment = HorizontalAlignment.Left };
                var progress = Ui.Column(6, bar, words);
                AutomationProperties.SetName(progress, $"Voice download, {downloading.Progress.PercentText}, {downloading.Progress.BytesText}");
                Content = progress;
                break;
            case SpeechDownloads.VoiceState.Failed failed:
                var why = Ui.Text(failed.Problem.Message, 12, Palette.Label);
                why.TextWrapping = TextWrapping.Wrap;
                var retry = new OpenGrindButton(OpenGrindButton.Words("Retry", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
                    OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Left };
                retry.Help(failed.Problem.Detail);
                retry.Click += (_, _) => app.StartVoiceDownload(model?.Mode ?? IOMode.Voice, model?.Voice);
                var flow = new ChipFlow(8);
                flow.Children.Add(retry);
                flow.Children.Add(switchToText());
                Content = Ui.Column(8, why, flow);
                break;
            default:
                var download = new OpenGrindButton(OpenGrindButton.Words($"Download {SpeechDownloads.ByteText(bytes)}", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small),
                    OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Left };
                download.Click += (_, _) => app.StartVoiceDownload(model?.Mode ?? IOMode.Voice, model?.Voice);
                var choices = new ChipFlow(8);
                choices.Children.Add(download);
                choices.Children.Add(switchToText());
                Content = choices;
                break;
        }
    }
}

internal static class StartSheetAway
{
    public static void Then(AppModel app, SetupModel? model, Action then)
    {
        if (model?.IsHelp == true) _ = app.CloseHelpStart();
        else app.CloseStartSheet();
        then();
    }
}

/// "Connecting…": checklist rows that tick off before entering the room, plus warning/blocker actions.
public sealed class ConnectingCard : UserControl
{
    private readonly SetupModel model;
    private readonly AppModel app;

    public ConnectingCard(SetupModel model, AppModel app)
    {
        this.model = model;
        this.app = app;
        var rows = ConnectingRow.Rows(model.Preparation ?? new PreparationProgress(model.Mode), app.ModelsName(model.SpeaksWithTeacher));
        var column = new StackPanel { Spacing = 10, Margin = new Thickness(18), MinWidth = 400, MaxWidth = 520, HorizontalAlignment = HorizontalAlignment.Left };
        if (IsWaiting)
        {
            column.Children.Add(new LoadingOrb(Heading, ConnectingRow.StepLine(rows), size: 26, compact: true, delay: 0));
        }
        else
        {
            var orb = new SamOrb(IsBlocked ? SamOrb.MoodType.Idle : SamOrb.MoodType.Thinking, 22, showsAura: false) { VerticalAlignment = VerticalAlignment.Center };
            var heading = Ui.Text(Heading, 15, Palette.Label, FontWeight.SemiBold);
            heading.LetterSpacing = -0.2;
            heading.VerticalAlignment = VerticalAlignment.Center;
            column.Children.Add(Ui.Row(10, orb, heading));
        }
        if (model.Preparation is not null || !IsBlocked)
        {
            var list = new StackPanel();
            for (var index = 0; index < rows.Count; index++)
            {
                var row = rows[index];
                list.Children.Add(RowView(row, explains: !rows.Take(index).Any(r => r.Reason == row.Reason)));
            }
            column.Children.Add(list);
        }
        if (Footer() is { } footer) column.Children.Add(footer);
        Content = column;
        Focusable = false;
    }

    private bool IsBlocked => model.Stage is SetupModel.StageType.Blocked;
    private bool IsWaiting => model.Stage is SetupModel.StageType.Loading or SetupModel.StageType.Preparing or SetupModel.StageType.Starting;

    private string Heading => model.Stage switch
    {
        SetupModel.StageType.Ready => "Ready, with a warning",
        SetupModel.StageType.Blocked => "Can't start yet",
        SetupModel.StageType.Starting => "Starting…",
        _ => "Connecting…",
    };

    private static Control RowView(ConnectingRow row, bool explains)
    {
        var icon = Icon(row.State);
        var iconCell = new Grid { Width = 16 };
        iconCell.Children.Add(icon);
        var title = Ui.Text(row.Title, 13, row.State is ConnectingRow.StateType.Pending ? Palette.Label3 : Palette.Label);
        title.VerticalAlignment = VerticalAlignment.Center;
        var line = Ui.Row(10, iconCell, title);
        line.Height = 28;
        var column = Ui.Column(0, line);
        if (Detail(row.State, explains) is { } detail)
        {
            var words = new SelectableTextBlock
            {
                Text = detail,
                FontSize = 12,
                Foreground = row.State is ConnectingRow.StateType.Skipped ? Palette.Label3 : Palette.Label2,
                FontFamily = Typefaces.Ui(12),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(26, 0, 0, 6),
            };
            column.Children.Add(words);
        }
        return column;
    }

    private static string? Detail(ConnectingRow.StateType state, bool explains) => state switch
    {
        ConnectingRow.StateType.Skipped skipped => skipped.Why,
        ConnectingRow.StateType.Warning warning when explains => warning.Why,
        ConnectingRow.StateType.Failed failed when explains => failed.Why,
        _ => null,
    };

    private static Control Icon(ConnectingRow.StateType state) => state switch
    {
        ConnectingRow.StateType.Pending => Ui.Image("circle", 13, Palette.Glyph3),
        ConnectingRow.StateType.Running => Ui.Spinner(12),
        ConnectingRow.StateType.Done => Ui.Image("checkmark.circle.fill", 13, Palette.Positive),
        ConnectingRow.StateType.Skipped => Ui.Image("minus.circle", 13, Palette.Label3),
        _ => Ui.Image("exclamationmark.triangle.fill", 13, Palette.Warning),
    };

    private Control? Footer()
    {
        switch (model.Stage)
        {
            case SetupModel.StageType.Loading or SetupModel.StageType.Preparing:
                var cancel = Button("Cancel", OpenGrindButton.Kind.Secondary, () => _ = model.Cancel());
                cancel.HorizontalAlignment = HorizontalAlignment.Right;
                return cancel;
            case SetupModel.StageType.Ready:
                var back = Button("Cancel", OpenGrindButton.Kind.Secondary, () => _ = model.Cancel());
                var label = Ui.Row(8, OpenGrindButton.Words(StartArea.StartTitle(model.Kind), OpenGrindButton.Kind.Primary));
                label.Children.Add(new KeyHint(KeyHint.Windows("↩"), KeyHint.StyleKind.OnAccent));
                var start = new OpenGrindButton(label, OpenGrindButton.Kind.Primary);
                start.Click += (_, _) => _ = model.StartAnyway();
                var row = Ui.Row(8, back, start);
                row.HorizontalAlignment = HorizontalAlignment.Right;
                return row;
            case SetupModel.StageType.Blocked blocked:
                var rows = ConnectingRow.Rows(model.Preparation ?? new PreparationProgress(model.Mode));
                return new BlockerActions(model, app, blocked.Blocker, showsMessage: !rows.Any(r => r.Reason == blocked.Blocker.Message));
            default:
                return null;
        }
    }

    internal static OpenGrindButton Button(string title, OpenGrindButton.Kind kind, Action action)
    {
        var button = new OpenGrindButton(OpenGrindButton.Words(title, kind), kind) { HorizontalAlignment = HorizontalAlignment.Left };
        button.Click += (_, _) => action();
        return button;
    }
}

internal sealed class BlockerActions : UserControl
{
    public BlockerActions(SetupModel model, AppModel app, SessionBlocker blocker, bool showsMessage = true)
    {
        var column = new StackPanel { Spacing = 10, Margin = new Thickness(0, 4, 0, 0) };
        if (showsMessage)
        {
            var message = new SelectableTextBlock
            {
                Text = blocker.MessageOffering(app.OffersPlan),
                FontSize = 12.5,
                Foreground = Palette.Label,
                FontFamily = Typefaces.Ui(12.5),
                TextWrapping = TextWrapping.Wrap,
            };
            column.Children.Add(message);
        }
        var flow = new ChipFlow(8);
        void Add(string title, OpenGrindButton.Kind kind, Action action) => flow.Children.Add(ConnectingCard.Button(title, kind, action));
        void Settings(SettingsPane pane) => StartSheetAway.Then(app, model, () => app.ShowSettings(pane));
        if (blocker.TextModeWouldHelp) Add("Continue in text mode", OpenGrindButton.Kind.Primary, () => _ = model.ContinueInTextMode());
        switch (blocker)
        {
            case SessionBlocker.MissingAPIKey or SessionBlocker.ApiKeyRejected:
                if (app.OffersPlan)
                {
                    Add("Use the OpenGrind plan", OpenGrindButton.Kind.Secondary, () =>
                    {
                        app.ChoosePlan(true);
                        _ = model.Cancel();
                    });
                }
                Add("Open settings", OpenGrindButton.Kind.Secondary, () => Settings(SettingsPane.Keys));
                break;
            case SessionBlocker.Plan plan:
                foreach (var button in PlanFailureFix.Buttons(app, plan.Failure, OpenGrindButton.Size.Medium)) flow.Children.Add(button);
                break;
            case SessionBlocker.ModelConfiguration:
                Add("Open settings", OpenGrindButton.Kind.Secondary, () => Settings(SettingsPane.Models));
                break;
            case SessionBlocker.SpeechModelsMissing missing when !missing.Models.All(ModelManager.Model.Essential.Contains):
                Add("Open voice settings", OpenGrindButton.Kind.Secondary, () => Settings(SettingsPane.Voice));
                break;
            case SessionBlocker.SpeechModelsMissing or SessionBlocker.SpeechModelsFailed:
                Add("Download speech models", OpenGrindButton.Kind.Secondary, () => _ = model.DownloadVoiceInstead());
                break;
            case SessionBlocker.MicrophoneDenied:
                Add("Open sound settings", OpenGrindButton.Kind.Secondary, BeforeYouStart.OpenMicrophonePrivacy);
                break;
            case SessionBlocker.ModelsUnavailable unavailable:
                foreach (var problem in unavailable.Problems)
                {
                    flow.Children.Add(new ModelSwitchDropdown(app, problem.Role, problem.Choice, chosen => _ = model.Start(),
                        unavailable.Problems.Count > 1 ? $"Switch {problem.Role.DisplayName.ToLowerInvariant()}" : "Switch model"));
                }
                break;
        }
        if (blocker is SessionBlocker.Plan temporary && PlanFailureFix.IsTemporary(temporary.Failure))
        {
            Add("Try again", OpenGrindButton.Kind.Primary, () => _ = model.Start());
            Add(PlanFailureFix.OwnKeyTitle(app), OpenGrindButton.Kind.Secondary, app.UseOwnKey);
        }
        else
        {
            Add("Try again", OpenGrindButton.Kind.Secondary, () => _ = model.Start());
        }
        Add("Cancel", OpenGrindButton.Kind.Ghost, () => _ = model.Cancel());
        column.Children.Add(flow);
        Content = column;
        Focusable = false;
    }
}

/// A sheet's header: title and optional subtitle on the left, actions on the right.
public sealed class SheetHeader : UserControl
{
    public SheetHeader(string title, string? subtitle = null, Control? actions = null)
    {
        var heading = Ui.Text(title, 19, Palette.Label, FontWeight.Bold);
        Font.Display(heading, 19, FontWeight.Bold);
        var words = Ui.Column(3, heading);
        if (subtitle is not null) words.Children.Add(Ui.Text(subtitle, 12.5, Palette.Label2));
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.Children.Add(words);
        if (actions is not null)
        {
            actions.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(actions, 1);
            row.Children.Add(actions);
        }
        Content = new Border { Padding = new Thickness(22, 18, 22, 18), Child = row };
        Focusable = false;
    }
}

/// Unfinished Codebase practice resume / discard card at the top of StartSheet.
public sealed class CodebaseResumeCard : UserControl
{
    public CodebaseResumeCard(SetupModel model, AppModel app, CodebaseStartModel codebase, CodebaseKept kept)
    {
        var glyph = Ui.Image("pause.circle.fill", 15, Palette.AccentColor);
        glyph.VerticalAlignment = VerticalAlignment.Top;
        glyph.Margin = new Thickness(0, 1, 0, 0);
        var title = Ui.Text("Unfinished practice", 13.5, Palette.Label, FontWeight.SemiBold);
        var line = Ui.Text(Format.KeptLine(kept.Format, kept.Resume), 12, Palette.Label2);
        line.TextWrapping = TextWrapping.Wrap;
        var words = Ui.Column(3, title, line);
        var top = new Grid { ColumnSpacing = 10 };
        top.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        top.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        top.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        top.Children.Add(glyph);
        Grid.SetColumn(words, 1);
        top.Children.Add(words);
        if (!codebase.AsksToDiscard)
        {
            var resume = Button("Resume practice", OpenGrindButton.Kind.Primary, () => app.ResumeCodebase(kept, codebase));
            resume.IsEnabled = !codebase.IsStarting;
            resume.VerticalAlignment = VerticalAlignment.Center;
            AutomationProperties.SetAutomationId(resume, "resume-practice");
            Grid.SetColumn(resume, 2);
            top.Children.Add(resume);
        }
        var column = new StackPanel { Spacing = 10 };
        column.Children.Add(top);
        if (codebase.AsksToDiscard)
        {
            var warning = Ui.Text("Starting fresh throws this practice away: its files, answers and chat. It can't be brought back.", 12.5, Palette.Label);
            warning.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(warning);
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
            buttons.Children.Add(Button("Keep it", OpenGrindButton.Kind.Secondary, () => codebase.AsksToDiscard = false));
            buttons.Children.Add(Button("Throw away and start", OpenGrindButton.Kind.Danger, async () =>
            {
                try
                {
                    await app.DiscardKeptCodebase(codebase);
                    if (codebase.Kept is null) await model.Start();
                }
                catch (Exception ex) { Log.Error($"Discard kept codebase failed: {ex.Message}"); }
            }));
            column.Children.Add(buttons);
        }
        Content = new Border
        {
            Background = Palette.Raised,
            BorderBrush = codebase.AsksToDiscard ? Palette.Negative : Palette.Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(14, 12, 14, 12),
            Child = column,
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        Focusable = false;
    }

    private static OpenGrindButton Button(string title, OpenGrindButton.Kind kind, Action action)
    {
        var button = new OpenGrindButton(OpenGrindButton.Words(title, kind, OpenGrindButton.Size.Small), kind, OpenGrindButton.Size.Small);
        button.Click += (_, _) => action();
        return button;
    }
}
