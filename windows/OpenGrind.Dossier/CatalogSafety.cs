using System.Text.RegularExpressions;
using OpenGrind.Core;

namespace OpenGrind.Dossier;

/// The rules every catalog question must pass before a room opens it. The catalog tests run them
/// on the built catalog; `opengrind check-questions` runs them on questions built from source, so
/// a fix can be checked in seconds. Each issue is one line in words, without the question's id.
public static partial class CatalogSafety
{
    [System.Text.Json.Serialization.JsonConverter(typeof(RawEnum<Rule>))]
    public enum Rule
    {
        /// No invariant error (`DossierInvariants`).
        Invariants,
        /// Every figure is clean, themed, small, and gives nothing away.
        Figures,
        /// Nothing the interviewer may say before a hint speaks a locked phrase.
        SpokenLines,
        /// Nothing the candidate sees holds a locked phrase, as the output filter reads it.
        CandidateText,
        /// Hint triggers and interviewer notes don't count minutes: the plan scales with the interview.
        Pace,
    }

    /// Every rule's issues, in rule order. A line two rules find alike is given once.
    public static List<string> Issues(ProblemDossier dossier)
    {
        var seen = new HashSet<string>();
        return RawEnum.AllCases<Rule>().SelectMany(rule => Issues(dossier, rule)).Where(seen.Add).ToList();
    }

    public static List<string> Issues(ProblemDossier dossier, Rule rule)
    {
        var issues = rule switch
        {
            Rule.Invariants => InvariantIssues(dossier),
            Rule.Figures => FigureIssues(dossier),
            Rule.SpokenLines => SpokenLines(dossier),
            Rule.CandidateText => CandidateText(dossier),
            Rule.Pace => Pace(dossier),
            _ => throw new ArgumentOutOfRangeException(nameof(rule)),
        };
        // One line each, so a script can read them line by line.
        return issues.Select(i => LineBreaks().Replace(i, " ")).ToList();
    }

    // MARK: - Rules

    private static List<string> InvariantIssues(ProblemDossier dossier) =>
        DossierInvariants.Check(dossier).Where(i => i.Severity == VerificationReport.Severity.Error).Select(i => i.Description).ToList();

    private static List<string> FigureIssues(ProblemDossier dossier)
    {
        var issues = new List<string>();
        // A figure the catalog's build drew is shown as built (StatementFigure.Drawn): the hand-written SVG's rules aren't its.
        foreach (var figure in dossier.StatementFigures.Where(f => !f.Drawn))
        {
            var result = FigureSanitizer.Sanitize(figure.Svg);
            var problems = result.Problems.Concat(result.StyleProblems).ToList();
            if (problems.Count > 0)
                issues.Add($"figure {figure.Id}: {string.Join("; ", problems)}");
            // Hand-drawn ones are small; a grid drawn from data can be a few KB more.
            var bytes = System.Text.Encoding.UTF8.GetByteCount(figure.Svg);
            if (bytes >= FigureSanitizer.MaxBytes / 2)
                issues.Add($"figure {figure.Id} is {bytes} bytes; a catalog figure stays under {FigureSanitizer.MaxBytes / 2}");
        }
        VerificationReport.Code[] codes = [VerificationReport.Code.Figure, VerificationReport.Code.UnsafeFigure, VerificationReport.Code.RevealsInsight];
        issues.AddRange(DossierInvariants.Check(dossier).Where(i => codes.Contains(i.Code)).Select(i => i.Description));
        return issues;
    }

