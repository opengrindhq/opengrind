using System.Globalization;
using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Dossier;

/// What the verifier found and what it changed, as `opengrind dossier verify` prints and writes it.
public sealed record VerificationReport
{
    /// What was verified. `Input` in Swift; the name clashes with the property.
    [JsonConverter(typeof(RawEnum<InputType>))]
    public enum InputType
    {
        /// A dossier plus large-test generators and naive implementations of the wrong approaches.
        Draft,
        /// A finished dossier (bundled, hand-written or saved). It carries no naive
        /// implementations, so its wrong approaches can't be checked: its draft proves them.
        Dossier,
    }

    [JsonRequired] public InputType Input { get; set; }
    [JsonRequired] public List<Issue> Issues { get; set; }
    [JsonRequired] public List<TestOutcome> Tests { get; set; }
    [JsonRequired] public List<ReferenceOutcome> References { get; set; }
    [JsonRequired] public List<WrongApproachOutcome> WrongApproaches { get; set; }

    public VerificationReport(
        InputType input = InputType.Draft, List<Issue>? issues = null, List<TestOutcome>? tests = null, List<ReferenceOutcome>? references = null,
        List<WrongApproachOutcome>? wrongApproaches = null)
    {
        Input = input;
        Issues = issues ?? [];
        Tests = tests ?? [];
        References = references ?? [];
        WrongApproaches = wrongApproaches ?? [];
    }

    [JsonConstructor] internal VerificationReport() : this(InputType.Draft) { }

    [JsonConverter(typeof(RawEnum<Severity>))]
    public enum Severity
    {
        /// Something the verifier changed on its own, for the record.
        Info,
        /// Usable, but weaker than it should be.
        Warning,
        /// Wrong or unproven in a way the verifier couldn't fix. Triggers a repair round.
        Error,
    }

    /// Stable identifiers for issue kinds, so the app and tests don't match on prose.
    [JsonConverter(typeof(RawEnum<Code>))]
    public enum Code
    {
        // Structure
        InvalidID, DuplicateID, RenamedTest, InvalidIdentifier, ReservedWord, InvalidSignature,
        MalformedTest, TestTooLarge, CompareMode,
        // Content
        Statement, VisibleTests, TestCount, Examples, Clarifications, SolutionLadder, WrongApproaches, Hints,
        TimePlan, Rubric, NeverReveal, RevealsInsight, Vocabulary, FollowUps,
        Figure, UnsafeFigure,
        // Running code
        PythonUnavailable, NoOptimalReference, ReferenceBroken, ReferenceCrashed, ReferenceTimeout, ReferenceSlow,
        ReferencesDisagree, BruteForceDisagrees, DisputedTest, DroppedTests, GeneratorFailed,
        CounterexampleRefuted, CounterexampleInconclusive, WrongApproachUnchecked, InvalidCheck,
    }

    public sealed record Issue
    {
        [JsonRequired] public Severity Severity { get; set; }
        [JsonRequired] public Code Code { get; set; }
        /// The id of the test, solution or wrong approach concerned, or a field name.
        public string? Subject { get; set; }
        [JsonRequired] public string Message { get; set; }

        public Issue(Severity severity, Code code, string? subject, string message)
        {
            Severity = severity;
            Code = code;
            Subject = subject;
            Message = message;
        }

        public Issue(Severity severity, Code code, string message) : this(severity, code, null, message) { }

        [JsonConstructor] internal Issue() { Message = ""; }

        [JsonIgnore] public string Description => $"{RawEnum.Of(Severity)} [{RawEnum.Of(Code)}]{(Subject is { } s ? $" {s}:" : "")} {Message}";

        public override string ToString() => Description;
    }

    public sealed record TestOutcome
    {
        [JsonConverter(typeof(RawEnum<KindType>))]
        public enum KindType
        {
            /// The stated expected value matched every optimal reference.
            Verified,
            /// The expected value was replaced by the optimal references' answer.
            Fixed,
            /// Arguments came from a generator; the expected value from the references.
            Generated,
            /// Removed: malformed, disputed, or the references couldn't run it.
            Dropped,
            /// Kept as written because nothing could check it (no runnable reference).
            Unverified,
        }

        [JsonRequired, JsonPropertyName("testID")] public string TestID { get; set; }
        [JsonRequired] public KindType Kind { get; set; }
        public string? Detail { get; set; }
        /// For `fixed`: the value the model wrote.
        [JsonConverter(typeof(JSONValue.OptionalCoding))] public JSONValue? PreviousExpected { get; set; }

