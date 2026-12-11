using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The room while the interview runs; the report once it has finished.
public sealed class InterviewScreen : UserControl
{
    private readonly InterviewModel model;
    private readonly AppModel app;
    private bool? showsReport;
    private bool observing;

    public InterviewScreen(InterviewModel model, AppModel app)
    {
        this.model = model;
        this.app = app;
        Focusable = false;
        Draw();
        this.TalkKey(model);
        AttachedToVisualTree += (_, _) =>
        {
            Observe(true);
            Draw();
        };
        DetachedFromVisualTree += (_, _) => Observe(false);
    }

    private void Observe(bool on)
    {
        if (on == observing) return;
        observing = on;
        if (on)
        {
            model.PropertyChanged += Changed;
            app.PropertyChanged += AppChanged;
            Palette.Changed += AppearanceChanged;
        }
        else
        {
            model.PropertyChanged -= Changed;
            app.PropertyChanged -= AppChanged;
            Palette.Changed -= AppearanceChanged;
        }
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(InterviewModel.State) or nameof(InterviewModel.IsLeaving)) Draw();
    }

    private void Draw()
    {
        var report = model.Result is not null && !model.IsLeaving;
        if (report == showsReport) return;
        showsReport = report;
        if (report)
        {
            var finished = new FinishedInterviewView(model, app);
            Content = finished;
            RoomFade.In(finished, 300);
        }
        else
        {
            Content = new InterviewRoomView(model, app);
        }
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.Settings)) model.Editor.Apply(app.Settings.Editor, Palette.IsDark);
    }

    private void AppearanceChanged()
    {
        model.Editor.Apply(app.Settings.Editor, Palette.IsDark);
        model.Board.Apply(Palette.IsDark);
    }
}

/// The interview room: a top bar with the phases, then three panels on the window's base — the statement, the editor/board (the widest)
/// and the interviewer. Side panels collapse and dividers drag; choices are remembered.
public sealed class InterviewRoomView : UserControl
{
    private readonly InterviewModel model;
    private readonly AppModel app;
    private readonly ContentControl topRow = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl toggle = new() { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(12, 12, 0, 0) };
    private readonly ContentControl finishing = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly RoomEndConfirmationLayer confirmation;
    private readonly RoomColumns columns;
    private readonly EditorArea? editorArea;
    private readonly DesignBoardArea? designArea;
    private RoomTopBar? topBar;
    private bool showInterviewer;
    private bool showStatement;
    private bool? finishingShown;
    private bool observing;
    private TopLevel? keyHost;
    private readonly Dictionary<(Key, KeyModifiers), Action> pageKeys = [];

