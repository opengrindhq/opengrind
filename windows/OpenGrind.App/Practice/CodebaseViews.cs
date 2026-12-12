using System.Globalization;
using OpenGrind.Core;
using OpenGrind.Session;
#if !OG_PURE
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.System;
#endif

namespace OpenGrind.App;

// The Codebase room's own views. The room is Practice's, with Build's files and tabs; what is new is here: the tests view, the task, the
// explain answers, the output and, in a With AI format, the assistant. The phase steps are in `CodebasePhaseSteps.cs`. What a view decides (the
// words, the order, what shows) is outside `#if !OG_PURE`, so OpenGrind.App.Tests compiles and tests it.

/// A reply's text cut into prose and code blocks, the blocks numbered as `CodebaseReply.CodeBlocks` numbers them.
public abstract record CodebaseReplySegments
{
    private CodebaseReplySegments() { }

    public sealed record Text(string Value) : CodebaseReplySegments;
    public sealed record Code(string Value, int Index) : CodebaseReplySegments;

    public static List<CodebaseReplySegments> Split(string text)
    {
        var output = new List<CodebaseReplySegments>();
        var prose = new List<string>();
        var code = new List<string>();
        string? fence = null;
        var index = 0;
        void FlushProse()
        {
            var joined = string.Join("\n", prose).Trim('\n');
            if (joined.Length > 0) output.Add(new Text(joined));
            prose = [];
        }
        foreach (var line in text.Split('\n'))
        {
            var trimmed = line.TrimStart(' ');
            if (fence is { } open)
            {
                if (trimmed.StartsWith(open, StringComparison.Ordinal))
                {
                    output.Add(new Code(string.Join("\n", code), index));
                    index += 1;
                    code = [];
                    fence = null;
                }
                else
                {
                    code.Add(line);
                }
            }
            else if (trimmed.StartsWith("```", StringComparison.Ordinal) || trimmed.StartsWith("~~~", StringComparison.Ordinal))
            {
                FlushProse();
                fence = trimmed[..3];
            }
            else
            {
                prose.Add(line);
            }
        }
        if (fence is not null) output.Add(new Code(string.Join("\n", code), index)); else FlushProse();
        return output;
    }
}

/// What the Codebase output draws for one test and one run, as words: the Mac's `CodebaseOutput` statics.
public sealed partial class CodebaseOutput
#if !OG_PURE
    : UserControl
#endif
{
    public const int LinesPerPhase = 4;

    /// Whether the output has anything to say: a run going, a run or a Submit to report, or why Submit couldn't judge.
    public static bool HasNews(bool isRunningCode, CodebaseRoom codebase) =>
        isRunningCode || codebase.Session.LastRun is not null || codebase.Session.Submission is not null || codebase.SubmitProblem is not null;

    /// A phase's failing tests, examples and large ones, in the order they ran: they come first and are open.
    public static List<CodebaseOutputRow.Test> Failing(CodebaseOutputRow row) =>
        row.Tests.Where(t => t.Kind != CodebaseOutputRow.Test.KindType.Hidden && !t.Passed).ToList();

    /// Large tests that passed: a number, a time against the limit, always on show.
    public static List<CodebaseOutputRow.Test> PassedLarge(CodebaseOutputRow row) =>
        row.Tests.Where(t => t.Kind == CodebaseOutputRow.Test.KindType.Large && t.Passed).ToList();

    public static List<CodebaseOutputRow.Test> PassedExamples(CodebaseOutputRow row) =>
        row.Tests.Where(t => t.Kind == CodebaseOutputRow.Test.KindType.Example && t.Passed).ToList();

    public static List<string> ExampleLines(CodebaseOutputRow.Test test)
    {
        var lines = new List<string> { test.Name + (test.Failure is { } failure ? $" · {failure.Label}" : "") };
        if (test.Example is { } example)
        {
            lines.Add($"input    {example.Input}");
            lines.Add($"expected {example.Output}");
        }
        if (test.Actual is { } actual) lines.Add($"got      {actual}");
        if (test.Error is { } error) lines.Add(error);
        return lines;
    }

    /// The hidden tests of a phase, as a count: their ids name the edges they check.
    public static string? HiddenLine(CodebaseOutputRow row)
    {
        var hidden = row.Tests.Where(t => t.Kind == CodebaseOutputRow.Test.KindType.Hidden).ToList();
        return hidden.Count == 0 ? null : $"Hidden tests: {hidden.Count(t => t.Passed)} of {hidden.Count} passed";
    }

    /// "Large test 2 · 1.4 s of 4.0 s" when it passed, and why when it didn't: "Large test 2 · wrong answer", "Large test 1 · too slow · over
    /// 4.0 s". What it held is never said; only how it ended.
    public static string LargeLine(CodebaseOutputRow.Test test)
    {
        if (!test.Passed) return $"{test.Name} · {Reason(test)}";
        return Time(test) is { } time ? $"{test.Name} · {time}" : test.Name;
    }

    /// Why a test failed, in a few words: the cause, and for a large test that ran, how long it took against its limit, so a wrong answer at
    /// 3.9 s of 4.0 s still says how near the limit it was. A time of nothing (a runner that didn't measure) is left out.
    public static string Reason(CodebaseOutputRow.Test test)
    {
        var why = test.Failure ?? (test.TimedOut ? CodebaseTestFailure.Slow : CodebaseTestFailure.Wrong);
        if (test.Kind != CodebaseOutputRow.Test.KindType.Large) return why.Label;
        var limit = test.LimitMs is { } l ? Seconds(l) : null;
        var took = test.TimeMs is { } t && t > 0 ? Seconds(t) : null;
        if (why == CodebaseTestFailure.Slow)
        {
            if (limit is null) return why.Label;
            // A test stopped at its limit took about as long as the limit; only a longer time is worth saying.
            var over = test.TimeMs is { } ms && ms > (test.LimitMs ?? 0);
            return $"{why.Label} · " + (over ? $"{took ?? ""}, over {limit}" : $"over {limit}");
        }
        if (took is null) return why.Label;
        return $"{why.Label} · {took}" + (limit is null ? "" : $" of {limit}");
    }

    /// A large test's time against its limit: "1.4 s of 4 s", or that it ran out.
    public static string? Time(CodebaseOutputRow.Test test)
    {
        if (test.TimeMs is not { } ms) return null;
        var limit = test.LimitMs is { } l ? $" of {Seconds(l)}" : "";
        return test.TimedOut ? $"ran out of time{(limit.Length == 0 ? "" : $" ({Seconds(test.LimitMs ?? 0)})")}" : $"{Seconds(ms)}{limit}";
    }

    public static string Seconds(double ms) =>
        ms >= 10_000 ? string.Create(CultureInfo.InvariantCulture, $"{ms / 1000:0} s") : string.Create(CultureInfo.InvariantCulture, $"{ms / 1000:0.0} s");

    /// The headline over a run: how many tests passed, and what the run opened.
    public static string Headline(CodebaseRoom codebase, CodebaseRun run, int passed, int total)
    {
        var (count, follow) = HeadlineParts(codebase, run, passed, total);
        return follow is null ? count : $"{count}. {follow}";
    }

    /// The headline's count ("All 12 tests passed", "9 of 12 tests passed") and the sentence after it, if the room has one.
    public static (string Count, string? Follow) HeadlineParts(CodebaseRoom codebase, CodebaseRun run, int passed, int total)
    {
        switch (run.Result.Status)
        {
            case RunResult.StatusType.CompileError: return ("The project didn't compile or load.", null);
            case RunResult.StatusType.Unavailable: return (run.Result.Message ?? "This language can't run here.", null);
            case RunResult.StatusType.InternalError: return (run.Result.Message ?? "The run didn't finish.", null);
        }
        var count = run.Result.Status == RunResult.StatusType.Passed && total > 0 && passed == total
            ? (total == 1 ? "The test passed" : $"All {total} tests passed")
            : $"{passed} of {Format.Count(total, "test")} passed";
        // The large tests come with the hidden ones, and Finish can't judge without them.
        if (codebase.Question.TestsMissing) return (count, "The hidden and large tests aren't downloaded yet, so Finish can't judge them.");
        if (codebase.JustOpened is { } opened) return (count, $"{opened.Title} is open.");
        // A run of the round judged no hidden test: passing it isn't passing the phases.
        if (codebase.Session.Progress.IsComplete && codebase.Format != CodebaseFormat.Assessment) return (count, "Every phase is open. Finish runs the hidden tests.");
        if (codebase.Session.Progress.IsComplete) return (count, "Submit when you're ready.");
        return (count, null);
    }

    /// Every word the output draws for a run, in order: what a test reads to check that nothing held back is on screen. The view draws its
    /// text from the same functions.
    public static List<string> DrawnText(CodebaseRoom codebase, CodebaseRun run)
    {
        var rows = CodebaseRoom.Rows(run, codebase.Question, codebase.Session.Language);
        var text = new List<string> { Headline(codebase, run, rows.Sum(r => r.Passed), rows.Sum(r => r.Tests.Count)) };
        foreach (var row in rows)
        {
            text.Add($"{row.Title} {row.Passed}/{row.Tests.Count}");
            foreach (var test in Failing(row).Take(LinesPerPhase))
                text.AddRange(test.Kind == CodebaseOutputRow.Test.KindType.Large ? [LargeLine(test)] : ExampleLines(test));
            if (HiddenLine(row) is { } hidden) text.Add(hidden);
            text.AddRange(PassedLarge(row).Select(LargeLine));
        }
        var printed = CodebaseRoom.Printed(run);
        if (printed.Length > 0) text.Add(printed);
        return text;
    }

    /// What Submit says once it has judged: how many of the hidden tests passed.
    public static string SubmissionLine(CodebaseRun submission)
    {
        var hidden = submission.Dossier.Tests.Where(t => !t.Visible).Select(t => t.Id).ToHashSet();
        var cases = submission.Result.TestedCases.Where(c => hidden.Contains(c.TestID)).ToList();
        var passed = cases.Count(c => c.Passed);
        return submission.Result.Status.RanTests
            ? $"Submitted: {passed} of {Format.Count(cases.Count, "hidden test")} passed."
            : $"Submitted: the project didn't run. {submission.Result.Message ?? ""}";
    }

    /// "Output (3 lines)": a test's disclosure; "Output (200+ lines)" when it was cut.
    public static string OutputLabel(string output)
    {
        var lines = output.Split('\n');
        var cut = lines[^1].StartsWith("[… ", StringComparison.Ordinal);
        var count = lines.Length - (cut ? 1 : 0);
        return $"Output ({count}{(cut ? "+" : "")} {(count == 1 && !cut ? "line" : "lines")})";
    }
}

/// The task pane's words: the brief and the phases open so far, the newest first, and the tabs' words while there are explain questions.
public sealed partial class CodebaseTaskContent
#if !OG_PURE
    : UserControl
#endif
{
    /// "The brief", or "Questions 1/3" (after the explain step, "Your answers 3/3").
    public static string TabTitle(CodebaseTaskTab tab, CodebaseRoom codebase) =>
        CodebaseExplain.TabTitle(tab, codebase.AnsweredCount, codebase.QuestionCount, codebase.AnswersDue);

    /// A brief's first sentence or line.
    public static string FirstLine(string brief)
    {
        var line = brief.Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? brief;
        return line.Trim(' ', '\t');
    }

    /// The card at the brief's end while the answers are due: what comes next, the files the brief names, and the way there.
    public static (string Title, string Line)? NextCard(CodebaseRoom codebase)
    {
        if (!codebase.AnswersDue || CodebaseExplain.Step(codebase.Session.Progress) is not { } step || codebase.Session.Progress.Current is not { } current) return null;
        var files = CodebaseExplain.FilesNamed(current.Brief, codebase.Session.Project.Files.Keys);
        return CodebaseExplain.NextCard(step, codebase.QuestionCount, files);
    }

    /// What the room has told the person: the brief, the phase open now with its brief, and the earlier ones under it. Nothing of a locked phase.
    public static string Markdown(CodebaseRoom codebase)
    {
        var progress = codebase.Session.Progress;
        var parts = new List<string>();
        if (progress.Current is { } current) parts.Add($"## {current.Title}\n\n{current.Brief}");
        foreach (var earlier in progress.Open.SkipLast(1).Reverse()) parts.Add($"### Earlier: {earlier.Title}\n\n{earlier.Brief}");
        parts.Add("### The project\n\n" + codebase.Question.Statement);
        return string.Join("\n\n", parts);
    }
}

/// The assistant's words that the panel and its tests share.
public sealed partial class CodebaseAssistantPanel
#if !OG_PURE
    : UserControl
#endif
{
    /// What the assistant can't see, under its header: it has asked twice for a test result it could never have had. In an Interview it also
    /// says the interviewer sees what is asked of it (2 Dec).
    public static string SightLine(string? interviewer) => interviewer is null
        ? "It sees the code and what you attach, not runs or test results unless you attach them."
        : $"Sees the code and what you attach, not runs or test results unless you attach them. {interviewer} sees what you ask here.";

    public static string RightsLine(CodebaseFormat format)
    {
        const string basis = "The assistant looks things up in the files as they are now and can't edit them. Copy what you want and paste it yourself.";
        return format.Assistant?.CodeBlockLines is { } lines ? $"{basis} In an assessment it explains and gives hints, never the fix, and its code is syntax of at most {lines} lines." : basis;
    }
}

