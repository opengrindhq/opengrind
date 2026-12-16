// Ported whole. One sheet shows at a time on Windows: the interviewer's notes open in this sheet's place, and the account's sheets (sign in, the
// plan's choices) close it first, where the Mac shows them over it.
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The one sheet that starts every session on every question: the session, the format where the question has formats, the
/// language, how an interview runs, what is still missing with its fix in place, and Start on Enter. Nothing about the question itself: its
/// page is right behind.
public sealed partial class StartSheet : UserControl, ISheetView
{
    public const double SheetWidth = 640;

    private readonly SetupModel model;
    private readonly AppModel app;
    private readonly Grid column = new() { Width = SheetWidth, Background = Palette.Panel };
    private readonly ContentPresenter middle = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter footer = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter header = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ScrollViewer scroller;
    private readonly FrameworkElement lowerRule;
    private readonly SheetKeyboard keyboard;
    private DossierInspector? inspector;
    private SessionReadiness? shown;
    private bool? planLookedFor;

    /// How tall the middle may be: all of it when it fits, else what the window leaves under the header and over the footer.
    public static double MiddleHeight(double content, double chrome, double window)
    {
        if (window <= 0) return content;
        return Math.Min(content, Math.Max(160, window - chrome - 24));
    }

    public StartSheet(SetupModel model, AppModel app)
    {
        this.model = model;
        this.app = app;
        keyboard = new SheetKeyboard(this);
        // The panel's colour of its own, so the sheet is the same drawn alone (the tour's picture) as in its dialog.
        column.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        column.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        column.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        column.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        column.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        column.Children.Add(header);
        var rule = Hairline.Make();
        Grid.SetRow(rule, 1);
        column.Children.Add(rule);
        scroller = new ScrollViewer { Content = middle, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
        Grid.SetRow(scroller, 2);
        column.Children.Add(scroller);
        lowerRule = Hairline.Make();
        Grid.SetRow(lowerRule, 3);
        column.Children.Add(lowerRule);
        Grid.SetRow(footer, 4);
        column.Children.Add(footer);
        Content = column;
        IsTabStop = false;
        Show();
        Watch(true);
        Loaded += (_, _) =>
        {
            // A dialog's content can be unloaded and loaded again as it opens: it follows the models again whenever it is loaded.
            Watch(true);
            Show();
            if (model.Run is not null) _ = LoadRun();
            else if (model.Codebase is { } codebase) _ = LoadLanguages(codebase);
            model.Route.Start();
            if (XamlRoot is { } root) root.Changed += WindowChanged;
            Fit();
        };
        header.SizeChanged += (_, _) => Fit();
        footer.SizeChanged += (_, _) => Fit();
        middle.SizeChanged += (_, _) => Fit();
        Unloaded += (_, _) =>
        {
            // The dialog unloads its content once or twice as it opens, while the sheet stays on screen and still loaded. Only a sheet that has
            // left stops following the models: else a mode, voice, key or download changed on it would leave Before you start and Start as they were.
            if (IsLoaded) return;
            model.Meter.Stop();
            model.Route.Stop();
            if (XamlRoot is { } root) root.Changed -= WindowChanged;
            Watch(false);
        };
    }

    private bool watching;

    /// Follows the sheet's models, the app and the keys, or stops: once each way, whatever order loading and unloading come in.
    private void Watch(bool on)
    {
        if (watching == on) return;
        watching = on;
        if (on)
        {
            model.PropertyChanged += Changed;
            if (model.Codebase is { } part) part.PropertyChanged += Changed;
            // An online assessment's tests, as they arrive or fail, and again after Try again.
            if (model.Run is { } run) run.PropertyChanged += Changed;
            app.PropertyChanged += AppChanged;
            foreach (var account in Enum.GetValues<APIKeyAccount>()) app.KeyController(account).PropertyChanged += KeyChanged;
        }
        else
        {
            model.PropertyChanged -= Changed;
            if (model.Codebase is { } part) part.PropertyChanged -= Changed;
            if (model.Run is { } run) run.PropertyChanged -= Changed;
            app.PropertyChanged -= AppChanged;
            foreach (var account in Enum.GetValues<APIKeyAccount>()) app.KeyController(account).PropertyChanged -= KeyChanged;
        }
    }

    /// A Codebase question's languages are read once the sheet is up, and the Language row follows the project.
    private async Task LoadLanguages(CodebaseStartModel codebase)
    {
        await app.LoadStartLanguages(codebase);
        Show();
    }

    /// An online assessment's two parts are read with their tests once the sheet is up, and its rows follow.
    private async Task LoadRun()
    {
        await app.LoadAssessmentRun(model);
        Show();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Show();

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.Toolchains) && app.Toolchains is { } report)
        {
            model.ToolchainsDetected(report);
            Show();
        }
        else if (e.PropertyName is nameof(AppModel.Settings) or nameof(AppModel.Plan) or nameof(AppModel.PlanProblem) or nameof(AppModel.Microphone)
            or nameof(AppModel.SpeechDownloads)) Show();
    }

    /// A key saved or refused: what Before you start lists.
    private void KeyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(APIKeyController.Status)) Show();
    }

    private void WindowChanged(XamlRoot sender, XamlRootChangedEventArgs e) => Fit();

    /// The middle scrolls when the header, the middle and the footer don't fit the window.
    private void Fit()
    {
        if (XamlRoot is not { } root) return;
        var chrome = header.ActualHeight + 1 + (footer.Visibility == Visibility.Visible ? footer.ActualHeight + 1 : 0);
        var content = middle.ActualHeight;
        if (content <= 0) return;
        scroller.MaxHeight = MiddleHeight(content, chrome, root.Size.Height);
    }

    // ISheetView

    /// Esc: the notes back to the sheet; the Connecting card's Cancel while it is up; else the sheet's Cancel.
    public void Cancel()
    {
        if (inspector is not null) model.InspectedDossier = null;
        else if (IsConnecting) _ = model.Cancel();
        else app.CloseStartSheet();
    }

    /// Return: the warning card's Start while it is up, else the sheet's Start once it may be pressed.
    public void Confirm()
    {
        if (inspector is not null) return;
        if (model.Stage is SetupModel.StageType.Ready) _ = model.StartAnyway();
        else if (!IsConnecting && model.CanStart(model.Readiness(app)) && !model.IsBusy) _ = model.Start();
    }

    public void Opened() { }

    // Parts

    /// Draws the sheet as its models are now, with the keyboard left on the control it is on.
    private void Show()
    {
        // The interviewer's notes are up already.
        if (model.InspectedDossier is not null && inspector is not null) return;
        keyboard.Redraw(Draw);
    }

    private void Draw()
    {
        // The interviewer's notes open in the sheet's place, and Done brings the sheet back as it was.
        if (model.InspectedDossier is { } dossier)
        {
            inspector = new DossierInspector(dossier, () => model.InspectedDossier = null);
            Content = inspector;
            return;
        }
        if (inspector is not null)
        {
            inspector = null;
            Content = column;
        }
        // Read here so every key, plan and setting it depends on is seen again on each change.
        var readiness = model.Readiness(app);
        var old = shown;
        shown = readiness;
        if (old is not null)
        {
            if (!old.Items.SequenceEqual(readiness.Items)) _ = model.ReadinessChanged(old, readiness);
            // The plan's row appeared: look at the plan again, so one bought in the browser is seen at once.
            if (old.ItemWith("plan") is null && readiness.ItemWith("plan") is not null) _ = app.RefreshPlan();
        }
        // The plan as last seen decides the rows: look again whenever this sheet starts to need it.
        var needsPlan = app.UsesPlan && model.NeedsModels;
        if (planLookedFor != needsPlan)
        {
            planLookedFor = needsPlan;
            if (needsPlan) _ = app.RefreshPlan();
        }
        var canStart = model.CanStart(readiness);
        header.Content = Header();
        middle.Content = Middle(readiness);
        var connecting = IsConnecting;
        footer.Visibility = connecting ? Visibility.Collapsed : Visibility.Visible;
        lowerRule.Visibility = footer.Visibility;
        footer.Content = connecting ? null : Footer(readiness, canStart);
    }

    /// The Connecting card has the sheet's way out while it is up; the footer's buttons would only repeat it.
    private bool IsConnecting => model.Stage is SetupModel.StageType.Loading or SetupModel.StageType.Preparing or SetupModel.StageType.Starting
        or SetupModel.StageType.Ready or SetupModel.StageType.Blocked;

    private string? Failure => model.Stage is SetupModel.StageType.Failed failed ? failed.Message : model.Codebase?.Failure;

    /// The question's name (or the mystery's), its difficulty, and for a named Learn or Interview the interviewer's notes.
    private FrameworkElement Header()
    {
        var title = Ui.Text(model.Title, 19, Palette.Label, FontWeights.Bold);
        Font.Display(title, 19, FontWeights.Bold);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        title.VerticalAlignment = VerticalAlignment.Center;
        title.Help(model.Title);
        var pill = (model.DesignLevel is { } level ? new DifficultyPill(level) : new DifficultyPill(model.Entry.Difficulty));
        pill.VerticalAlignment = VerticalAlignment.Center;
        // An online assessment names no question, so no difficulty either.
        if (model.Run is not null) pill.Visibility = Visibility.Collapsed;
        // A grid, not a row: a long title gives way to the pill, never the other way round.
        var line = new Grid { ColumnSpacing = 10, HorizontalAlignment = HorizontalAlignment.Left };
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        line.Children.Add(title);
        Grid.SetColumn(pill, 1);
        line.Children.Add(pill);
        if (!model.IsRandom && model.Codebase?.Entry.OffersAI == true)
        {
            var mark = new WithAIMark { VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(mark, 2);
            line.Children.Add(mark);
        }
        var words = Ui.Column(4, line);
        if (model.Run is not null)
        {
            words.Children.Add(Ui.Text(SetupModel.RunParts, 12, Palette.Label2));
        }
        else if (model.IsRandom)
        {
            words.Children.Add(Ui.Text($"{model.InterviewerName} presents the problem when the interview starts, as in a real one.", 12, Palette.Label2));
        }
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 12, Padding = new Thickness(22, 16, 22, 14) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(words);
        if (model.OffersNotes)
        {
            var notes = new OpenGrindButton(OpenGrindButton.Words("Interviewer's notes", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, -OpenGrindButton.Inset(OpenGrindButton.Size.Small), 0) };
            notes.Help("The interviewer's private notes: solutions, hints, tests. Reading it spoils the problem.");
            Sheet.Enable(notes, !model.IsBusy);
            notes.Click += (_, _) => _ = model.InspectDossier();
            Grid.SetColumn(notes, 1);
            row.Children.Add(notes);
        }
        return row;
    }

    /// The session, format and option rows, Before you start, a failure or the key check's note, and the Connecting card.
    private FrameworkElement Middle(SessionReadiness readiness)
    {
        var column = new StackPanel { Spacing = 18, Padding = new Thickness(22, 18, 22, 20) };
        if (model.Kind == SessionKind.Practice && model.Codebase is { Kept: { } kept } codebase && !IsConnecting)
            column.Children.Add(new CodebaseResumeCard(model, app, codebase, kept));
        if (SessionKindTiles.Picker(model.Kind, model.InterviewerName, model.Kinds, kind => model.Kind = kind, SessionTileContent.Layout.Inline,
                detail: kind => SessionDetail(kind, model), unavailable: model.KindUnavailable) is { } tiles)
        {
            column.Children.Add(Busy(Group("Session", tiles)));
        }
        if (model.HasFormats) column.Children.Add(Busy(Group("Format", FormatTiles())));
        if (Options(readiness) is { } options) column.Children.Add(Busy(options));
        if ((model.NeedsModels ? !readiness.IsReady : readiness.BlocksEveryStart) && !IsConnecting) column.Children.Add(new BeforeYouStart(model, app, readiness));
        if (Failure is { } failure) column.Children.Add(Note("exclamationmark.triangle.fill", failure, 12.5, Palette.Negative, selectable: true));
        if (model.KeyCheckNote is { } note) column.Children.Add(Note("wifi.exclamationmark", note, 12, Palette.Label3));
        if (IsConnecting)
        {
            column.Children.Add(new Border
            {
                Background = Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12),
                Child = new ConnectingCard(model, app), HorizontalAlignment = HorizontalAlignment.Stretch,
            });
        }
        return column;
    }

    /// Off while busy: SwiftUI's `.disabled(model.isBusy)`.
    private FrameworkElement Busy(FrameworkElement part)
    {
        part.IsHitTestVisible = !model.IsBusy;
        part.Opacity = model.IsBusy ? 0.6 : 1;
        return part;
    }

    private static FrameworkElement Note(string symbol, string text, double size, Microsoft.UI.Xaml.Media.Brush color, bool selectable = false)
    {
        var glyph = Ui.Image(symbol, size, color);
        glyph.VerticalAlignment = VerticalAlignment.Top;
        glyph.Margin = new Thickness(0, 2, 0, 0);
        var words = Ui.Text(text, size, color);
        words.TextWrapping = TextWrapping.Wrap;
        words.IsTextSelectionEnabled = selectable;
        var row = new Grid { ColumnSpacing = 6 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.Children.Add(glyph);
        Grid.SetColumn(words, 1);
        row.Children.Add(words);
        return row;
    }

    private static FrameworkElement Group(string title, UIElement content)
    {
        var group = Ui.Column(8, new SectionLabel(title), content);
        group.Tag = new SheetPart(title);
        return group;
    }

    private enum Row { Language, Framework, Length, Strictness, Teaching, Talk, Voice, Audio, Model }

    private List<Row> OptionRows
    {
        get
        {
            var rows = new List<Row>();
            if (model.Languages.Count > 1) rows.Add(Row.Language);
            if (model.Codebase?.Frameworks.Count > 1) rows.Add(Row.Framework);
            if (model.Codebase is { } codebase)
            {
                if (codebase.Format.Assistant?.StrongOnRequest == true) rows.Add(Row.Model);
                if (model.Kind == SessionKind.Interview)
                {
                    rows.Add(Row.Talk);
                    if (model.CodebaseMode == IOMode.Voice) rows.AddRange([Row.Voice, Row.Audio]);
                }
                return rows;
            }
            if (model.Kind == SessionKind.Practice) return rows;
            if (model.Kind == SessionKind.Interview) rows.AddRange([Row.Length, Row.Strictness]);
            if (model.OffersTeachingStyle) rows.Add(Row.Teaching);
            rows.Add(Row.Talk);
            if (model.Mode != IOMode.Text) rows.AddRange([Row.Voice, Row.Audio]);
            return rows;
        }
    }

    /// The rows that apply to this session, in one card: the language, the length and strictness (an interview's) or the teaching style (a
    /// design lesson's), how to talk, and the voice and audio when it talks. Practice in one language has none, and no card.
    private FrameworkElement? Options(SessionReadiness readiness)
    {
        var rows = OptionRows;
        if (rows.Count == 0) return null;
        var list = new StackPanel();
        for (var i = 0; i < rows.Count; i++)
        {
            if (i > 0) list.Children.Add(Hairline.Make());
            var row = OptionRow(rows[i], readiness);
            row.Tag = new SheetPart(rows[i].ToString());
            list.Children.Add(row);
        }
        return new Border
        {
            Background = Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Child = list,
        };
    }

    private FrameworkElement OptionRow(Row row, SessionReadiness readiness)
    {
        switch (row)
        {
            case Row.Language when model.Codebase is { } codebase && model.Run is null:
                var languages = codebase.Languages;
                var projectLanguages = ChoiceTrack.Make(languages, codebase.Language ?? languages[0], l => codebase.Language = l, l => l.DisplayName, compact: true);
                projectLanguages.HorizontalAlignment = HorizontalAlignment.Left;
                return new ChoiceRow("Language", projectLanguages, compact: true);
            case Row.Framework when model.Codebase is { } apps:
                var frameworks = ChoiceTrack.Make(apps.Frameworks, apps.Framework ?? apps.Frameworks[0], f => app.ChooseFramework(f, apps), f => f.Title, compact: true);
                frameworks.HorizontalAlignment = HorizontalAlignment.Left;
                return new ChoiceRow("Framework", frameworks, compact: true);
            case Row.Model when model.Codebase is { } assistant:
                var fastOrStrong = ChoiceTrack.Make(Enum.GetValues<CodebaseAssistantModel>(), assistant.Model, m => assistant.Model = m,
                    m => m == CodebaseAssistantModel.Fast ? "Fast" : "Strong", compact: true);
                return new ChoiceRow("Assistant", Beside(fastOrStrong, "You can switch in the room. Strong uses more of the plan, or of your key's spend."), compact: true);
            case Row.Language:
                var runnable = app.Toolchains?.Runnable;
                var track = ChoiceTrack.Make(CodeLanguage.Programming, model.Language, l => model.Language = l, l => l.DisplayName,
                    isEnabled: l => runnable?.Contains(l) ?? true,
                    help: l => runnable is { } r && !r.Contains(l) ? $"{l.DisplayName} can't run on this PC (Settings → Languages)" : null, compact: true);
                // The track as wide as its choices, as the Mac's and the other tracks on the sheet are.
                track.HorizontalAlignment = HorizontalAlignment.Left;
                var cell = Ui.Column(8, track);
                // Where the language's runtime stands: nothing to say when it runs, its download otherwise.
                cell.Children.Add(new RuntimeLine(app, model.Language) { MaxWidth = 460, HorizontalAlignment = HorizontalAlignment.Left });
                return new ChoiceRow("Language", cell, compact: true);
            case Row.Length:
                if (model.IsBuild)
                {
                    // A Build round has the length of its format.
                    return new ChoiceRow("Length", Ui.Text($"{(int)model.BuildFormat.Minutes} min, the round's own length", 12.5, Palette.Label2), compact: true);
                }
                return new ChoiceRow("Length", ChoiceTrack.Make(SetupModel.Durations, model.DurationMinutes, d => model.DurationMinutes = d, d => $"{(int)d} min", compact: true), compact: true);
            case Row.Strictness:
                return new ChoiceRow("Interviewer", Beside(
                    ChoiceTrack.Make(Enum.GetValues<Strictness>(), model.Strictness, s => model.Strictness = s, Format.Strictness, compact: true),
                    Format.StrictnessDetail(model.Strictness)), compact: true);
            case Row.Teaching:
                return new ChoiceRow("Teaching", Beside(
                    ChoiceTrack.Make(Enum.GetValues<TeachingStyle>(), model.Teaching, t => model.Teaching = t, Format.Teaching, compact: true),
                    Format.TeachingDetail(model.Teaching, model.InterviewerName)), compact: true);
            case Row.Talk:
                // One track for every interview: aloud (voice), typed with a spoken interviewer, or typed.
                var needsDownload = ModesNeedingDownload;
                var available = model.AvailableModes;
                // A Codebase Interview is aloud or typed, and aloud you can still type there.
                var inCodebase = model.Codebase is not null;
                var offered = inCodebase ? new List<IOMode> { IOMode.Voice, IOMode.Text } : model.OfferedModes;
                var talk = ChoiceTrack.Make(offered, inCodebase ? model.CodebaseMode : model.Mode, m => model.Mode = m, Format.Mode, isEnabled: available.Contains,
                    help: m => !available.Contains(m) ? "The demo has no audio: text only."
                        : needsDownload.Contains(m) ? "Its speech models aren't on this PC yet. They download once, under Before you start." : null,
                    compact: true);
                return new ChoiceRow("Talk", Beside(talk, inCodebase ? (model.CodebaseMode == IOMode.Text ? "Type both ways" : "Talk both ways; you can still type")
                    : Format.ModeDetail(model.Mode, model.InterviewerName)), compact: true);
            case Row.Voice:
                // Before you start already offers these files, once.
                return new ChoiceRow("Voice", new VoicePicker(model.Voice, v => model.Voice = v, app, model.InterviewerName,
                    offersDownload: readiness.ItemWith("voiceDownload") is null) { HorizontalAlignment = HorizontalAlignment.Stretch }, compact: true);
            default:
                return new ChoiceRow("Audio", new AudioCheck(model) { HorizontalAlignment = HorizontalAlignment.Stretch }, compact: true);
        }
    }

    /// A track with its one or two lines of detail beside it, which take the room the track leaves.
    private static FrameworkElement Beside(FrameworkElement track, string detail)
    {
        var words = Ui.Text(detail, 11.5, Palette.Label3);
        words.TextWrapping = TextWrapping.Wrap;
        words.MaxLines = 2;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 14, HorizontalAlignment = HorizontalAlignment.Stretch };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.Children.Add(track);
        Grid.SetColumn(words, 1);
        row.Children.Add(words);
        return row;
    }

    /// The voice modes that can't run yet because their speech models aren't on this PC. None in the demo (text only), and none known while
    /// nothing has made the speech stack: a typed session never makes it just to hint at a download.
    private HashSet<IOMode> ModesNeedingDownload
    {
        get
        {
            if (app.Options.Demo || model.Kind == SessionKind.Practice) return [];
            return [.. new[] { IOMode.Voice, IOMode.TextInVoiceOut }.Where(mode => (app.MissingVoiceModelsIfKnown(mode, model.Voice) ?? []).Count > 0)];
        }
    }

    // Footer

    /// What Start waits for, or the plan's line, on the left; Cancel and Start on the right, as a Windows dialog has them.
    private FrameworkElement Footer(SessionReadiness readiness, bool canStart)
    {
        var row = new Grid { Padding = new Thickness(22, 14, 22, 14), ColumnSpacing = 10, Background = Palette.Faded(Palette.Sunken, 0.5) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var left = Ui.Row(8);
        left.VerticalAlignment = VerticalAlignment.Center;
        if (Footnote(canStart, readiness) is { } line)
        {
            var words = Ui.Text(line, 12, Palette.Label3);
            words.TextWrapping = TextWrapping.Wrap;
            words.MaxLines = 2;
            // A row doesn't bound its children's width: this keeps the line to two lines beside the link.
            words.MaxWidth = 380;
            words.VerticalAlignment = VerticalAlignment.Center;
            left.Children.Add(words);
        }
        if (canStart && model.Codebase is null && PlanSwitch() is { } planSwitch) left.Children.Add(planSwitch);
        row.Children.Add(left);
        var cancel = new OpenGrindButton(OpenGrindButton.Words("Cancel", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium);
        cancel.Click += (_, _) => app.CloseStartSheet();
        Sheet.Enable(cancel, model.Codebase?.IsStarting != true);
        Grid.SetColumn(cancel, 1);
        row.Children.Add(cancel);
        var startWords = OpenGrindButton.Words(StartTitle, canStart ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium);
        var label = Ui.Row(8);
        if (model.IsBusy) label.Children.Add(new Microsoft.UI.Xaml.Controls.ProgressRing { Width = 14, Height = 14, IsActive = true, Foreground = Palette.OnAccent });
        label.Children.Add(startWords);
        if (canStart && !model.IsBusy) label.Children.Add(new KeyHint(KeyHint.Windows("↩"), KeyHint.StyleKind.OnAccent));
        var start = new OpenGrindButton(label, canStart ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium);
        // The same button whatever it says.
        start.Tag = new SheetPart("Start");
        // A disabled button's shortcut doesn't fire, so Enter waits too.
        Sheet.Enable(start, canStart && !model.IsBusy);
        start.Click += (_, _) => Confirm();
        Grid.SetColumn(start, 2);
        row.Children.Add(start);
        return row;
    }

    private string? Footnote(bool canStart, SessionReadiness readiness)
    {
        if (!canStart)
        {
            // The plan's own row in the box above says it all, with its buttons.
            if (readiness.Items.All(item => item.Fix.IsPlanChoice)) return null;
            return SetupModel.WaitingLine(readiness, downloading: app.SpeechDownloadsIfMade?.IsDownloadingVoice == true);
        }
        if (model.Codebase is { } codebase) return model.Kind == SessionKind.Practice && codebase.Format.WithAI ? app.CodebasePlanNote() : null;
        return app.PlanStartNote(model.Kind) ?? app.OwnKeyStartNote(model.Kind);
    }

    /// Beside the AI line: "Use my own key" on the plan, "Use my plan" on a key while a plan with use is there.
    private TextLink? PlanSwitch()
    {
        if (app.PlanStartNote(model.Kind) is not null) return new TextLink("Use my own key", app.UseOwnKey);
        if (app.OwnKeyStartNote(model.Kind) is not null) return new TextLink("Use my plan", () => app.ChoosePlan(true));
        return null;
    }

    private string StartTitle
    {
        get
        {
            if (Failure is not null) return "Try again";
            if (model.Run is not null) return "Start";
            if (model.Kind == SessionKind.Practice && model.Codebase?.Kept is not null) return "Start fresh";
            if (model.Kind == SessionKind.Practice && model.IsBuild && app.BuildDrafts.Exists(model.Entry.Id, model.BuildFormat, model.Language)) return "Continue";
            return StartArea.StartTitle(model.Kind);
        }
    }

    /// A Codebase question's Practice says whether an assistant is in the room.
    public static string? SessionDetail(SessionKind kind, SetupModel model)
    {
        if (kind != SessionKind.Practice || model.Codebase is not { } codebase) return null;
        return codebase.Format.WithAI ? "You, the tests and an AI assistant" : "Just you and the tests, no AI";
    }

    /// A question's formats as tiles in one row: the name with the With AI sparkles, one line on what it is, and
    /// "Practice only" on a round alone where the question has an Interview at all. In an Interview those are off.
    private FrameworkElement FormatTiles()
    {
        var row = new Grid { ColumnSpacing = 8 };
        var count = model.Codebase?.Entry.CodebaseFormats.Count ?? model.Entry.Formats.Count;
        for (var i = 0; i < count; i++)
        {
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            FrameworkElement tile;
            if (model.Codebase is { } codebase)
            {
                var format = codebase.Entry.CodebaseFormats[i];
                tile = FormatTile(format.Title, About(format, [.. codebase.Phases.Where(p => format.Runs(p)).Select(p => p.Kind)]), format.WithAI, model.Entry.Supports(SessionKind.Interview) && SetupModel.IsPracticeOnly(format),
                    codebase.Format == format, !(model.Kind == SessionKind.Interview && SetupModel.IsPracticeOnly(format)), () => model.Choose(format));
            }
            else
            {
                var format = model.Entry.Formats[i];
                tile = FormatTile(format.Title, About(format), false, model.Entry.Supports(SessionKind.Interview) && SetupModel.IsPracticeOnly(format),
                    model.BuildFormat == format, !(model.Kind == SessionKind.Interview && SetupModel.IsPracticeOnly(format)), () => model.Choose(format));
            }
            Grid.SetColumn(tile, i);
            row.Children.Add(tile);
        }
        return row;
    }

    private static FrameworkElement FormatTile(string title, string detail, bool withAI, bool practiceOnly, bool selected, bool enabled, Action choose)
    {
        var name = Ui.Text(title, 12.5, Palette.Label, FontWeights.SemiBold);
        name.MaxLines = 1;
        var head = Ui.Row(5);
        if (withAI)
        {
            var sparkles = Ui.Image("sparkles", 10.5, Palette.Violet);
            sparkles.FontWeight = FontWeights.SemiBold;
            sparkles.VerticalAlignment = VerticalAlignment.Center;
            head.Children.Add(sparkles);
        }
        head.Children.Add(name);
        var about = Ui.Text(detail, 11.5, Palette.Label3);
        about.TextWrapping = TextWrapping.Wrap;
        about.MaxLines = 3;
        var content = Ui.Column(3, head, about);
        if (practiceOnly)
        {
            var only = Ui.Text("Practice only", 10.5, Palette.Label3, FontWeights.Medium);
            only.Margin = new Thickness(0, 4, 0, 0);
            content.Children.Add(only);
        }
        var tile = ChoiceTile.Make(content, selected, enabled ? null : "A round alone, so it has no interview.", choose, title, new Thickness(12, 10, 12, 10));
        if (enabled) tile.Help(detail);
        return tile;
    }

    /// One line on what a format is: the phases it runs, once the question is read (an app task may have no scale phase, or no
    /// build), and what its assistant may do. The assistant looks things up in the files; it doesn't read them all.
    public static string About(CodebaseFormat format, List<CodebasePhaseKind>? phases = null) => format switch
    {
        CodebaseFormat.InheritedProject => $"{Steps(phases ?? [], "Fix, build, then scale")}, with an assistant that looks things up in the files.",
        CodebaseFormat.CodeReading => $"{Steps(phases ?? [], "Explain the code, fix it, then make it faster")}.",
        CodebaseFormat.Assessment => $"{Steps(phases ?? [], "Fix and build")}, then Submit. Hints and explanations only, no fixes.",
        _ => "The same project with no assistant.",
    };

    /// "Fix, build, then scale" from the phases' kinds, in order; `fallback` before the question is read.
    public static string Steps(List<CodebasePhaseKind> phases, string fallback)
    {
        var words = new List<string>();
        foreach (var kind in phases)
        {
            var word = kind switch
            {
                CodebasePhaseKind.Fix => "fix",
                CodebasePhaseKind.Build => "build",
                CodebasePhaseKind.Scale => "scale",
                CodebasePhaseKind.SpeedUp => "make it faster",
                _ => "explain the code",
            };
            if (!words.Contains(word)) words.Add(word);
        }
        if (words.Count == 0) return fallback;
        var line = words is ["fix"] ? "fix the bugs" : words.Count == 1 ? words[0]
            : words.Count == 2 && phases[^1] is not (CodebasePhaseKind.Scale or CodebasePhaseKind.SpeedUp) ? $"{words[0]} and {words[1]}"
            : string.Join(", ", words[..^1]) + ", then " + words[^1];
        return char.ToUpperInvariant(line[0]) + line[1..];
    }

    public static string About(BuildFormat format) => format switch
    {
        BuildFormat.Implementation => "Working code, with requirements released stage by stage.",
        BuildFormat.MachineCoding => "A written spec alone, then a live change.",
        _ => "Talk and sketch from a vague prompt. Tests don't decide.",
    };
}