    public InterviewRoomView(InterviewModel model, AppModel app)
    {
        this.model = model;
        this.app = app;
        Shown = new WeakReference<InterviewRoomView>(this);
        showStatement = app.Defaults.Get(RoomDefaults.ShowStatementKey) != "false";
        showInterviewer = app.Defaults.Get(RoomDefaults.ShowInterviewerKey) != "false";
        var middle = new Grid();
        if (model.Talk is { } talk) middle.Children.Add(new TalkHelpArea(talk, model));
        else if (model.IsDesign) middle.Children.Add(designArea = new DesignBoardArea(model, showInterviewer, SetShowInterviewer));
        else middle.Children.Add(editorArea = new EditorArea(model, app, showInterviewer, SetShowInterviewer));
        middle.Children.Add(new AnalysisFailureLayer(model, app));
        var statementHost = new ContentControl { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
        columns = new RoomColumns(app, Panel(statementHost), Panel(middle), StatementShown,
            statementWidthKey: model.IsDesign ? RoomDefaults.DesignStatementWidthKey : RoomDefaults.StatementWidthKey,
            statementDefault: model.IsDesign ? RoomColumnLayout.DesignStatementDefault : RoomColumnLayout.StatementDefault,
            side: isStrip => isStrip ? new SamStrip(model) : new SamPane(model),
            showSide: showInterviewer,
            sideName: model.Setup.InterviewerName,
            sideWidthKey: RoomDefaults.InterviewerWidthKey,
            sideCanBeStrip: true)
        {
            Margin = new Thickness(Metrics.Gutter, 0, Metrics.Gutter, Metrics.Gutter),
        };
        var root = new Grid { Background = Palette.Base };
        root.RowDefinitions.Add(new RowDefinition(Metrics.ToolbarHeight, GridUnitType.Pixel));
        root.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        root.Children.Add(topRow);
        Grid.SetRow(columns, 1);
        root.Children.Add(columns);
        root.Children.Add(toggle);
        var failure = new RoomFailureLayer(model, app);
        Grid.SetRowSpan(failure, 2);
        root.Children.Add(failure);
        Grid.SetRowSpan(finishing, 2);
        root.Children.Add(finishing);
        confirmation = new RoomEndConfirmationLayer(model);
        Grid.SetRowSpan(confirmation, 2);
        root.Children.Add(confirmation);
        Content = root;
        Focusable = true;
        var flagging = root.RoomFlagging(app, () => model.FlagSubject, open => model.RoomCoverChanged(RoomCover.Flag, open));
        if (model.IsDesign || model.Setup.Problem.IsTalk || model.Talk is not null) StatementView.SetReading(statementHost, true);
        statementHost.Content = new StatementPane(model.HelpHandover?.Statement ?? model, app, columns.Layout, flagging);
        DrawTopRow();
        DrawToggle();
        DrawFinishing();
        SetupKeys();
        AttachedToVisualTree += (_, _) =>
        {
            Observe(true);
            DrawFinishing();
        };
        DetachedFromVisualTree += (_, _) => Observe(false);
    }

    private void Observe(bool on)
    {
        if (on == observing) return;
        observing = on;
        if (on)
        {
            model.PropertyChanged += Changed;
            app.PropertyChanged += AppChanged;
            model.Editor.RoomKey += PageKey;
            keyHost = TopLevel.GetTopLevel(this);
            keyHost?.AddHandler(InputElement.KeyDownEvent, OnRoomKeyDown, RoutingStrategies.Tunnel);
        }
        else
        {
            model.PropertyChanged -= Changed;
            app.PropertyChanged -= AppChanged;
            model.Editor.RoomKey -= PageKey;
            keyHost?.RemoveHandler(InputElement.KeyDownEvent, OnRoomKeyDown);
            keyHost = null;
        }
    }

    private static Border Panel(Control content)
    {
        var panel = PanelLook.Panel(content);
        panel.Padding = new Thickness(1);
        return panel;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(InterviewModel.State) or nameof(InterviewModel.IsLeaving)) DrawFinishing();
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(AppModel.RoomLeave):
                DrawTopRow();
                if (app.RoomLeave is { } words) _ = AskToLeave(words);
                break;
            case nameof(AppModel.PracticeOpening):
            case nameof(AppModel.HelpStart):
                DrawTopRow();
                break;
        }
    }

    private async Task AskToLeave(RoomLeaveWords words)
    {
        if (app.SheetHost is not { } host)
        {
            app.CancelRoomLeave();
            return;
        }
        try
        {
            var confirmed = await AccountSheets.ConfirmDialog(host, words.Title, words.Message, words.Leave, words.Stay, primaryIsDefault: false);
            if (confirmed) app.ConfirmRoomLeave(); else app.CancelRoomLeave();
        }
        catch (Exception ex)
        {
            Log.Error($"Leave confirmation failed: {ex.Message}");
            app.CancelRoomLeave();
        }
    }

    private void DrawTopRow()
    {
        topBar = new RoomTopBar(model, app, SideToggle());
        topRow.Content = topBar;
    }

    private IconButton SideToggle()
    {
        var name = model.Setup.InterviewerName;
        var button = new IconButton("sidebar.right", showInterviewer ? $"Hide {name}" : $"Show {name}", () => SetShowInterviewer(!showInterviewer),
            help: showInterviewer ? $"Hide {name} and give the editor the width (Ctrl+Alt+I)" : $"Show {name} (Ctrl+Alt+I)");
        TopRow.Register(button);
        return button;
    }

    private bool StatementShown => showStatement && !model.IsCardHelp;

    private void DrawToggle() => toggle.Content = model.IsCardHelp ? null : new RoomProblemToggle(showStatement, ToggleStatement);

    public static WeakReference<InterviewRoomView>? Shown { get; set; }

    public void SetSidePanels(bool shown)
    {
        if (shown != showStatement) ToggleStatement();
        SetShowInterviewer(shown);
    }

    private void ToggleStatement()
    {
        showStatement = !showStatement;
        Remember(RoomDefaults.ShowStatementKey, showStatement);
        columns.ShowStatement = StatementShown;
        DrawToggle();
    }

    private void SetShowInterviewer(bool show)
    {
        if (show == showInterviewer) return;
        showInterviewer = show;
        Remember(RoomDefaults.ShowInterviewerKey, show);
        columns.ShowSide = show;
        if (editorArea is not null) editorArea.ShowInterviewer = show;
        if (designArea is not null) designArea.ShowInterviewer = show;
        topBar?.SetSideToggle(SideToggle());
    }

    private void Remember(string key, bool value)
    {
        app.Defaults.Set(key, value ? "true" : "false");
        if (!app.Options.IsTour) app.Defaults.Save();
    }

    private void DrawFinishing()
    {
        var shows = model.IsFinishing && !model.IsLeaving;
        if (shows == finishingShown) return;
        finishingShown = shows;
        if (!shows)
        {
            finishing.Content = null;
            return;
        }
        var overlay = new FinishingOverlay(model.Setup.InterviewerName, model.WritesReportAtEnd, model.ReportEstimate, model.IsLearn);
        finishing.Content = overlay;
        RoomFade.In(overlay, 300);
    }

    private void SetupKeys()
    {
        void Register(Key key, KeyModifiers modifiers, Action action)
        {
            pageKeys[(key, modifiers)] = () => { if (!app.IsSheetUp && !model.IsRoomCovered) action(); };
        }
        var ctrl = KeyModifiers.Control;
        Register(Key.Enter, ctrl, () => { if (!model.IsDesign && model.Talk is null && model.SolutionShown is null) model.RunCode(); });
        Register(Key.M, ctrl, model.ToggleMute);
        Register(Key.C, ctrl | KeyModifiers.Shift, () => model.ShowCaptions = !model.ShowCaptions);
        Register(Key.D, ctrl | KeyModifiers.Shift, () => model.ShowDebugDrawer = !model.ShowDebugDrawer);
        Register(Key.J, ctrl, () => { if (!model.IsDesign) ResultsPanel.ToggleCollapsed(app.Defaults); });
        Register(Key.D1, ctrl, () => model.ShowPane(PanelPane.Code));
        Register(Key.D2, ctrl, () => model.ShowPane(PanelPane.Board));
        Register(Key.OemPeriod, ctrl, () =>
        {
            if (model.HelpActions is { } help) help.Finish();
            else if (model.IsLive) model.IsConfirmingEnd = true;
        });
        Register(Key.S, ctrl | KeyModifiers.Shift, ToggleStatement);
        Register(Key.I, ctrl | KeyModifiers.Alt, () => SetShowInterviewer(!showInterviewer));
        Register(Key.OemPeriod, ctrl | KeyModifiers.Alt, model.SpeedUp);
        Register(Key.OemComma, ctrl | KeyModifiers.Alt, model.SlowDown);
        Register(Key.T, ctrl, () => this.GetVisualDescendants().OfType<SamPane>().FirstOrDefault()?.ToggleTranscript());
        Register(Key.OemOpenBrackets, ctrl, app.BackFromRoom);
    }

    private void OnRoomKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Handled || app.IsSheetUp) return;
        var mods = e.KeyModifiers & (KeyModifiers.Control | KeyModifiers.Shift | KeyModifiers.Alt | KeyModifiers.Meta);
        if (e.Key == Key.Escape && mods == KeyModifiers.None && model.IsConfirmingEnd)
        {
            model.IsConfirmingEnd = false;
            e.Handled = true;
            return;
        }
        if (model.IsRoomCovered) return;
        if (!pageKeys.TryGetValue((e.Key, mods), out var action)) return;
        action();
        e.Handled = true;
    }

    private void PageKey(Key key, KeyModifiers modifiers)
    {
        if (app.IsSheetUp || model.IsRoomCovered) return;
        var mods = modifiers & (KeyModifiers.Control | KeyModifiers.Shift | KeyModifiers.Alt | KeyModifiers.Meta);
        if (pageKeys.TryGetValue((key, mods), out var action)) action();
    }
}

