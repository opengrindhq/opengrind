using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

// M3 shared results strip and room case controls (`EditorArea`, `MiniInterviewerTile`, `ControlDock`, `LessonSpeedControl`
// are added in M4 alongside the live Interview/Learn room).

/// The results under the code, in the room's `ResultsPanel`, as Tests / Result / Debug tabs.
public sealed class ResultsStrip : UserControl
{
    public sealed record Inputs
    {
        public RunSummary? Summary { get; init; }
        public bool IsRunning { get; init; }
        public double? RanAt { get; init; }
        public CodeLanguage? RanIn { get; init; }
        public CodeLanguage? Current { get; init; }
        public List<BuildStageRow>? Stages { get; init; }
        public BuildErrorLocation? Location { get; init; }
        public Action<BuildErrorLocation>? OpenLocation { get; init; }
        public string? Notice { get; init; }
        public string? IdleLine { get; init; }
        public bool OrderedRows { get; init; }
        public LineLinks? Links { get; init; }
        public Control? DebugDrawer { get; init; }
        public CustomTestBench? CustomTests { get; init; }
        public List<TestCaseInput> Cases { get; init; } = [];
        public string TestsTitle { get; init; } = "Tests";
        public Signature? ProblemSignature { get; init; }
        public SolveSlot? Solve { get; init; }

        public bool Stale => RanIn is not null && RanIn != Current;
        public bool Settled => !IsRunning && !Stale && Notice is null;
        public bool HasTests => Cases.Count > 0 || CustomTests is not null;
        public bool HasRun => IsRunning || Stale || Summary is not null || Notice is not null;
        public bool HasNews => HasTests || IsRunning || Stale || Summary is not null || Notice is not null || IdleLine is not null || DebugDrawer is not null;
    }

    public sealed record LineLinks(Func<ErrorLineLink, bool> Accepts, Action<ErrorLineLink> Open);

    public sealed class Choices
    {
        public ResultsTab? ChosenTab { get; set; }
        public CaseKey? Selected { get; set; }
        public string? Copied { get; set; }
        public bool CaseTapped { get; set; }
        internal object? Run { get; set; }
        internal bool Running { get; set; }
        internal bool Drawer { get; set; }
        internal Action? Redraw { get; set; }
    }

    public const int TableRows = 50;
    public const double TwoColumnsFrom = 560;

    private readonly Inputs inputs;
    private readonly ResultsPanel panel;
    private readonly Choices choices;
    private bool played;

    public ResultsStrip(Inputs inputs, LocalDefaults defaults, ResultsRoom room, Choices? choices = null)
    {
        this.inputs = inputs;
        this.choices = choices ?? new Choices();
        Follow();
        panel = new ResultsPanel(defaults, room);
        Content = panel;
        Focusable = false;
        Draw();
    }

    private void Follow()
    {
        if (inputs.IsRunning && !choices.Running) choices.ChosenTab = ResultsTab.Result;
        choices.Running = inputs.IsRunning;
        var drawer = inputs.DebugDrawer is not null;
        if (drawer != choices.Drawer) choices.ChosenTab = drawer ? ResultsTab.Debug : choices.ChosenTab == ResultsTab.Debug ? null : choices.ChosenTab;
        choices.Drawer = drawer;
        var run = inputs.Summary is { } s ? (object)(inputs.RanAt, s.Headline, s.Counts, s.WallTimeMs) : null;
        if (!Equals(run, choices.Run))
        {
            choices.Run = run;
            choices.Copied = null;
            choices.CaseTapped = false;
            if (inputs.Summary is { } summary) choices.Selected = ResultsTabs.Selection(summary, CustomRows, choices.Selected);
        }
        choices.Redraw = Draw;
    }

    private ResultsTab Tab => choices.ChosenTab switch
    {
        ResultsTab.Debug when inputs.DebugDrawer is not null => ResultsTab.Debug,
        ResultsTab.Tests when inputs.HasTests => ResultsTab.Tests,
        ResultsTab.Result => ResultsTab.Result,
        _ => inputs.HasTests && !inputs.HasRun ? ResultsTab.Tests : ResultsTab.Result,
    };

    private void Draw()
    {
        var tab = Tab;
        Control details = tab switch
        {
            ResultsTab.Debug => inputs.DebugDrawer!,
            ResultsTab.Tests => new TestsTab(inputs.Cases, inputs.CustomTests, choices.Selected, Select),
            _ => ResultBody(),
        };
        var animates = inputs.Solve is { Animates: true } && !played;
        panel.Show(Header(tab), details, inputs.HasNews, scrolls: tab != ResultsTab.Debug, glow: (inputs.Solve is not null && tab == ResultsTab.Result, animates));
        if (inputs.Solve is not null && tab == ResultsTab.Result) played = true;
    }

    private void Select(CaseKey? key)
    {
        choices.Selected = key;
        (choices.Redraw ?? Draw)();
    }