        public TestOutcome(string testID, KindType kind, string? detail = null, JSONValue? previousExpected = null)
        {
            TestID = testID;
            Kind = kind;
            Detail = detail;
            PreviousExpected = previousExpected;
        }

        [JsonConstructor] internal TestOutcome() { TestID = ""; }
    }

    public sealed record ReferenceOutcome
    {
        [JsonRequired, JsonPropertyName("solutionID")] public string SolutionID { get; set; }
        [JsonRequired] public bool Optimal { get; set; }
        /// The optimal reference whose answers became the expected values (the first one
        /// that ran).
        [JsonRequired] public bool Baseline { get; set; }
        [JsonRequired] public RunResult.StatusType Status { get; set; }
        /// Tests whose answer matched the expected value it was checked against: the
        /// written one for the baseline optimal reference, the established answer for the
        /// others.
        [JsonRequired] public int Agreed { get; set; }
        [JsonRequired] public int Total { get; set; }
        /// Tests where it gave a different answer, crashed or ran out of time.
        [JsonRequired] public List<string> Failing { get; set; }
        /// The test it spent the most time on, and that time in milliseconds (time inside
        /// the reference, as the harness measures it).
        [JsonPropertyName("slowestTestID")] public string? SlowestTestID { get; set; }
        public double? SlowestMs { get; set; }

        public ReferenceOutcome(
            string solutionID, bool optimal, RunResult.StatusType status, int agreed, int total, List<string> failing, bool baseline = false,
            string? slowestTestID = null, double? slowestMs = null)
        {
            SolutionID = solutionID;
            Optimal = optimal;
            Baseline = baseline;
            Status = status;
            Agreed = agreed;
            Total = total;
            Failing = failing;
            SlowestTestID = slowestTestID;
            SlowestMs = slowestMs;
        }

        [JsonConstructor] internal ReferenceOutcome() { SolutionID = ""; Failing = []; }
    }

    public sealed record WrongApproachOutcome
    {
        [JsonConverter(typeof(RawEnum<KindType>))]
        public enum KindType
        {
            /// The naive implementation gave a wrong answer on the counterexample.
            Confirmed,
            /// The naive implementation got the counterexample right.
            Refuted,
            /// It crashed or timed out, or the counterexample test was dropped.
            Inconclusive,
            /// No check was provided.
            Unchecked,
        }

        [JsonRequired] public string WrongApproachID { get; set; }
        [JsonRequired] public KindType Kind { get; set; }
        /// What happened, for people: "returns 3 instead of 2 on greedy-trap".
        public string? Detail { get; set; }
        /// The counterexample test it was checked on, when there was one.
        [JsonPropertyName("testID")] public string? TestID { get; set; }

        public WrongApproachOutcome(string wrongApproachID, KindType kind, string? detail = null, string? testID = null)
        {
            WrongApproachID = wrongApproachID;
            Kind = kind;
            Detail = detail;
            TestID = testID;
        }

        [JsonConstructor] internal WrongApproachOutcome() { WrongApproachID = ""; }
    }

    // MARK: - Reading the report

    [JsonIgnore] public List<Issue> Errors => Issues.Where(i => i.Severity == Severity.Error).ToList();
    [JsonIgnore] public List<Issue> Warnings => Issues.Where(i => i.Severity == Severity.Warning).ToList();

    /// No errors: every kept test agrees with every optimal reference and the dossier is
    /// structurally sound.
    [JsonIgnore] public bool Passed => Errors.Count == 0;

    public int Count(TestOutcome.KindType kind) => Tests.Count(t => t.Kind == kind);

    /// Tests that made it into the dossier.
    [JsonIgnore] public int KeptTests => Tests.Count(t => t.Kind != TestOutcome.KindType.Dropped);

    /// Warnings that say how loaded the machine was as much as anything about the
    /// dossier: a reference near the time limit, a brute force that ran out of time on
    /// part of its cross-check. The bar for shipping ignores them, since a gate that
    /// passes or fails with the load is worse than none. (An optimal reference that runs
    /// out of time still fails it: its tests are dropped, or it is an error.)
    internal static readonly HashSet<Code> LoadDependent = [Code.ReferenceSlow, Code.ReferenceTimeout];

