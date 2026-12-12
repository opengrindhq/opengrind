using OpenGrind.Core;
using OpenGrind.Dossier;

namespace OpenGrind.App;

/// The interview clock's colour: amber at 10 minutes left, red at 5.
public enum ClockTone
{
    Normal, Warning, Critical,
}

public static class ClockToneExtensions
{
    public const double WarningAt = 10 * 60;
    public const double CriticalAt = 5 * 60;

    extension(ClockTone)
    {
        /// The tone for `remaining` seconds left (`init(remaining:)` in Swift).
        public static ClockTone Of(double remaining) =>
            remaining <= CriticalAt ? ClockTone.Critical : remaining <= WarningAt ? ClockTone.Warning : ClockTone.Normal;
    }
}

/// The live caption under the interviewer's tile.
public static class Captions
{
    /// How long a finished line stays up, in interview seconds. Long enough to finish reading a two-sentence line, short enough that a stale
    /// caption doesn't sit there while the candidate talks.
    public const double Linger = 6;

    /// The transcript's lines with text. The line the interviewer's caption shows lives there while it is up, so it isn't said twice.
    public static List<TranscriptEntry> Transcript(List<TranscriptEntry> transcript, TranscriptEntry? caption)
    {
        var lines = transcript.Where(t => t.Text.Trim().Length > 0).ToList();
        // Not only the last line: a test run can land after it while the caption is still up.
        if (caption is null) return lines;
        var index = lines.FindLastIndex(l => l.Equals(caption));
        if (index < 0) return lines;
        lines.RemoveAt(index);
        return lines;
    }

    /// The interviewer line to caption now, or null.
    ///
    /// The latest interviewer line, while it is being spoken (it grows as it streams), and for `Linger` seconds after it ends. Once the candidate
    /// has said something after it, it is cleared: a caption of the previous question while they answer would be noise. `lingers` false (replies
    /// that are read, not heard) keeps it up until then, as nobody can say how long a person takes to read.
    public static TranscriptEntry? Current(List<TranscriptEntry> transcript, InterviewerState interviewer, double elapsed, bool lingers = true)
    {
        var index = transcript.FindLastIndex(t => t.Speaker == Speaker.Interviewer);
        if (index < 0) return null;
        var line = transcript[index];
        if (line.Text.Trim().Length == 0) return null;
        if (transcript.Skip(index + 1).Any(t => t.Speaker == Speaker.Candidate)) return null;
        if (interviewer == InterviewerState.Speaking) return line;
        if (!lingers || line.End is not { } end) return line;
        return elapsed - end <= Linger ? line : null;
    }
}

/// A test run as the results strip shows it.
public sealed record RunSummary
{
    public enum ToneType { Success, Failure, Neutral }

    public string Headline { get; set; }
    /// The results panel's big word for the run: "Accepted", "Wrong answer", "Runtime error".
    public string Verdict { get; set; }
    /// A line under the verdict, when the room has one: a Build room's stage that just opened, classic's "Not part of the verdict."
    public string? Note { get; set; }
    public ToneType Tone { get; set; }
    /// Tests that passed, of the ones that ran: the verdict's "16 of 19 tests".
    public int Passed { get; }
    public int Total { get; }
    /// Example tests the candidate can see, in run order.
    public List<CaseResult> Visible { get; }
    public int HiddenPassed { get; }
    public int HiddenTotal { get; }
    /// Compiler output, a runtime error or the runner's message.
    public string? Message { get; }
    /// Pass or fail per hidden test, in run order: the strip's ticks. Never itemised further.
    public List<bool> HiddenTicks { get; }
    /// The first failing visible test, else the first failing hidden one, for the input / expected / got line.
    public CaseResult? FirstFailure { get; }
    /// "prices = [10, 9, 6, 4, 1]": the failing case's arguments, named after the signature's parameters when they line up.
    public string? FailureInput { get; }
    /// Each visible test's arguments, one per line ("prices = [10, 9, 6]"), in the order of `Visible`.
    public List<List<string>> ExampleInputs { get; }
    /// The first failure's arguments, one per line.
    public List<string>? FailureInputLines { get; }
    public double WallTimeMs { get; }
    /// What the code printed: the examples and the first failure, never a hidden test that passed.
    public List<PrintedType> Printed { get; }