/// The room's top row, on the base beside the caption buttons: Back, the phases in the middle, and End.
public sealed class RoomTopBar : UserControl
{
    private readonly InterviewModel model;
    private readonly PhaseCapsule? capsule;
    private readonly StackPanel trailing;

    public RoomTopBar(InterviewModel model, AppModel app, Control sideToggle)
    {
        this.model = model;
        Control? centre = model.Talk is { } talk ? new TalkHelpCapsule(talk) : null;
        if (model.Talk is null)
        {
            centre = capsule = new PhaseCapsule(model.Snapshot.Phase, model.PhaseProgress, model.IsLearn, model.Format, model.DesignRound, model.Lesson)
            {
                IsHitTestVisible = false,
            };
        }
        trailing = Ui.Row(8, new RoomEndButton(model), sideToggle);
        Content = new RoomTopRow(new RoomBackLink(app), centre, trailing, leadingToggle: !model.IsCardHelp);
        Focusable = false;
        if (capsule is null) return;
        AttachedToVisualTree += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            model.PropertyChanged += Changed;
            capsule.Update(model.Snapshot.Phase, model.PhaseProgress, model.Lesson);
        };
        DetachedFromVisualTree += (_, _) => model.PropertyChanged -= Changed;
    }

    public void SetSideToggle(Control toggle)
    {
        trailing.Children.RemoveAt(1);
        trailing.Children.Add(toggle);
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(InterviewModel.Snapshot)) capsule?.Update(model.Snapshot.Phase, model.PhaseProgress, model.Lesson);
    }
}

