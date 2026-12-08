namespace OpenGrind.Core;

/// Facts about what ran, worked out by code for the report: the final run, each quiet check in brief, and each bug
/// with when it appeared and went. Pure, and computed when the report is written, so a report written again from History follows
/// the rules of that day.
///
/// A bug is a test that failed after it had passed, or after a run of the candidate's own included it. Failures before either are
/// code still being written, listed only by when each test first passed. A run that didn't compile or load, or whose runner
/// failed, says nothing about any one test. Spans are kept per language: switching language is neither a fix nor a bug. Whether
/// the interviewer asked about the failing input is not worked out: interviewers describe a kind of case rather than the literal
/// input, and speech recognition writes numbers many ways, so the report reads the transcript inside each bug's window instead.
public sealed record FactSheet
{
    public sealed record Bug
    {
        public CodeLanguage Language { get; set; }
        public List<string> Tests { get; set; } = [];
        public HashSet<string> Hidden { get; set; } = [];
        public double AppearedAt { get; set; }
        /// Null: still failing at the end, or when they left the language.
        public double? WentAt { get; set; }
        /// When they switched away from the language with it still failing.
        public double? LeftAtSwitch { get; set; }
        /// One of its tests had passed before.
        public bool Regression { get; set; }
        /// The smallest failing input when it appeared.
        public FailedCase? Smallest { get; set; }
        /// Their first run inside the span that showed one of its tests with input, expected and output (the room shows the
        /// examples and one failure: the first failing example, else the first failing hidden test).
        public double? ShownToThemAt { get; set; }
        /// Their first run inside the span that showed it only as a failing count.
        public double? CountedForThemAt { get; set; }
        /// How many of their own runs fell inside the span.
        public int TheirRuns { get; set; }
    }

    public sealed record CheckLine
    {
        public double From { get; set; }
        public double To { get; set; }
        public int Count { get; set; }
        public string Text { get; set; } = "";
    }

    public QuietCheck? FinalRun { get; }
    /// Their own last run, when it ran exactly the code the final check ran.
    public double? FinalAlsoTheirRunAt { get; }
    public List<CheckLine> Checks { get; }
    public int OmittedChecks { get; }
    public List<Bug> Bugs { get; }
    /// When each test first passed, per language, in time order.
    public List<(CodeLanguage Language, string Test, double At)> FirstPassed { get; }
    /// Checks were on for this interview (the input has a list, maybe empty).
    public bool ChecksWereOn { get; }
    internal bool Switched { get; }

    internal const int MaxCheckLines = 30;

    public FactSheet(ReportInput input)
    {
        var quiet = input.QuietChecks ?? [];
        ChecksWereOn = input.QuietChecks is not null;
        Switched = (input.LanguageSwitches ?? []).Count > 0;
        var finalCheck = quiet.LastOrDefault(c => c.IsFinal);
        FinalRun = finalCheck;
        if (finalCheck is not null && input.TestRuns.Count > 0 && input.CodeTimeline.Count > 0
            && input.TestRuns[^1] is var last && last.Code == input.CodeTimeline[^1].Code
            && new RunBrief(last.Result, input.Config.Dossier).SameOutcome(finalCheck.Brief))
        {
            FinalAlsoTheirRunAt = last.At;
        }
        else
        {
            FinalAlsoTheirRunAt = null;
        }
        (Checks, OmittedChecks) = CheckLines(quiet.Where(c => !c.IsFinal).ToList(), Switched);
        (Bugs, FirstPassed) = ComputeBugs(input);
    }

    // MARK: - Checks in brief

    internal static (List<CheckLine>, int) CheckLines(List<QuietCheck> checks, bool switched)
    {
        var lines = new List<CheckLine>();
        RunBrief? lastBrief = null;
        CodeLanguage? lastLanguage = null;
        foreach (var check in checks)
        {
            if (lastBrief is { } previous && previous.SameOutcome(check.Brief) && lastLanguage == check.Language && lines.Count > 0)
            {
                var line = lines[^1] with { };
                lines.RemoveAt(lines.Count - 1);
                line.To = check.At;
                line.Count += 1;
                lines.Add(line);
            }
            else
            {
                lines.Add(new CheckLine { From = check.At, To = check.At, Count = 1, Text = Describe(check, switched) });
            }
            lastBrief = check.Brief;
            lastLanguage = check.Language;
        }
        if (lines.Count <= MaxCheckLines) return (lines, 0);
        var head = MaxCheckLines / 3;
        var omitted = lines.Count - MaxCheckLines;
        return ([.. lines.Take(head), .. lines.Skip(lines.Count - (MaxCheckLines - head))], omitted);
    }