#if !OG_PURE

// MARK: - Tests view

/// The open phases' example tests, read-only, where the editor is. Hidden and large tests never appear.
public sealed partial class CodebaseTestsView : UserControl
{
    private readonly CodebaseRoom codebase;
    private string? drawnFor;

    public CodebaseTestsView(CodebaseRoom codebase)
    {
        this.codebase = codebase;
        Background = Palette.Panel;
        IsTabStop = false;
        Draw();
        Loaded += (_, _) => { codebase.PropertyChanged -= Changed; codebase.PropertyChanged += Changed; Draw(); };
        Unloaded += (_, _) => codebase.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Draw();

    private void Draw()
    {
        var phases = string.Join(", ", codebase.Session.Progress.Open.Where(p => p.Kind.HasTests).Select(p => p.Title));
        var markdown = $"Example tests of {(phases.Length == 0 ? "the open phases" : phases)}. Read-only: they are what Run checks, with a "
            + "scale phase's large tests. Finish also judges the hidden tests.";
        var examples = codebase.VisibleExamples;
        var key = markdown + "|" + string.Join(",", examples.Select(e => e.Input));
        if (key == drawnFor) return;
        drawnFor = key;
        Content = new StatementView(new StatementContent(markdown: markdown) { Examples = examples }, StatementHTML.Style.Pane);
    }
}

// MARK: - The task

/// The task column. While the question has explain questions it has two tabs, The brief and the questions, and the chosen one has the whole
/// height under them, in Read mode too. Without explain questions it is the brief alone.
public sealed partial class CodebaseTaskContent
{
    private readonly PracticeModel model;
    private readonly CodebaseRoom codebase;
    private readonly ContentPresenter trackHost = new() { HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(20, 0, 20, 10) };
    private readonly ContentPresenter body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly Grid tabbed = new();
    /// The questions, made once: switching tabs keeps what is typed and where the cursor was.
    private CodebaseExplainAnswers? answers;
    private string? drawnFor;
    private string? trackFor;
    private string? bodyFor;

    public CodebaseTaskContent(PracticeModel model, CodebaseRoom codebase)
    {
        this.model = model;
        this.codebase = codebase;
        IsTabStop = false;
        tabbed.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        tabbed.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        tabbed.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        tabbed.Children.Add(trackHost);
        var rule = Hairline.Make();
        Grid.SetRow(rule, 1);
        tabbed.Children.Add(rule);
        Grid.SetRow(body, 2);
        tabbed.Children.Add(body);
        Draw();
        Loaded += (_, _) => { codebase.PropertyChanged -= Changed; codebase.PropertyChanged += Changed; Draw(); };
        Unloaded += (_, _) => codebase.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Draw();

    private void Draw()
    {
        var markdown = Markdown(codebase);
        if (codebase.QuestionCount == 0)
        {
            if (drawnFor == markdown) return;
            drawnFor = markdown;
            trackFor = bodyFor = null;
            Content = new StatementView(new StatementContent(markdown: markdown, overview: model.Overview), StatementHTML.Style.Pane);
            return;
        }
        if (drawnFor != "tabbed")
        {
            drawnFor = "tabbed";
            Content = tabbed;
        }
        var tab = codebase.TaskTab;
        // The track's words carry the count, so it is made again as answers come; the answers' own field is never touched by it.
        var trackKey = $"{TabTitle(CodebaseTaskTab.Brief, codebase)}|{TabTitle(CodebaseTaskTab.Questions, codebase)}|{tab}";
        if (trackKey != trackFor)
        {
            trackFor = trackKey;
            trackHost.Content = ChoiceTrack.Make(new List<CodebaseTaskTab> { CodebaseTaskTab.Brief, CodebaseTaskTab.Questions }, tab, codebase.ChooseTab, t => TabTitle(t, codebase));
        }
        var card = NextCard(codebase);
        var bodyKey = tab == CodebaseTaskTab.Brief ? $"brief|{markdown}|{card?.Title}|{card?.Line}" : "questions";
        if (bodyKey == bodyFor) return;
        bodyFor = bodyKey;
        if (tab == CodebaseTaskTab.Questions)
        {
            body.Content = answers ??= new CodebaseExplainAnswers(model, codebase);
            return;
        }
        var brief = new Grid();
        brief.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        brief.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        brief.Children.Add(new StatementView(new StatementContent(markdown: markdown, overview: model.Overview), StatementHTML.Style.Pane));
        if (card is { } next)
        {
            var row = Ui.Column(0, Hairline.Make(), NextCardRow(next.Title, next.Line));
            Grid.SetRow(row, 1);
            brief.Children.Add(row);
        }
        body.Content = brief;
    }

    private FrameworkElement NextCardRow(string title, string line)
    {
        var heading = Ui.Text(title, 13, Palette.Label, FontWeights.SemiBold);
        heading.TextWrapping = TextWrapping.Wrap;
        var words = Ui.Text(line, 12, Palette.Label3);
        words.TextWrapping = TextWrapping.Wrap;
        var arrow = Ui.Image("arrow.right", 10.5, Palette.OnAccent);
        arrow.ClearValue(TextBlock.ForegroundProperty);
        var go = new OpenGrindButton(Ui.Row(6, OpenGrindButton.Words("Go to the questions", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small), arrow),
            OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small) { VerticalAlignment = VerticalAlignment.Center };
        go.Click += (_, _) => codebase.ChooseTab(CodebaseTaskTab.Questions);
        var row = new Grid { Padding = new Thickness(20, 12, 20, 12), ColumnSpacing = 12, Background = Palette.Raised };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(Ui.Column(3, heading, words));
        Grid.SetColumn(go, 1);
        row.Children.Add(go);
        return row;
    }
}

/// The explain questions as numbered cards, one open at a time, under a banner while the answers are due and over a footer with Submit. Typed
/// answers are drafts in the room until Submit saves them all, which opens the next phase. After it an edited answer has Save changes; On your own
/// offers Reveal per question, as a card's Reveal does, and With AI keeps the key for the review.
///
/// The cards are made again only when what they show has changed (the open card, a closed card's answer, what is saved or revealed). Typing in
/// the open card, a citation added to it and a new selection change its parts in place, so the cursor stays where it is.
public sealed partial class CodebaseExplainAnswers : UserControl
{
    private readonly PracticeModel model;
    private readonly CodebaseRoom codebase;
    private readonly StackPanel column = new() { Spacing = 10, Padding = new Thickness(16) };
    private readonly ContentPresenter footer = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private string? drawnFor;
    private string? footerFor;
    /// The open card's parts that follow the typing.
    private TextBox? box;
    private string? boxFor;
    private ContentPresenter? chipsHost;
    private string? chipsFor;
    private OpenGrindButton? citeButton;
    private Action? syncSave;

    public CodebaseExplainAnswers(PracticeModel model, CodebaseRoom codebase)
    {
        this.model = model;
        this.codebase = codebase;
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.Children.Add(new ScrollViewer { Content = column, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled });
        var rule = Hairline.Make();
        Grid.SetRow(rule, 1);
        grid.Children.Add(rule);
        Grid.SetRow(footer, 2);
        grid.Children.Add(footer);
        Content = grid;
        IsTabStop = false;
        Draw();
        Loaded += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            codebase.PropertyChanged += Changed;
            model.PropertyChanged -= ModelChanged;
            model.PropertyChanged += ModelChanged;
            Draw();
        };
        Unloaded += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            model.PropertyChanged -= ModelChanged;
        };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Draw();