/// An interview's Finish: End interview (End session in Learn), behind confirmation.
public sealed class RoomEndButton : UserControl
{
    private readonly InterviewModel model;
    private string? drawnFor;

    public RoomEndButton(InterviewModel model)
    {
        this.model = model;
        Focusable = false;
        Draw();
        AttachedToVisualTree += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            model.PropertyChanged += Changed;
            Draw();
        };
        DetachedFromVisualTree += (_, _) => model.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(InterviewModel.State) or nameof(InterviewModel.Snapshot)) Draw();
    }

    private void Draw()
    {
        var critical = model.ClockTone == ClockTone.Critical;
        var key = $"{model.IsHelp}|{critical}|{model.IsLive}|{model.HelpFinishLabel}";
        if (key == drawnFor) return;
        drawnFor = key;
        var button = model.IsHelp ? HelpFinish() : End(critical);
        TopRow.Register(button);
        Content = button;
    }

    private OpenGrindButton HelpFinish()
    {
        var flag = Ui.Image("flag.checkered", 11.5, Palette.OnAccent);
        var label = Ui.Row(7, flag, OpenGrindButton.Words(model.HelpFinishLabel, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium),
            new KeyHint("Ctrl+.", KeyHint.StyleKind.OnAccent));
        var button = new OpenGrindButton(label, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium);
        button.Click += (_, _) => model.End();
        button.Help(model.HelpFinishTip);
        return button;
    }

    private OpenGrindButton End(bool critical)
    {
        var kind = critical ? OpenGrindButton.Kind.Secondary : OpenGrindButton.Kind.Danger;
        var glyph = Ui.Image("phone.down.fill", 11, critical ? Palette.Label : Palette.End);
        var label = Ui.Row(7, glyph, OpenGrindButton.Words(model.IsLearn ? "End session" : "End interview", kind, OpenGrindButton.Size.Medium),
            new KeyHint("Ctrl+.", KeyHint.StyleKind.Plain, critical ? Palette.Label3 : Palette.Faded(Palette.End, 0.75)));
        var button = new OpenGrindButton(label, kind, OpenGrindButton.Size.Medium) { IsEnabled = model.IsLive };
        button.Click += (_, _) => model.IsConfirmingEnd = true;
        button.Help(model.IsLearn ? "End the session (Ctrl+.)" : "End the interview (Ctrl+.)");
        return button;
    }
}