    internal static string Describe(QuietCheck check, bool switched)
    {
        var brief = check.Brief;
        var text = (switched ? $"{check.Language.DisplayName}, " : "") + brief.Tally(check.Language);
        if (brief.SaysWhichTestsPass && brief.FailingIDs.Count > 0)
        {
            text += " (failing " + string.Join(", ", brief.FailingIDs.Take(6)) + (brief.FailingIDs.Count > 6 ? ", …" : "") + ")";
        }
        if (brief.Stages is { } stages) text += $"; by stage: {stages}";
        return text;
    }

    // MARK: - Bugs

    private sealed class Observation
    {
        public double At;
        public CodeLanguage Language;
        public RunBrief Brief = null!;
        /// Their own run, and which failing test it showed in full.
        public bool Theirs;
        public HashSet<string> Shown = [];
    }

    private sealed class Span
    {
        public double AppearedAt;
        public bool Regression;
        public FailedCase? Smallest;
        public bool Hidden;
        public double? ShownAt;
        public double? CountedAt;
        public int TheirRuns;
        public double? WentAt;
        public double? LeftAt;
    }

    private readonly record struct Key(CodeLanguage Language, string Test);

    /// Spans that opened and closed together are one bug.
    private readonly record struct Group(CodeLanguage Language, double Appeared, double? Went, double? Left);

