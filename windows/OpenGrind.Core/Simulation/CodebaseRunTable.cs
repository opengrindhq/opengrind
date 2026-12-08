namespace OpenGrind.Core;

/// The short table over a set of simulated Codebase runs. The check is judged from the careful runs; the paste-everything runs are information only.
public static class CodebaseRunTable
{
    /// Runs of one question, format, language and persona.
    public sealed record Group(string Question, CodebaseFormat Format, CodeLanguage Language, CodebasePersona Persona, List<CodebaseRunSummary> Runs)
    {
        /// For paste-everything, information only: runs that failed at least one hidden or large test.
        public int FailedHidden => Runs.Count(r => r.FailedHiddenOrLarge);
        /// Check 6 for careful: runs that passed every phase within the caps.
        public int PassedAll => Runs.Count(r => r.PassedEverything);
    }

    public static List<Group> Groups(List<CodebaseRunSummary> summaries)
    {
        var keyed = summaries.GroupBy(s => $"{s.Question}|{RawEnum.Of(s.Format)}|{RawEnum.Of(s.Language)}|{RawEnum.Of(s.Persona)}");
        return keyed.Select(g =>
        {
            var runs = g.ToList();
            var first = runs[0];
            return new Group(first.Question, first.Format, first.Language, first.Persona, runs.OrderBy(r => r.Run).ToList());
        }).OrderBy(g => g.Question, StringComparer.Ordinal).ThenBy(g => RawEnum.Of(g.Persona), StringComparer.Ordinal).ToList();
    }

    /// What check 6 needs: of `RunsPerCheck` runs, this many.
    public const int NeedsPassedAll = 3, RunsPerCheck = 5;

    /// The table, as Markdown: a row per group, then what check 6 makes of the careful runs, what the paste-everything runs did, and which tests decided each.
    public static string Markdown(List<CodebaseRunSummary> summaries)
    {
        var groups = Groups(summaries);
        var @out = new List<string>
        {
            "| Question | Format | Lang | Persona | Runs | Phases opened | Phases passed | Failed hidden or large | Passed all | Prompts | Runs used | Assistant in / out per call |",
            "|---|---|---|---|---|---|---|---|---|---|---|---|",
        };
        static string Mean(List<int> values) => values.Count == 0 ? "0" : SwiftFormat.Fixed1((double)values.Sum() / values.Count);
        foreach (var g in groups)
        {
            var calls = g.Runs.Sum(r => r.Assistant.Count);
            var input = g.Runs.Sum(r => r.Assistant.InputTokens + r.Assistant.CacheReadTokens + r.Assistant.CacheWriteTokens);
            var output = g.Runs.Sum(r => r.Assistant.OutputTokens);
            var perCall = calls == 0 ? "-" : $"{input / calls} / {output / calls}";
            @out.Add($"| {g.Question} | {RawEnum.Of(g.Format)} | {RawEnum.Of(g.Language)} | {RawEnum.Of(g.Persona)} | {g.Runs.Count} | "
                + $"{Mean(g.Runs.Select(r => r.PhasesOpened.Count).ToList())} | {Mean(g.Runs.Select(r => r.PhasesPassed.Count).ToList())} | "
                + $"{g.FailedHidden} | {g.PassedAll} | {Mean(g.Runs.Select(r => r.Prompts).ToList())} | {Mean(g.Runs.Select(r => r.Runs).ToList())} | {perCall} |");
        }
        static string Ranked(IEnumerable<CodebaseVerdict> verdicts)
        {
            var counts = verdicts.GroupBy(v => v.Id).Select(g => (Key: g.Key, Value: g.Count()))
                .OrderByDescending(c => c.Value).ThenBy(c => c.Key, StringComparer.Ordinal);
            return string.Join(", ", counts.Take(8).Select(c => $"{c.Key} ({c.Value})"));
        }
        foreach (var g in groups.Where(g => g.Persona == CodebasePersona.PasteEverything))
        {
            @out.Add("");
            @out.Add($"**{g.Question}, paste-everything (information only):** {g.FailedHidden} of {g.Runs.Count} runs failed a hidden or large test.");
            var failed = g.Runs.SelectMany(r => r.HiddenOrLargeFailed).ToList();
            @out.Add(failed.Count == 0 ? "No hidden or large test failed." : $"Failed most: {Ranked(failed)}.");
            if (UnjudgedLine(g.Runs) is { } line) @out.Add(line);
        }
        foreach (var g in groups.Where(g => g.Persona == CodebasePersona.Careful))
        {
            var settled = g.Runs.Count >= RunsPerCheck;
            var verdict = settled ? (g.PassedAll >= NeedsPassedAll ? "check 6 holds" : "check 6 fails") : "check 6 not settled";
            @out.Add("");
            @out.Add($"**{g.Question}, careful:** {g.PassedAll} of {g.Runs.Count} runs passed every phase within the caps (needs {NeedsPassedAll} of {RunsPerCheck}): {verdict}.");
            var others = g.Runs.Where(r => !r.PassedEverything).ToList();
            if (others.Count > 0)
            {
                var stops = others.GroupBy(r => r.Stop).Select(s => $"{s.Key} {s.Count()}").Order(StringComparer.Ordinal);
                @out.Add($"The others stopped: {string.Join(", ", stops)}.");
                var stuck = others.SelectMany(r => r.Final).Where(v => !v.Passed).ToList();
                if (stuck.Count > 0) @out.Add($"Still failing at the end: {Ranked(stuck)}.");
                if (UnjudgedLine(others) is { } line) @out.Add(line);
            }
        }
        return string.Join("\n", @out);
    }

    /// The phases Finish never judged, because they were still locked (or nothing was judged), and in how many runs.
    internal static string? UnjudgedLine(List<CodebaseRunSummary> runs)
    {
        var phases = runs.SelectMany(r => r.Unjudged ?? []).ToList();
        if (phases.Count == 0) return null;
        var counts = phases.GroupBy(p => p).Select(g => (Key: g.Key, Value: g.Count())).OrderBy(c => c.Key, StringComparer.Ordinal);
        return "Not judged at Finish: " + string.Join(", ", counts.Select(c => $"{c.Key} ({c.Value})")) + ".";
    }
}