    /// The lines the interviewer may say before any hint, as they will be heard: the filter
    /// reads `MinPriorityQueue` the way the voice says it, so a clarification naming it is dropped.
    private static List<string> SpokenLines(ProblemDossier dossier)
    {
        var filter = new OutputFilter(dossier);
        // A clarification is answered after the candidate asked it, so its question counts as said.
        var lines = dossier.Clarifications.Select(c => (Said: c.Answer, Heard: c.Question, What: $"the answer to \"{c.Question}\"")).ToList();
        foreach (var wrong in dossier.WrongApproaches)
        {
            lines.Add((wrong.Probe, "", $"wrong approach {wrong.Id}'s probe"));
            lines.Add((wrong.Counterexample, "", $"wrong approach {wrong.Id}'s counterexample"));
        }
        lines.AddRange(dossier.FollowUps.Select(f => (f.Question, "", "a follow-up")));
        var result = new List<string>();
        foreach (var line in lines)
        {
            var context = new OutputFilter.Context(Phase.Clarify, hintLevelReached: 0, candidateText: line.Heard);
            if (!filter.Leaks(line.Said, context)) continue;
            result.Add($"{line.What} speaks {LockedPhrases(line.Said, context, dossier)} before any hint: \"{line.Said}\"");
        }
        return result;
    }

    private static List<string> CandidateText(ProblemDossier dossier)
    {
        var filter = new OutputFilter(dossier);
        var seen = new List<(string Text, string What)> { (dossier.Statement, "the statement") };
        seen.AddRange(dossier.Constraints.Select((c, i) => (c, $"constraint {i + 1}")));
        seen.AddRange(dossier.Examples.Select((e, i) => (string.Join(" ", [e.Input, e.Output, e.Explanation ?? ""]), $"example {i + 1}")));
        foreach (var figure in dossier.StatementFigures)
        {
            seen.Add((figure.Caption, $"figure {figure.Id}'s caption"));
            seen.Add((figure.Alt, $"figure {figure.Id}'s alt text"));
            seen.AddRange(FigureSanitizer.Sanitize(figure.Svg).Text.Select(t => (t, $"figure {figure.Id}'s text")));
        }
        var context = new OutputFilter.Context(Phase.Approach);
        var result = new List<string>();
        foreach (var item in seen)
        {
            if (!filter.Leaks(item.Text, context)) continue;
            var shown = item.What == "the statement" ? "" : $": \"{Characters.Prefix(item.Text, 80)}{(Characters.Count(item.Text) > 80 ? "…" : "")}\"";
            result.Add($"{item.What} shows {LockedPhrases(item.Text, context, dossier)}{shown}");
        }
        return result;
    }

    /// Finding absolute-minutes-dont-scale: the plan scales with the interview's length and the
    /// hint timing with the interviewer's style, so "after about five minutes" or "done coding
    /// around the thirty-minute mark" is wrong in most interviews and contradicts the style.
    private static List<string> Pace(ProblemDossier dossier)
    {
        static bool CountsMinutes(string text) => MinutesWord().IsMatch(text);
        var texts = dossier.Hints.Select(h => (h.When, $"hint {h.Level}'s trigger counts")).ToList();
        texts.Add((dossier.InterviewerNotes, "the interviewer notes count"));
        var result = new List<string>();
        foreach (var (text, what) in texts)
        {
            if (!CountsMinutes(text)) continue;
            var sentences = SentenceEnd().Replace(text, "$1\n").Split('\n', StringSplitOptions.RemoveEmptyEntries).Where(CountsMinutes);
            result.Add($"{what} minutes: \"{string.Join(" ", sentences)}\"");
        }
        return result;
    }

    // MARK: - Helpers

    /// The locked phrases `text` says, each quoted: a filter is built per phrase, since a phrase
    /// locks on its own words and the hints that unlock it.
    private static string LockedPhrases(string text, OutputFilter.Context context, ProblemDossier dossier)
    {
        var said = dossier.NeverReveal.Where(p => new OutputFilter([p], dossier.Hints).Leaks(text, context)).ToList();
        return said.Count == 0 ? "a locked phrase" : string.Join(" and ", said.Select(p => $"\"{p}\""));
    }

    [GeneratedRegex(@"\s*\n\s*")]
    private static partial Regex LineBreaks();

    [GeneratedRegex(@"\bminutes?\b", RegexOptions.IgnoreCase)]
    private static partial Regex MinutesWord();

    [GeneratedRegex(@"([.!?])\s+")]
    private static partial Regex SentenceEnd();
}
