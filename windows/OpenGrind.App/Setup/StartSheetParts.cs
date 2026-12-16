// Ported whole but for the audio row's output route and the microphone check, which have Windows' own parts, and the privacy settings'
// address. Swift's `Text(markdown:)` has no twin: Windows draws inline Markdown where it is used.
using System.Runtime.CompilerServices;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A row of the setup card: the label in a 118 point column (104 compact), the control after it.
public sealed partial class ChoiceRow : UserControl
{
    /// `compact`: the start sheet's rows, shorter, so a whole Interview fits a window without scrolling. `top`: the label at
    /// the top of a tall control, not its middle.
    public ChoiceRow(string label, UIElement content, bool compact = false, bool top = false)
    {
        var words = Ui.Text(label, 13, Palette.Label2, FontWeights.Medium);
        words.Width = compact ? 104 : 118;
        words.VerticalAlignment = top ? VerticalAlignment.Top : VerticalAlignment.Center;
        if (top) words.Margin = new Thickness(0, 4, 0, 0);
        var vertical = compact ? 8 : top ? 14 : 12;
        var row = new Grid { Padding = new Thickness(compact ? 16 : 18, vertical, compact ? 16 : 18, vertical), MinHeight = compact ? 48 : 58 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.Children.Add(words);
        if (content is FrameworkElement control)
        {
            control.VerticalAlignment = top ? VerticalAlignment.Top : VerticalAlignment.Center;
            if (control.HorizontalAlignment != HorizontalAlignment.Stretch) control.HorizontalAlignment = HorizontalAlignment.Left;
        }
        Grid.SetColumn((FrameworkElement)content, 1);
        row.Children.Add(content);
        Content = row;
        IsTabStop = false;
    }
}

/// How to talk, as tiles: the symbol, the name and a line; the chosen one has an accent rim and a soft accent halo.
public sealed partial class ModeTiles : UserControl
{
    /// `options`: the tiles to draw, in order: Learn's and Interview's three, or help's four (`IOMode.Offered`). `available`: modes this
    /// session can run (the demo has no audio); the others show, dimmed. `needsDownload`: modes whose speech models aren't downloaded yet,
    /// still chosen freely, with a hint.
    public ModeTiles(IReadOnlyList<IOMode> options, IReadOnlyList<IOMode> available, HashSet<IOMode> needsDownload, IOMode selection,
        Action<IOMode> choose, string interviewer)
    {
        // Tiles in a row keep one height when a description takes two lines.
        var row = new Grid { ColumnSpacing = 8, HorizontalAlignment = HorizontalAlignment.Stretch };
        for (var i = 0; i < options.Count; i++)
        {
            var mode = options[i];
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var tile = Tile(mode, mode == selection, available.Contains(mode), needsDownload.Contains(mode), interviewer, () => choose(mode));
            Grid.SetColumn(tile, i);
            row.Children.Add(tile);
        }
        Content = row;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        IsTabStop = false;
    }