    private void ModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PracticeModel.IsFinished)) Draw();
    }

    private void Draw()
    {
        var ids = codebase.QuestionIDs;
        var answered = codebase.AnsweredIDs.ToHashSet();
        var due = codebase.AnswersDue;
        var open = codebase.OpenQuestion;
        var texts = codebase.AnswerTexts;
        var saved = codebase.Session.Progress.Answers;
        var step = CodebaseExplain.Step(codebase.Session.Progress);
        var key = string.Join("|", ids.Select(id => id == open
                ? $"{id}:open:{saved.GetValueOrDefault(id)}:{codebase.Session.RevealedKeys.GetValueOrDefault(id)}:{(due ? CodebaseExplain.Next(id, ids, answered) : null)}"
                : $"{id}:{texts.GetValueOrDefault(id)}"))
            + $"|{due}|{codebase.KeyProblem}|{model.IsFinished}|{step?.Number}";
        if (key != drawnFor)
        {
            var hadFocus = box is { FocusState: not FocusState.Unfocused };
            drawnFor = key;
            column.Children.Clear();
            box = null;
            boxFor = null;
            chipsHost = null;
            chipsFor = null;
            citeButton = null;
            syncSave = null;
            if (due && step is not null) column.Children.Add(Banner(step, ids.Count));
            var questions = codebase.Session.OpenQuestions;
            for (var i = 0; i < questions.Count; i++)
            {
                var question = questions[i];
                column.Children.Add(question.Id == open ? OpenCard(question, i + 1, due, ids, answered) : ClosedCard(question, i + 1, answered.Contains(question.Id)));
            }
            if (codebase.KeyProblem is { } problem)
            {
                var words = Ui.Text(problem, 12, Palette.Negative);
                words.TextWrapping = TextWrapping.Wrap;
                column.Children.Add(words);
            }
            // A card opened by Next question, Ctrl+Enter or Ctrl+L takes the typing.
            if (hadFocus && box is { } next) next.Loaded += (_, _) => next.Focus(FocusState.Programmatic);
        }
        Refresh(ids, answered, due, step);
    }

    /// What follows the typing: the open field's text when a citation was added to it, its chips, Cite and Save, and the footer.
    private void Refresh(List<string> ids, HashSet<string> answered, bool due, CodebaseExplain.StepType? step)
    {
        if (citeButton is not null) Sheet.Enable(citeButton, codebase.Selection is not null && !model.IsFinished);
        if (box is { } field && boxFor is { } id)
        {
            var text = codebase.AnswerTexts.GetValueOrDefault(id) ?? "";
            if (field.Text != text)
            {
                field.Text = text;
                field.SelectionStart = text.Length;
            }
            var citations = codebase.Citations(id);
            var chipsKey = string.Join(",", citations.Select(c => $"{c.Path} {c.First}-{c.Last}"));
            if (chipsHost is not null && chipsKey != chipsFor)
            {
                chipsFor = chipsKey;
                chipsHost.Content = citations.Count == 0 ? null : Chips(citations);
                chipsHost.Visibility = citations.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
            }
            syncSave?.Invoke();
        }
        var footerKey = $"{string.Join(",", ids.Select(answered.Contains))}|{due}|{model.IsFinished}|{step?.Number}";
        if (footerKey == footerFor) return;
        footerFor = footerKey;
        footer.Content = Footer(due, ids, answered, step);
    }

    /// "Step 1 of 3: answer these to go on." and what Submit opens, in the accent's tint, with the step's pace.
    private static FrameworkElement Banner(CodebaseExplain.StepType step, int questions)
    {
        var (lead, words) = CodebaseExplain.Banner(step, questions);
        var text = Ui.Text("", 12.5, Palette.Label);
        text.TextWrapping = TextWrapping.Wrap;
        text.Inlines.Add(new Run { Text = lead, FontWeight = FontWeights.SemiBold });
        text.Inlines.Add(new Run { Text = " " + words });
        if (step.Minutes is { } pace) text.Inlines.Add(new Run { Text = "  " + pace, FontFamily = Typefaces.Mono, FontSize = 11, Foreground = Palette.AccentText });
        return new Border { Padding = new Thickness(12, 10, 12, 10), CornerRadius = new CornerRadius(10), Background = Palette.AccentTint, Child = text };
    }

    /// A green check once it has text, the open card's accent number, or a grey number not started.
    private static FrameworkElement Marker(int number, bool answered, bool open)
    {
        var circle = new Border { Width = 18, Height = 18, CornerRadius = new CornerRadius(9), VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 1, 0, 0) };
        FrameworkElement mark;
        if (open)
        {
            circle.Background = Palette.AccentColor;
            mark = Ui.Text($"{number}", 10.5, Palette.OnAccent, FontWeights.SemiBold, mono: true);
        }
        else if (answered)
        {
            circle.Background = Palette.PositiveFill;
            var check = Ui.Image("checkmark", 9, Palette.Positive);
            check.FontWeight = FontWeights.Bold;
            mark = check;
        }
        else
        {
            circle.BorderBrush = Palette.Line2;
            circle.BorderThickness = new Thickness(1.5);
            mark = Ui.Text($"{number}", 10, Palette.Label3, FontWeights.SemiBold, mono: true);
        }
        mark.HorizontalAlignment = HorizontalAlignment.Center;
        mark.VerticalAlignment = VerticalAlignment.Center;
        circle.Child = mark;
        return circle;
    }

    /// A closed card: the question, and once it has text the answer's first lines and its citations. A click opens it.
    private FrameworkElement ClosedCard(CodebaseExplainQuestion question, int number, bool answered)
    {
        var title = Ui.Text(question.Question, 12.5, answered ? Palette.Label : Palette.Label2, answered ? FontWeights.SemiBold : FontWeights.Medium);
        title.TextWrapping = TextWrapping.Wrap;
        var head = new Grid { ColumnSpacing = 9 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.Children.Add(Marker(number, answered, open: false));
        Grid.SetColumn(title, 1);
        head.Children.Add(title);
        if (!answered)
        {
            var notStarted = Ui.Text("Not started", 11, Palette.Label3);
            Grid.SetColumn(notStarted, 2);
            head.Children.Add(notStarted);
        }
        var parts = Ui.Column(6, head);
        if (answered)
        {
            var text = Ui.Text((codebase.AnswerTexts.GetValueOrDefault(question.Id) ?? "").Trim(), 12.5, Palette.Label2);
            text.TextWrapping = TextWrapping.Wrap;
            text.MaxLines = 2;
            text.TextTrimming = TextTrimming.CharacterEllipsis;
            text.Margin = new Thickness(27, 0, 0, 0);
            parts.Children.Add(text);
            var citations = codebase.Citations(question.Id);
            if (citations.Count > 0)
            {
                var chips = Chips(citations);
                chips.Margin = new Thickness(27, 0, 0, 0);
                parts.Children.Add(chips);
            }
        }
        var card = new Border
        {
            Padding = new Thickness(12, 10, 12, 10), CornerRadius = new CornerRadius(10), Background = answered ? Palette.Raised : Palette.Panel,
            BorderBrush = Palette.Line, BorderThickness = new Thickness(1), Child = parts,
        };
        card.Tapped += (_, _) => codebase.OpenCard(question.Id);
        card.Help(answered ? "Open this answer" : "Answer this question");
        AutomationProperties.SetName(card, $"Question {number}, {(answered ? "answered" : "not started")}: {question.Question}");
        return card;
    }

    /// The open card: the question as the field's label, the field (Enter adds a line), its citations, Cite and Next question; after Submit,
    /// Save changes, and On your own's Reveal and key.
    private FrameworkElement OpenCard(CodebaseExplainQuestion question, int number, bool due, List<string> ids, HashSet<string> answered)
    {
        var saved = codebase.Session.Progress.Answers.GetValueOrDefault(question.Id);
        string Draft() => codebase.AnswerDrafts.GetValueOrDefault(question.Id) ?? saved ?? "";
        var label = Ui.Text(question.Question, 13, Palette.Label, FontWeights.SemiBold);
        label.TextWrapping = TextWrapping.Wrap;
        var head = new Grid { ColumnSpacing = 9 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.Children.Add(Marker(number, answered: false, open: true));
        Grid.SetColumn(label, 1);
        head.Children.Add(label);

        var field = new PromptedField(question.Question, "A few sentences in your own words", well: false);
        var input = field.Box;
        input.AcceptsReturn = true;
        input.TextWrapping = TextWrapping.Wrap;
        input.MinHeight = 5 * 17;
        input.MaxHeight = 14 * 17;
        input.Text = Draft();
        input.IsEnabled = !model.IsFinished;
        box = input;
        boxFor = question.Id;
        var well = new Border { Padding = new Thickness(10, 8, 10, 8), CornerRadius = new CornerRadius(9), Background = Palette.Sunken, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), Child = field };
        input.GotFocus += (_, _) => { well.BorderBrush = Palette.AccentColor; well.BorderThickness = new Thickness(1.5); };
        input.LostFocus += (_, _) => { well.BorderBrush = Palette.Line; well.BorderThickness = new Thickness(1); };
        input.TextChanged += (_, _) => { codebase.SetDraft(question.Id, input.Text); model.ScheduleCodebaseKeep(); };
        input.PreviewKeyDown += (_, e) =>
        {
            if (e.Key != VirtualKey.Enter) return;
            var control = Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Control).HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);
            if (!control) return;
            e.Handled = true;
            model.ExplainCommandReturn(question.Id);
        };

        chipsHost = new ContentPresenter { HorizontalContentAlignment = HorizontalAlignment.Left, Visibility = Visibility.Collapsed };
        var plus = Ui.Image("plus", 10, Palette.Label2);
        plus.ClearValue(TextBlock.ForegroundProperty);
        var cite = new OpenGrindButton(Ui.Row(6, plus, OpenGrindButton.Words("Cite the selected lines", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), new KeyHint(KeyHint.Windows("⌘L"))),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
        cite.Click += (_, _) => model.CiteSelection();
        cite.Help("Select lines in the code, then cite them in this answer (Ctrl+L)");
        citeButton = cite;
        // Cite has a row of its own and Next question one under it, at the right: side by side they don't fit the column's usual 380, and Next
        // question was cut off.
        cite.HorizontalAlignment = HorizontalAlignment.Left;
        var parts = Ui.Column(9, well, chipsHost, cite);
        if (due && CodebaseExplain.Next(question.Id, ids, answered) is { } next)
        {
            var chevron = Ui.Image("chevron.right", 10, Palette.Label2);
            chevron.ClearValue(TextBlock.ForegroundProperty);
            var go = new OpenGrindButton(Ui.Row(5, OpenGrindButton.Words("Next question", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), chevron),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            go.Click += (_, _) => codebase.OpenCard(next);
            go.Help("Open the next question (Ctrl+Enter in the box goes to the next one with no answer)");
            go.HorizontalAlignment = HorizontalAlignment.Right;
            parts.Children.Add(go);
        }
        if (!due) parts.Children.Add(SaveRow(question, saved, Draft));
        if (codebase.Session.RevealedKeys.GetValueOrDefault(question.Id) is { } key)
        {
            var text = Ui.Text(key, 12.5, Palette.Label);
            text.TextWrapping = TextWrapping.Wrap;
            text.IsTextSelectionEnabled = true;
            parts.Children.Add(new Border
            {
                Padding = new Thickness(12), CornerRadius = new CornerRadius(8), Background = Palette.Raised, Child = Ui.Column(4, new SectionLabel("A good answer"), text),
            });
        }
        parts.Margin = new Thickness(27, 0, 0, 0);
        return new Border
        {
            Padding = new Thickness(12), CornerRadius = new CornerRadius(10), Background = Palette.Panel, BorderBrush = Palette.AccentRing, BorderThickness = new Thickness(1.5),
            Child = Ui.Column(9, head, parts),
        };
    }

    /// After Submit: Save changes while the answer differs from what is saved, Saved once it doesn't, and On your own's Reveal.
    private FrameworkElement SaveRow(CodebaseExplainQuestion question, string? saved, Func<string> draft)
    {
        var save = new OpenGrindButton(OpenGrindButton.Words(saved is null ? "Save answer" : "Save changes", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
        save.Click += (_, _) => model.SaveExplainAnswer(question.Id);
        save.Help("Save this answer (Ctrl+Enter in the box)");
        var tick = Ui.Row(5, Ui.Image("checkmark", 10, Palette.Label3), Ui.Text("Saved", 11.5, Palette.Label3));
        tick.VerticalAlignment = VerticalAlignment.Center;
        syncSave = () =>
        {
            var changed = draft() != (saved ?? "");
            Sheet.Enable(save, !(model.IsFinished || (!changed && saved is not null) || draft().Trim().Length == 0));
            tick.Visibility = saved is not null && !changed ? Visibility.Visible : Visibility.Collapsed;
        };
        syncSave();
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(save);
        Grid.SetColumn(tick, 1);
        row.Children.Add(tick);
        if (codebase.Format == CodebaseFormat.OnYourOwn && saved is not null && !codebase.Session.RevealedKeys.ContainsKey(question.Id))
        {
            var reveal = new OpenGrindButton(OpenGrindButton.Words("Reveal", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            reveal.Click += (_, _) => model.RevealExplainKey(question.Id);
            reveal.Help("Show a good answer, now that you have written yours");
            Grid.SetColumn(reveal, 3);
            row.Children.Add(reveal);
        }
        return row;
    }

    /// An answer's citations as chips; a click opens the file with the lines selected.
    private FrameworkElement Chips(List<CodebaseLines> citations)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        foreach (var lines in citations)
        {
            var words = Ui.Text(lines.Reference, 11, Palette.AccentText, FontWeights.Medium, mono: true);
            words.VerticalAlignment = VerticalAlignment.Center;
            var chip = new PlainButton { Content = new Border { Height = 20, Padding = new Thickness(7, 0, 7, 0), CornerRadius = new CornerRadius(6), Background = Palette.AccentTint, Child = words } };
            var target = lines;
            chip.Click += (_, _) => model.OpenCitation(target);
            // A chip on a closed card opens the file, not the card.
            chip.Tapped += (_, e) => e.Handled = true;
            chip.Help($"Open {lines.Path} at {lines.Span}");
            row.Children.Add(chip);
        }
        return new ScrollViewer
        {
            Content = row, HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
            HorizontalScrollMode = ScrollMode.Enabled, VerticalScrollMode = ScrollMode.Disabled,
        };
    }

    /// The progress, one segment a question, and while the answers are due the filled Submit with what is left under it.
    private FrameworkElement Footer(bool due, List<string> ids, HashSet<string> answered, CodebaseExplain.StepType? step)
    {
        var segments = new Grid { ColumnSpacing = 4, VerticalAlignment = VerticalAlignment.Center };
        for (var i = 0; i < ids.Count; i++)
        {
            segments.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var bar = new Border
            {
                Height = 5, CornerRadius = new CornerRadius(2.5),
                Background = answered.Contains(ids[i]) ? (due ? Palette.AccentColor : Palette.Positive) : Palette.FillStrong,
            };
            Grid.SetColumn(bar, i);
            segments.Children.Add(bar);
        }
        var count = Ui.Text(CodebaseExplain.ProgressLine(answered.Count, ids.Count), 12, Palette.Label2, FontWeights.Medium);
        count.VerticalAlignment = VerticalAlignment.Center;
        var top = new Grid { ColumnSpacing = 10 };
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        top.Children.Add(segments);
        Grid.SetColumn(count, 1);
        top.Children.Add(count);
        var parts = Ui.Column(9, top);
        if (due)
        {
            var label = Ui.Row(8, OpenGrindButton.Words(CodebaseExplain.SubmitTitle(step, ids.Count), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium),
                new KeyHint(KeyHint.Windows("⌘↩"), KeyHint.StyleKind.OnAccent));
            var submit = new OpenGrindButton(label, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium) { HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Stretch };
            submit.Click += (_, _) => model.SubmitExplainAnswers();
            submit.Help("Save every answer and go on (Ctrl+Enter in an answer once each has one)");
            Sheet.Enable(submit, answered.Count == ids.Count && !model.IsFinished);
            parts.Children.Add(submit);
        }
        var note = Ui.Text(CodebaseExplain.Footnote(ids.Count - answered.Count, due), 11.5, Palette.Label3);
        note.TextWrapping = TextWrapping.Wrap;
        note.TextAlignment = TextAlignment.Center;
        note.HorizontalAlignment = HorizontalAlignment.Center;
        parts.Children.Add(note);
        parts.Padding = new Thickness(16, 12, 16, 14);
        return parts;
    }
}

/// Under the code while lines are selected: which lines, "Cite in question 3 Ctrl+L" while a question's card is open, and With AI "Ask the
/// assistant Ctrl+K" in violet. A row of its own under the editor, never over it, and only when it offers something.
public sealed partial class CodebaseSelectionRow : UserControl
{
    private readonly PracticeModel model;
    private readonly CodebaseRoom codebase;
    private string? drawnFor;

    public CodebaseSelectionRow(PracticeModel model, CodebaseRoom codebase)
    {
        this.model = model;
        this.codebase = codebase;
        IsTabStop = false;
        Draw();
        Loaded += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            codebase.PropertyChanged += Changed;
            model.PropertyChanged -= Changed;
            model.PropertyChanged += Changed;
            Draw();
        };
        Unloaded += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            model.PropertyChanged -= Changed;
        };
    }

    /// Whether the row is there: lines are selected in the editor on screen, and there is a question to cite them in or an assistant.
    public static bool Shows(PracticeModel model, CodebaseRoom codebase) =>
        codebase.Selection is not null && !codebase.ShowsTests && !model.IsFinished && (codebase.CanCite || codebase.Format.WithAI);

    private void Changed(object? sender, PropertyChangedEventArgs e) => Draw();

    private void Draw()
    {
        var shows = Shows(model, codebase);
        var key = shows ? $"{codebase.Selection}|{codebase.CanCite}|{codebase.OpenQuestionNumber}" : "";
        if (key == drawnFor) return;
        drawnFor = key;
        if (!shows || codebase.Selection is not { } lines)
        {
            Content = null;
            Visibility = Visibility.Collapsed;
            return;
        }
        Visibility = Visibility.Visible;
        var link = Ui.Image("link", 11, Palette.Label3);
        link.FontWeight = FontWeights.SemiBold;
        var words = Ui.Text(CodebaseExplain.SelectionLine(lines), 12, Palette.Label2);
        words.MaxLines = 1;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { Height = 40, Padding = new Thickness(14, 0, 14, 0), ColumnSpacing = 10, Background = Palette.Sunken };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(link);
        Grid.SetColumn(words, 1);
        row.Children.Add(words);
        if (codebase.CanCite && codebase.OpenQuestionNumber is { } number)
        {
            var cite = new OpenGrindButton(Ui.Row(6, OpenGrindButton.Words($"Cite in question {number}", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
                new KeyHint(KeyHint.Windows("⌘L"))), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small) { VerticalAlignment = VerticalAlignment.Center };
            cite.Click += (_, _) => model.CiteSelection();
            cite.Help($"Add {lines.Reference} to your answer to question {number}");
            Grid.SetColumn(cite, 2);
            row.Children.Add(cite);
        }
        if (codebase.Format.WithAI)
        {
            var sparkles = Ui.Image("sparkles", 10.5, Palette.Violet);
            sparkles.FontWeight = FontWeights.SemiBold;
            var askWords = OpenGrindButton.Words("Ask the assistant", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            askWords.Foreground = Palette.Violet;
            var ask = new OpenGrindButton(Ui.Row(6, sparkles, askWords, new KeyHint(KeyHint.Windows("⌘K"), color: Palette.Violet)),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { VerticalAlignment = VerticalAlignment.Center };
            ask.Click += (_, _) => model.AskAboutSelection();
            ask.Help($"Ask the assistant about {lines.Reference}");
            Grid.SetColumn(ask, 3);
            row.Children.Add(ask);
        }
        Content = Ui.Column(0, Hairline.Make(), row);
    }
}

/// On your own's problem panel: the format, then the task.
public sealed partial class CodebaseTaskPane : UserControl
{
    public CodebaseTaskPane(PracticeModel model, CodebaseRoom codebase, AppModel app, RoomLayoutState? layout)
    {
        var head = new Grid { Padding = new Thickness(20, 14, 20, 10), ColumnSpacing = 8 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var solved = new ContentControl { IsTabStop = false };
        void ShowSolved() => solved.Content = model.ShowsSolved ? new SolvedPill() : null;
        ShowSolved();
        var lead = Ui.Row(8, new DifficultyPill(codebase.Question.Difficulty), solved, Ui.Text(codebase.Format.Title, 12, Palette.Label3, FontWeights.Medium));
        foreach (var child in lead.Children.OfType<FrameworkElement>()) child.VerticalAlignment = VerticalAlignment.Center;
        head.Children.Add(lead);
        if (layout is not null)
        {
            var read = new ReadToggle(layout);
            Grid.SetColumn(read, 2);
            head.Children.Add(read);
        }
        var page = new Grid();
        page.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        page.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        page.Children.Add(head);
        var task = new CodebaseTaskContent(model, codebase);
        Grid.SetRow(task, 1);
        page.Children.Add(task);
        var foot = new ContentPresenter { HorizontalContentAlignment = HorizontalAlignment.Stretch };
        Grid.SetRow(foot, 2);
        page.Children.Add(foot);
        // Help when stuck: On your own Practice only, and only when asked for.
        void DrawFoot()
        {
            if (!app.OffersHelp(model))
            {
                foot.Content = null;
                return;
            }
            var stuck = Ui.Text("Stuck? A teacher can look at your work.", 12.5, Palette.Label2);
            stuck.MaxLines = 1;
            stuck.VerticalAlignment = VerticalAlignment.Center;
            var ask = new AskTeacherButton(() => app.AskForHelp(model)) { HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            var row = new Grid { Height = 54, Padding = new Thickness(20, 0, 20, 0), ColumnSpacing = 8 };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.Children.Add(stuck);
            Grid.SetColumn(ask, 1);
            row.Children.Add(ask);
            foot.Content = Ui.Column(0, Hairline.Make(), row);
        }
        DrawFoot();
        void RoomChanged(object? sender, PropertyChangedEventArgs e)
        {
            DrawFoot();
            if (e.PropertyName == nameof(PracticeModel.Solved)) ShowSolved();
        }
        Loaded += (_, _) =>
        {
            codebase.PropertyChanged -= RoomChanged;
            codebase.PropertyChanged += RoomChanged;
            model.PropertyChanged -= RoomChanged;
            model.PropertyChanged += RoomChanged;
            DrawFoot();
        };
        Unloaded += (_, _) =>
        {
            codebase.PropertyChanged -= RoomChanged;
            model.PropertyChanged -= RoomChanged;
        };
        Content = page;
        IsTabStop = false;
    }
}

// MARK: - The assistant

/// With AI's right column: the assistant, with a one-line header (the model menu where the format allows one, else what it may do), the chat
/// and the field. The brief is on the left, as in every format. Code blocks have Copy, never Apply: the assistant reads the files and can't edit
/// them. In an Interview it sits under the interviewer and its header's chevron folds it.
public sealed partial class CodebaseAssistantPanel
{
    private readonly PracticeModel model;
    private readonly CodebaseRoom codebase;
    private readonly AppModel app;
    private readonly Action relayout;
    /// An Interview's section fold; null where the assistant is the whole column, whose header narrows it to the strip instead.
    private readonly Func<bool>? folded;
    private readonly Action<bool>? setFolded;
    private readonly ContentPresenter header = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly StackPanel chat = new() { Spacing = 14, Padding = new Thickness(16) };
    private readonly ScrollViewer scroller;
    private readonly ContentPresenter prompt = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter sendHost = new();
    private readonly TextBlock problemLine = Ui.Text("", 12, Palette.Negative);
    /// The chips above the words: Ctrl+K's lines or the open file, @ files and a failing test.
    private readonly ContentPresenter chipsHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(10, 8, 6, 0) };
    private string? chipFor;
    /// The @ picker, over the field while an @ ends the words.
    private readonly ContentPresenter mentionHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private string? mentionFor;
    private readonly Grid body = new();
    private readonly Dictionary<int, CodebaseChatTurnView> turns = [];
    private readonly TextBlock rights;
    private TextBox? promptBox;
    private string? headerFor;
    private int lastLength = -1;

    public CodebaseAssistantPanel(PracticeModel model, CodebaseRoom codebase, AppModel app, Action relayout, Func<bool>? folded = null, Action<bool>? setFolded = null)
    {
        this.model = model;
        this.codebase = codebase;
        this.app = app;
        this.relayout = relayout;
        this.folded = folded;
        this.setFolded = setFolded;
        rights = Ui.Text(RightsLine(codebase.Format), 12, Palette.Label3);
        rights.TextWrapping = TextWrapping.Wrap;
        chat.Children.Add(rights);
        scroller = new ScrollViewer { Content = chat, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
        body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        body.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        body.Children.Add(header);
        var sight = new Border { Padding = new Thickness(16, 7, 16, 7), Child = Wrapped(SightLine(model.CodebaseInterview?.Name)) };
        var sightColumn = Ui.Column(0, Hairline.Make(), sight, Hairline.Make());
        Grid.SetRow(sightColumn, 1);
        body.Children.Add(sightColumn);
        Grid.SetRow(scroller, 2);
        body.Children.Add(scroller);
        Grid.SetRow(prompt, 3);
        body.Children.Add(prompt);
        prompt.Content = PromptRow();
        Content = body;
        IsTabStop = false;
        Draw();
        Loaded += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            codebase.PropertyChanged += Changed;
            model.PropertyChanged -= ModelChanged;
            model.PropertyChanged += ModelChanged;
            Draw();
            TakeFocusIfAsked();
        };
        Unloaded += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            model.PropertyChanged -= ModelChanged;
        };
    }

    private static TextBlock Wrapped(string text)
    {
        var words = Ui.Text(text, 11.5, Palette.Label3);
        words.TextWrapping = TextWrapping.Wrap;
        return words;
    }

    private bool IsFolded => folded?.Invoke() == true;

    /// The column's fold changed (an Interview's section): the body shows or goes.
    public void FoldChanged()
    {
        headerFor = null;
        Draw();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CodebaseRoom.WantsPromptFocus)) TakeFocusIfAsked();
        Draw();
    }

    private void ModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PracticeModel.IsFinished)) Draw();
    }

    /// The strip's Ask opened the column: the cursor goes to the field once the panel is there.
    private async void TakeFocusIfAsked()
    {
        if (!codebase.WantsPromptFocus) return;
        codebase.WantsPromptFocus = false;
        if (IsFolded) setFolded?.Invoke(false);
        await Task.Delay(150);
        promptBox?.Focus(FocusState.Programmatic);
    }

    private void Draw()
    {
        var key = $"{codebase.Session.Model}|{codebase.Session.IsAsking}|{model.IsFinished}|{IsFolded}|{IsFolded && codebase.HasUnread()}";
        if (key != headerFor)
        {
            headerFor = key;
            header.Content = Header();
            var open = !IsFolded;
            for (var row = 1; row < 4; row++) foreach (var child in body.Children.OfType<FrameworkElement>().Where(c => Grid.GetRow(c) == row)) child.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
        }
        DrawChat();
        RefreshPrompt();
    }

    private FrameworkElement Header()
    {
        var row = new Grid { Height = 44, Padding = new Thickness(16, 0, 10, 0), ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var sparkles = Ui.Image("sparkles", 12, Palette.Violet);
        sparkles.FontWeight = FontWeights.SemiBold;
        sparkles.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(sparkles);
        var name = Ui.Text("Assistant", 13, Palette.Label, FontWeights.SemiBold);
        name.MaxLines = 1;
        name.VerticalAlignment = VerticalAlignment.Center;
        var title = Ui.Row(8, name);
        if (codebase.Format.Assistant?.CodeBlockLines is not null)
        {
            // An assessment's assistant gives explanations and hints, never the fix, and there is no model to choose.
            var hints = Ui.Text("Hints only", 10.5, Palette.Label2, FontWeights.SemiBold);
            title.Children.Add(new Border
            {
                Padding = new Thickness(6, 2, 6, 2), CornerRadius = new CornerRadius(4), Background = Palette.FillStrong, Child = hints, VerticalAlignment = VerticalAlignment.Center,
            });
        }
        Grid.SetColumn(title, 1);
        Grid.SetColumnSpan(title, 2);
        row.Children.Add(title);
        if (IsFolded && codebase.HasUnread())
        {
            // Folded under the call: a reply waits (the call's designs, 2 Dec).
            var news = Ui.Row(5, new Microsoft.UI.Xaml.Shapes.Ellipse { Width = 6, Height = 6, Fill = Palette.Violet, VerticalAlignment = VerticalAlignment.Center },
                Ui.Text("New reply", 11.5, Palette.Violet, FontWeights.Medium));
            news.VerticalAlignment = VerticalAlignment.Center;
            news.HorizontalAlignment = HorizontalAlignment.Right;
            Grid.SetColumn(news, 2);
            row.Children.Add(news);
        }
        if (codebase.OffersStrong)
        {
            // A menu, not a track: the header stays one line and the cost is read where Strong is picked.
            var menu = new Dropdown("The assistant's model", ModelItems, codebase.Session.Model, id => model.ChooseAssistantModel((CodebaseAssistantModel)id!),
                listWidth: 260, filterable: false) { VerticalAlignment = VerticalAlignment.Center };
            var menuOn = !(codebase.Session.IsAsking || model.IsFinished);
            menu.IsHitTestVisible = menuOn;
            menu.Opacity = menuOn ? 1 : 0.5;
            Grid.SetColumn(menu, 3);
            row.Children.Add(menu);
        }
        if (setFolded is not null)
        {
            var chevron = new IconButton(IsFolded ? "chevron.down" : "chevron.up", IsFolded ? "Open the assistant" : "Fold the assistant", () => setFolded(!IsFolded), size: 24, iconSize: 10)
            { VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(chevron, 4);
            row.Children.Add(chevron);
        }
        else
        {
            var narrow = new IconButton("arrow.right.to.line", "Narrow the assistant to a strip", () =>
            {
                Remember(RoomDefaults.OpenWidthKey(RoomDefaults.AssistantWidthKey), Stored(RoomDefaults.AssistantWidthKey));
                Remember(RoomDefaults.AssistantWidthKey, RoomColumnLayout.StripWidth);
                relayout();
            }, help: "Narrow the assistant to a strip (Ctrl+Alt+I hides it)", size: 24, iconSize: 11) { VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(narrow, 4);
            row.Children.Add(narrow);
        }
        return row;
    }

    public static readonly List<DropdownItem> ModelItems =
    [
        new(CodebaseAssistantModel.Fast, "Fast"),
        new(CodebaseAssistantModel.Strong, "Strong", Subtitle: "Uses more of the plan, or of your key's spend."),
    ];

    private double Stored(string key) =>
        double.TryParse(app.Defaults.Get(key), NumberStyles.Float, CultureInfo.InvariantCulture, out var width) ? width : RoomColumnLayout.InterviewerDefault;

    private void Remember(string key, double width)
    {
        app.Defaults.Set(key, width.ToString(CultureInfo.InvariantCulture));
        if (!app.Options.IsTour) app.Defaults.Save();
    }

    private void DrawChat()
    {
        var added = false;
        foreach (var turn in codebase.Session.Chat)
        {
            if (!turns.TryGetValue(turn.Id, out var view))
            {
                view = new CodebaseChatTurnView(model, codebase);
                turns[turn.Id] = view;
                chat.Children.Add(view);
                added = true;
            }
            view.Show(turn);
        }
        var length = (codebase.Session.Chat.LastOrDefault()?.Reply.Text.Length ?? 0) + (codebase.Session.Chat.LastOrDefault()?.Lookups.Count ?? 0);
        if (added || length != lastLength)
        {
            lastLength = length;
            // The newest reply stays in view as it grows.
            DispatcherQueue.TryEnqueue(() => scroller.ChangeView(null, scroller.ScrollableHeight, null, disableAnimation: true));
        }
    }

    /// What the field shows that can change while someone types in it: why the last prompt failed, whether it may be used, and Send. The field
    /// itself is never made again, so the cursor stays where it is.
    private void RefreshPrompt()
    {
        problemLine.Text = codebase.AskProblem ?? "";
        problemLine.Visibility = codebase.AskProblem is null ? Visibility.Collapsed : Visibility.Visible;
        if (promptBox is { } box)
        {
            box.IsEnabled = !model.IsFinished;
            // Words put in from elsewhere (a failing test's Ask, an @ pick): the cursor goes to their end.
            if (box.Text != codebase.Prompt)
            {
                box.Text = codebase.Prompt;
                box.SelectionStart = box.Text.Length;
            }
        }
        sendHost.Content = SendButton(!codebase.Session.IsAsking && !model.IsFinished && codebase.Prompt.Trim().Length > 0);
        var offers = codebase.Context.OffersOpenFile(codebase.ActiveFile, codebase.Session.Project);
        var chip = $"{codebase.PromptLines}|{codebase.OpenFileChip}|{string.Join(",", codebase.Context.Files)}|{codebase.Context.Failure}|{offers}";
        if (chip != chipFor)
        {
            chipFor = chip;
            var shows = codebase.PromptLines is not null || codebase.OpenFileChip is not null || codebase.Context.Files.Count > 0 || codebase.Context.Failure is not null || offers;
            chipsHost.Content = shows ? Chips(offers) : null;
            chipsHost.Visibility = shows ? Visibility.Visible : Visibility.Collapsed;
        }
        var picks = model.IsFinished ? null : codebase.MentionPicks;
        var mention = picks is null ? "" : $"{string.Join(",", picks)}|{codebase.MentionPick}|{codebase.Context.CanAddFile}";
        if (mention != mentionFor)
        {
            mentionFor = mention;
            mentionHost.Content = picks is null ? null : MentionPicker(picks);
            mentionHost.Visibility = picks is null ? Visibility.Collapsed : Visibility.Visible;
        }
    }

    /// The widest a chip's words go before they are cut: a test's name can run to a sentence.
    private const double ChipText = 190;

    /// What goes with the prompt, one chip each, and "+ Current file" once the open file was taken off.
    private FrameworkElement Chips(bool offersOpenFile)
    {
        var flow = new ChipFlow(6);
        if (codebase.PromptLines is { } lines) flow.Children.Add(LinesChip(lines));
        if (codebase.OpenFileChip is { } open)
            flow.Children.Add(FileChip(open, "The open file goes with your question. × leaves it out of this question.", () => codebase.ChangeContext(c => c.FollowsOpenFile = false)));
        foreach (var path in codebase.Context.Files) flow.Children.Add(FileChip(path, path, () => codebase.ChangeContext(c => c.Remove(path))));
        if (codebase.Context.Failure is { } failure) flow.Children.Add(FailureChip(failure));
        if (offersOpenFile)
        {
            var add = new PlainButton { Content = new Grid { Height = 22, Children = { Centered(Ui.Text("+ Current file", 11, Palette.Label3, FontWeights.Medium)) } } };
            add.Click += (_, _) => codebase.ChangeContext(c => c.FollowsOpenFile = true);
            add.Help("Send the open file with your question again");
            flow.Children.Add(add);
        }
        return flow;
    }

    private static TextBlock Centered(TextBlock text)
    {
        text.VerticalAlignment = VerticalAlignment.Center;
        return text;
    }

    /// A file that goes with the prompt, by its name, with × to take it off.
    private FrameworkElement FileChip(string path, string help, Action remove)
    {
        var name = path.Split('/')[^1];
        var icon = Ui.Image("doc.text", 10, Palette.Label2);
        icon.VerticalAlignment = VerticalAlignment.Center;
        var words = Centered(Ui.Text(name, 11, Palette.Label2, FontWeights.Medium, mono: true));
        words.MaxLines = 1;
        words.MaxWidth = ChipText;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        var chip = new Border
        {
            Height = 22, Padding = new Thickness(7, 0, 7, 0), CornerRadius = new CornerRadius(6), Background = Palette.FillStrong,
            Child = Ui.Row(5, icon, words, RemoveButton($"Remove {name}", Palette.Label2, remove)),
        };
        ToolTipService.SetToolTip(chip, help);
        return chip;
    }

    /// A failing test that goes with the prompt.
    private FrameworkElement FailureChip(CodebaseFailureNote note)
    {
        var icon = Ui.Image("xmark.circle", 10, Palette.Negative);
        icon.FontWeight = FontWeights.SemiBold;
        icon.VerticalAlignment = VerticalAlignment.Center;
        var words = Centered(Ui.Text(note.Test, 11, Palette.Negative, FontWeights.Medium, mono: true));
        words.MaxLines = 1;
        words.MaxWidth = ChipText;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        var chip = new Border
        {
            Height = 22, Padding = new Thickness(7, 0, 7, 0), CornerRadius = new CornerRadius(6), Background = Palette.NegativeFill,
            Child = Ui.Row(5, icon, words, RemoveButton("Remove the failing test", Palette.Negative, () => codebase.ChangeContext(c => c.Failure = null))),
        };
        ToolTipService.SetToolTip(chip, $"The failing test goes with your question: its name, what it said{(note.Place is { } place ? $" and {place}" : "")}");
        return chip;
    }

    private static PlainButton RemoveButton(string label, Brush color, Action action)
    {
        var cross = Ui.Image("xmark", 8.5, color);
        cross.FontWeight = FontWeights.Bold;
        var remove = new PlainButton { Content = new Grid { Width = 12, Height = 12, Children = { cross } }, VerticalAlignment = VerticalAlignment.Center };
        remove.Click += (_, _) => action();
        remove.Help(label);
        AutomationProperties.SetName(remove, label);
        return remove;
    }

    /// The @ picker: files ranked as Go to file ranks them, the picked one lit; a click, or Enter, attaches it.
    private FrameworkElement MentionPicker(List<string> picks)
    {
        var pick = Math.Min(codebase.MentionPick, Math.Max(picks.Count - 1, 0));
        var column = Ui.Column(2);
        var title = Ui.Text(codebase.Context.CanAddFile ? "Attach a file" : "Three files at most. Take one off to add another.", 11, Palette.Label3, FontWeights.SemiBold);
        title.Margin = new Thickness(8, 4, 8, 2);
        title.TextWrapping = TextWrapping.Wrap;
        column.Children.Add(title);
        if (codebase.Context.CanAddFile)
        {
            if (picks.Count == 0)
            {
                var none = Ui.Text("No file matches", 12, Palette.Label3);
                none.Margin = new Thickness(8, 4, 8, 4);
                column.Children.Add(none);
            }
            for (var index = 0; index < picks.Count; index++)
            {
                var path = picks[index];
                var row = new Grid { Height = 24, Padding = new Thickness(8, 0, 8, 0), ColumnSpacing = 6 };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                var icon = Ui.Image("doc.text", 10.5, Palette.Label3);
                icon.VerticalAlignment = VerticalAlignment.Center;
                row.Children.Add(icon);
                var name = Centered(Ui.Text(path.Split('/')[^1], 11.5, Palette.Label, FontWeights.Medium, mono: true));
                Grid.SetColumn(name, 1);
                row.Children.Add(name);
                var where = Centered(Ui.Text(path, 11, Palette.Label3));
                where.TextTrimming = TextTrimming.CharacterEllipsis;
                where.MaxLines = 1;
                Grid.SetColumn(where, 2);
                row.Children.Add(where);
                var lit = new Border { CornerRadius = new CornerRadius(5), Background = index == pick ? Palette.VioletFill : null, Child = row };
                var button = new PlainButton { Content = lit, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Stretch };
                button.Click += (_, _) => model.AttachMention(path);
                AutomationProperties.SetName(button, $"Attach {path}");
                column.Children.Add(button);
            }
        }
        return new Border
        {
            Padding = new Thickness(4), CornerRadius = new CornerRadius(9), Background = Palette.Raised, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = column,
        };
    }

    /// Enter while the @ picker is open attaches its lit row; otherwise it sends.
    private void Submit()
    {
        if (codebase.MentionPicks is { } picks)
        {
            if (!codebase.Context.CanAddFile || picks.Count == 0) return;
            model.AttachMention(picks[Math.Min(codebase.MentionPick, picks.Count - 1)]);
            if (promptBox is { } box) { box.Text = codebase.Prompt; box.SelectionStart = box.Text.Length; }
        }
        else
        {
            model.AskAssistant();
        }
    }

    private bool MoveMentionPick(int step)
    {
        if (codebase.MentionPicks is not { Count: > 0 } picks) return false;
        codebase.MentionPick = (Math.Min(codebase.MentionPick, picks.Count - 1) + step + picks.Count) % picks.Count;
        return true;
    }

    /// The lines the prompt is about, with × to take them off. They go in place of the open file.
    private FrameworkElement LinesChip(CodebaseLines lines)
    {
        var words = Ui.Text(lines.Reference, 11, Palette.Violet, FontWeights.Medium, mono: true);
        words.VerticalAlignment = VerticalAlignment.Center;
        var cross = Ui.Image("xmark", 8.5, Palette.Violet);
        cross.FontWeight = FontWeights.Bold;
        var remove = new PlainButton { Content = new Grid { Width = 12, Height = 12, Children = { cross } }, VerticalAlignment = VerticalAlignment.Center };
        remove.Click += (_, _) => codebase.PromptLines = null;
        remove.Help("Remove the attached lines");
        AutomationProperties.SetName(remove, "Remove the attached lines");
        return new Border
        {
            Height = 22, Padding = new Thickness(7, 0, 7, 0), CornerRadius = new CornerRadius(6), Background = Palette.VioletFill, Child = Ui.Row(5, words, remove),
        };
    }

    /// The field, with Send as a round button inside it at the right, and above the words its chips: Ctrl+K's lines or the open file, @
    /// files and a failing test. While an @ ends the words, the file picker sits over the field.
    private FrameworkElement PromptRow()
    {
        var field = new PromptedField("Ask the assistant", "Ask about the code, @ to attach a file…", well: false) { VerticalAlignment = VerticalAlignment.Center };
        var box = field.Box;
        promptBox = box;
        box.AcceptsReturn = true;
        box.TextWrapping = TextWrapping.Wrap;
        box.MaxHeight = 6 * Math.Round(13 * 1.19) + 4;
        box.Text = codebase.Prompt;
        var well = new Border { MinHeight = 36, CornerRadius = new CornerRadius(9), Background = Palette.Sunken, BorderBrush = Palette.Line, BorderThickness = new Thickness(1) };
        box.TextChanged += (_, _) =>
        {
            if (codebase.Prompt == box.Text) return;
            codebase.Prompt = box.Text;
            if (codebase.MentionPicks is null) codebase.MentionPick = 0;
            sendHost.Content = SendButton(!codebase.Session.IsAsking && !model.IsFinished && box.Text.Trim().Length > 0);
        };
        box.PreviewKeyDown += (_, e) =>
        {
            switch (e.Key)
            {
                case VirtualKey.Down: e.Handled = MoveMentionPick(1); return;
                case VirtualKey.Up: e.Handled = MoveMentionPick(-1); return;
                case VirtualKey.Escape when codebase.MentionPicks is not null:
                    e.Handled = true;
                    codebase.Prompt = CodebasePromptContext.DroppingMention(codebase.Prompt);
                    box.Text = codebase.Prompt;
                    box.SelectionStart = box.Text.Length;
                    return;
                case VirtualKey.Enter:
                    var shift = Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Shift).HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);
                    if (shift) return;
                    e.Handled = true;
                    Submit();
                    return;
            }
        };
        box.GotFocus += (_, _) => { well.BorderBrush = Palette.AccentColor; well.BorderThickness = new Thickness(1.5); };
        box.LostFocus += (_, _) => { well.BorderBrush = Palette.Line; well.BorderThickness = new Thickness(1); };
        var inner = new Grid { Padding = new Thickness(10, 8, 6, 6), ColumnSpacing = 6 };
        inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        inner.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        inner.Children.Add(field);
        sendHost.VerticalAlignment = VerticalAlignment.Bottom;
        Grid.SetColumn(sendHost, 1);
        inner.Children.Add(sendHost);
        well.Child = Ui.Column(0, chipsHost, inner);
        problemLine.TextWrapping = TextWrapping.Wrap;
        var column = Ui.Column(6, problemLine, mentionHost, well);
        column.Padding = new Thickness(12);
        RefreshPrompt();
        return column;
    }

    private FrameworkElement SendButton(bool canSend)
    {
        var glyph = Ui.Image(codebase.Session.IsAsking ? "ellipsis" : "arrow.up", 10.5, canSend ? Palette.OnAccent : Palette.Label3);
        glyph.FontWeight = FontWeights.Bold;
        glyph.HorizontalAlignment = HorizontalAlignment.Center;
        glyph.VerticalAlignment = VerticalAlignment.Center;
        var circle = new Border { Width = 22, Height = 22, CornerRadius = new CornerRadius(11), Child = glyph };
        if (canSend) circle.Background = Palette.BrandGradient; else circle.Background = Palette.FillStrong;
        var button = new PlainButton { Content = circle, IsEnabled = canSend, Width = 22, Height = 22 };
        button.Click += (_, _) => model.AskAssistant();
        button.Help("Send (Enter)");
        AutomationProperties.SetName(button, "Send");
        return button;
    }
}

