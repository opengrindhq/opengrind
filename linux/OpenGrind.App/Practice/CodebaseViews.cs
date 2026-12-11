using System.Globalization;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

// Pure Codebase output & reply segment helpers (full Avalonia Codebase views are added in M3 Task 5).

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

/// What the Codebase output draws for one test and one run, as words (Avalonia visual body is added in Task 5).
public sealed partial class CodebaseOutput
{
    public const int LinesPerPhase = 4;

    public static bool HasNews(bool isRunningCode, CodebaseRoom codebase) =>
        isRunningCode || codebase.Session.LastRun is not null || codebase.Session.Submission is not null || codebase.SubmitProblem is not null;

    public static List<CodebaseOutputRow.Test> Failing(CodebaseOutputRow row) =>
        row.Tests.Where(t => t.Kind != CodebaseOutputRow.Test.KindType.Hidden && !t.Passed).ToList();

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

    public static string? HiddenLine(CodebaseOutputRow row)
    {
        var hidden = row.Tests.Where(t => t.Kind == CodebaseOutputRow.Test.KindType.Hidden).ToList();
        return hidden.Count == 0 ? null : $"Hidden tests: {hidden.Count(t => t.Passed)} of {hidden.Count} passed";
    }

    public static string LargeLine(CodebaseOutputRow.Test test)
    {
        if (!test.Passed) return $"{test.Name} · {Reason(test)}";
        return Time(test) is { } time ? $"{test.Name} · {time}" : test.Name;
    }

    public static string Reason(CodebaseOutputRow.Test test)
    {
        var why = test.Failure ?? (test.TimedOut ? CodebaseTestFailure.Slow : CodebaseTestFailure.Wrong);
        if (test.Kind != CodebaseOutputRow.Test.KindType.Large) return why.Label;
        var limit = test.LimitMs is { } l ? Seconds(l) : null;
        var took = test.TimeMs is { } t && t > 0 ? Seconds(t) : null;
        if (why == CodebaseTestFailure.Slow)
        {
            if (limit is null) return why.Label;
            var over = test.TimeMs is { } ms && ms > (test.LimitMs ?? 0);
            return $"{why.Label} · " + (over ? $"{took ?? ""}, over {limit}" : $"over {limit}");
        }
        if (took is null) return why.Label;
        return $"{why.Label} · {took}" + (limit is null ? "" : $" of {limit}");
    }

    public static string? Time(CodebaseOutputRow.Test test)
    {
        if (test.TimeMs is not { } ms) return null;
        var limit = test.LimitMs is { } l ? $" of {Seconds(l)}" : "";
        return test.TimedOut ? $"ran out of time{(limit.Length == 0 ? "" : $" ({Seconds(test.LimitMs ?? 0)})")}" : $"{Seconds(ms)}{limit}";
    }

    public static string Seconds(double ms) =>
        ms >= 10_000 ? string.Create(CultureInfo.InvariantCulture, $"{ms / 1000:0} s") : string.Create(CultureInfo.InvariantCulture, $"{ms / 1000:0.0} s");

    public static string Headline(CodebaseRoom codebase, CodebaseRun run, int passed, int total)
    {
        switch (run.Result.Status)
        {
            case RunResult.StatusType.CompileError: return "The project didn't compile or load.";
            case RunResult.StatusType.Unavailable: return run.Result.Message ?? "This language can't run here.";
            case RunResult.StatusType.InternalError: return run.Result.Message ?? "The run didn't finish.";
        }
        var line = $"{passed} of {Format.Count(total, "test")} passed";
        if (codebase.Question.TestsMissing)
        {
            line += ". The hidden and large tests aren't downloaded yet, so Finish can't judge them.";
        }
        else if (codebase.JustOpened is { } opened)
        {
            line += $". {opened.Title} is open.";
        }
        else if (codebase.Session.Progress.IsComplete && codebase.Format != CodebaseFormat.Assessment)
        {
            line += ". Every phase is open. Finish runs the hidden tests.";
        }
        else if (codebase.Session.Progress.IsComplete)
        {
            line += ". Submit when you're ready.";
        }
        return line;
    }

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

    public static string SubmissionLine(CodebaseRun submission)
    {
        var hidden = submission.Dossier.Tests.Where(t => !t.Visible).Select(t => t.Id).ToHashSet();
        var cases = submission.Result.TestedCases.Where(c => hidden.Contains(c.TestID)).ToList();
        var passed = cases.Count(c => c.Passed);
        return submission.Result.Status.RanTests
            ? $"Submitted: {passed} of {Format.Count(cases.Count, "hidden test")} passed."
            : $"Submitted: the project didn't run. {submission.Result.Message ?? ""}";
    }

    public static string OutputLabel(string output)
    {
        var lines = output.Split('\n');
        var cut = lines[^1].StartsWith("[… ", StringComparison.Ordinal);
        var count = lines.Length - (cut ? 1 : 0);
        return $"Output ({count}{(cut ? "+" : "")} {(count == 1 && !cut ? "line" : "lines")})";
    }
}

/// Adaptive multi-column layout panel: as many columns as fit at least `MinColumnWidth` wide, sharing the width.
public sealed class AdaptiveColumns : Avalonia.Controls.Panel
{
    public double MinColumnWidth { get; set; } = 320;
    public double ColumnSpacing { get; set; }
    public double RowSpacing { get; set; }

    private int ColumnsFor(double width)
    {
        if (double.IsInfinity(width) || width <= 0) return 1;
        return Math.Max(1, (int)Math.Floor((width + ColumnSpacing) / (MinColumnWidth + ColumnSpacing)));
    }

    protected override Avalonia.Size MeasureOverride(Avalonia.Size available)
    {
        var columns = Math.Min(ColumnsFor(available.Width), Math.Max(1, Children.Count));
        var cell = double.IsInfinity(available.Width) ? MinColumnWidth : (available.Width - ColumnSpacing * (columns - 1)) / columns;
        double height = 0, rowHeight = 0;
        for (var i = 0; i < Children.Count; i++)
        {
            Children[i].Measure(new Avalonia.Size(cell, double.PositiveInfinity));
            rowHeight = Math.Max(rowHeight, Children[i].DesiredSize.Height);
            if (i % columns == columns - 1 || i == Children.Count - 1)
            {
                height += rowHeight + (i == Children.Count - 1 ? 0 : RowSpacing);
                rowHeight = 0;
            }
        }
        return new Avalonia.Size(double.IsInfinity(available.Width) ? cell : available.Width, height);
    }

    protected override Avalonia.Size ArrangeOverride(Avalonia.Size final)
    {
        var columns = Math.Min(ColumnsFor(final.Width), Math.Max(1, Children.Count));
        var cell = (final.Width - ColumnSpacing * (columns - 1)) / columns;
        double y = 0, rowHeight = 0;
        for (var i = 0; i < Children.Count; i++)
        {
            var column = i % columns;
            Children[i].Arrange(new Avalonia.Rect(column * (cell + ColumnSpacing), y, cell, Children[i].DesiredSize.Height));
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