    private Control Header(ResultsTab tab)
    {
        var head = new Grid { Height = 40, ColumnSpacing = 14 };
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        head.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var tabs = Ui.Row(20);
        tabs.VerticalAlignment = VerticalAlignment.Stretch;
        if (inputs.HasTests) tabs.Children.Add(TabButton(tab, ResultsTab.Tests, inputs.TestsTitle));
        tabs.Children.Add(TabButton(tab, ResultsTab.Result, "Result", Pip));
        if (inputs.DebugDrawer is not null) tabs.Children.Add(TabButton(tab, ResultsTab.Debug, "Debug"));
        head.Children.Add(tabs);
        if (tab == ResultsTab.Result && inputs.Location is { } location && inputs.Settled)
        {
            var open = new OpenGrindButton(OpenGrindButton.Label("arrow.up.forward.square", $"{location.Path}:{location.Line}", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { VerticalAlignment = VerticalAlignment.Center };
            open.Click += (_, _) => inputs.OpenLocation?.Invoke(location);
            open.Help($"Open {location.Path} at line {location.Line}");
            Grid.SetColumn(open, 2);
            head.Children.Add(open);
        }
        if (tab == ResultsTab.Result && inputs.Summary is not null && inputs.Settled && inputs.RanAt is { } at)
        {
            var meta = Ui.Text($"ran at {Format.Clock(at)}", 11, Palette.Label3, mono: true);
            meta.MaxLines = 1;
            meta.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(meta, 3);
            head.Children.Add(meta);
        }
        return head;
    }

    private SolidColorBrush? Pip => inputs.Summary is { } summary && inputs.Settled ? Color(summary.Tone) : null;

    private Control TabButton(ResultsTab tab, ResultsTab which, string title, SolidColorBrush? pip = null)
    {
        var on = tab == which;
        var words = Ui.Text(title, 12.5, on ? Palette.Label : Palette.Label3, on ? FontWeight.SemiBold : FontWeight.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = Ui.Row(5, words);
        if (pip is not null) row.Children.Add(new Ellipse { Width = 5, Height = 5, Fill = pip, VerticalAlignment = VerticalAlignment.Center });
        row.VerticalAlignment = VerticalAlignment.Center;
        var face = new Grid { Margin = new Thickness(2, 0, 2, 0), Background = Brushes.Transparent };
        face.Children.Add(row);
        if (on) face.Children.Add(new Rectangle { Height = 2, Fill = Palette.AccentColor, VerticalAlignment = VerticalAlignment.Bottom });
        var button = new PlainButton { Content = face, VerticalAlignment = VerticalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
        AutomationProperties.SetName(button, title);
        if (on) AutomationProperties.SetItemStatus(button, "Selected");
        button.Click += (_, _) =>
        {
            choices.ChosenTab = which;
            Draw();
        };
        return button;
    }

    private Control ResultBody()
    {
        var column = new StackPanel { Spacing = 14, Margin = new Thickness(16, 14, 16, 16) };
        if (inputs.IsRunning)
        {
            var ring = Ui.Spinner(14);
            var words = Ui.Text("Running the tests…", 12.5, Palette.Label2, FontWeight.Medium);
            words.VerticalAlignment = VerticalAlignment.Center;
            column.Children.Add(Ui.Row(8, ring, words));
        }
        else if (inputs.Notice is { } notice) column.Children.Add(QuietLine(notice, "text.badge.plus"));
        else if (inputs.Stale && inputs.RanIn is { } ranIn && inputs.Current is { } current)
            column.Children.Add(Ui.Row(8, QuietLine($"The last run was in {ranIn.DisplayName}. Run to check your {current.DisplayName} code.", "clock.arrow.circlepath"),
                new KeyHint(KeyHint.Windows("⌘↩"))));
        else if (inputs.Summary is { } summary) Run(summary, column);
        else if (inputs.IdleLine is { } idle) column.Children.Add(QuietLine(idle, null));
        else column.Children.Add(Ui.Row(8, QuietLine("Run checks your code against every test, hidden ones included.", null), new KeyHint(KeyHint.Windows("⌘↩"))));
        return column;
    }

    private static Control QuietLine(string text, string? icon)
    {
        var words = Ui.Text(text, 12.5, Palette.Label2);
        words.TextWrapping = TextWrapping.Wrap;
        words.VerticalAlignment = VerticalAlignment.Center;
        if (icon is null) return words;
        var image = Ui.Image(icon, 13, Palette.Label3);
        image.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.Children.Add(image);
        Grid.SetColumn(words, 1);
        row.Children.Add(words);
        return row;
    }

    private void Run(RunSummary summary, StackPanel column)
    {
        var key = inputs.Solve is not null && !choices.CaseTapped ? null : ShownKey(summary);
        if (inputs.Solve is { } solve) column.Children.Add(SolveMoment(solve, summary));
        else column.Children.Add(Verdict(summary));
        if (inputs.Solve is null && summary.Message is { } message && !ShownInCase(message, summary, key)) column.Children.Add(ErrorBox(message));
        var chips = ChipKeys(summary);
        if (chips.Count > 0)
        {
            var flow = new ChipFlow(6);
            foreach (var chip in chips) flow.Children.Add(ResultChip(chip, summary, Equals(chip, key)));
            column.Children.Add(flow);
        }
        if (key is not null && CaseView(key, summary) is { } view) column.Children.Add(view);
    }

    private Control SolveMoment(SolveSlot solve, RunSummary summary)
    {
        var animates = solve.Animates && !played;
        var quiet = QuietCounts(summary);
        Control moment = solve.Card is { } card
            ? Ui.Column(14, new SolveHeadline(card.Headline, quiet, animates), new SolveCardView(card, animates, solve.IsOpening, solve.GoNext, solve.Compare, solve.Quiet))
            : new StageDoneView(solve.Stage!, quiet, animates, solve.Read);
        solve.Drawn();
        return moment;
    }

    private string? QuietCounts(RunSummary summary)
    {
        var stageCount = (inputs.Stages?.Count ?? 0) > 1 ? $"{inputs.Stages!.Count} stages" : null;
        var quiet = new[] { summary.Counts, stageCount, summary.WallTimeMs > 0 ? Format.Latency(summary.WallTimeMs / 1000) : null }.OfType<string>().ToList();
        return quiet.Count == 0 ? null : string.Join(" · ", quiet);
    }

    private Control Verdict(RunSummary summary)
    {
        var word = Ui.Text(summary.Verdict, 19, summary.Tone == RunSummary.ToneType.Neutral ? Palette.Label : Color(summary.Tone), FontWeight.SemiBold);
        word.LetterSpacing = -0.3;
        word.VerticalAlignment = VerticalAlignment.Bottom;
        var flow = new ChipFlow(12);
        var words = Ui.Row(12, word);
        var quiet = new[] { summary.Counts, summary.WallTimeMs > 0 ? Format.Latency(summary.WallTimeMs / 1000) : null }.OfType<string>().ToList();
        if (quiet.Count > 0)
        {
            var counts = Ui.Text(string.Join(" · ", quiet), 12.5, Palette.Label3);
            counts.MaxLines = 1;
            counts.VerticalAlignment = VerticalAlignment.Bottom;
            counts.Margin = new Thickness(0, 0, 0, 2);
            words.Children.Add(counts);
        }
        flow.Children.Add(words);
        foreach (var stage in inputs.Stages ?? [])
        {
            var ticks = new TickGroup($"{stage.Number} · {stage.Passed}/{stage.Ticks.Count}", stage.Ticks).Help(stage.Title);
            ticks.Margin = new Thickness(0, 6, 0, 0);
            flow.Children.Add(ticks);
        }
        var column = Ui.Column(4, flow);
        if (summary.Note is { } note)
        {
            var line = Ui.Text(note, 12.5, Palette.Label2);
            line.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(line);
        }
        return column;
    }

    private List<(string Id, bool Failed)> CustomRows
    {
        get
        {
            if (inputs.CustomTests is not { } bench) return [];
            return [.. bench.OwnTests.Where(t => bench.Results.ContainsKey(t.Id)).Select(t => (t.Id, bench.Results[t.Id].IsJudged && !bench.Results[t.Id].Result.Passed))];
        }
    }

    private List<CaseKey> ChipKeys(RunSummary summary)
    {
        var keys = new List<CaseKey>(Enumerable.Range(0, summary.Visible.Count).Select(i => new CaseKey.Example(i)));
        if (inputs.CustomTests is { } bench)
            keys.AddRange(bench.OwnTests.Where(t => bench.Results.ContainsKey(t.Id) || bench.Running.Contains(t.Id)).Select(t => new CaseKey.Custom(t.Id)));
        if (summary.HiddenPassed < summary.HiddenTotal) keys.Add(new CaseKey.Hidden());
        return keys;
    }

    private CaseKey? ShownKey(RunSummary summary)
    {
        var keys = ChipKeys(summary);
        if (choices.Selected is { } selected && keys.Contains(selected)) return selected;
        return ResultsTabs.Selection(summary, CustomRows, null) is { } key ? (keys.Contains(key) ? key : keys.FirstOrDefault()) : null;
    }

    private string CaseNumber(CaseKey key, RunSummary summary)
    {
        switch (key)
        {
            case CaseKey.Example example: return $"Case {example.Index + 1}";
            case CaseKey.Custom custom:
                var own = Math.Max(0, inputs.CustomTests?.OwnTests.FindIndex(t => t.Id == custom.Id) ?? 0);
                return $"Case {Math.Max(summary.Visible.Count, inputs.CustomTests?.Examples.Count ?? 0) + own + 1}";
            default:
                var table = summary.Visible.FirstOrDefault() is { } first ? IsTable(first.Expected) : summary.FirstFailure is { } failure && IsTable(failure.Expected);
                return table ? "Hidden dataset" : "Hidden test";
        }
    }

    private CustomTestResult? EditedRun(int index)
    {
        if (inputs.CustomTests is not { } bench || bench.Edited(index) is null) return null;
        return bench.Results.TryGetValue(CustomTestBench.ExampleID(index), out var run) ? run : null;
    }

    private Control ResultChip(CaseKey key, RunSummary summary, bool on)
    {
        CaseChip.Mark? mark = null;
        var edited = false;
        switch (key)
        {
            case CaseKey.Example example:
                if (EditedRun(example.Index) is { } run)
                {
                    edited = true;
                    mark = run.IsJudged ? (run.Result.Passed ? CaseChip.Mark.Passed : CaseChip.Mark.Failed) : CaseChip.Mark.Unjudged;
                }
                else if (example.Index < summary.Visible.Count) mark = summary.Visible[example.Index].Passed ? CaseChip.Mark.Passed : CaseChip.Mark.Failed;
                break;
            case CaseKey.Custom custom:
                if (inputs.CustomTests is { } bench && bench.Tests.FirstOrDefault(t => t.Id == custom.Id) is { } test)
                {
                    var state = new CustomRowState(bench, test);
                    mark = state.IsRunning ? CaseChip.Mark.Running
                        : bench.Results.TryGetValue(custom.Id, out var result) ? (result.IsJudged ? (result.Result.Passed ? CaseChip.Mark.Passed : CaseChip.Mark.Failed) : CaseChip.Mark.Unjudged)
                        : null;
                }
                break;
            default:
                mark = CaseChip.Mark.Failed;
                break;
        }
        return new CaseChip(CaseNumber(key, summary), mark, on, () =>
        {
            choices.CaseTapped = true;
            Select(key);
        }, locked: key is CaseKey.Hidden, edited: edited);
    }

    private Control? CaseView(CaseKey key, RunSummary summary)
    {
        switch (key)
        {
            case CaseKey.Example example:
                if (EditedRun(example.Index) is { } run && inputs.CustomTests is { } bench)
                    return CaseDetail(run.Result, RunSummary.InputFields(run.Result.Args, bench.Problem.Signature), CaseNumber(key, summary), fromReference: true, noExpected: run.NoExpected);
                if (example.Index < summary.Visible.Count)
                {
                    var test = summary.Visible[example.Index];
                    return CaseDetail(test, RunSummary.InputFields(test.Args, Signature), CaseNumber(key, summary));
                }
                return null;
            case CaseKey.Custom custom:
                if (inputs.CustomTests is { } own && own.Results.TryGetValue(custom.Id, out var result))
                    return CaseDetail(result.Result, RunSummary.InputFields(result.Result.Args, own.Problem.Signature), CaseNumber(key, summary), fromReference: true, noExpected: result.NoExpected);
                return QuietLine("Running…", null);
            default:
                if (summary.FirstFailure is { Visible: false } failure)
                {
                    if (IsTable(failure.Expected)) return ErrorBox(failure.Error ?? "The table is not the expected one.");
                    return CaseDetail(failure, RunSummary.InputFields(failure.Args, Signature), CaseNumber(key, summary), showsPrinted: false, copyKey: "hidden");
                }
                return QuietLine($"{summary.HiddenPassed} of {Format.Count(summary.HiddenTotal, "hidden test")} passed. Once every example passes, "
                    + "the first failing hidden test shows its input here.", "lock");
        }
    }

    private Signature? Signature => inputs.CustomTests?.Problem.Signature ?? inputs.ProblemSignature;

    private static bool ShownInCase(string message, RunSummary summary, CaseKey? key) =>
        key is CaseKey.Example example && example.Index < summary.Visible.Count && summary.Visible[example.Index].Error is { } error
        && error.Trim() == message.Trim();

    private Control CaseDetail(CaseResult test, List<CaseField> fields, string label, bool fromReference = false, string? noExpected = null,
        bool showsPrinted = true, string? copyKey = null)
    {
        if (IsTable(test.Expected)) return SqlDetail(test);
        if (test.Actual is null && test.Error is { } raised && noExpected is null)
        {
            var line = new SelectableTextBlock
            {
                Text = CaseLine(label, fields),
                FontSize = 11.5,
                Foreground = Palette.Label3,
                FontFamily = Typefaces.Ui(11.5),
                TextWrapping = TextWrapping.Wrap,
            };
            var raisedColumn = Ui.Column(8, ErrorBox(raised), line);
            if (copyKey is not null) raisedColumn.Children.Add(CopyButton(string.Join(", ", fields.Select(f => f.Value)), copyKey));
            return raisedColumn;
        }
        var input = Ui.Column(6, new SectionLabel("Input"));
        for (var index = 0; index < fields.Count; index++)
        {
            if (fields[index].Name is { } name) input.Children.Add(new FieldName(name) { Margin = new Thickness(0, index == 0 ? 0 : 4, 0, 0) });
            input.Children.Add(new ValueBox(Value(fields[index].Value, Palette.Label)));
        }
        var expectedHead = Ui.Row(8, new SectionLabel("Expected"));
        if (fromReference)
        {
            var from = Ui.Text("Expected comes from the reference solution", 11.5, Palette.Label3);
            from.MaxLines = 1;
            expectedHead.Children.Add(from);
        }
        foreach (var part in expectedHead.Children.OfType<Control>()) part.VerticalAlignment = VerticalAlignment.Center;
        expectedHead.Margin = new Thickness(0, 8, 0, 0);
        var answer = Ui.Column(6, new SectionLabel("Output"), new ValueBox(Output(test, noExpected)), expectedHead, new ValueBox(Expected(test, noExpected)));
        var sides = new AdaptiveColumns { MinColumnWidth = (TwoColumnsFrom - 28) / 2, ColumnSpacing = 28, RowSpacing = 14 };
        sides.Children.Add(input);
        sides.Children.Add(answer);
        var column = Ui.Column(12, sides);
        if (test.Error is { } error) column.Children.Add(ErrorBox(error));
        var printed = showsPrinted ? test.Stdout.Trim() : "";
        if (printed.Length > 0) column.Children.Add(Ui.Column(6, new SectionLabel("Printed"), new ValueBox(Value(printed, Palette.Label2))));
        if (copyKey is not null && !test.Passed) column.Children.Add(CopyButton(string.Join(", ", fields.Select(f => f.Value)), copyKey));
        return column;
    }

    public static string CaseLine(string label, List<CaseField> fields)
    {
        var input = string.Join(", ", fields.Select(f => f.Name is { } name ? $"{name} = {f.Value}" : f.Value));
        return input.Length == 0 ? $"On {label}" : $"On {label} · {input}";
    }

    private static SelectableTextBlock Output(CaseResult test, string? noExpected)
    {
        if (test.Actual is not { } actual) return Value(test.Status == CaseResult.OutcomeType.NotRun ? "not run" : "nothing", Palette.Label3);
        if (noExpected is null) return Tinted(ValueComparison.Compare(test.Expected, actual).Got, Palette.Negative);
        return Value(CatalogQuestion.Render(actual), Palette.Label);
    }

    private static SelectableTextBlock Expected(CaseResult test, string? noExpected)
    {
        if (noExpected is not null) return Value($"No expected answer: {noExpected}", Palette.Label3);
        if (test.Actual is { } actual) return Tinted(ValueComparison.Compare(test.Expected, actual).Expected, Palette.Positive);
        return Value(CatalogQuestion.Render(test.Expected), Palette.Label);
    }

    private Control ErrorBox(string text) => new Border
    {
        Background = Palette.NegativeFill,
        BorderBrush = Palette.Faded(Palette.Negative, 0.2),
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(7),
        Padding = new Thickness(12, 10, 12, 10),
        Child = Linked(text, 12, Palette.Negative),
    };

    private Control SqlDetail(CaseResult test)
    {
        var column = Ui.Column(10);
        if (test.Error is { } error && test.Status != CaseResult.OutcomeType.Wrong) column.Children.Add(ErrorBox(error));
        if (TableDiff.Compare(test.Expected, test.Actual, inputs.OrderedRows) is { } comparison)
        {
            var flow = new ChipFlow(28);
            if (comparison.Actual is { } actual) flow.Children.Add(new ResultTableView("Output", actual, TableRows));
            flow.Children.Add(new ResultTableView("Expected", comparison.Expected, TableRows));
            var note = Ui.Text(ResultsTabs.TableNote(comparison, inputs.OrderedRows, test.Status == CaseResult.OutcomeType.Wrong ? test.Error : null), 11.5, Palette.Label3);
            note.TextWrapping = TextWrapping.Wrap;
            note.MaxWidth = 260;
            note.Margin = new Thickness(0, 22, 0, 0);
            flow.Children.Add(note);
            column.Children.Add(flow);
        }
        return column;
    }

    private static SelectableTextBlock Value(string text, IBrush color) => new()
    {
        Text = text,
        FontSize = 12.5,
        Foreground = color,
        FontFamily = Typefaces.Mono,
        TextWrapping = TextWrapping.Wrap,
    };

    private Control CopyButton(string text, string key)
    {
        var done = choices.Copied == key;
        var button = new OpenGrindButton(OpenGrindButton.Label(done ? "checkmark" : "doc.on.doc", done ? "Input copied" : "Copy input", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Left };
        button.Help("Copy this test's input");
        button.Click += async (_, _) =>
        {
            if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard)
            {
                try { await clipboard.SetTextAsync(text); } catch { }
            }
            choices.Copied = key;
            Draw();
        };
        return button;
    }

    private static SelectableTextBlock Tinted(List<ValueComparison.Part> parts, SolidColorBrush tint)
    {
        var block = Value("", Palette.Label);
        block.Inlines ??= new InlineCollection();
        var bg = Palette.Faded(tint, 0.16);
        foreach (var part in parts)
        {
            var run = new Run { Text = part.Text };
            if (part.Differs)
            {
                run.Background = bg;
                run.Foreground = tint;
            }
            block.Inlines.Add(run);
        }
        return block;
    }

    private SelectableTextBlock Linked(string text, double size, SolidColorBrush color)
    {
        var block = new SelectableTextBlock
        {
            FontSize = size,
            Foreground = color,
            FontFamily = Typefaces.Mono,
            TextWrapping = TextWrapping.Wrap,
        };
        block.Inlines ??= new InlineCollection();
        var at = 0;
        if (inputs.Links is { } links)
        {
            foreach (var link in ErrorLines.Links(text).Where(l => links.Accepts(l) && l.Start >= at))
            {
                if (link.Start > at) block.Inlines.Add(new Run { Text = text[at..link.Start] });
                var label = new TextBlock
                {
                    Text = text.Substring(link.Start, link.Length),
                    FontSize = size,
                    FontFamily = Typefaces.Mono,
                    Foreground = color,
                    TextDecorations = TextDecorations.Underline,
                };
                var target = link;
                var linkButton = new PlainButton
                {
                    Content = label,
                    Padding = new Thickness(0),
                    Cursor = new Cursor(StandardCursorType.Hand),
                    VerticalAlignment = VerticalAlignment.Bottom,
                };
                linkButton.Click += (_, _) => links.Open(target);
                block.Inlines.Add(new InlineUIContainer { Child = linkButton, BaselineAlignment = BaselineAlignment.Baseline });
                at = link.Start + link.Length;
            }
        }
        if (at < text.Length) block.Inlines.Add(new Run { Text = text[at..] });
        return block;
    }

    public static string Outcome(CaseResult test) => test.Status switch
    {
        CaseResult.OutcomeType.Passed => "passed",
        CaseResult.OutcomeType.Wrong => "wrong answer",
        CaseResult.OutcomeType.Error => "error",
        CaseResult.OutcomeType.Timeout => "timed out",
        CaseResult.OutcomeType.MemoryLimit => "out of memory",
        CaseResult.OutcomeType.OutputLimit => "printed too much",
        _ => "not run",
    };

    private static bool IsTable(JSONValue value) => TableDiff.Table(value) is not null;

    private static SolidColorBrush Color(RunSummary.ToneType tone) => tone switch
    {
        RunSummary.ToneType.Success => Palette.Positive,
        RunSummary.ToneType.Failure => Palette.Negative,
        _ => Palette.Label3,
    };
}

/// A case's chip on either tab: "Case 2", with pass/fail mark, lock for hidden, dot for edited, × for removable custom test.
public sealed class CaseChip : UserControl
{
    public enum Mark { Passed, Failed, Unjudged, Running }

    private readonly ContentControl markSlot = new() { Focusable = false, VerticalAlignment = VerticalAlignment.Center };
    private readonly Ellipse dot = new() { Width = 5, Height = 5, Fill = Palette.AccentColor, VerticalAlignment = VerticalAlignment.Center };

    public CaseChip(string title, Mark? mark, bool on, Action select, bool locked = false, bool edited = false, Action? remove = null)
    {
        SetMark(mark);
        dot.Help("Edited. Restore example puts it back.");
        Edited = edited;
        var face = Ui.Row(5, markSlot);
        if (locked)
        {
            var lockImage = Ui.Image("lock", 9, Palette.Label3);
            lockImage.VerticalAlignment = VerticalAlignment.Center;
            face.Children.Add(lockImage);
        }
        var words = Ui.Text(title, 12.5, on ? Palette.Label : Palette.Label2, on ? FontWeight.Medium : FontWeight.Normal);
        words.MaxLines = 1;
        words.VerticalAlignment = VerticalAlignment.Center;
        face.Children.Add(words);
        face.Children.Add(dot);
        var choose = new PlainButton { Content = face, VerticalAlignment = VerticalAlignment.Stretch };
        AutomationProperties.SetName(choose, title);
        if (on) AutomationProperties.SetItemStatus(choose, "Selected");
        choose.Click += (_, _) => select();
        var row = Ui.Row(6, choose);
        if (remove is not null)
        {
            var cross = new PlainButton { Content = Ui.Image("xmark", 8, Palette.Label3), Width = 14, Height = 14, VerticalAlignment = VerticalAlignment.Center };
            cross.Help($"Remove {title}");
            AutomationProperties.SetName(cross, $"Remove {title}");
            cross.Click += (_, _) => remove();
            row.Children.Add(cross);
        }
        var shape = new Border
        {
            Height = 26,
            Padding = new Thickness(10, 0, 10, 0),
            CornerRadius = new CornerRadius(6),
            BorderThickness = new Thickness(1),
            Background = on ? Palette.Raised : Brushes.Transparent,
            BorderBrush = on ? Palette.Line2 : Brushes.Transparent,
            Child = row,
        };
        if (!on)
        {
            shape.PointerEntered += (_, _) => shape.Background = Palette.Fill;
            shape.PointerExited += (_, _) => shape.Background = Brushes.Transparent;
        }
        Content = shape;
        Focusable = false;
    }

    public bool Edited
    {
        set => dot.IsVisible = value;
    }

    public void SetMark(Mark? mark)
    {
        markSlot.Content = mark switch
        {
            Mark.Passed => Ui.Image("checkmark", 9.5, Palette.Positive),
            Mark.Failed => Ui.Image("xmark", 9.5, Palette.Negative),
            Mark.Unjudged => Ui.Image("minus", 9.5, Palette.Label3),
            Mark.Running => Ui.Spinner(10),
            _ => null,
        };
        markSlot.IsVisible = mark is not null;
    }
}

/// "nums =" over a case's box.
public sealed class FieldName : UserControl
{
    public FieldName(string name)
    {
        Content = Ui.Text($"{name} =", 11.5, Palette.Label3, mono: true);
        Focusable = false;
    }
}

/// A case's value in its box: raised, a hairline rim, the panel's mono type.
public sealed class ValueBox : UserControl
{
    private readonly Border box;

    public ValueBox(Control content, IBrush? stroke = null)
    {
        box = new Border
        {
            Background = Palette.Raised,
            BorderBrush = stroke ?? Palette.Line2,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(12, 7, 12, 7),
            MinHeight = 32,
            Child = content,
        };
        Content = box;
        Focusable = false;
    }

    public IBrush Stroke
    {
        set => box.BorderBrush = value;
    }
}

/// A SQL table with diff cell/row tinting, right-aligned numbers, and italic NULLs.
public sealed class ResultTableView : UserControl
{
    public ResultTableView(string title, ResultTable table, int rows, bool named = false)
    {
        var grid = new Grid { MinWidth = 150 };
        foreach (var _ in table.Columns) grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        var header = new Border { Background = Palette.Fill };
        Grid.SetColumnSpan(header, Math.Max(1, table.Columns.Count));
        grid.Children.Add(header);
        for (var c = 0; c < table.Columns.Count; c++)
        {
            var cell = new Border
            {
                Padding = new Thickness(10, 5, 10, 5),
                Child = Ui.Text(table.Columns[c], 11, Palette.Label2, FontWeight.SemiBold),
                Background = c < table.ColumnDiffers.Count && table.ColumnDiffers[c] ? Palette.Faded(Palette.Negative, 0.16) : null,
            };
            Grid.SetColumn(cell, c);
            grid.Children.Add(cell);
        }
        foreach (var row in table.Rows.Take(rows))
        {
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var r = grid.RowDefinitions.Count - 1;
            var apart = row.Mark is ResultTable.RowMark.Extra or ResultTable.RowMark.Missing;
            if (apart)
            {
                var band = new Border { Background = Palette.NegativeFill };
                band.Help(row.Mark == ResultTable.RowMark.Extra ? "Only in your output" : "Missing from your output");
                Grid.SetRow(band, r);
                Grid.SetColumnSpan(band, Math.Max(1, table.Columns.Count));
                grid.Children.Add(band);
            }
            for (var c = 0; c < row.Cells.Count && c < Math.Max(1, table.Columns.Count); c++)
            {
                var value = row.Cells[c];
                var text = new SelectableTextBlock
                {
                    Text = value.Text,
                    FontSize = 11.5,
                    Foreground = value.IsNull ? Palette.Label3 : apart ? Palette.Negative : Palette.Label,
                    FontFamily = Typefaces.Mono,
                    FontStyle = value.IsNull ? FontStyle.Italic : FontStyle.Normal,
                    HorizontalAlignment = value.IsNumber ? HorizontalAlignment.Right : HorizontalAlignment.Left,
                };
                var cell = new Border
                {
                    Padding = new Thickness(10, 4, 10, 4),
                    Child = text,
                    Background = value.Differs ? Palette.Faded(Palette.Negative, 0.16) : null,
                };
                Grid.SetRow(cell, r);
                Grid.SetColumn(cell, c);
                grid.Children.Add(cell);
            }
        }
        var box = new Border
        {
            Background = Palette.Raised,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            Child = grid,
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        var scroller = new ScrollViewer
        {
            Content = box,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
        };
        Control name = named ? Ui.Text(title, 11.5, Palette.Label2, FontWeight.Medium, mono: true) : new SectionLabel(title);
        var heading = Ui.Row(6, name, Ui.Text(Format.Count(table.Rows.Count, "row"), 11, Palette.Label3));
        foreach (var part in heading.Children.OfType<Control>()) part.VerticalAlignment = VerticalAlignment.Center;
        var column = Ui.Column(6, heading, scroller);
        if (table.Rows.Count > rows) column.Children.Add(Ui.Text($"{Format.Count(table.Rows.Count - rows, "more row")} not drawn", 11, Palette.Label3));
        Content = column;
        Focusable = false;
    }
}

/// "Hidden 22/22" with one thin tick per test, green or red.
public sealed class TickGroup : UserControl
{
    public TickGroup(string label, List<bool> ticks, Action<int>? tap = null)
    {
        var rule = new Rectangle { Width = 1, Height = 16, Fill = Palette.Line2 };
        var words = Ui.Text(label, 11.5, Palette.Label2, FontWeight.Medium, mono: true);
        words.VerticalAlignment = VerticalAlignment.Center;
        var bars = Ui.Row(tap is null ? 2 : 0);
        foreach (var (passed, index) in ticks.Take(60).Select((p, i) => (p, i)))
        {
            var bar = new Rectangle { Width = 3, Height = 11, RadiusX = 1, RadiusY = 1, Fill = passed ? Palette.Positive : Palette.Negative };
            if (tap is null)
            {
                bars.Children.Add(bar);
                continue;
            }
            var button = new PlainButton { Content = new Border { Padding = new Thickness(1.5, 4, 1.5, 4), Child = bar, Background = Brushes.Transparent } };
            button.Help($"Example {index + 1}");
            button.Click += (_, _) => tap(index);
            bars.Children.Add(button);
        }
        bars.VerticalAlignment = VerticalAlignment.Center;
        AutomationProperties.SetAccessibilityView(bars, AccessibilityView.Raw);
        Content = Ui.Row(9, rule, words, bars);
        Focusable = false;
    }
}

/// "Back to code Ctrl+1" floating pill at the board's foot.
public sealed class BackToCodeHint : UserControl
{
    public BackToCodeHint(Action show)
    {
        var glyph = Ui.Image("chevron.left.forwardslash.chevron.right", 10.5, Palette.Label2);
        glyph.FontWeight = FontWeight.SemiBold;
        var words = Ui.Text("Back to code", 12, Palette.Label2, FontWeight.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        var keys = new Border
        {
            Height = 17,
            Padding = new Thickness(5, 0, 5, 0),
            CornerRadius = new CornerRadius(4),
            Background = Palette.Fill,
            VerticalAlignment = VerticalAlignment.Center,
            Child = Ui.Text("Ctrl+1", 10.5, Palette.Label3, FontWeight.Medium, mono: true),
        };
        var face = new Border
        {
            Height = 28,
            Padding = new Thickness(11, 0, 6, 0),
            CornerRadius = new CornerRadius(14),
            Background = Palette.Raised,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            BoxShadow = new BoxShadows(new BoxShadow { Blur = 12, OffsetY = 2, Color = Palette.PanelShadow.Color }),
            Child = Ui.Row(7, glyph, words, keys),
        };
        var button = new PlainButton { Content = face, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        button.Click += (_, _) => show();
        Hover.Track(button, (hovering, _) =>
        {
            var ink = hovering ? Palette.Label : Palette.Label2;
            glyph.Foreground = ink;
            words.Foreground = ink;
            face.Background = hovering ? Palette.Raised2 : Palette.Raised;
        });
        button.Help("Show the code (Ctrl+1)");
        AutomationProperties.SetName(button, "Back to code");
        Content = button;
        Focusable = false;
    }
}

/// "End the interview?" confirmation popover content.
public sealed class EndConfirmation : UserControl
{
    public EndConfirmation(string message, bool learn, Action end, Action keepGoing)
    {
        var title = Ui.Text(learn ? "End the session?" : "End the interview?", 15, Palette.Label, FontWeight.SemiBold);
        title.LetterSpacing = -0.2;
        var words = Ui.Text(message, 12.5, Palette.Label2);
        words.TextWrapping = TextWrapping.Wrap;
        var stay = new OpenGrindButton(OpenGrindButton.Words("Keep going"));
        stay.Click += (_, _) => keepGoing();
        var stop = new OpenGrindButton(OpenGrindButton.Words("End", OpenGrindButton.Kind.Danger), OpenGrindButton.Kind.Danger);
        stop.Click += (_, _) => end();
        var buttons = Ui.Row(8, stay, stop);
        buttons.HorizontalAlignment = HorizontalAlignment.Right;
        var column = Ui.Column(12, title, words, buttons);
        column.Margin = new Thickness(18);
        column.Width = 300;
        Content = column;
        Focusable = false;
        KeyDown += (_, e) =>
        {
            if (e.Key != Key.Escape) return;
            e.Handled = true;
            keepGoing();
        };
        AttachedToVisualTree += (_, _) => stay.Focus();
    }
}