/// The End confirmation popover drawn in the window under the End button.
public sealed class RoomEndConfirmationLayer : Grid
{
    private readonly InterviewModel model;

    public RoomEndConfirmationLayer(InterviewModel model)
    {
        this.model = model;
        Draw();
        AttachedToVisualTree += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            model.PropertyChanged += Changed;
            Draw();
        };
        DetachedFromVisualTree += (_, _) => model.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(InterviewModel.IsConfirmingEnd)) Draw();
    }

    private void Draw()
    {
        Children.Clear();
        if (!model.IsConfirmingEnd) return;
        var outside = new Rectangle { Fill = Brushes.Transparent };
        outside.PointerPressed += (_, _) => model.IsConfirmingEnd = false;
        Children.Add(outside);
        var card = new EndConfirmation(InterviewModel.EndWarning(model.ReportPolicy, model.Setup.InterviewerName, model.IsLearn), model.IsLearn, model.End,
            () => model.IsConfirmingEnd = false);
        var panel = PanelLook.Panel(card, 14);
        panel.BoxShadow = new BoxShadows(new BoxShadow { Blur = 28, OffsetY = 8, Color = Palette.DropShadow.Color });
        panel.HorizontalAlignment = HorizontalAlignment.Right;
        panel.VerticalAlignment = VerticalAlignment.Top;
        panel.Margin = new Thickness(0, Metrics.ToolbarHeight + 2, RoomTopRow.CaptionReserve + 36, 0);
        Children.Add(panel);
        RoomFade.In(panel, 150, rise: -4);
    }
}

/// Intro -> Wrap-up in a sunken track: done phases with a green dot, the current one on the accent gradient with its minutes, upcoming ones quiet.
public sealed class PhaseCapsule : UserControl
{
    public static readonly List<Phase> Phases = [Phase.Intro, Phase.Clarify, Phase.Approach, Phase.Coding, Phase.Testing, Phase.FollowUps, Phase.WrapUp];

    private readonly bool learn;
    private readonly SessionFormat format;
    private readonly DesignRound round;
    private LessonProgress? lesson;
    private readonly Grid track = new();
    private readonly Border pill;
    private StackPanel? labels;
    private Phase current;
    private (int Spent, int Planned)? progress;
    private double room = double.PositiveInfinity;
    private (double X, double Width)? pillAt;

