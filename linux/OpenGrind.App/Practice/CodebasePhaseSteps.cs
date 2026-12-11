using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

public sealed partial class CodebaseRoom
{
    /// The phases as the step bar draws them.
    public List<CodebaseStep> Steps => Session.Progress.Steps(AnsweredCount, phase => CodebaseProgress.Examples(phase, Session.Question, Session.LastRun), Question.IsApp ? "tests" : "examples");
}

/// The phase steps beside Run (and Submit in an assessment).
public sealed class CodebasePhaseSteps : UserControl
{
    private readonly PracticeModel model;
    private readonly CodebaseRoom codebase;
    private readonly OneOfFits fits = new();
    private string? drawnFor;
    private RoomTopRow? row;

    public CodebasePhaseSteps(PracticeModel model, CodebaseRoom codebase)
    {
        this.model = model;
        this.codebase = codebase;
        Content = fits;
        Focusable = false;
        Draw();
        AttachedToVisualTree += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            codebase.PropertyChanged += Changed;
            model.PropertyChanged -= ModelChanged;
            model.PropertyChanged += ModelChanged;
            if (row is null && FindRow() is { } found)
            {
                row = found;
                row.SizeChanged += (_, _) => Fit();
                if (row.Children.Count > 2 && row.Children[2] is Control right) right.SizeChanged += (_, _) => Fit();
                Dispatcher.UIThread.Post(Fit);
            }
        };
        DetachedFromVisualTree += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            model.PropertyChanged -= ModelChanged;
        };
    }

    private RoomTopRow? FindRow() => this.FindAncestorOfType<RoomTopRow>();

    private void Fit()
    {
        if (row is null || row.Bounds.Width <= 0) return;
        var side = Math.Max(RoomTopRow.LeadingPastToggle + 14 + 140, row.Children.Count > 2 && row.Children[2] is Control right ? right.DesiredSize.Width : 0);
        var room = Math.Max(0, row.Bounds.Width - 2 * side - 24);
        if (Math.Abs(MaxWidth - room) > 0.5 || double.IsInfinity(MaxWidth)) MaxWidth = room;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Draw();

    private void ModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(PracticeModel.IsRunningCode) or nameof(PracticeModel.IsFinished)) Draw();
    }

    private void Draw()
    {
        var progress = codebase.Session.Progress;
        var steps = codebase.Steps;
        var key = string.Join("|", string.Join(",", steps.Select(s => $"{s.State}/{s.Progress}")), progress.NextAction, model.IsRunningCode, model.IsFinished,
            codebase.IsSubmitting, progress.RunLockedReason);
        if (key == drawnFor) return;
        drawnFor = key;
        fits.Children.Clear();
        fits.Children.Add(Controls(progress, steps, compact: false, counts: true, plan: true, why: progress.RunLockedNote));
        fits.Children.Add(Controls(progress, steps, compact: true, counts: true, plan: true, why: progress.RunLockedNote));
        fits.Children.Add(Controls(progress, steps, compact: true, counts: true, plan: true, why: null));
        fits.Children.Add(Controls(progress, steps, compact: true, counts: false, plan: true, why: null));
        fits.Children.Add(Controls(progress, steps, compact: true, counts: false, plan: false, why: null));
    }

    private Control Controls(CodebaseProgress progress, List<CodebaseStep> steps, bool compact, bool counts, bool plan, string? why)
    {
        var row = Ui.Row(14);
        if (plan) row.Children.Add(PlanButton());
        row.Children.Add(Phases(steps, compact, counts));
        var run = new RunButton(model.IsRunningCode && !codebase.IsSubmitting,
            progress.RunLockedReason ?? "Run the open phases' examples, and a scale phase's large tests (Ctrl+Enter)", model.Run, progress.NextAction.FillsRun)
        {
            VerticalAlignment = VerticalAlignment.Center,
        };
        run.Button.IsEnabled = !(model.IsRunningCode || model.IsFinished || progress.OpenTestPhases.Count == 0);
        TopRow.Register(run.Button);
        row.Children.Add(run);
        if (why is not null && !model.IsFinished)
        {
            var words = Ui.Text(why, 11.5, Palette.Label2, FontWeight.Medium);
            words.MaxLines = 1;
            words.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(words);
        }
        if (codebase.Format.Submits)
        {
            var label = Ui.Row(6);
            if (codebase.IsSubmitting) label.Children.Add(Ui.Spinner(12));
            else label.Children.Add(Ui.Image("paperplane", 10.5, Palette.Label));
            label.Children.Add(OpenGrindButton.Words("Submit"));
            var submit = new OpenGrindButton(label, OpenGrindButton.Kind.Secondary) { VerticalAlignment = VerticalAlignment.Center };
            submit.Click += (_, _) => model.SubmitCodebase();
            Sheet.Enable(submit, !(model.IsRunningCode || model.IsFinished));
            submit.Help("Judge every hidden test, as the assessment does at the end");
            TopRow.Register(submit);
            row.Children.Add(submit);
        }
        row.VerticalAlignment = VerticalAlignment.Center;
        return row;
    }

    private Control PlanButton()
    {
        var button = new OpenGrindButton(OpenGrindButton.Label("list.bullet.rectangle", "Plan", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
        {
            VerticalAlignment = VerticalAlignment.Center,
        };
        button.Click += (_, _) => codebase.ShowsKickoff = true;
        button.Help("Show the plan for this round again");
        TopRow.Register(button);
        return button;
    }

    private static Control Phases(List<CodebaseStep> steps, bool compact, bool counts)
    {
        var row = Ui.Row(6);
        for (var index = 0; index < steps.Count; index++)
        {
            if (index > 0) row.Children.Add(new Rectangle { Fill = Palette.Line2, Width = compact ? 8 : 14, Height = 1, VerticalAlignment = VerticalAlignment.Center });
            var step = steps[index];
            row.Children.Add(Step(step, titled: !compact || step.State == CodebaseStep.StateType.Current, counts));
        }
        row.VerticalAlignment = VerticalAlignment.Center;
        return row;
    }

    private static Control Step(CodebaseStep step, bool titled, bool counts)
    {
        static Border Circle(double size, IBrush? fill, IBrush? ring, Control inside) => new()
        {
            Width = size,
            Height = size,
            CornerRadius = new CornerRadius(size / 2),
            Child = inside,
            Background = fill ?? Brushes.Transparent,
            BorderBrush = ring,
            BorderThickness = new Thickness(ring is null ? 0 : 1),
        };
        static Control Number(int number, IBrush color)
        {
            var text = Ui.Text(number.ToString(CultureInfo.InvariantCulture), 10.5, color, FontWeight.SemiBold, mono: true);
            text.HorizontalAlignment = HorizontalAlignment.Center;
            text.VerticalAlignment = VerticalAlignment.Center;
            return text;
        }
        static TextBlock Title(string text, IBrush color, FontWeight? weight = null)
        {
            var title = Ui.Text(text, 12, color, weight);
            title.MaxLines = 1;
            title.VerticalAlignment = VerticalAlignment.Center;
            return title;
        }
        Control face;
        switch (step.State)
        {
            case CodebaseStep.StateType.Done:
                var tick = Ui.Image("checkmark", 9, Palette.Positive);
                tick.FontWeight = FontWeight.Bold;
                var doneRow = Ui.Row(6, Circle(20, Palette.PositiveFill, null, tick));
                if (titled) doneRow.Children.Add(Title(step.Title, Palette.Label2));
                face = doneRow;
                break;
            case CodebaseStep.StateType.Current:
                var inner = Ui.Row(7, Circle(20, Palette.AccentColor, null, Number(step.Number, Palette.OnAccent)));
                if (titled)
                {
                    inner.Children.Add(Title(step.Title, Palette.Label, FontWeight.SemiBold));
                    if (counts && step.Progress is { } progress)
                    {
                        var mono = Ui.Text(progress, 11, Palette.AccentText, mono: true);
                        mono.MaxLines = 1;
                        mono.VerticalAlignment = VerticalAlignment.Center;
                        inner.Children.Add(mono);
                    }
                }
                face = new Border
                {
                    Height = 28,
                    CornerRadius = new CornerRadius(14),
                    Padding = new Thickness(4, 0, titled ? 10 : 4, 0),
                    Background = Palette.AccentTint,
                    BorderBrush = Palette.AccentRing,
                    BorderThickness = new Thickness(1),
                    Child = inner,
                    VerticalAlignment = VerticalAlignment.Center,
                };
                break;
            case CodebaseStep.StateType.Open:
                var openRow = Ui.Row(6, Circle(20, Palette.Raised, Palette.Line, Number(step.Number, Palette.Label3)));
                if (titled) openRow.Children.Add(Title(step.Title, Palette.Label2));
                face = openRow;
                break;
            default:
                face = Ui.Row(5, Ui.Image("lock", 10.5, Palette.Label3), Title(titled ? $"{step.Number} {step.Title}" : step.Number.ToString(CultureInfo.InvariantCulture), Palette.Label2));
                break;
        }
        face.VerticalAlignment = VerticalAlignment.Center;
        face.Help(step.OpensWhen ?? step.Title);
        AutomationProperties.SetName(face, Words(step));
        return face;
    }

    public static string Words(CodebaseStep step)
    {
        var state = step.State switch
        {
            CodebaseStep.StateType.Done => "done",
            CodebaseStep.StateType.Current => step.Progress is { } progress ? $"current, {progress}" : "current",
            CodebaseStep.StateType.Open => "open",
            _ => step.OpensWhen is { } rule ? $"locked. {rule}" : "locked",
        };
        return $"Step {step.Number}, {step.Title}, {state}";
    }
}

/// The row at the top of the code pane when a step opens, by Submit or by a Run.
public sealed class CodebaseStepNotice : UserControl
{
    public static string Title(int number, CodebasePhase phase) => $"Step {number} is open: {phase.Title}";

    private readonly PracticeModel model;
    private readonly CodebaseRoom codebase;
    private readonly DispatcherTimer timer;
    private int seenOpen;
    private string? drawnFor;

    public CodebaseStepNotice(PracticeModel model, CodebaseRoom codebase)
    {
        this.model = model;
        this.codebase = codebase;
        Focusable = false;
        seenOpen = codebase.Session.Progress.OpenCount;
        timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(8) };
        timer.Tick += (_, _) => { timer.Stop(); codebase.OpenedStep = null; };
        Draw();
        AttachedToVisualTree += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            codebase.PropertyChanged += Changed;
            model.PropertyChanged -= ModelChanged;
            model.PropertyChanged += ModelChanged;
        };
        DetachedFromVisualTree += (_, _) =>
        {
            timer.Stop();
            codebase.PropertyChanged -= Changed;
            model.PropertyChanged -= ModelChanged;
        };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        var progress = codebase.Session.Progress;
        var open = progress.OpenCount;
        var rose = open > seenOpen;
        seenOpen = open;
        if (rose && progress.Current is { } current)
        {
            codebase.OpenedStep = current;
            timer.Stop();
            timer.Start();
        }
        Draw();
    }

    private void ModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PracticeModel.IsRunningCode) && model.IsRunningCode) codebase.OpenedStep = null;
    }

    private void Draw()
    {
        var phase = codebase.OpenedStep;
        var key = phase?.Id;
        if (key == drawnFor) return;
        drawnFor = key;
        if (phase is null)
        {
            if (codebase.OpenedStep is null) timer.Stop();
            Content = null;
            return;
        }
        var number = codebase.Session.Progress.Phases.FindIndex(p => p.Id == phase.Id) + 1;
        var mark = new Border
        {
            Width = 30,
            Height = 30,
            CornerRadius = new CornerRadius(9),
            Background = Palette.AccentTint,
            VerticalAlignment = VerticalAlignment.Center,
            Child = Ui.Image("lock.open", 13, Palette.AccentText),
        };
        var title = Ui.Text(Title(number, phase), 13.5, Palette.Label, FontWeight.SemiBold);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        var sentence = Ui.Text(CodebaseProgress.FirstSentence(phase.Brief), 12.5, Palette.Label2);
        sentence.MaxLines = 2;
        sentence.TextWrapping = TextWrapping.Wrap;
        sentence.TextTrimming = TextTrimming.CharacterEllipsis;
        var words = Ui.Column(2, title, sentence);
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.Children.Add(mark);
        Grid.SetColumn(words, 1);
        row.Children.Add(words);
        if (phase.Kind.HasTests)
        {
            var run = new RunButton(false, "Run the open phases' examples (Ctrl+Enter)", model.Run) { VerticalAlignment = VerticalAlignment.Center };
            run.Button.IsEnabled = !(model.IsRunningCode || model.IsFinished);
            Grid.SetColumn(run, 2);
            row.Children.Add(run);
        }
        var close = new IconButton("xmark", "Close", () => codebase.OpenedStep = null, help: "Close", size: 24, iconSize: 10) { VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(close, 3);
        row.Children.Add(close);
        var column = Ui.Column(0, new Border { Padding = new Thickness(14, 9, 14, 9), Child = row }, Hairline.Make());
        Content = new Grid { Background = Palette.Faded(Palette.AccentTint, 0.5), Children = { column } };
    }
}