    public sealed record PrintedType(string Label, string Text);

    public RunSummary(RunResult result, Signature? signature = null)
    {
        // A run that never reached the tests (`Status.RanTests`) shows no rows and no ticks.
        var cases = result.TestedCases;
        Visible = [.. cases.Where(c => c.Visible)];
        var hidden = cases.Where(c => !c.Visible).ToList();
        HiddenPassed = hidden.Count(c => c.Passed);
        HiddenTotal = hidden.Count;
        HiddenTicks = [.. hidden.Select(c => c.Passed)];
        Message = result.Message is { } m && m.Trim().Length > 0 ? m : null;
        WallTimeMs = result.WallTimeMs;
        var shownExamples = Visible;
        Printed = [.. result.CasesWithPrints.Select(testCase =>
        {
            var number = shownExamples.IndexOf(testCase);
            return new PrintedType(number >= 0 ? $"Example {number + 1}" : "Hidden test", testCase.Stdout.Trim());
        })];
        FirstFailure = result.ShownFailure;
        FailureInput = FirstFailure is { } failure ? Input(failure, signature) : null;
        FailureInputLines = FirstFailure is { } first ? InputLines(first, signature) : null;
        ExampleInputs = [.. Visible.Select(c => InputLines(c, signature))];
        var total = cases.Count;
        Total = total;
        Passed = result.PassedCount;
        (Headline, Verdict, Tone) = result.Status switch
        {
            RunResult.StatusType.Passed => (total == 1 ? "The test passed" : $"All {total} tests passed", "Accepted", ToneType.Success),
            RunResult.StatusType.Failed => ($"{result.PassedCount} of {Format.Count(total, "test")} passed", VerdictOf(cases.FirstOrDefault(c => c.RanAndFailed)), ToneType.Failure),
            RunResult.StatusType.CompileError => (new RunWording(result).Headline, new RunWording(result).Headline, ToneType.Failure),
            RunResult.StatusType.RuntimeError => (total > 0 ? $"Runtime error ({result.PassedCount} of {total} passed)" : "Runtime error", "Runtime error", ToneType.Failure),
            RunResult.StatusType.Timeout => ($"Timed out after {Format.Latency(result.WallTimeMs / 1000)}", "Time limit exceeded", ToneType.Failure),
            RunResult.StatusType.MemoryLimit => ("Memory limit exceeded", "Memory limit exceeded", ToneType.Failure),
            RunResult.StatusType.Unavailable => ($"Can't run {result.Language.DisplayName} here", $"Can't run {result.Language.DisplayName} here", ToneType.Neutral),
            _ => ("The runner failed", "The runner failed", ToneType.Neutral),
        };
    }

    /// A failed run's word, from how its first failing test ended: one that raised is a runtime error, one that ran too long a time limit, and
    /// so on; else a wrong answer.
    public static string VerdictOf(CaseResult? test) => test?.Status switch
    {
        CaseResult.OutcomeType.Error => "Runtime error",
        CaseResult.OutcomeType.Timeout => "Time limit exceeded",
        CaseResult.OutcomeType.MemoryLimit => "Memory limit exceeded",
        CaseResult.OutcomeType.OutputLimit => "Output limit exceeded",
        _ => "Wrong answer",
    };

    /// "16 of 19 tests", null for a run that never reached its tests.
    public string? Counts => Total == 0 ? null : $"{Passed} of {Format.Count(Total, "test")}";

    public string? HiddenSummary => HiddenTotal == 0 ? null : $"Hidden tests: {HiddenPassed} of {HiddenTotal} passed";