    /// Why the dossier falls short of the bar for shipping it (`opengrind dossier verify
    /// --strict`); empty when it meets it: no errors; every test as written, none
    /// corrected or dropped; every wrong approach of a draft confirmed by running its
    /// naive implementation (a finished dossier's are unchecked by design); and no other
    /// warnings, except the load-dependent ones.
    [JsonIgnore]
    public List<string> StrictFailures
    {
        get
        {
            var reasons = new List<string>();
            var errors = Errors;
            if (errors.Count > 0) reasons.Add(Wording.Count(errors.Count, "error"));
            foreach (var (kind, verb) in new[] { (TestOutcome.KindType.Fixed, "corrected"), (TestOutcome.KindType.Dropped, "dropped") })
            {
                var ids = Tests.Where(t => t.Kind == kind).Select(t => t.TestID).ToList();
                if (ids.Count > 0) reasons.Add($"{Wording.Count(ids.Count, "test")} {verb}: {Wording.List(ids)}");
            }
            foreach (var kind in new[] { WrongApproachOutcome.KindType.Refuted, WrongApproachOutcome.KindType.Inconclusive, WrongApproachOutcome.KindType.Unchecked })
            {
                if (kind == WrongApproachOutcome.KindType.Unchecked && Input != InputType.Draft) continue;
                var ids = WrongApproaches.Where(w => w.Kind == kind).Select(w => w.WrongApproachID).ToList();
                if (ids.Count > 0) reasons.Add($"{Wording.Count(ids.Count, "wrong approach", "wrong approaches")} {RawEnum.Of(kind)}: {Wording.List(ids)}");
            }
            // Warnings not already counted above.
            HashSet<Code> counted =
            [
                .. LoadDependent, Code.CounterexampleRefuted, Code.CounterexampleInconclusive, Code.WrongApproachUnchecked, Code.DroppedTests,
            ];
            var others = Warnings.Where(w => !counted.Contains(w.Code)).ToList();
            if (others.Count > 0)
            {
                var codes = others.Select(w => RawEnum.Of(w.Code)).Distinct().Order(StringComparer.Ordinal);
                reasons.Add($"{Wording.Count(others.Count, "warning")} ({string.Join(", ", codes)})");
            }
            return reasons;
        }
    }

    /// The evidence behind the verdict, for people (`opengrind dossier verify`): what each
    /// reference agreed with and its slowest test, and what became of each wrong approach.
    [JsonIgnore]
    public List<string> EvidenceLines
    {
        get
        {
            var lines = new List<string>();
            if (References.Count > 0) lines.Add("references:");
            foreach (var reference in References)
            {
                var role = !reference.Optimal ? "not optimal" : reference.Baseline ? "optimal, sets the expected values" : "optimal";
                var line = $"  {reference.SolutionID} ({role}): {RawEnum.Of(reference.Status)}, agreed on {reference.Agreed}/{reference.Total}";
                if (reference.SlowestTestID is { } test && reference.SlowestMs is { } ms)
                    line += $", slowest {Wording.Duration(ms)} on {test}";
                if (reference.Failing.Count > 0) line += $"; failed on {Wording.List(reference.Failing)}";
                lines.Add(line);
            }
            if (WrongApproaches.Count == 0) return lines;
            if (Input == InputType.Dossier && WrongApproaches.All(w => w.Kind == WrongApproachOutcome.KindType.Unchecked))
            {
                lines.Add($"wrong approaches: {WrongApproaches.Count} unchecked, as expected for a finished dossier: "
                    + "the naive implementations that prove them live in its draft, so verify the draft");
                return lines;
            }
            var confirmed = WrongApproaches.Count(w => w.Kind == WrongApproachOutcome.KindType.Confirmed);
            lines.Add($"wrong approaches: {confirmed} of {WrongApproaches.Count} confirmed");
            foreach (var outcome in WrongApproaches)
                lines.Add($"  {outcome.WrongApproachID}: {RawEnum.Of(outcome.Kind)}" + (outcome.Detail is { } detail ? $", {detail}" : ""));
            return lines;
        }
    }