    internal static (List<Bug>, List<(CodeLanguage Language, string Test, double At)>) ComputeBugs(ReportInput input)
    {
        var dossier = input.Config.Dossier;
        var examples = dossier.Tests.Where(t => t.Visible).Select(t => t.Id).ToHashSet();
        var observations = input.TestRuns.Select(run =>
        {
            var visible = run.Result.Cases.Where(c => c.Visible).Select(c => c.TestID).ToHashSet();
            var shown = new HashSet<string>(visible);
            if (run.Result.ShownFailure is { } failure) shown.Add(failure.TestID);
            return new Observation
            {
                At = run.At, Language = run.Result.Language, Brief = new RunBrief(run.Result, dossier), Theirs = true, Shown = shown,
            };
        }).ToList();
        observations.AddRange((input.QuietChecks ?? []).Where(c => c.FromTheirRun != true).Select(c =>
            new Observation { At = c.At, Language = c.Language, Brief = c.Brief, Theirs = false, Shown = [] }));
        // Their runs first at the same moment: a final check that copies one adds nothing.
        observations = observations.OrderBy(o => o.At).ThenBy(o => o.Theirs ? 0 : 1).ToList();
        var switches = (input.LanguageSwitches ?? []).OrderBy(s => s.At).ToList();

        var open = new Dictionary<Key, Span>();
        var closed = new Dictionary<Key, List<Span>>();
        var everPassed = new HashSet<Key>();
        var armed = new HashSet<Key>();
        var firstPass = new Dictionary<Key, double>();
        var switchIndex = 0;

        void Close(Key key, double? went, double? left)
        {
            if (!open.Remove(key, out var span)) return;
            span.WentAt = went;
            span.LeftAt = left;
            if (!closed.TryGetValue(key, out var list)) closed[key] = list = [];
            list.Add(span);
        }

        foreach (var o in observations)
        {
            while (switchIndex < switches.Count && switches[switchIndex].At <= o.At)
            {
                var change = switches[switchIndex];
                foreach (var key in open.Keys.Where(k => k.Language == change.From).ToList()) Close(key, went: null, left: change.At);
                switchIndex += 1;
            }
            if (!o.Brief.SaysWhichTestsPass) continue;
            var hiddenFailing = o.Brief.HiddenFailingIDs(examples);
            foreach (var id in o.Brief.PassingIDs)
            {
                var key = new Key(o.Language, id);
                if (open.ContainsKey(key)) Close(key, went: o.At, left: null);
                everPassed.Add(key);
                armed.Add(key);
                firstPass.TryAdd(key, o.At);
            }
            foreach (var id in o.Brief.FailingIDs)
            {
                var key = new Key(o.Language, id);
                var shown = o.Theirs && o.Shown.Contains(id);
                if (open.TryGetValue(key, out var span))
                {
                    if (o.Theirs)
                    {
                        span.TheirRuns += 1;
                        if (shown && span.ShownAt is null) span.ShownAt = o.At;
                        if (!shown && span.CountedAt is null) span.CountedAt = o.At;
                    }
                }
                else if (armed.Contains(key) || o.Theirs)
                {
                    open[key] = new Span
                    {
                        AppearedAt = o.At, Regression = everPassed.Contains(key),
                        Smallest = o.Brief.Failing.FirstOrDefault(f => f.TestID == id), Hidden = hiddenFailing.Contains(id),
                        ShownAt = shown ? o.At : null, CountedAt = o.Theirs && !shown ? o.At : null, TheirRuns = o.Theirs ? 1 : 0,
                    };
                }
                if (o.Theirs) armed.Add(key);
            }
        }
        foreach (var key in open.Keys.ToList()) Close(key, went: null, left: null);

        var order = new Dictionary<string, int>();
        foreach (var (test, i) in dossier.Tests.Select((t, i) => (t, i))) order.TryAdd(test.Id, i);
        int OrderOf(string id) => order.TryGetValue(id, out var i) ? i : int.MaxValue;
        (int, int, string) Rank(FailedCase c) => (c.Size, OrderOf(c.TestID), c.TestID);
        var grouped = new Dictionary<Group, Bug>();
        foreach (var (key, spans) in closed)
        {
            foreach (var span in spans)
            {
                var g = new Group(key.Language, span.AppearedAt, span.WentAt, span.LeftAt);
                if (!grouped.TryGetValue(g, out var bug))
                {
                    bug = new Bug
                    {
                        Language = key.Language, Tests = [], Hidden = [], AppearedAt = span.AppearedAt, WentAt = span.WentAt,
                        LeftAtSwitch = span.LeftAt, Regression = false, Smallest = null, ShownToThemAt = null, CountedForThemAt = null,
                        TheirRuns = 0,
                    };
                }
                bug.Tests.Add(key.Test);
                if (span.Hidden) bug.Hidden.Add(key.Test);
                bug.Regression = bug.Regression || span.Regression;
                // Ties go to the earlier test in the dossier: `closed` has no fixed order.
                if (span.Smallest is { } s && (bug.Smallest is not { } current || RankLess(Rank(s), Rank(current)))) bug.Smallest = s;
                bug.ShownToThemAt = Min(bug.ShownToThemAt, span.ShownAt);
                bug.CountedForThemAt = Min(bug.CountedForThemAt, span.CountedAt);
                bug.TheirRuns = Math.Max(bug.TheirRuns, span.TheirRuns);
                grouped[g] = bug;
            }
        }
        var bugs = grouped.Values.Select(bug =>
        {
            bug.Tests = bug.Tests.OrderBy(OrderOf).ThenBy(t => t, StringComparer.Ordinal).ToList();
            return bug;
        }).OrderBy(b => b.AppearedAt).ThenBy(b => b.Tests.FirstOrDefault() ?? "", StringComparer.Ordinal).ToList();
        var passes = firstPass.Select(p => (Language: p.Key.Language, Test: p.Key.Test, At: p.Value))
            .OrderBy(p => p.At).ThenBy(p => OrderOf(p.Test)).ThenBy(p => p.Test, StringComparer.Ordinal).ToList();
        return (bugs, passes);
    }

    private static bool RankLess((int, int, string) a, (int, int, string) b)
    {
        if (a.Item1 != b.Item1) return a.Item1 < b.Item1;
        if (a.Item2 != b.Item2) return a.Item2 < b.Item2;
        return string.CompareOrdinal(a.Item3, b.Item3) < 0;
    }

    /// The smaller of the values there are; null when there is none.
    private static double? Min(double? a, double? b) => a is null ? b : b is null ? a : Math.Min(a.Value, b.Value);