    public PhaseCapsule(Phase current, (int Spent, int Planned)? progress, bool learn = false, SessionFormat format = SessionFormat.Coding, DesignRound round = DesignRound.Hld,
        LessonProgress? lesson = null)
    {
        this.lesson = lesson;
        this.current = current;
        this.progress = progress;
        this.learn = learn;
        this.format = format;
        this.round = round;
        var shine = new Border
        {
            CornerRadius = new CornerRadius(6),
            BorderThickness = new Thickness(1),
            Margin = new Thickness(0.5),
            BorderBrush = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.5, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Palette.Rgba(255, 255, 255, 0.25), 0),
                    new GradientStop(Palette.Rgba(255, 255, 255, 0), 1),
                },
            },
        };
        pill = new Border
        {
            Height = 24,
            CornerRadius = new CornerRadius(6),
            Background = Palette.AccentGradient,
            BoxShadow = new BoxShadows(new BoxShadow { Blur = 12, OffsetY = 2, Color = Palette.AccentRing.Color }),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
            IsHitTestVisible = false,
            Child = shine,
        };
        track.Children.Add(pill);
        Content = new Border
        {
            Padding = new Thickness(3),
            CornerRadius = new CornerRadius(9),
            Background = Palette.Sunken,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = track,
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        Focusable = false;
        Draw();
        track.LayoutUpdated += (_, _) => PlacePill();
    }

    public double Room
    {
        get => room;
        set
        {
            if (Math.Abs(room - value) < 0.5) return;
            room = value;
            Draw();
        }
    }

    public void Update(Phase current, (int Spent, int Planned)? progress, LessonProgress? lesson = null)
    {
        if (current == this.current && progress == this.progress && SameStep(lesson, this.lesson)) return;
        this.current = current;
        this.progress = progress;
        this.lesson = lesson;
        Draw();
    }

    private static bool SameStep(LessonProgress? a, LessonProgress? b) =>
        a is null || b is null ? a is null && b is null : a.Current == b.Current && a.Titles.Count == b.Titles.Count;

    private StackPanel LessonLabels(LessonProgress walk)
    {
        var title = walk.Current is { } at && at < walk.Titles.Count ? walk.Titles[at] : null;
        var heading = Ui.Text(LessonStepList.Heading(walk), 12, Palette.OnAccent, FontWeight.SemiBold);
        heading.VerticalAlignment = VerticalAlignment.Center;
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        row.Children.Add(new Border
        {
            Height = 24,
            Padding = new Thickness(10, 0, 10, 0),
            CornerRadius = new CornerRadius(6),
            Background = Palette.AccentGradient,
            Child = heading,
        });
        if (title is not null)
        {
            var question = Ui.Text(title, 12, Palette.Label2, FontWeight.Medium);
            question.MaxLines = 1;
            question.TextTrimming = TextTrimming.CharacterEllipsis;
            question.MaxWidth = 340;
            question.VerticalAlignment = VerticalAlignment.Center;
            question.Margin = new Thickness(0, 0, 7, 0);
            row.Children.Add(question);
        }
        return row;
    }

    private List<string> Steps
    {
        get
        {
            if (format == SessionFormat.SystemDesign) return [.. Enum.GetValues<DesignStage>().Select(s => s.Title(round))];
            if (format == SessionFormat.Build) return [.. Phases.Select(p => p.Name(SessionFormat.Build))];
            return learn ? [.. Enum.GetValues<LearnStage>().Select(s => s.Title)] : [.. Phases.Select(Name)];
        }
    }

    private int CurrentIndex
    {
        get
        {
            if (format == SessionFormat.SystemDesign) return (int)DesignStage.Of(current);
            var index = Phases.IndexOf(current);
            var plain = index >= 0 ? index : current < Phase.Intro ? -1 : Phases.Count;
            if (format == SessionFormat.Build) return plain;
            return learn ? LearnStage.Of(current).Index : plain;
        }
    }

    private void Draw()
    {
        StackPanel? chosen = null;
        if (lesson is { } walk)
        {
            if (labels is not null) track.Children.Remove(labels);
            labels = LessonLabels(walk);
            track.Children.Add(labels);
            pill.IsVisible = false;
            pillAt = null;
            var step = walk.Current is { } at && at < walk.Titles.Count ? $": {walk.Titles[at]}" : "";
            AutomationProperties.SetName(this, LessonStepList.Heading(walk) + step);
            return;
        }
        foreach (var (inset, minutes) in new[] { (10.0, true), (6.0, true), (6.0, false) })
        {
            chosen = Labels(inset, minutes);
            chosen.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            if (chosen.DesiredSize.Width + 8 <= room) break;
        }
        if (labels is not null) track.Children.Remove(labels);
        labels = chosen;
        if (labels is not null) track.Children.Add(labels);
        pillAt = null;
        AutomationProperties.SetName(this, learn ? $"Stage: {LearnStage.Of(current).Title}" : $"Phase: {current.DisplayName}");
    }

    private StackPanel Labels(double inset, bool minutes)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 1 };
        var index = CurrentIndex;
        var steps = Steps;
        for (var i = 0; i < steps.Count; i++) row.Children.Add(Label(steps[i], i, index, inset, minutes));
        return row;
    }

    private Control Label(string name, int index, int currentIndex, double inset, bool minutes)
    {
        StackPanel content;
        if (index == currentIndex)
        {
            content = Ui.Row(6, Ui.Text(name, 12, Palette.OnAccent, FontWeight.SemiBold));
            if (progress is { } p && !learn && minutes)
            {
                var time = Ui.Text($"{p.Spent} of {p.Planned} min", 10.5, Palette.OnAccent, FontWeight.Medium, mono: true);
                time.Opacity = 0.85;
                content.Children.Add(time);
            }
        }
        else if (index < currentIndex)
        {
            content = Ui.Row(inset == 10 ? 6 : 4, new Ellipse { Width = 5, Height = 5, Fill = Palette.Positive, VerticalAlignment = VerticalAlignment.Center },
                Ui.Text(name, 12, Palette.Label2, FontWeight.Medium));
        }
        else
        {
            content = Ui.Row(0, Ui.Text(name, 12, Palette.Label3, FontWeight.Medium));
        }
        foreach (var child in content.Children) child.VerticalAlignment = VerticalAlignment.Center;
        return new Border { Height = 24, Padding = new Thickness(inset, 0, inset, 0), Child = content };
    }

    private void PlacePill()
    {
        if (labels is null || lesson is not null) return;
        var index = CurrentIndex;
        if (index < 0 || index >= labels.Children.Count)
        {
            pill.IsVisible = false;
            pillAt = null;
            return;
        }
        if (labels.Children[index] is not Control label || label.Bounds.Width <= 0) return;
        var x = label.Bounds.X;
        if (pillAt is { } at && Math.Abs(at.X - x) < 0.5 && Math.Abs(at.Width - label.Bounds.Width) < 0.5) return;
        pillAt = (x, label.Bounds.Width);
        pill.IsVisible = true;
        pill.Width = label.Bounds.Width;
        pill.Margin = new Thickness(x, 0, 0, 0);
    }

    private new static string Name(Phase phase) => phase == Phase.Clarify ? "Clarify" : phase.DisplayName;
}