    /// One line for logs and the UI.
    [JsonIgnore]
    public string Summary
    {
        get
        {
            var parts = new List<string>
            {
                $"{KeptTests} tests kept ({Count(TestOutcome.KindType.Verified)} verified, {Count(TestOutcome.KindType.Fixed)} corrected, " +
                $"{Count(TestOutcome.KindType.Generated)} generated",
            };
            if (Count(TestOutcome.KindType.Unverified) > 0) parts[0] += $", {Count(TestOutcome.KindType.Unverified)} unverified";
            parts[0] += ")";
            if (Count(TestOutcome.KindType.Dropped) > 0) parts.Add($"{Count(TestOutcome.KindType.Dropped)} dropped");
            if (Input == InputType.Dossier && WrongApproaches.Count > 0 && WrongApproaches.All(w => w.Kind == WrongApproachOutcome.KindType.Unchecked))
            {
                parts.Add($"{WrongApproaches.Count} wrong approaches not rechecked (no draft)");
            }
            else if (WrongApproaches.Count > 0)
            {
                var confirmed = WrongApproaches.Count(w => w.Kind == WrongApproachOutcome.KindType.Confirmed);
                parts.Add($"{confirmed}/{WrongApproaches.Count} wrong approaches confirmed");
            }
            parts.Add($"{Wording.Count(Errors.Count, "error")}, {Wording.Count(Warnings.Count, "warning")}");
            return string.Join("; ", parts);
        }
    }
}

/// How the verifier and its report word numbers and lists.
internal static class Wording
{
    /// "2 s", "1.24 s", "12 ms", "1.6 ms", "0.042 ms": two significant digits below 10 ms.
    public static string Duration(double ms)
    {
        if (ms >= 1000)
        {
            var seconds = ms / 1000;
            return seconds == Math.Round(seconds, MidpointRounding.AwayFromZero)
                ? $"{(long)seconds} s"
                : $"{Fixed(seconds, 2)} s";
        }
        var rounded = Math.Round(ms, MidpointRounding.AwayFromZero);
        if (ms >= 10 || ms == rounded) return $"{(long)rounded} ms";
        return $"{TwoSignificant(ms)} ms";
    }

    /// "a, b, c" or "a, b, c, d, e, f and 4 more".
    public static string List(List<string> ids, int limit = 6) =>
        ids.Count <= limit ? string.Join(", ", ids) : string.Join(", ", ids.Take(limit)) + $" and {ids.Count - limit} more";

    /// "1 test", "3 tests".
    public static string Count(int n, string noun, string? plural = null) => $"{n} {(n == 1 ? noun : plural ?? noun + "s")}";

    /// `String(format: "%.<digits>f", x)` as the C library writes it: a value exactly half way rounds to the even digit, where
    /// .NET's "F" rounds it away from zero.
    private static string Fixed(double x, int digits)
    {
        var text = x.ToString("F" + digits, CultureInfo.InvariantCulture);
        var exact = x.ToString("F40", CultureInfo.InvariantCulture);
        var point = exact.IndexOf('.');
        if (exact[point + digits + 1] != '5' || exact.AsSpan(point + digits + 2).ContainsAnyExcept('0')) return text;
        var kept = exact[..(point + digits + 1)];
        return (exact[point + digits] - '0') % 2 == 0 ? kept : text;
    }

    /// `String(format: "%.2g", x)` for a positive finite `x`: two significant digits, trailing zeros dropped, an exponent when it
    /// is below -4 or at least 2.
    private static string TwoSignificant(double x)
    {
        var scientific = x.ToString("E1", CultureInfo.InvariantCulture);
        var e = scientific.IndexOf('E');
        var exponent = int.Parse(scientific[(e + 1)..], CultureInfo.InvariantCulture);
        var mantissa = scientific[..e];
        if (exponent < -4 || exponent >= 2)
        {
            if (mantissa.Contains('.')) mantissa = mantissa.TrimEnd('0').TrimEnd('.');
            return $"{mantissa}e{(exponent < 0 ? '-' : '+')}{Math.Abs(exponent):00}";
        }
        var fixedText = x.ToString("F" + Math.Max(0, 1 - exponent), CultureInfo.InvariantCulture);
        return fixedText.Contains('.') ? fixedText.TrimEnd('0').TrimEnd('.') : fixedText;
    }
}

/// A dossier after verification, with the report that explains what changed.
public sealed record VerificationResult
{
    public ProblemDossier Dossier { get; set; }
    public VerificationReport Report { get; set; }

    public VerificationResult(ProblemDossier dossier, VerificationReport report)
    {
        Dossier = dossier;
        Report = report;
    }

    /// Ordering for picking between an original and a repaired dossier: fewer errors,
    /// then more tests that made it through.
    public bool IsBetter(VerificationResult than)
    {
        var (mine, theirs) = (Report.Errors.Count, than.Report.Errors.Count);
        if (mine != theirs) return mine < theirs;
        return Report.KeptTests - Report.Count(VerificationReport.TestOutcome.KindType.Unverified)
            > than.Report.KeptTests - than.Report.Count(VerificationReport.TestOutcome.KindType.Unverified);
    }
}