    public int VisiblePassed => Visible.Count(c => c.Passed);

    /// "Examples 2/2", null without visible tests.
    public string? ExamplesCount => Visible.Count == 0 ? null : $"Examples {VisiblePassed}/{Visible.Count}";

    /// "Hidden 22/22", null without hidden tests.
    public string? HiddenCount => HiddenTotal == 0 ? null : $"Hidden {HiddenPassed}/{HiddenTotal}";

    /// Every test that ran passed: the panel says so plainly, with nothing left open to check.
    public bool AllPassed => Tone == ToneType.Success && Total > 0 && Passed == Total;

    /// Tests that ran and didn't pass.
    public int Remaining => Math.Max(0, Total - Passed);

    /// "All 19 tests passed", "The test passed"; null unless every test passed.
    public string? PassedLine => AllPassed ? (Total == 1 ? "The test passed" : $"All {Total} tests passed") : null;

    /// "16 of 19 passed", null for a run that never reached its tests.
    public string? PassedOfTotal => Total == 0 ? null : $"{Passed} of {Total} passed";

    /// "3 remain", "1 remains"; null when none does.
    public string? RemainLine => RemainWords(Remaining);

    /// "3 remain", "1 remains", null for none: every room's words for the tests still failing.
    public static string? RemainWords(int remaining) =>
        remaining <= 0 ? null : remaining == 1 ? "1 remains" : $"{remaining.ToString("N0", System.Globalization.CultureInfo.InvariantCulture)} remain";

    /// "19/19" on the Result tab, so a folded panel still says it; null without tests, or for a run that is no verdict (a classic Build
    /// question's).
    public string? TabCount => Total == 0 || Tone == ToneType.Neutral ? null : $"{Passed}/{Total}";

    /// The arguments of one case as the candidate would write them; a node given by position shows bare, `p = root[3]`, as the statement shows it.
    public static string Input(CaseResult result, Signature? signature) => string.Join(", ", InputLines(result, signature));

    /// The same arguments, one to a line, as the results panel lists them.
    public static List<string> InputLines(CaseResult result, Signature? signature)
    {
        var values = result.Args.Select(a => DossierInvariants.IsNodeReference(a) ? a.StringValue ?? "" : a.CompactText).ToList();
        if (signature is Signature.Function function && function.Value.Params.Count == values.Count)
            return [.. function.Value.Params.Zip(values, (p, v) => $"{p.Name} = {v}")];
        return values;
    }

    /// The same arguments as named fields, as the results panel's boxes show them: "nums" over its value. A field has no name when the
    /// signature doesn't line up (a class question's two lists are named for what they hold).
    public static List<CaseField> InputFields(List<JSONValue> args, Signature? signature)
    {
        var values = args.Select(a => DossierInvariants.IsNodeReference(a) ? a.StringValue ?? "" : a.CompactText).ToList();
        return signature switch
        {
            Signature.Function function when function.Value.Params.Count == values.Count =>
                [.. function.Value.Params.Zip(values, (p, v) => new CaseField(p.Name, v))],
            Signature.Design when values.Count == 2 => [new CaseField(CustomTests.OperationsField, values[0]), new CaseField(CustomTests.ArgumentsField, values[1])],
            _ => [.. values.Select(v => new CaseField(null, v))],
        };
    }
}

/// One bar of the debug drawer's latency waterfall.
public sealed record LatencyBar(string Name, double Start, double Duration)
{
    public string Id => Name;

    /// `TurnLatency.Stages` are durations between consecutive recorded points; laid end to end they make the waterfall.
    public static List<LatencyBar> Bars(TurnLatency turn)
    {
        var offset = 0.0;
        var bars = new List<LatencyBar>();
        foreach (var stage in turn.Stages)
        {
            bars.Add(new LatencyBar(stage.Name, offset, Math.Max(0, stage.Seconds)));
            offset += Math.Max(0, stage.Seconds);
        }
        return bars;
    }
}