/// The room's middle panel in a system design session: the board and the dock, and nothing about code.
public sealed class DesignBoardArea : UserControl
{
    private readonly InterviewModel model;
    private readonly Action<bool> setShowInterviewer;
    private readonly ContentControl accessory = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly ContentControl problem = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly ContentControl drawer = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private bool showInterviewer;

    private void DrawProblem()
    {
        if (model.Board.LoadProblem is not { } text)
        {
            problem.Content = null;
            return;
        }
        var words = Ui.Text(text, 12, Palette.Negative);
        words.VerticalAlignment = VerticalAlignment.Center;
        problem.Content = Ui.Row(6, Ui.Image("exclamationmark.triangle.fill", 12, Palette.Negative), words);
    }

    public DesignBoardArea(InterviewModel model, bool showInterviewer, Action<bool> setShowInterviewer)
    {
        this.model = model;
        this.showInterviewer = showInterviewer;
        this.setShowInterviewer = setShowInterviewer;
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        var body = new Grid();
        body.Children.Add(new EditorWebView(model.Editor) { Width = 1, Height = 1, Opacity = 0, IsHitTestVisible = false, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top });
        body.Children.Add(new BoardWebView(model.Board, showsProblem: false));
        model.Board.EnsureStarted();
        var corner = Ui.Row(8, problem, accessory);
        corner.HorizontalAlignment = HorizontalAlignment.Right;
        corner.VerticalAlignment = VerticalAlignment.Top;
        corner.Margin = new Thickness(12);
        body.Children.Add(corner);
        body.Children.Add(new ControlDock(model) { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, 16) });
        grid.Children.Add(body);
        Grid.SetRow(drawer, 1);
        grid.Children.Add(drawer);
        Content = grid;
        Focusable = false;
        model.Panel.SetBoardVisible(true);
        DrawProblem();
        DrawAccessory();
        DrawDrawer();
        AttachedToVisualTree += (_, _) =>
        {
            model.Board.ReadyChanged -= DrawProblem;
            model.Board.ReadyChanged += DrawProblem;
            model.PropertyChanged -= Changed;
            model.PropertyChanged += Changed;
            DrawProblem();
            DrawDrawer();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            model.Board.ReadyChanged -= DrawProblem;
            model.PropertyChanged -= Changed;
        };
    }

    public bool ShowInterviewer
    {
        get => showInterviewer;
        set
        {
            showInterviewer = value;
            DrawAccessory();
        }
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(InterviewModel.ShowDebugDrawer)) DrawDrawer();
    }

    private void DrawAccessory()
    {
        if (showInterviewer)
        {
            accessory.Content = null;
            return;
        }
        var show = new OpenGrindButton(OpenGrindButton.Label("sidebar.right", model.Setup.InterviewerName, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
        show.Click += (_, _) => setShowInterviewer(true);
        show.Help($"Show {model.Setup.InterviewerName} (Ctrl+Alt+I)");
        accessory.Content = show;
    }

    private void DrawDrawer()
    {
        var shows = model.ShowDebugDrawer;
        if (shows == drawer.Content is not null) return;
        drawer.Content = shows ? Ui.Column(0, Hairline.Make(), new DebugDrawer(model) { Height = 250 }) : null;
    }
}

/// Shown while the session saves and the report model writes the report (up to a minute).
public sealed class FinishingOverlay : Grid
{
    public FinishingOverlay(string interviewer, bool writesReport = true, ReportCostEstimate? estimate = null, bool learn = false)
    {
        Children.Add(new Rectangle { Fill = Palette.Faded(Palette.Base, 0.82) });
        var orb = new SamOrb(SamOrb.MoodType.Thinking, 72) { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 14) };
        var title = new TextBlock { Text = learn ? "Session over" : "Interview over", Foreground = Palette.Label, HorizontalAlignment = HorizontalAlignment.Center };
        Font.Display(title, 26, FontWeight.Bold);
        var line = Ui.Text(!writesReport ? (learn ? "Saving the session…" : "Saving the interview…")
            : learn ? $"{interviewer} is writing your summary. This can take a minute."
            : $"{interviewer} is writing your report. This can take a minute.", 14, Palette.Label2);
        line.HorizontalAlignment = HorizontalAlignment.Center;
        line.TextAlignment = TextAlignment.Center;
        line.TextWrapping = TextWrapping.Wrap;
        var column = Ui.Column(14, orb, title, line);
        if (writesReport && estimate is { } cost)
        {
            var price = Ui.Text($"{cost.ModelName} · {cost.Short}", 11, Palette.Label3, mono: true);
            price.HorizontalAlignment = HorizontalAlignment.Center;
            price.Help(cost.Detail);
            column.Children.Add(price);
        }
        var panel = PanelLook.Panel(new Border { Padding = new Thickness(48, 40, 48, 40), Child = column }, 20);
        panel.HorizontalAlignment = HorizontalAlignment.Center;
        panel.VerticalAlignment = VerticalAlignment.Center;
        panel.MaxWidth = 560;
        Children.Add(panel);
    }
}
