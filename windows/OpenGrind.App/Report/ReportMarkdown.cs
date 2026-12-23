using System.Globalization;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The report as a Markdown file ("Export as Markdown"): the same sections as the report screen, in the same order, with the optimal
/// solution and full transcript at the end.
public static class ReportMarkdown
{
    public static string Render(ReportDocument document)
    {
        var @out = new List<string>();
        void Line(string text = "") => @out.Add(text);

        Line($"# {document.Title}");
        Line();
        var facts = new List<string>
        {
            Format.DateTime(document.StartedAt),
            Format.DifficultyWord(document.Problem.Difficulty),
            document.IsDesign ? HomeFile.Shared.NameOfCategory("system-design") : document.LanguageLabel,
            document.IsLearn ? "Learn, no time limit" : $"{(int)document.DurationMinutes} min planned",
            Format.Mode(document.Mode),
            document.IsLearn ? $"with {document.InterviewerName}" : Format.Strictness(document.Strictness) + " interviewer",
        };
        if (document.IsRandom) facts.Add("random interview");
        Line(string.Join(" · ", facts));
        if (document.Outcome is { } outcome)
        {
            Line();
            Line($"{Format.EndReason(outcome.EndReason)} after {Format.Duration(outcome.Elapsed)}; last phase: {outcome.LastPhase.DisplayName}.");
        }

        if (document.IsLearn)
        {
            Line();
            if (document.Summary is { } summary) Line(summary.Markdown(Fence(document.Language)));
            else Line($"_No summary{(document.Outcome?.ReportError is { } why ? $": {why}" : ".")}_");
        }
        else if (document.Report is { } report)
        {
            Line();
            Line($"## Overall: {report.Overall.DisplayName}");
            Line();
            Line(report.Headline);

            Line();
            Line("## By dimension");
            foreach (var dimension in report.Dimensions)
            {
                Line();
                Line($"### {Format.RubricDimension(dimension.Dimension)}: {dimension.Score}/5, {dimension.Signal.DisplayName}");
                Line();
                Line(dimension.Summary);
                if (report.LacksQuote(dimension))
                {
                    Line();
                    Line($"_{Report.NoQuoteLine}_");
                }
                foreach (var quote in dimension.ShownEvidence)
                {
                    var at = quote.Minute is { } minute ? $"[{Format.Clock(minute * 60)}] " : "";
                    Line($"- {at}“{quote.Quote}”: {quote.Comment}");
                }
            }

            List("## Strengths", report.WentWell, @out);
            List("## Where to focus", report.ToWorkOn, @out);

            if (report.Timeline.Count > 0)
            {
                Line();
                Line("## Timeline");
                Line();
                foreach (var entry in report.Timeline)
                    Line($"- {Format.Clock(entry.Minute * 60)} {entry.Phase.Name(document.Format, document.DesignRound)}: {entry.Event}");
            }
        }
        else if (document.Outcome?.ReportError is { } problem)
        {
            Line();
            Line($"_No report: {problem}_");
        }

        if (!document.IsLearn && document.PhaseTimings.Any(t => t.Actual is not null))
        {
            Line();
            Line("## Time plan");
            Line();
            Line("| Phase | Planned | Actual |");
            Line("|---|---|---|");
            foreach (var row in document.PhaseTimings)
                Line($"| {row.Phase.Name(document.Format, document.DesignRound)} | {Format.Duration(row.Planned)} | {(row.Actual is { } actual ? Format.Duration(actual) : "skipped")} |");
        }

        if (!document.IsDesign && document.FinalCode is { } code)
        {
            Line();
            Line("## Final code");
            Line();
            Line($"```{Fence(document.Language)}");
            Line(TrimNewlines(code));
            Line("```");
        }
        foreach (var draft in document.OtherDrafts)
        {
            Line();
            Line($"### Draft left in {draft.Language.DisplayName}");
            Line();
            Line($"```{Fence(draft.Language)}");
            Line(TrimNewlines(draft.Code));
            Line("```");
        }
        if (document.LastRun is { } run)
        {
            var summary = new RunSummary(run);
            Line();
            Line($"Last run: {summary.Headline}." + (summary.HiddenSummary is { } hidden ? $" {hidden}." : ""));
        }

        if (document.Report?.OptimalSolution is { } solution)
        {
            Line();
            Line($"## {(document.IsDesign ? "Reference design" : "Optimal solution")}: {solution.Name}");
            Line();
            Line(document.IsDesign ? solution.Idea : $"{solution.Idea} {Complexity(solution.TimeComplexity, solution.SpaceComplexity)}");
            if (solution.Explanation.Length > 0) { Line(); Line(solution.Explanation); }
            if (solution.ComparedToCandidate.Length > 0) { Line(); Line($"Compared with yours: {solution.ComparedToCandidate}"); }
            if (solution.Code.Length > 0)
            {
                Line();
                Line($"```{Fence(document.Language)}");
                Line(TrimNewlines(solution.Code));
                Line("```");
            }
        }

        if (document.Transcript.Count > 0)
        {
            Line();
            Line("## Transcript");
            Line();
            foreach (var entry in document.Transcript)
            {
                Line($"**{Format.Clock(entry.Start)} {Speaker(entry, document.InterviewerName)}:** {entry.Text}{(entry.Interrupted ? "…" : "")}");
                Line();
            }
            if (@out.Count > 0 && @out[^1] == "") @out.RemoveAt(@out.Count - 1);
        }
        return string.Join("\n", @out) + "\n";
    }

    private static void List(string title, List<string> items, List<string> @out)
    {
        if (items.Count == 0) return;
        @out.Add("");
        @out.Add(title);
        @out.Add("");
        @out.AddRange(items.Select(i => $"- {i}"));
    }

    /// Swift's `trimmingCharacters(in: .newlines)`.
    private static string TrimNewlines(string text) => text.Trim('\n', '\r', '\v', '\f', '\u0085', (char)0x2028, (char)0x2029);

    /// "Time O(n), space O(1).": the model often ends each with its own stop, which is dropped before the join.
    public static string Complexity(string time, string space)
    {
        static string Clause(string text)
        {
            var trimmed = text.Trim();
            return trimmed.EndsWith('.') && !trimmed.EndsWith("...", StringComparison.Ordinal) ? trimmed[..^1] : trimmed;
        }
        return $"Time {Clause(time)}, space {Clause(space)}.";
    }

    public static string Speaker(TranscriptEntry entry, string interviewer) => entry.Speaker switch
    {
        OpenGrind.Core.Speaker.Interviewer => interviewer,
        OpenGrind.Core.Speaker.Candidate => "You",
        _ => "Event",
    };

    public static string Fence(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => "python",
        CodeLanguage.Cpp => "cpp",
        CodeLanguage.Java => "java",
        CodeLanguage.JavaScript => "javascript",
        _ => "sql",
    };

    /// "2026-10-29 Trapping Rain Water.md".
    public static string SuggestedFileName(ReportDocument document)
    {
        var day = document.StartedAt.ToLocalTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var title = document.Problem.Title.Replace("/", "-").Replace(":", "-");
        return $"{day} {title}.md";
    }
}