    private static FrameworkElement Tile(IOMode mode, bool selected, bool enabled, bool needsDownload, string interviewer, Action action)
    {
        var symbol = Ui.Image(Format.ModeSymbol(mode), 16, selected ? Palette.AccentText : Palette.Label2);
        symbol.HorizontalAlignment = HorizontalAlignment.Left;
        var glyph = new Grid { Height = 20, Margin = new Thickness(0, 0, 0, 8), HorizontalAlignment = HorizontalAlignment.Left };
        glyph.Children.Add(symbol);
        var name = Ui.Text(Format.Mode(mode), 12.5, Palette.Label, FontWeights.SemiBold);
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
            var words = Ui.Text("Needs download", 11, Palette.Warning, FontWeights.Medium);
            // A tile here is narrower than the Mac's: the words wrap to a second line in the room beside the icon rather than being cut.
            words.TextWrapping = TextWrapping.Wrap;
            words.MaxLines = 2;
            icon.VerticalAlignment = VerticalAlignment.Top;
            icon.Margin = new Thickness(0, 2, 0, 0);
            var label = new Grid { ColumnSpacing = 4, Margin = new Thickness(0, 6, 0, 0) };
            label.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            label.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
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

/// The interviewer's voice: engine, then voice, and a sample of it (output only, never the microphone).
public sealed partial class VoicePicker : UserControl
{
    /// `offersDownload`: whether the notes may offer the voice's files; off where Before you start already does.
    public VoicePicker(VoiceSettings voice, Action<VoiceSettings> changed, AppModel app, string interviewer, bool offersDownload)
    {
        var clones = app.Settings.ClonedVoices;
        var engine = MenuPicker.Make("Engine", voice.Engine, Enum.GetValues<VoiceEngine>(), e => e.DisplayName,
            picked => changed(VoiceCatalog.KeepingVoice(voice with { Engine = picked }, clones)));
        var chooser = new VoiceDropdown(voice, clones, id => changed(voice with { Voice = id }));
        var sample = new VoiceSampleButton(app.VoiceSample, voice, interviewer, app.CanPlayVoiceSample, "Not during an interview") { HorizontalAlignment = HorizontalAlignment.Right };
        var line = new Grid { ColumnSpacing = 8 };
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        line.Children.Add(engine);
        Grid.SetColumn(chooser, 1);
        line.Children.Add(chooser);
        Grid.SetColumn(sample, 2);
        line.Children.Add(sample);
        Content = Ui.Column(7, line, new VoiceSampleNotes(app.VoiceSample, app.SpeechDownloads, voice, offersDownload));
        HorizontalAlignment = HorizontalAlignment.Stretch;
        IsTabStop = false;
    }
}

/// Where audio goes, with the barge-in advice, and the microphone check (voice mode).
public sealed partial class AudioCheck : UserControl
{
    public AudioCheck(SetupModel model)
    {
        var route = model.Route.Route;
        var icon = Ui.Image(route == OutputRoute.Headphones ? "headphones" : "speaker.wave.2", 13, Palette.Label2);
        var name = Ui.Text(Format.Route(route), 13, Palette.Label, FontWeights.Medium);
        var advice = Ui.Text(OutputRouteWatcher.ShortAdvice(route), 12,
            model.Mode == IOMode.Voice && route != OutputRoute.Headphones ? Palette.Warning : Palette.Label3);
        advice.MaxLines = 1;
        advice.TextTrimming = TextTrimming.CharacterEllipsis;
        foreach (var part in new FrameworkElement[] { icon, name, advice }) part.VerticalAlignment = VerticalAlignment.Center;
        var where = Ui.Row(8, icon, name, advice);
        where.Help(OutputRouteWatcher.Advice(route));
        var row = new Grid { ColumnSpacing = 16 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(where);
        if (model.Mode == IOMode.Voice)
        {
            var check = new MicrophoneCheck(model.Meter, model.AllowsAudioCheck, model.CheckMicrophone) { VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(check, 1);
            row.Children.Add(check);
        }
        Content = row;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        IsTabStop = false;
    }
}

/// "Check microphone" → a live level meter ("Say something"). Opens the microphone only on a click, never on appear.
public sealed partial class MicrophoneCheck : UserControl
{
    private readonly MicrophoneLevelMeter meter;
    private readonly bool allowed;
    private readonly Func<Task>? start;

    public MicrophoneCheck(MicrophoneLevelMeter meter, bool allowed = true, Func<Task>? start = null)
    {
        this.meter = meter;
        this.allowed = allowed;
        this.start = start;
        IsTabStop = false;
        Show();
        meter.PropertyChanged += Changed;
        // Not on the unloading a sheet's dialog does as it opens, which leaves it on screen (`StartSheet`).
        Unloaded += (_, _) => { if (!IsLoaded) meter.PropertyChanged -= Changed; };
    }

    private void Changed(object? sender, System.ComponentModel.PropertyChangedEventArgs e) => Show();

    private void Show()
    {
        var row = Ui.Row(12);
        if (meter.IsRunning)
        {
            var bars = new LevelMeterBars(meter.Level, Palette.AccentText) { VerticalAlignment = VerticalAlignment.Center };
            var say = Ui.Text("Say something", 12.5, Palette.Label2);
            say.VerticalAlignment = VerticalAlignment.Center;
            var stop = new OpenGrindButton(OpenGrindButton.Words("Stop", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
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
                if (start is not null) await start(); else await meter.Start();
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

/// Ten thin bars lit to the level, as the room's dock meter.
public sealed partial class LevelMeterBars : UserControl
{
    public LevelMeterBars(double level, SolidColorBrush? color = null, int count = 10)
    {
        var tint = color ?? Palette.Label;
        var bars = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2.5, Height = 22 };
        for (var index = 0; index < count; index++)
        {
            var threshold = (double)index / count;
            var lit = level > threshold;
            bars.Children.Add(new Rectangle
            {
                Width = 3, Height = lit ? 6 + 14 * Math.Min(1, (level - threshold) * 2 + 0.3) : 4, RadiusX = 1.5, RadiusY = 1.5,
                Fill = Palette.Faded(tint, lit ? 0.85 : 0.18), VerticalAlignment = VerticalAlignment.Center,
            });
        }
        AutomationProperties.SetName(bars, "Microphone level");
        AutomationProperties.SetHelpText(bars, $"{(int)(level * 100)} percent");
        Content = bars;
        IsTabStop = false;
    }
}

/// Start, then the Connecting card, warnings, blockers and failures in the same place. Learn and Interview list what is still missing above
/// Start, which waits until it is done.
public sealed partial class StartArea : UserControl
{
    private readonly SetupModel model;
    private readonly AppModel app;
    private readonly SessionReadiness readiness;
    /// The plan was last looked at for each sheet: what the note under Start says is from the plan as last seen, so it looks again as Start
    /// comes up, once for each time that question changes (`task(id:)` on the Mac).
    private static readonly ConditionalWeakTable<SetupModel, StrongBox<bool>> planLooked = [];

    private bool CanStart => SetupModel.CanStart(model.Kind, readiness);

    public StartArea(SetupModel model, AppModel app, SessionReadiness readiness)
    {
        this.model = model;
        this.app = app;
        this.readiness = readiness;
        IsTabStop = false;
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
                var words = Ui.Text(failed.Message, 13, Palette.Negative);
                words.TextWrapping = TextWrapping.Wrap;
                words.IsTextSelectionEnabled = true;
                var label = new Grid { ColumnSpacing = 6 };
                label.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                label.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                label.Children.Add(glyph);
                Grid.SetColumn(words, 1);
                label.Children.Add(words);
                Content = Ui.Column(14, label, StartBlock("Try again"));
                break;
            default:
                var card = new Border
                {
                    Background = Palette.Panel, BorderBrush = Palette.Line2, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(14),
                    Child = new ConnectingCard(model, app), HorizontalAlignment = HorizontalAlignment.Left,
                };
                // The card's soft drop, drawn by the compositor under a shape of its size.
                var shadowHost = new Grid();
                var shape = new Rectangle { RadiusX = 14, RadiusY = 14, Fill = Palette.Panel };
                var stack = new Grid { HorizontalAlignment = HorizontalAlignment.Left };
                stack.Children.Add(shadowHost);
                stack.Children.Add(shape);
                stack.Children.Add(card);
                Motion.Shadow(shadowHost, shape, () => Palette.DropShadow.Color, 18, 8);
                Content = stack;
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

    /// Start alone when nothing is missing; otherwise what is, then Start, disabled, with what's left beside it.
    private FrameworkElement StartBlock(string title)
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
            // What the note says is from the plan as last seen: look again as Start comes up.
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
        // Off reads as off: a neutral button, no shortcut hint.
        if (CanStart) label.Children.Add(new KeyHint(KeyHint.Windows("⌘↩"), KeyHint.StyleKind.OnAccent));
        var button = new OpenGrindButton(label, kind, OpenGrindButton.Size.Large) { HorizontalAlignment = HorizontalAlignment.Left };
        // A disabled button's shortcut doesn't fire, so Ctrl+Enter waits too (the sheet's Return asks `CanStart` first).
        Sheet.Enable(button, CanStart);
        button.Click += (_, _) =>
        {
            if (CanStart) _ = model.Start();
        };
        return button;
    }
}

/// "Before you start": what a Learn or Interview session still needs, one row each, with its fix right there. A row goes when it is done; the
/// box goes with the last one.
public sealed partial class BeforeYouStart : UserControl
{
    /// The setup the rows are for; null on a sheet with no speech, whose rows are only the models' (a Codebase room's).
    private readonly SetupModel? model;
    private readonly AppModel app;

    public BeforeYouStart(SetupModel? model, AppModel app, SessionReadiness readiness)
    {
        this.model = model;
        this.app = app;
        IsTabStop = false;
        // Only the plan stands in the way: its compact choice, or its amber line, with no box around it.
        if (readiness.Items.Count > 0 && readiness.Items.All(item => item.Fix.IsPlanChoice))
        {
            var rows = new StackPanel { Spacing = 10 };
            foreach (var item in readiness.Items)
                rows.Children.Add(item.Fix is SessionReadiness.Fix.PlanSignIn ? new PlanOrKeyStartChoice(app) : new PlanUsedUpStartLine(app));
            Content = rows;
            return;
        }
        var heading = Ui.Text("Before you start", 13, Palette.Label, FontWeights.SemiBold);
        heading.Margin = new Thickness(18, 14, 18, 0);
        var list = Ui.Column(0, heading);
        for (var i = 0; i < readiness.Items.Count; i++)
        {
            if (i > 0) list.Children.Add(Hairline.Make());
            list.Children.Add(Row(readiness.Items[i]));
        }
        // The voice models stand out: the box is the only way to a spoken session that sounds natural.
        var asksForVoice = readiness.ItemWith("voiceDownload") is not null;
        Content = new Border
        {
            Background = Palette.Raised, BorderBrush = asksForVoice ? Palette.AccentRing : Palette.Line, BorderThickness = new Thickness(asksForVoice ? 1.5 : 1),
            CornerRadius = new CornerRadius(12), Child = list,
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        IsTabStop = false;
    }

    private FrameworkElement Row(SessionReadiness.Item item)
    {
        var voice = item.Id == "voiceDownload";
        var glyph = Ui.Image(voice ? "arrow.down.circle.fill" : "exclamationmark.triangle.fill", 11.5, voice ? Palette.AccentColor : Palette.Warning);
        glyph.FontWeight = FontWeights.SemiBold;
        glyph.Width = 16;
        glyph.VerticalAlignment = VerticalAlignment.Top;
        glyph.Margin = new Thickness(0, 2, 0, 0);
        var title = Ui.Text(item.Title, 13, Palette.Label, FontWeights.Medium);
        title.TextWrapping = TextWrapping.Wrap;
        var reason = Ui.Text(Reason(item), 12, Palette.Label2);
        reason.TextWrapping = TextWrapping.Wrap;
        var fix = Fix(item);
        fix.Margin = new Thickness(0, 8, 0, 0);
        var words = Ui.Column(4, title, reason, fix);
        var row = new Grid { Padding = new Thickness(18, 14, 18, 14), ColumnSpacing = 10, Tag = new SheetPart(item.Id) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.Children.Add(glyph);
        Grid.SetColumn(words, 1);
        row.Children.Add(words);
        return row;
    }

    private string Reason(SessionReadiness.Item item)
    {
        if (item.Fix is not SessionReadiness.Fix.VoiceDownload download) return item.Reason;
        // While it runs the total is the run's, which doesn't shrink as models land.
        var total = app.SpeechDownloads.Voice is SpeechDownloads.VoiceState.Downloading { Progress.BytesTotal: > 0 } running ? running.Progress.BytesTotal : download.Bytes;
        var size = SpeechDownloads.ByteText(total);
        if (model is null) return item.Reason;
        return SessionReadiness.DownloadWhy(model.Mode, model.SpeaksWithTeacher ? "teacher" : "interviewer", size);
    }

    private FrameworkElement Fix(SessionReadiness.Item item)
    {
        switch (item.Fix)
        {
            case SessionReadiness.Fix.ChatKey key:
                // Up to 440 wide, at the left (`.frame(maxWidth: 440, alignment: .leading)`): a control with a MaxWidth that stretches is centred.
                var entry = new Grid();
                entry.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MaxWidth = 440 });
                entry.Children.Add(new APIKeyEntry(app.KeyController(key.Account)));
                var ways = Ui.Row(14);
                // The other way in, as plain as the key: the row becomes the plan's sign-in or purchase.
                if (app.OffersPlan)
                {
                    ways.Children.Add(Button("Use the OpenGrind plan", OpenGrindButton.Kind.Secondary, () => app.ChoosePlan(true)));
                }
                ways.Children.Add(new TextLink("Use a model server instead", () => OpenSettings(SettingsPane.Models)));
                return Ui.Column(8, entry, ways);
            // Sign-in and buying open over the start sheet and come back to it (`AccountSheets`).
            case SessionReadiness.Fix.PlanSignIn:
                return PlanFix([new PlanFixButton("Sign in", OpenGrindButton.Kind.Primary, null, () => app.RequestSignIn("to use your plan"))]);
            case SessionReadiness.Fix.PlanBuy:
                // The offers and their prices, in the buy sheet over this one.
                return PlanFix([new PlanFixButton("Choose a plan", OpenGrindButton.Kind.Primary, null, () => app.OpenPlanBuy())]);
            case SessionReadiness.Fix.PlanFixPayment:
                return PlanFix([
                    new PlanFixButton("Fix the payment", OpenGrindButton.Kind.Primary, PlanChoiceSheet.Choice.FixPayment, () => _ = app.ManagePlan()),
                    new PlanFixButton("Buy a pack", OpenGrindButton.Kind.Secondary, null, () => app.OpenPlanBuy(PlanCheckoutKind.Pack))]);
            case SessionReadiness.Fix.PlanUsedUp:
                // The row is the only place this is said: it has the same choices the sheet would.
                return PlanFix([new PlanFixButton("Buy a pack", OpenGrindButton.Kind.Primary, null, () => app.OpenPlanBuy(PlanCheckoutKind.Pack))]);
            case SessionReadiness.Fix.PlanSignInAgain:
                return PlanFix([new PlanFixButton("Sign in again", OpenGrindButton.Kind.Primary, null, app.SignInAgainForPlan)], showsProblem: false);
            case SessionReadiness.Fix.PlanRefused or SessionReadiness.Fix.PlanNoAssistant:
                return PlanFix([], showsProblem: false);
            case SessionReadiness.Fix.PlanUpdateRequired:
                return PlanFix(app.Updater.CanUpdate ? [new PlanFixButton("Update the app", OpenGrindButton.Kind.Primary, null, app.Updater.CheckNow)] : [], showsProblem: false);
            case SessionReadiness.Fix.PlanUnknown unknown:
                // Nothing to buy until the plan has answered: a subscriber could be sold a pack they don't need.
                return PlanFix(unknown.Checking ? [] : [new PlanFixButton("Try again", OpenGrindButton.Kind.Primary, null, () => _ = app.RefreshPlan())], showsProblem: false);
            case SessionReadiness.Fix.ModelSettings:
                return Flow(Button("Open model settings", OpenGrindButton.Kind.Secondary, () => OpenSettings(SettingsPane.Models)));
            case SessionReadiness.Fix.VoiceDownload download:
                return VoiceDownload(download.Bytes);
            case SessionReadiness.Fix.FrameworkRuntime:
                // After an install: look for the runtimes again, then at the framework.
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
                return Flow(Button("Open privacy settings", OpenGrindButton.Kind.Secondary, OpenMicrophonePrivacy), SwitchToText());
        }
    }

    /// The runtime row's Check again: the runtimes looked for again, then the framework.
    private async Task CheckRuntimeAgain()
    {
        await app.DetectToolchains();
        if (model?.Codebase is { } codebase) await app.RefreshFramework(codebase);
    }

    /// An app task's framework packages: Download, then the bytes as they come, then the row goes.
    private FrameworkElement FrameworkPackages(SessionReadiness.Framework.PackagesType packages)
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

    /// The plan's fixes, and the way out: use your own key instead, which switches Settings → Models to your own keys. `showsProblem`: the
    /// last plan request's words under the buttons; off where the row's own words already say it. The sheet looks at the plan again when this
    /// row appears (`StartSheet`), so a plan bought in the browser is seen and Start isn't left blocked by what was last seen.
    private FrameworkElement PlanFix(List<PlanFixButton> fixes, bool showsProblem = true)
    {
        var flow = new ChipFlow(8);
        foreach (var fix in fixes) flow.Children.Add(new PlanPageButton(app, fix.Title, fix.Kind, OpenGrindButton.Size.Small, fix.Page, fix.Action));
        // On Setup this switches in place: the key row takes this one's place.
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

    /// The voice download's row: its button, or its progress while it runs, or why it stopped with Retry. The progress listens to the downloads itself,
    /// so the sheet is not drawn again for every tick.
    private FrameworkElement VoiceDownload(long bytes) => new VoiceDownloadFix(app, model, bytes, SwitchToText);

    private OpenGrindButton SwitchToText() => Button("Switch to Text mode", OpenGrindButton.Kind.Secondary, () =>
    {
        if (model is not null) model.Mode = IOMode.Text;
    });

    private static ChipFlow Flow(params UIElement[] buttons)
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

    /// Settings is a page of this window, under the sheet: the sheet closes first, where the Mac opens its Settings window beside it.
    private void OpenSettings(SettingsPane pane) => Away(() => app.ShowSettings(pane));

    /// Something that opens in the window or a sheet of its own (Settings, the sign-in): one sheet shows at a time on Windows, so this one goes
    /// first.
    private void Away(Action then) => StartSheetAway.Then(app, model, then);

    public static void OpenMicrophonePrivacy() => _ = global::Windows.System.Launcher.LaunchUriAsync(new Uri("ms-settings:privacy-microphone"));
}

/// The fix of the voice download row: "Download 443 MB" and Switch to Text mode, a bar and the bytes while it runs ("Keeps going if you leave this page"),
/// or why it stopped, with Retry. Listens to the downloads, so it follows the run's progress.
public sealed partial class VoiceDownloadFix : UserControl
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
        IsTabStop = false;
        Show();
        Loaded += (_, _) =>
        {
            app.SpeechDownloads.PropertyChanged -= Changed;
            app.SpeechDownloads.PropertyChanged += Changed;
            Show();
        };
        // Not on the unloading a sheet's dialog does as it opens, which leaves it on screen (`StartSheet`).
        Unloaded += (_, _) => { if (!IsLoaded) app.SpeechDownloads.PropertyChanged -= Changed; };
    }

    private void Changed(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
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
                // The download for this setup's models: carries on with the stopped run and adds what this mode needs.
                var retry = new OpenGrindButton(OpenGrindButton.Words("Retry", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary,
                    OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Left };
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

/// Closing the start sheet (or help's) before what replaces it: a sheet over the window, or a page under it.
internal static class StartSheetAway
{
    public static void Then(AppModel app, SetupModel? model, Action then)
    {
        if (model?.IsHelp == true) _ = app.CloseHelpStart();
        else app.CloseStartSheet();
        then();
    }
}

/// "Connecting…": three rows that tick off, then the room. Warnings and blockers stay on the card.
public sealed partial class ConnectingCard : UserControl
{
    private readonly SetupModel model;
    private readonly AppModel app;
    /// While speech loads: its clock and its parts, filled in once a second (SwiftUI's `TimelineView`). The card is made again when a step moves.
    private readonly DispatcherTimer tick = new() { Interval = TimeSpan.FromSeconds(1) };
    private ConnectingRow? speechRow;
    private TextBlock? speechClock;
    private StackPanel? speechParts;
    private List<ConnectingPart> parts = [];

    public ConnectingCard(SetupModel model, AppModel app)
    {
        this.model = model;
        this.app = app;
        var progress = model.Preparation ?? new PreparationProgress(model.Mode);
        parts = ConnectingRow.SpeechParts(progress);
        var rows = ConnectingRow.Rows(progress, app.ModelsName(model.SpeaksWithTeacher));
        var column = new StackPanel { Spacing = 10, Padding = new Thickness(18), MinWidth = 400, MaxWidth = 520, HorizontalAlignment = HorizontalAlignment.Left };
        if (IsWaiting)
        {
            // Still connecting: the orb breathes over what is happening and how far it has got.
            column.Children.Add(new LoadingOrb(Heading, ConnectingRow.StepLine(rows), size: 26, compact: true, delay: 0));
        }
        else
        {
            var orb = new SamOrb(IsBlocked ? SamOrb.MoodType.Idle : SamOrb.MoodType.Thinking, 22, showsAura: false) { VerticalAlignment = VerticalAlignment.Center };
            var heading = Ui.Text(Heading, 15, Palette.Label, FontWeights.SemiBold);
            heading.CharacterSpacing = Font.Tracking(-0.2, 15);
            heading.VerticalAlignment = VerticalAlignment.Center;
            column.Children.Add(Ui.Row(10, orb, heading));
        }
        // Blocked before anything was prepared (the plan said no at the start): no checklist of steps that never ran.
        if (model.Preparation is not null || !IsBlocked)
        {
            var list = new StackPanel();
            for (var index = 0; index < rows.Count; index++)
            {
                // One cause often fails several steps ("speech isn't available" fails the voice and the stock lines); say it once.
                var row = rows[index];
                var view = RowView(row, explains: !rows.Take(index).Any(r => r.Reason == row.Reason));
                if (row.Kind == ConnectingRow.KindType.Speech && row.State is ConnectingRow.StateType.Running && model.PreparationStarted is not null)
                {
                    speechRow = row;
                    view = SpeechRowView(view);
                }
                list.Children.Add(view);
            }
            column.Children.Add(list);
        }
        if (Footer() is { } footer) column.Children.Add(footer);
        Content = column;
        IsTabStop = false;
        if (speechRow is not null)
        {
            ShowElapsed();
            tick.Tick += (_, _) => ShowElapsed();
            Loaded += (_, _) => tick.Start();
            Unloaded += (_, _) => tick.Stop();
        }
    }

    /// The speech row with room for its clock (right of its title) and its parts (under it), both empty until `ShowElapsed` fills them.
    private FrameworkElement SpeechRowView(FrameworkElement row)
    {
        speechClock = Ui.Text("", 11.5, Palette.Label3);
        Font.Mono(speechClock, 11.5);
        Typography.SetNumeralAlignment(speechClock, FontNumeralAlignment.Tabular);
        speechClock.HorizontalAlignment = HorizontalAlignment.Right;
        speechClock.VerticalAlignment = VerticalAlignment.Top;
        speechClock.Margin = new Thickness(8, 6, 0, 0);
        speechParts = new StackPanel { Margin = new Thickness(26, 0, 0, 4) };
        var top = new Grid();
        top.Children.Add(row);
        top.Children.Add(speechClock);
        return Ui.Column(0, top, speechParts);
    }

    /// The clock, and the parts the first time it passes `ConnectingRow.PartsAfter`: a fast computer is done before then and sees neither.
    private void ShowElapsed()
    {
        if (speechRow is null || speechClock is null || speechParts is null || model.PreparationStarted is not { } started) return;
        var elapsed = (DateTimeOffset.Now - started).TotalSeconds;
        if (!ConnectingRow.ShowsParts(speechRow, elapsed)) return;
        speechClock.Text = ConnectingRow.ElapsedText(elapsed);
        AutomationProperties.SetName(speechClock, $"{(int)elapsed} seconds so far");
        if (speechParts.Children.Count > 0) return;
        foreach (var part in parts)
        {
            var iconCell = new Grid { Width = 14 };
            var icon = Icon(part.State);
            if (icon is Microsoft.UI.Xaml.Controls.ProgressRing ring) { ring.Width = 10; ring.Height = 10; }
            iconCell.Children.Add(icon);
            var title = Ui.Text(part.Title, 12, part.State is ConnectingRow.StateType.Pending ? Palette.Label3 : Palette.Label2);
            title.VerticalAlignment = VerticalAlignment.Center;
            var line = new Grid { Height = 23 };
            line.Children.Add(Ui.Row(8, iconCell, title));
            if (part.Percent is { } percent)
            {
                var amount = Ui.Text($"{percent}%", 11, Palette.Label3);
                Font.Mono(amount, 11);
                Typography.SetNumeralAlignment(amount, FontNumeralAlignment.Tabular);
                amount.HorizontalAlignment = HorizontalAlignment.Right;
                amount.VerticalAlignment = VerticalAlignment.Center;
                line.Children.Add(amount);
            }
            speechParts.Children.Add(line);
        }
    }

    private bool IsBlocked => model.Stage is SetupModel.StageType.Blocked;

    /// Still on its way to the room: reading the question, preparing or starting.
    private bool IsWaiting => model.Stage is SetupModel.StageType.Loading or SetupModel.StageType.Preparing or SetupModel.StageType.Starting;

    private string Heading => model.Stage switch
    {
        SetupModel.StageType.Ready => "Ready, with a warning",
        SetupModel.StageType.Blocked => "Can't start yet",
        SetupModel.StageType.Starting => "Starting…",
        _ => "Connecting…",
    };

    /// The row's title, and under it why it was skipped, warned or failed, wrapping.
    private static FrameworkElement RowView(ConnectingRow row, bool explains)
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
            var words = Ui.Text(detail, 12, row.State is ConnectingRow.StateType.Skipped ? Palette.Label3 : Palette.Label2);
            words.TextWrapping = TextWrapping.Wrap;
            words.IsTextSelectionEnabled = true;
            words.Margin = new Thickness(26, 0, 0, 6);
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

    private static FrameworkElement Icon(ConnectingRow.StateType state) => state switch
    {
        ConnectingRow.StateType.Pending => Ui.Image("circle", 13, Palette.Glyph3),
        ConnectingRow.StateType.Running => new Microsoft.UI.Xaml.Controls.ProgressRing { Width = 12, Height = 12, IsActive = true },
        ConnectingRow.StateType.Done => Ui.Image("checkmark.circle.fill", 13, Palette.Positive),
        ConnectingRow.StateType.Skipped => Ui.Image("minus.circle", 13, Palette.Label3),
        _ => Ui.Image("exclamationmark.triangle.fill", 13, Palette.Warning),
    };

    private FrameworkElement? Footer()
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
                // Return, as the sheet's own Start.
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

/// The ways out of a blocker: text mode, Settings, the speech download, privacy settings. They wrap onto a second line rather than cut a label
/// short.
internal sealed partial class BlockerActions : UserControl
{
    public BlockerActions(SetupModel model, AppModel app, SessionBlocker blocker, bool showsMessage = true)
    {
        var column = new StackPanel { Spacing = 10, Margin = new Thickness(0, 4, 0, 0) };
        if (showsMessage)
        {
            var message = Ui.Text(blocker.MessageOffering(app.OffersPlan), 12.5, Palette.Label);
            message.TextWrapping = TextWrapping.Wrap;
            message.IsTextSelectionEnabled = true;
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
                    // Back to the choices, where the plan's own row (sign in, buy) takes the key's place.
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
                // A recogniser chosen in Settings, which the voice download doesn't fetch.
                Add("Open voice settings", OpenGrindButton.Kind.Secondary, () => Settings(SettingsPane.Voice));
                break;
            case SessionBlocker.SpeechModelsMissing or SessionBlocker.SpeechModelsFailed:
                // Starts the download and goes back to the choices, where Before you start shows it.
                Add("Download speech models", OpenGrindButton.Kind.Secondary, () => _ = model.DownloadVoiceInstead());
                break;
            case SessionBlocker.MicrophoneDenied:
                Add("Open privacy settings", OpenGrindButton.Kind.Secondary, BeforeYouStart.OpenMicrophonePrivacy);
                break;
            case SessionBlocker.ModelsUnavailable unavailable:
                // Picking a model saves it and starts again; the other roles' lists are cached.
                foreach (var problem in unavailable.Problems)
                {
                    flow.Children.Add(new ModelSwitchDropdown(app, problem.Role, problem.Choice, chosen => _ = model.Start(),
                        unavailable.Problems.Count > 1 ? $"Switch {problem.Role.DisplayName.ToLowerInvariant()}" : "Switch model"));
                }
                break;
        }
        // A plan that only needs a moment: Try again leads, and the person's own key is the other way on.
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
        IsTabStop = false;
    }
}

/// A sheet's top: title and a line under it on the left, actions on the right.
public sealed partial class SheetHeader : UserControl
{
    public SheetHeader(string title, string? subtitle = null, UIElement? actions = null)
    {
        var words = Ui.Column(3, ReportText.Display(title, 19, Palette.Label));
        if (subtitle is not null) words.Children.Add(Ui.Text(subtitle, 12.5, Palette.Label2));
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 12, Padding = new Thickness(22, 18, 22, 18) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(words);
        if (actions is FrameworkElement a)
        {
            a.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(a, 1);
            row.Children.Add(a);
        }
        Content = row;
        IsTabStop = false;
    }
}

/// A Codebase question's practice kept unfinished, at the top of its start sheet: what it is and how far it got, with Resume practice. Start
/// over it asks here first, and Throw away and start is the only way a kept practice goes.
public sealed partial class CodebaseResumeCard : UserControl
{
    public CodebaseResumeCard(SetupModel model, AppModel app, CodebaseStartModel codebase, CodebaseKept kept)
    {
        var glyph = Ui.Image("pause.circle.fill", 15, Palette.AccentColor);
        glyph.VerticalAlignment = VerticalAlignment.Top;
        glyph.Margin = new Thickness(0, 1, 0, 0);
        var title = Ui.Text("Unfinished practice", 13.5, Palette.Label, FontWeights.SemiBold);
        var line = Ui.Text(Format.KeptLine(kept.Format, kept.Resume), 12, Palette.Label2);
        line.TextWrapping = TextWrapping.Wrap;
        var words = Ui.Column(3, title, line);
        var top = new Grid { ColumnSpacing = 10 };
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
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
                await app.DiscardKeptCodebase(codebase);
                if (codebase.Kept is null) await model.Start();
            }));
            column.Children.Add(buttons);
        }
        Content = new Border
        {
            Background = Palette.Raised, BorderBrush = codebase.AsksToDiscard ? Palette.Negative : Palette.Line, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12), Padding = new Thickness(14, 12, 14, 12), Child = column, HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        IsTabStop = false;
    }

    private static OpenGrindButton Button(string title, OpenGrindButton.Kind kind, Action action)
    {
        var button = new OpenGrindButton(OpenGrindButton.Words(title, kind, OpenGrindButton.Size.Small), kind, OpenGrindButton.Size.Small);
        button.Click += (_, _) => action();
        return button;
    }
}