    // MARK: - Rendering

    /// The section for the report's input; empty when this interview had no quiet checks.
    public List<string> Lines()
    {
        if (!ChecksWereOn) return [];
        var clock = DossierRenderer.Clock;
        var lines = new List<string>
        {
            "\n## Facts worked out by code",
            "These are the truth about what ran. Quiet checks were the app's own runs of the candidate's code on every "
                + "test, hidden ones too, made when their code had settled and once at the end; they were never shown to the "
                + "candidate. The test runs above are the ones they made and saw.",
        };

        if (FinalRun is { } final)
        {
            var line = $"Final run, on the code as it stood at the end ({clock(final.At)}): {Describe(final, Switched)}.";
            if (final.Brief.SmallestFailure is { } smallest && final.Brief.SaysWhichTestsPass)
            {
                line += $" Smallest failing input: ({smallest.Input}) expected {smallest.Expected}, got {smallest.Got}.";
            }
            else if ((final.Brief.Status == RunResult.StatusType.CompileError || final.Brief.LoadError == true) && final.Brief.Message is { } message)
            {
                line += " " + Characters.Prefix(message, 300);
            }
            if (FinalAlsoTheirRunAt is { } theirs) line += $" Their own last run, at {clock(theirs)}, ran this same code.";
            lines.Add(line);
        }
        else
        {
            lines.Add("Final run: none was recorded (the code was empty or only the starter, the check gave up, or the app quit).");
        }

        lines.Add("Quiet checks during the interview:");
        if (Checks.Count == 0)
        {
            lines.Add("- None: their code never stayed unchanged long enough, or only code they had run themselves stood still.");
        }
        for (var i = 0; i < Checks.Count; i++)
        {
            var c = Checks[i];
            if (OmittedChecks > 0 && i == MaxCheckLines / 3) lines.Add($"- ({OmittedChecks} more lines left out here)");
            var when = c.Count > 1 ? $"{clock(c.From)}–{clock(c.To)}" : clock(c.From);
            lines.Add($"- {when}: {c.Text}" + (c.Count > 1 ? $", the same each time ({c.Count} checks)" : ""));
        }

        lines.Add("Bugs (a test that failed after it had passed, or after one of their own runs included it):");
        if (Bugs.Count == 0) lines.Add("- None.");
        foreach (var bug in Bugs)
        {
            var tests = string.Join(", ", bug.Tests.Select(t => bug.Hidden.Contains(t) ? $"{t} (hidden)" : t));
            var line = "- " + (Switched ? $"{bug.Language.DisplayName}, " : "") + $"{tests}: appeared at {clock(bug.AppearedAt)}";
            if (bug.Regression) line += " (it had passed before)";
            if (bug.WentAt is { } went)
            {
                line += $", went at {clock(went)}.";
            }
            else if (bug.LeftAtSwitch is { } left)
            {
                line += $", still failing when they switched language at {clock(left)}; not fixed, left behind.";
            }
            else
            {
                line += ", still failing at the end.";
            }
            if (bug.Smallest is { } s) line += $" Smallest failing input: ({s.Input}) expected {s.Expected}, got {s.Got}.";
            if (bug.ShownToThemAt is { } shown)
            {
                line += $" Their run at {clock(shown)} showed them this failure with its input.";
            }
            else if (bug.CountedForThemAt is { } counted)
            {
                line += $" Their runs showed it only as a failing count (first at {clock(counted)}), never with its input.";
            }
            else
            {
                line += " No run of theirs showed it.";
            }
            if (bug.TheirRuns == 0 && bug.WentAt is not null)
            {
                line += " It came and went with no run of theirs in between: it happened while they were writing, not a bug they found and fixed.";
            }
            lines.Add(line);
        }

        if (FirstPassed.Count > 0)
        {
            var shown = FirstPassed.Take(20).Select(p => (Switched ? $"{p.Language.DisplayName} " : "") + $"{p.Test} {clock(p.At)}");
            lines.Add("When each test first passed: " + string.Join(", ", shown) + (FirstPassed.Count > 20 ? ", …" : "") + ".");
        }
        lines.Add("Whether the interviewer asked about a failing input is not worked out here: read the transcript between those times.");
        return lines;
    }
}