/// One prompt and its reply. The reply's text as written, the places it cites made links that open the file at those lines; each code block in a
/// box of its own with Copy. It draws itself again only when the turn has changed, so a reply that streams in costs one turn's views, not the chat's.
public sealed partial class CodebaseChatTurnView : UserControl
{
    private readonly PracticeModel model;
    private readonly CodebaseRoom codebase;
    private string? drawnFor;

    public CodebaseChatTurnView(PracticeModel model, CodebaseRoom codebase)
    {
        this.model = model;
        this.codebase = codebase;
        IsTabStop = false;
    }

    public void Show(CodebaseChatTurn turn)
    {
        var copiedHere = codebase.Copied is { } c && c.Turn == turn.Id ? c.Block : -1;
        var last = codebase.Session.Chat.LastOrDefault()?.Id == turn.Id;
        var key = $"{turn.Attached.Count}|{turn.Lookups.Count}|{turn.Reply.Text.Length}|{turn.State}|{turn.Cut}|{copiedHere}|{last}|{codebase.OffersContinue(turn)}|{model.IsFinished}";
        if (key == drawnFor) return;
        drawnFor = key;
        Content = Draw(turn, copiedHere, last);
    }

    private FrameworkElement Draw(CodebaseChatTurn turn, int copiedBlock, bool isLast)
    {
        var column = Ui.Column(8);
        var prompt = Ui.Text(turn.Prompt, 13, Palette.Label);
        prompt.TextWrapping = TextWrapping.Wrap;
        prompt.IsTextSelectionEnabled = true;
        var bubble = new Border { Padding = new Thickness(12, 8, 12, 8), CornerRadius = new CornerRadius(10), Background = Palette.Raised, Child = prompt, HorizontalAlignment = HorizontalAlignment.Right, MaxWidth = 520 };
        column.Children.Add(bubble);
        // What went with the prompt, under it on the right: a file's lines, or a failing test.
        foreach (var attached in turn.Attached)
        {
            var line = Ui.Row(6, Ui.Image(attached.Kind == CodebaseAttached.KindType.Failure ? "xmark.circle" : "paperclip", 11.5, Palette.Label3), Ui.Text(attached.Summary, 11.5, Palette.Label3));
            foreach (var part in line.Children.OfType<FrameworkElement>()) part.VerticalAlignment = VerticalAlignment.Center;
            line.HorizontalAlignment = HorizontalAlignment.Right;
            ToolTipService.SetToolTip(line, attached.Target);
            column.Children.Add(line);
        }
        if (turn.Model == CodebaseAssistantModel.Strong) column.Children.Add(Ui.Text("Strong", 10.5, Palette.Label3, FontWeights.SemiBold));
        var files = codebase.Session.Project.Files.Keys.ToList();
        // A citation opens its lines; a link the reply wrote to anything else is drawn as its words, never as a link that does nothing.
        // A search lookup's pattern shows the Search view with it.
        Action? Open(string link) => CodebaseCitation.Of(link) is { } citation ? () => model.OpenAssistantCitation(citation)
            : CodebaseCitation.SearchPattern(link) is { } pattern ? () => model.ShowAssistantSearch(pattern) : null;
        // Each lookup as one quiet line, before the answer: what it looked for, never what came back.
        foreach (var lookup in turn.Lookups)
        {
            var said = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Palette.Label3, VerticalAlignment = VerticalAlignment.Center };
            Font.Ui(said, 11.5);
            foreach (var run in InlineMarkdown.Runs(CodebaseCitation.LinkedSummary(lookup, files), Palette.Label3, Open, Palette.Violet)) said.Inlines.Add(run);
            column.Children.Add(Ui.Row(6, Ui.Image(Symbol(lookup), 11.5, Palette.Label3), said));
        }
        foreach (var segment in CodebaseReplySegments.Split(turn.Reply.Text))
        {
            switch (segment)
            {
                case CodebaseReplySegments.Text text:
                    var words = new TextBlock { TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true, Foreground = Palette.Label };
                    Font.Ui(words, 13);
                    foreach (var run in InlineMarkdown.Runs(CodebaseCitation.Linked(text.Value, files), Palette.Label, Open, Palette.Violet)) words.Inlines.Add(run);
                    column.Children.Add(words);
                    break;
                case CodebaseReplySegments.Code code:
                    column.Children.Add(CodeBlock(turn, code.Value, code.Index, copiedBlock == code.Index));
                    break;
            }
        }
        if (turn.Cut is not null && turn.State is CodebaseChatTurn.StateType.Done) column.Children.Add(CutLine(turn, isLast));
        switch (turn.State)
        {
            case CodebaseChatTurn.StateType.Streaming when turn.Reply.Text.Length == 0:
                column.Children.Add(new Microsoft.UI.Xaml.Controls.ProgressRing { Width = 16, Height = 16, IsActive = true, HorizontalAlignment = HorizontalAlignment.Left });
                break;
            case CodebaseChatTurn.StateType.Failed failed:
                var warning = Ui.Row(6, Ui.Image("exclamationmark.triangle.fill", 12, Palette.Negative));
                var reason = Ui.Text(failed.Message, 12, Palette.Negative);
                reason.TextWrapping = TextWrapping.Wrap;
                warning.Children.Add(reason);
                column.Children.Add(warning);
                break;
        }
        return column;
    }

    /// A search's magnifying glass, or a read's page.
    public static string Symbol(CodebaseLookup lookup) => lookup.Request.Tool == CodebaseLookup.Tool.Read ? "doc.text" : "magnifyingglass";

    /// Under a reply that stopped at the output limit, or for any other reason short of finishing: one quiet line, and Continue on the newest
    /// reply only, off while a reply is on its way.
    private FrameworkElement CutLine(CodebaseChatTurn turn, bool isLast)
    {
        var line = Ui.Text(turn.Cut?.Line ?? "", 11.5, Palette.Label3);
        line.VerticalAlignment = VerticalAlignment.Center;
        var row = Ui.Row(8, line);
        if (isLast)
        {
            var carry = new OpenGrindButton(OpenGrindButton.Words("Continue", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            carry.Click += (_, _) => model.ContinueAssistant();
            Sheet.Enable(carry, codebase.OffersContinue(turn) && !model.IsFinished);
            carry.Help("Ask the assistant to carry on from where it stopped");
            row.Children.Add(carry);
        }
        return row;
    }

    private FrameworkElement CodeBlock(CodebaseChatTurn turn, string code, int index, bool copied)
    {
        var copy = new OpenGrindButton(OpenGrindButton.Label(copied ? "checkmark" : "doc.on.doc", copied ? "Copied" : "Copy", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Right };
        copy.Click += (_, _) => model.CopyFromAssistant(turn.Id, index);
        Sheet.Enable(copy, turn.State is CodebaseChatTurn.StateType.Done);
        copy.Help("Copy this code, then paste it where you want it");
        var text = Ui.Text(code, 12, Palette.Label, mono: true);
        text.IsTextSelectionEnabled = true;
        var scroll = new ScrollViewer
        {
            Content = new Border { Padding = new Thickness(12, 0, 12, 10), Child = text }, HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
            HorizontalScrollMode = ScrollMode.Enabled, VerticalScrollMode = ScrollMode.Disabled,
        };
        var inside = Ui.Column(0, new Border { Padding = new Thickness(4, 2, 4, 0), Child = copy }, scroll);
        return new Border
        {
            CornerRadius = new CornerRadius(8), Background = Palette.Sunken, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), Child = inside,
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
    }
}

// MARK: - Output

/// Under the editor, in the room's `ResultsPanel`: a Result tab, the run's headline large in its colour, then each phase's tests, the time a large test took, the
/// examples' printed output, and an assessment's Submit. An example's input and expected value show; a large test is its number, its verdict and
/// its time, never what it held. A run of the round judges no hidden edge test, so none shows here before Finish.
public sealed partial class CodebaseOutput
{
    private readonly PracticeModel model;
    private readonly CodebaseRoom codebase;
    private bool showsPrinted;
    /// Phases whose passed examples are listed, and whose failures past the first few are.
    private readonly HashSet<string> showsPassed = [];
    private readonly HashSet<string> showsAllFailed = [];
    /// The test whose Copy was just pressed, for the tick.
    private string? copied;
    private string? drawnFor;
    private readonly ResultsPanel panel;
    /// Finish's verdict passed every task: the Accepted moment in place of the last run's output (`SolveSlot`).
    private SolveSlot? solve;
    public SolveSlot? Solve
    {
        get => solve;
        set
        {
            var changed = (solve?.Card is null) != (value?.Card is null) || solve?.Card?.Next != value?.Card?.Next || solve?.IsOpening != value?.IsOpening;
            solve = value;
            if (changed) Draw(force: true);
        }
    }
    /// The Accepted moment has played: a redraw never plays it twice.
    private bool played;

    public CodebaseOutput(PracticeModel model, CodebaseRoom codebase, LocalDefaults defaults, ResultsRoom resultsRoom)
    {
        this.model = model;
        this.codebase = codebase;
        panel = new ResultsPanel(defaults, resultsRoom);
        Content = panel;
        IsTabStop = false;
        Draw();
        Loaded += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            codebase.PropertyChanged += Changed;
            model.PropertyChanged -= ModelChanged;
            model.PropertyChanged += ModelChanged;
            Draw();
        };
        Unloaded += (_, _) =>
        {
            codebase.PropertyChanged -= Changed;
            model.PropertyChanged -= ModelChanged;
        };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Draw();

    private void ModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(PracticeModel.IsRunningCode) or nameof(PracticeModel.IsFinished)) Draw();
    }

    private void Draw(bool force = false)
    {
        var session = codebase.Session;
        var key = $"{model.IsRunningCode}|{codebase.IsSubmitting}|{codebase.IsJudging}|{Identity(session.LastRun)}|{Identity(session.Submission)}|{codebase.SubmitProblem}|{codebase.JustOpened?.Id}|{codebase.ShowsConsole}|{string.Join(",", codebase.OpenOutputs.Order(StringComparer.Ordinal))}|{showsPrinted}|{copied}|{string.Join(",", showsPassed)}|{string.Join(",", showsAllFailed)}|{session.Progress.IsComplete}";
        if (key == drawnFor && !force) return;
        drawnFor = key;
        var column = Ui.Column(12);
        FrameworkElement? extra = null;
        if (solve is { Card: { } card } && !model.IsRunningCode)
        {
            var animates = solve.Animates && !played;
            column.Children.Add(SolveMoment(card, animates));
            solve.Drawn();
            column.Padding = new Thickness(16, 14, 16, 14);
            panel.Show(Head(null), column, true, glow: (true, animates));
            played = true;
            return;
        }
        if (model.IsRunningCode)
        {
            var words = Ui.Text(codebase.IsSubmitting ? "Judging every hidden test…" : codebase.IsJudging ? "Judging every test…" : RunningWords, 12.5, Palette.Label2, FontWeights.Medium);
            words.VerticalAlignment = VerticalAlignment.Center;
            var wait = Ui.Row(8, new Microsoft.UI.Xaml.Controls.ProgressRing { Width = 14, Height = 14, IsActive = true }, words);
            if (session.Framework is not null) wait.Children.Add(new CodebaseRunClock { VerticalAlignment = VerticalAlignment.Center });
            column.Children.Add(wait);
        }
        else if (session.LastRun is { Report: { } report } appRun)
        {
            extra = AppRunView(column, appRun, report);
        }
        else if (session.LastRun is { } run)
        {
            extra = RunView(column, run);
        }
        if (!model.IsRunningCode && session.Submission is { } submission)
        {
            var line = Ui.Text(SubmissionLine(submission), 12.5, Palette.Label, FontWeights.Medium);
            line.TextWrapping = TextWrapping.Wrap;
            line.VerticalAlignment = VerticalAlignment.Center;
            column.Children.Add(Ui.Row(8, Ui.Image("paperplane.fill", 11, Palette.Label3), line));
        }
        if (codebase.SubmitProblem is { } problem)
        {
            var words = Ui.Text(problem, 12, Palette.Negative);
            words.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(words);
        }
        column.Padding = new Thickness(16, 14, 16, 14);
        var hasNews = HasNews(model.IsRunningCode, codebase);
        panel.Show(Head(extra), column, hasNews);
    }

    /// Every task done: the check, "All tasks done" with the verdict's counts, the card, and the tasks ticked.
    private FrameworkElement SolveMoment(SolveCard card, bool animates)
    {
        var tasks = codebase.Session.Progress.Phases;
        var tested = codebase.Session.Verdict?.Result.TestedCases ?? [];
        var quiet = new List<string>();
        if (tested.Count > 0) quiet.Add($"{tested.Count(t => t.Passed)} of {Format.Count(tested.Count, "test")}");
        quiet.Add(Format.Count(tasks.Count, "task"));
        var ticks = new ChipFlow(18) { Margin = new Thickness(10, 0, 0, 0) };
        foreach (var phase in tasks)
        {
            var tick = Ui.Image("checkmark", 11, Palette.Label2);
            tick.VerticalAlignment = VerticalAlignment.Center;
            var words = Ui.Text(phase.Title, 12, Palette.Label2, FontWeights.Medium);
            words.VerticalAlignment = VerticalAlignment.Center;
            ticks.Children.Add(Ui.Row(6, tick, words));
        }
        return Ui.Column(14, new SolveHeadline(card.Headline, string.Join(" · ", quiet), animates),
            new SolveCardView(card, animates, solve!.IsOpening, solve.GoNext, solve.Compare, solve.Quiet), ticks);
    }

    /// The panel's header, as every coding room's: its one tab, Result, with the last run's colour; then where the error points, an app task's
    /// Tests and Console (`extra`), and the run's time. The project's tests are the Tests file tab over the code, so there is no Tests tab here.
    private FrameworkElement Head(FrameworkElement? extra)
    {
        var head = new Grid { Height = 40, ColumnSpacing = 10 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var words = Ui.Text("Result", 12.5, Palette.Label, FontWeights.SemiBold);
        words.VerticalAlignment = VerticalAlignment.Center;
        var title = Ui.Row(5, words);
        title.VerticalAlignment = VerticalAlignment.Center;
        var lastRun = model.IsRunningCode ? null : codebase.Session.LastRun;
        if (lastRun is not null)
        {
            var passed = lastRun.Result.Status == RunResult.StatusType.Passed;
            title.Children.Add(new Microsoft.UI.Xaml.Shapes.Ellipse { Width = 5, Height = 5, Fill = passed ? Palette.Positive : Palette.Negative, VerticalAlignment = VerticalAlignment.Center });
            var counts = RunCounts(lastRun);
            // "12/12", so a folded panel still says how the run went.
            if (counts.Total > 0 && lastRun.Result.Status.RanTests)
                title.Children.Add(new CountBadge($"{counts.Passed}/{counts.Total}", passed) { Margin = new Thickness(3, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
        }
        var tab = new Grid { Padding = new Thickness(2, 0, 2, 0) };
        tab.Children.Add(title);
        tab.Children.Add(new Microsoft.UI.Xaml.Shapes.Rectangle { Height = 2, Fill = Palette.AccentColor, VerticalAlignment = VerticalAlignment.Bottom });
        head.Children.Add(tab);
        if (extra is not null)
        {
            extra.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(extra, 2);
            head.Children.Add(extra);
        }
        if (lastRun is not null)
        {
            var time = Ui.Text(string.Create(CultureInfo.InvariantCulture, $"{lastRun.Result.WallTimeMs / 1000:0.0} s"), 11, Palette.Label3, mono: true);
            time.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(time, 3);
            head.Children.Add(time);
        }
        return head;
    }

    /// A run's headline, large, in its colour: the check before it when every test passed, and "3 remain" after it when some didn't.
    private static FrameworkElement VerdictLine(string text, bool passed, int remaining = 0)
    {
        var line = Ui.Text(text, 17, passed ? Palette.Positive : Palette.Negative, FontWeights.SemiBold);
        line.CharacterSpacing = -12;
        line.TextWrapping = TextWrapping.Wrap;
        line.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        if (passed) row.Children.Add(new DrawnCheck(false, 20) { VerticalAlignment = VerticalAlignment.Center });
        Grid.SetColumn(line, 1);
        row.Children.Add(line);
        if (!passed && RunSummary.RemainWords(remaining) is { } remain)
        {
            var pill = new RemainPill(remain) { VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(pill, 2);
            row.Children.Add(pill);
        }
        return row;
    }

    /// The tests a run judged and how many passed: an app task's visible tests, else each phase's.
    private (int Passed, int Total) RunCounts(CodebaseRun run)
    {
        if (run.Report is { } report)
        {
            var visible = run.Dossier.Tests.Where(t => t.Visible).ToList();
            var lines = CodebaseAppRun.Output(report, visible, codebase.Session.Language);
            return (lines.Count(l => l.Kind == CodebaseAppRun.Line.KindType.Passed), visible.Count);
        }
        var rows = CodebaseRoom.Rows(run, codebase.Question, codebase.Session.Language);
        return (rows.Sum(r => r.Passed), rows.Sum(r => r.Tests.Count));
    }

    /// What Run says while it works: an app task's framework takes a while to start.
    private string RunningWords => codebase.Session.Framework is { } framework ? $"Starting {framework.Title} and running the tests…" : "Running the tests…";

    /// An app task's run: its headline into `column`, and Tests and Console returned for the header when the run printed anything; then the
    /// compile errors, what stopped the run, the failing tests with their message and place, and the passing ones
    /// (`CodebaseAppRun.Output`), each with what it printed behind a disclosure. Console shows the run's whole output instead, as a terminal
    /// would. The panel scrolls them.
    private FrameworkElement? AppRunView(StackPanel column, CodebaseRun run, AppReport report)
    {
        var lines = CodebaseAppRun.Output(report, run.Dossier.Tests.Where(t => t.Visible).ToList(), codebase.Session.Language);
        var passed = lines.Count(l => l.Kind == CodebaseAppRun.Line.KindType.Passed);
        var console = CodebaseAppRun.Console(report, run.Dossier.Tests);
        // "2 of 3 tests failed" already says what remains.
        column.Children.Add(VerdictLine(CodebaseAppRun.Headline(run.Result.Status, passed, run.Dossier.Tests.Count(t => t.Visible)),
            run.Result.Status == RunResult.StatusType.Passed));
        FrameworkElement? head = null;
        if (console is not null)
        {
            head = ChoiceTrack.Make([false, true], codebase.ShowsConsole, shows => codebase.ShowsConsole = shows, shows => shows ? "Console" : "Tests",
                help: shows => shows ? "Everything the run printed, as a terminal shows it" : "Each test's result", compact: true);
        }
        if (console is not null && codebase.ShowsConsole)
        {
            var text = Ui.Text(console, 11.5, Palette.Label, mono: true);
            text.IsTextSelectionEnabled = true;
            text.TextWrapping = TextWrapping.Wrap;
            text.Margin = new Thickness(10);
            column.Children.Add(new Border
            {
                Background = Palette.Panel, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Child = text,
            });
            return head;
        }
        var list = Ui.Column(6);
        foreach (var line in lines) list.Children.Add(AppLine(line));
        column.Children.Add(list);
        return head;
    }

    /// A test's Output disclosure, and what it printed under it when open.
    private void PrintedOutput(StackPanel column, CodebaseAppRun.Line line)
    {
        if (line.Output is not { } output) return;
        var open = codebase.OpenOutputs.Contains(line.Title);
        var label = Ui.Row(4, Ui.Image(open ? "chevron.down" : "chevron.right", 9, Palette.Label2), Ui.Text(OutputLabel(output), 11.5, Palette.Label2, FontWeights.Medium));
        foreach (var part in label.Children.OfType<FrameworkElement>()) part.VerticalAlignment = VerticalAlignment.Center;
        var button = new PlainButton { Content = label, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(16, 0, 0, 0) };
        button.Help(open ? "Hide what this test printed" : "Show what the code printed while this test ran");
        button.Click += (_, _) =>
        {
            var next = new HashSet<string>(codebase.OpenOutputs);
            if (!next.Remove(line.Title)) next.Add(line.Title);
            codebase.OpenOutputs = next;
        };
        column.Children.Add(button);
        if (!open) return;
        var text = Ui.Text(output, 11.5, Palette.Label, mono: true);
        text.IsTextSelectionEnabled = true;
        text.TextWrapping = TextWrapping.Wrap;
        text.Margin = new Thickness(8);
        column.Children.Add(new Border
        {
            Background = Palette.Panel, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6),
            Margin = new Thickness(16, 0, 0, 0), Child = text,
        });
    }


    private UIElement AppLine(CodebaseAppRun.Line line)
    {
        switch (line.Kind)
        {
            case CodebaseAppRun.Line.KindType.Compile or CodebaseAppRun.Line.KindType.Stopped:
                var text = Ui.Text(line.Title, 11.5, Palette.Label, mono: true);
                text.IsTextSelectionEnabled = true;
                text.TextWrapping = TextWrapping.Wrap;
                return text;
            case CodebaseAppRun.Line.KindType.Failed:
                var top = Ui.Row(6, Ui.Image("xmark", 10, Palette.Negative), Ui.Text(line.Title, 12, Palette.Label, FontWeights.Medium, mono: true));
                foreach (var part in top.Children.OfType<FrameworkElement>()) part.VerticalAlignment = VerticalAlignment.Center;
                if (line.Place is { } place) top.Children.Add(PlaceButton(place));
                if (AskButton(CodebaseFailureNote.Of(line)) is { } ask) top.Children.Add(ask);
                var failed = Ui.Column(2, top);
                if (line.Message is { } message)
                {
                    var why = Ui.Text(message, 11.5, Palette.Label2, mono: true);
                    why.IsTextSelectionEnabled = true;
                    why.TextWrapping = TextWrapping.Wrap;
                    why.MaxLines = 6;
                    why.Margin = new Thickness(16, 0, 0, 0);
                    failed.Children.Add(why);
                }
                PrintedOutput(failed, line);
                return failed;
            default:
                var passed = Ui.Column(2, Ui.Row(6, Ui.Image("checkmark", 10, Palette.Positive), Ui.Text(line.Title, 12, Palette.Label2, mono: true)));
                PrintedOutput(passed, line);
                return passed;
        }
    }

    /// `file:line`, which opens the file there.
    private UIElement PlaceButton(string place)
    {
        var parts = place.Split(':');
        int? line = parts.Length > 1 && int.TryParse(parts[^1], CultureInfo.InvariantCulture, out var n) ? n : null;
        var path = line is null ? place : string.Join(":", parts[..^1]);
        // The file's name and line: a framework's test paths run deep, and the line is what must show. The whole path is its tip.
        var name = path.Split('/')[^1];
        var shown = line is { } at ? $"{name}:{at}" : name;
        var words = OpenGrindButton.Words(shown, OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
        Font.Mono(words, 11.5);
        var button = new OpenGrindButton(words, OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
        {
            IsEnabled = line is not null && codebase.Session.Project.Files.ContainsKey(path),
            VerticalAlignment = VerticalAlignment.Center,
        };
        ToolTipService.SetToolTip(button, place);
        button.Click += (_, _) => { if (line is { } at) model.OpenLocation(new BuildErrorLocation(path, at)); };
        return button;
    }

    private static int Identity(object? value) => value is null ? 0 : System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(value);

    /// A run's headline into `column`, and where its error points returned for the header; then the whole message of a run that reached no
    /// test, and each phase's tests.
    private FrameworkElement? RunView(StackPanel column, CodebaseRun run)
    {
        var rows = CodebaseRoom.Rows(run, codebase.Question, codebase.Session.Language);
        var passed = rows.Sum(r => r.Passed);
        var total = rows.Sum(r => r.Tests.Count);
        var (count, follow) = HeadlineParts(codebase, run, passed, total);
        column.Children.Add(VerdictLine(count, run.Result.Status == RunResult.StatusType.Passed, run.Result.Status.RanTests ? total - passed : 0));
        if (follow is not null)
        {
            var then = Ui.Text(follow, 12.5, Palette.Label2);
            then.TextWrapping = TextWrapping.Wrap;
            then.Margin = new Thickness(0, -10, 0, 0);
            column.Children.Add(then);
        }
        FrameworkElement? head = null;
        if (model.CodebaseErrorLocation is { } location)
        {
            var where = new OpenGrindButton(OpenGrindButton.Label("arrow.up.forward.square", $"{location.Path}:{location.Line}", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            where.Click += (_, _) => model.OpenLocation(location);
            head = where;
        }
        if (total == 0 && run.Result.Message is { } message)
        {
            var text = Ui.Text(message, 12, Palette.Label, mono: true);
            text.IsTextSelectionEnabled = true;
            text.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(text);
        }
        var phases = Ui.Column(8);
        foreach (var row in rows) phases.Children.Add(PhaseRow(row));
        var printed = CodebaseRoom.Printed(run);
        if (printed.Length > 0)
        {
            var toggle = new OpenGrindButton(OpenGrindButton.Words(showsPrinted ? "Hide printed output" : "Show printed output", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Left };
            toggle.Click += (_, _) => { showsPrinted = !showsPrinted; Draw(); };
            phases.Children.Add(toggle);
            if (showsPrinted)
            {
                var text = Ui.Text(printed, 11.5, Palette.Label2, mono: true);
                text.IsTextSelectionEnabled = true;
                text.TextWrapping = TextWrapping.Wrap;
                phases.Children.Add(text);
            }
        }
        column.Children.Add(phases);
        return head;
    }

    private FrameworkElement PhaseRow(CodebaseOutputRow row)
    {
        var failing = Failing(row);
        var allFailed = showsAllFailed.Contains(row.Id);
        var passedExamples = PassedExamples(row);
        var column = Ui.Column(6);
        var title = Ui.Text(row.Title, 12, Palette.Label2, FontWeights.Medium);
        title.MaxLines = 1;
        var count = Ui.Text($"{row.Passed}/{row.Tests.Count}", 11, Palette.Label3, mono: true);
        var capsules = Ui.Row(2);
        foreach (var test in row.Tests) capsules.Children.Add(new Border { Width = 3, Height = 12, CornerRadius = new CornerRadius(1.5), Background = test.Passed ? Palette.Positive : Palette.Negative });
        var head = Ui.Row(8, title, count, capsules);
        foreach (var child in head.Children.OfType<FrameworkElement>()) child.VerticalAlignment = VerticalAlignment.Center;
        column.Children.Add(head);
        // Failing tests first, each open: its name and why, then what it was given and what came back, and its own Copy. A hidden test's id names
        // the edge it checks, so it is only ever counted; a large test is never shown what it held. Two columns when there's room for two
        // failures side by side, one under the other otherwise.
        var grid = new AdaptiveColumns { MinColumnWidth = 320, ColumnSpacing = 24, RowSpacing = 10 };
        foreach (var test in allFailed ? failing : failing.Take(LinesPerPhase).ToList()) grid.Children.Add(TestLine(test, row));
        column.Children.Add(grid);
        if (failing.Count > LinesPerPhase)
        {
            var more = new OpenGrindButton(OpenGrindButton.Words(allFailed ? "Show fewer" : $"Show {failing.Count - LinesPerPhase} more", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Left };
            more.Click += (_, _) =>
            {
                if (!showsAllFailed.Remove(row.Id)) showsAllFailed.Add(row.Id);
                Draw();
            };
            column.Children.Add(more);
        }
        if (HiddenLine(row) is { } hidden) column.Children.Add(CountLine(hidden, row.Tests.All(t => t.Kind != CodebaseOutputRow.Test.KindType.Hidden || t.Passed)));
        foreach (var test in PassedLarge(row)) column.Children.Add(CopyableLine(LargeLine(test), test, row));
        if (passedExamples.Count > 0)
        {
            var open = showsPassed.Contains(row.Id);
            var label = OpenGrindButton.Label(open ? "chevron.down" : "chevron.right", open ? "Hide the passed examples" : $"{Format.Count(passedExamples.Count, "example")} passed",
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            var toggle = new OpenGrindButton(label, OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Left };
            toggle.Click += (_, _) =>
            {
                if (!showsPassed.Remove(row.Id)) showsPassed.Add(row.Id);
                Draw();
            };
            column.Children.Add(toggle);
            if (open) foreach (var test in passedExamples) column.Children.Add(CopyableLine(test.Name, test, row));
        }
        return column;
    }

    private FrameworkElement CopyableLine(string text, CodebaseOutputRow.Test test, CodebaseOutputRow row)
    {
        var grid = new Grid { ColumnSpacing = 8 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.Children.Add(CountLine(text, passed: true));
        var copy = CopyButton(test, row);
        Grid.SetColumn(copy, 1);
        grid.Children.Add(copy);
        return grid;
    }

    private static FrameworkElement CountLine(string text, bool passed)
    {
        var mark = Ui.Image(passed ? "checkmark" : "xmark", 9, passed ? Palette.Positive : Palette.Negative);
        mark.FontWeight = FontWeights.Bold;
        mark.VerticalAlignment = VerticalAlignment.Center;
        var words = Ui.Text(text, 12, Palette.Label);
        words.TextWrapping = TextWrapping.Wrap;
        words.VerticalAlignment = VerticalAlignment.Center;
        return Ui.Row(6, mark, words);
    }

    /// Ask, on a failing test (With AI): the failure goes to the assistant's field as a chip, with a short question to change.
    private FrameworkElement? AskButton(CodebaseFailureNote note)
    {
        if (!codebase.Format.WithAI || model.IsFinished) return null;
        var button = new OpenGrindButton(OpenGrindButton.Label("sparkles", "Ask", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { VerticalAlignment = VerticalAlignment.Center };
        button.Click += (_, _) => model.AskAboutFailure(note);
        button.Help("Ask the assistant about this failure: it goes with your question");
        AutomationProperties.SetName(button, $"Ask the assistant about {note.Test}");
        return button;
    }

    /// One Copy a test: its name, input, expected and actual output as labelled plain text, so one test's input never travels with another's output.
    private FrameworkElement CopyButton(CodebaseOutputRow.Test test, CodebaseOutputRow row)
    {
        var key = $"{row.Id}/{test.Id}";
        var done = copied == key;
        var button = new OpenGrindButton(OpenGrindButton.Label(done ? "checkmark" : "doc.on.doc", done ? "Copied" : "Copy", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { VerticalAlignment = VerticalAlignment.Center };
        button.Click += async (_, _) =>
        {
            var package = new Windows.ApplicationModel.DataTransfer.DataPackage();
            package.SetText(test.CopyText);
            Windows.ApplicationModel.DataTransfer.Clipboard.SetContent(package);
            copied = key;
            Draw();
            await Task.Delay(TimeSpan.FromSeconds(1.6));
            if (copied == key)
            {
                copied = null;
                Draw();
            }
        };
        button.Help("Copy this test: its name, input, expected and actual output");
        AutomationProperties.SetName(button, $"Copy {test.Name}");
        return button;
    }

    private FrameworkElement TestLine(CodebaseOutputRow.Test test, CodebaseOutputRow row)
    {
        var column = Ui.Column(3);
        var head = new Grid { ColumnSpacing = 6 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var mark = Ui.Image(test.Passed ? "checkmark" : "xmark", 9, test.Passed ? Palette.Positive : Palette.Negative);
        mark.FontWeight = FontWeights.Bold;
        mark.VerticalAlignment = VerticalAlignment.Center;
        head.Children.Add(mark);
        var name = test.Kind == CodebaseOutputRow.Test.KindType.Large ? Ui.Text(test.Name, 12, Palette.Label) : Ui.Text(test.Name, 11.5, Palette.Label, FontWeights.Medium, mono: true);
        name.MaxLines = 2;
        name.TextWrapping = TextWrapping.Wrap;
        name.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(name, 1);
        head.Children.Add(name);
        var copy = CopyButton(test, row);
        var actions = !test.Passed && AskButton(CodebaseRoom.FailureNote(test)) is { } ask ? Ui.Row(0, ask, copy) : copy;
        Grid.SetColumn(actions, 2);
        head.Children.Add(actions);
        column.Children.Add(head);
        if (!test.Passed)
        {
            var why = Ui.Text(Reason(test), 11.5, Palette.Negative, FontWeights.SemiBold);
            why.Margin = new Thickness(15, 0, 0, 0);
            why.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(why);
        }
        if (test.Kind == CodebaseOutputRow.Test.KindType.Large && !test.Passed)
        {
            var kept = Ui.Text("What it was given is a large file, kept back.", 11.5, Palette.Label3);
            kept.Margin = new Thickness(15, 0, 0, 0);
            kept.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(kept);
        }
        if (test.Example is { } example && !test.Passed)
        {
            var lines = Ui.Column(0);
            lines.Margin = new Thickness(15, 0, 0, 0);
            lines.Children.Add(Mono($"input    {example.Input}"));
            if (test.ExpectedValue is { } expected && test.ActualValue is { } actual)
            {
                // Printed the same way, the value that differs in bold, so the failure is the value and never the spacing.
                var comparison = ValueComparison.Compare(expected, actual);
                lines.Children.Add(Compared("expected ", comparison.Expected, Palette.Label2, null));
                lines.Children.Add(Compared("got      ", comparison.Got, Palette.Label2, Palette.Negative));
            }
            else
            {
                lines.Children.Add(Mono($"expected {example.Output}"));
                if (test.Actual is { } got) lines.Children.Add(Mono($"got      {got}"));
            }
            if (test.Error is { } error)
            {
                var text = Mono(error);
                text.Foreground = Palette.Negative;
                lines.Children.Add(text);
            }
            column.Children.Add(lines);
        }
        return column;
    }

    private static TextBlock Mono(string text)
    {
        var words = Ui.Text(text, 11.5, Palette.Label2, mono: true);
        words.IsTextSelectionEnabled = true;
        words.MaxLines = 2;
        words.TextWrapping = TextWrapping.Wrap;
        return words;
    }

    /// The parts as one line of text: the differing ones in bold, and in `differs` colour where given.
    private static TextBlock Compared(string label, List<ValueComparison.Part> parts, Brush color, Brush? differs)
    {
        var words = Ui.Text(label, 11.5, color, mono: true);
        words.IsTextSelectionEnabled = true;
        words.MaxLines = 2;
        words.TextWrapping = TextWrapping.Wrap;
        foreach (var part in parts)
        {
            words.Inlines.Add(new Run
            {
                Text = part.Text, FontFamily = Typefaces.Mono, FontSize = 11.5, FontWeight = part.Differs ? FontWeights.Bold : FontWeights.Normal,
                Foreground = part.Differs ? differs ?? color : color,
            });
        }
        return words;
    }
}

/// SwiftUI's `LazyVGrid(columns: [.adaptive(minimum:)])`: as many columns as fit at least `MinColumnWidth` wide, sharing the width, each item at
/// the top of its cell.
public sealed partial class AdaptiveColumns : Panel
{
    public double MinColumnWidth { get; set; } = 320;
    public double ColumnSpacing { get; set; }
    public double RowSpacing { get; set; }

    private int ColumnsFor(double width)
    {
        if (double.IsInfinity(width) || width <= 0) return 1;
        return Math.Max(1, (int)Math.Floor((width + ColumnSpacing) / (MinColumnWidth + ColumnSpacing)));
    }

    protected override Windows.Foundation.Size MeasureOverride(Windows.Foundation.Size available)
    {
        var columns = Math.Min(ColumnsFor(available.Width), Math.Max(1, Children.Count));
        var cell = double.IsInfinity(available.Width) ? MinColumnWidth : (available.Width - ColumnSpacing * (columns - 1)) / columns;
        double height = 0, rowHeight = 0;
        for (var i = 0; i < Children.Count; i++)
        {
            Children[i].Measure(new Windows.Foundation.Size(cell, double.PositiveInfinity));
            rowHeight = Math.Max(rowHeight, Children[i].DesiredSize.Height);
            if (i % columns == columns - 1 || i == Children.Count - 1)
            {
                height += rowHeight + (i == Children.Count - 1 ? 0 : RowSpacing);
                rowHeight = 0;
            }
        }
        return new Windows.Foundation.Size(double.IsInfinity(available.Width) ? cell : available.Width, height);
    }

    protected override Windows.Foundation.Size ArrangeOverride(Windows.Foundation.Size final)
    {
        var columns = Math.Min(ColumnsFor(final.Width), Math.Max(1, Children.Count));
        var cell = (final.Width - ColumnSpacing * (columns - 1)) / columns;
        double y = 0, rowHeight = 0;
        for (var i = 0; i < Children.Count; i++)
        {
            var column = i % columns;
            Children[i].Arrange(new Windows.Foundation.Rect(column * (cell + ColumnSpacing), y, cell, Children[i].DesiredSize.Height));
            rowHeight = Math.Max(rowHeight, Children[i].DesiredSize.Height);
            if (column == columns - 1)
            {
                y += rowHeight + RowSpacing;
                rowHeight = 0;
            }
        }
        return final;
    }
}

#endif

#if !OG_PURE
/// The seconds a run has taken, while an app task's framework starts and runs.
public sealed partial class CodebaseRunClock : UserControl
{
    private readonly DateTimeOffset started = DateTimeOffset.Now;
    private readonly TextBlock text = Ui.Text("0 s", 11.5, Palette.Label3, mono: true);
    private readonly Microsoft.UI.Xaml.DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(1) };

    public CodebaseRunClock()
    {
        Content = text;
        IsTabStop = false;
        timer.Tick += (_, _) => text.Text = $"{(int)(DateTimeOffset.Now - started).TotalSeconds} s";
        Loaded += (_, _) => timer.Start();
        Unloaded += (_, _) => timer.Stop();
    }
}
#endif
