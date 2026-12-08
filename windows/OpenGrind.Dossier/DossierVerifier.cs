using System.Text;
using System.Text.Json;
using OpenGrind.Core;
using Code = OpenGrind.Dossier.VerificationReport.Code;
using Severity = OpenGrind.Dossier.VerificationReport.Severity;

namespace OpenGrind.Dossier;

/// Proves a dossier by running its code. See docs/mac/modules/dossier.md § Verification for
/// the policy and why it is this one.
///
/// 1. Tidy: rescale the time plan to 45 minutes, rename duplicate test ids, drop tests
///    whose arguments don't fit the signature or are too big.
/// 2. Run each large-test generator to get its arguments.
/// 3. Run the optimal references. The first that runs defines the answer to every test;
///    every other optimal reference must agree, or the test is dropped. A stated expected
///    value that disagrees is replaced with the references' answer.
/// 4. Run the other references (brute force) on the small tests. A disagreement is a red
///    flag; if a brute force sides with the model's original expected value against the
///    optimal reference, that test is dropped as disputed.
/// 5. Run each wrong approach's naive implementation on its counterexample test. If it
///    gets the right answer, the counterexample is wrong and the approach is dropped.
/// 6. Check the invariants on the result.
///
/// All comparisons go through the runner, so they follow the dossier's compare mode,
/// including custom checkers, exactly as the candidate's code will be judged.
public sealed record DossierVerifier
{
    /// `Policy` in Swift; the name clashes with the property.
    public sealed record PolicyType
    {
        /// A test whose arguments are bigger than this as compact JSON is dropped. The
        /// dossier sits in the prompt prefix of every interview call.
        public int MaxTestBytes { get; set; }
        /// Remove a wrong approach whose counterexample doesn't break its naive
        /// implementation. A counterexample the interviewer says aloud that turns out to
        /// work for the candidate is worse than no counterexample.
        public bool DropRefutedWrongApproaches { get; set; }
        /// The runner's per-test time limit (`LocalCodeRunner`'s default is 2 s), for the
        /// slow-reference warning: an optimal reference that needs more than half of it on
        /// a test can time out when the machine is busy, and a candidate's optimal Python
        /// would be about as slow.
        public TimeSpan PerTestTimeLimit { get; set; }

        public PolicyType(int maxTestBytes = 256 * 1024, bool dropRefutedWrongApproaches = true, TimeSpan? perTestTimeLimit = null)
        {
            MaxTestBytes = maxTestBytes;
            DropRefutedWrongApproaches = dropRefutedWrongApproaches;
            PerTestTimeLimit = perTestTimeLimit ?? TimeSpan.FromSeconds(2);
        }

        internal double PerTestTimeLimitMs => PerTestTimeLimit.TotalMilliseconds;
    }

    public ICodeRunner Runner { get; }
    public PolicyType Policy { get; set; }

    public DossierVerifier(ICodeRunner runner, PolicyType? policy = null)
    {
        Runner = runner;
        Policy = policy ?? new PolicyType();
    }

    /// Re-verifies a finished dossier (bundled, hand-written or saved). Its wrong approaches
    /// are recorded as unchecked without a warning: the naive implementations that prove
    /// them live only in the draft the dossier was built from.
    public Task<VerificationResult> Verify(ProblemDossier dossier, Action<VerificationStage>? progress = null) =>
        Verify(new DossierDraft(dossier), VerificationReport.InputType.Dossier, progress ?? (_ => { }));

    public Task<VerificationResult> Verify(DossierDraft draft, Action<VerificationStage>? progress = null) =>
        Verify(draft, VerificationReport.InputType.Draft, progress ?? (_ => { }));

    private async Task<VerificationResult> Verify(DossierDraft draft, VerificationReport.InputType input, Action<VerificationStage> progress)
    {
        progress(new VerificationStage.CheckingStructure());
        var ledger = new Ledger(draft.Dossier, input);
        ledger.NormalizeTimePlan();
        ledger.RenameDuplicateTests();
        ledger.DropUnrunnableTests(Policy.MaxTestBytes);
        ledger.DropBadFigures();

        if ((await Runner.AvailableLanguages()).Contains(CodeLanguage.Python))
        {
            if (draft.LargeTests.Count > 0)
            {
                progress(new VerificationStage.GeneratingLargeTests(draft.LargeTests.Count));
                foreach (var spec in draft.LargeTests) await Materialize(spec, ledger);
            }
            var truthEstablished = await EstablishTruth(ledger, progress);
            if (truthEstablished) await CheckBruteForce(ledger, progress);
            await CheckWrongApproaches(draft.WrongApproachChecks, ledger, progress);
        }
        else
        {
            ledger.Issue(Severity.Error, Code.PythonUnavailable, "Python 3 isn't available to the runner, so nothing could be run");
            ledger.MarkUnverified("no Python to run the generator");
        }

        var result = ledger.Finish();
        progress(new VerificationStage.Finished());
        return result;
    }

    // MARK: - Large tests

    /// Name of the function wrapped around a generator. It returns the arguments as a JSON
    /// string, because a string passes through every harness unchanged, whatever shapes
    /// the arguments have.
    internal const string GeneratorEntryPoint = "opengrind_generate_args";

    private async Task Materialize(LargeTestSpec spec, Ledger ledger)
    {
        var id = ledger.UniqueTestID(spec.Id.Trimmed.Length == 0 ? "large" : spec.Id);
        var probe = ledger.Dossier with
        {
            Signature = new Signature.Function(new FunctionSignature(GeneratorEntryPoint, [], new Core.ValueType.String())),
            Compare = new CompareMode.Exact(),
            Tests = [],
        };
        var code = spec.GeneratorPython + "\n\n"
            + $"def {GeneratorEntryPoint}():\n    import json\n    return json.dumps(generate(), separators=(\",\", \":\"))";
        var test = new TestCase(id, [], new JSONValue.String(""), TestCase.CategoryType.Large);
        var result = await Runner.Run(code, CodeLanguage.Python, probe, [test]);

        if (result.Cases.FirstOrDefault()?.Actual?.StringValue is not { Length: > 0 } output)
        {
            ledger.GeneratorFailed(id, result.Cases.FirstOrDefault()?.Error ?? result.Message ?? $"status {RawEnum.Of(result.Status)}");
            return;
        }
        List<JSONValue>? args = null;
        try { args = JSONValue.Parse(output).ArrayValue; } catch (JsonException) { }
        if (args is null)
        {
            ledger.GeneratorFailed(id, "generate() didn't return a list of arguments");
            return;
        }
        var generated = new TestCase(id, args, JSONValue.NullValue, TestCase.CategoryType.Large, visible: false, note: spec.Note);
        if (DossierInvariants.Malformation(generated, ledger.Dossier.Signature) is { } problem)
        {
            ledger.GeneratorFailed(id, $"generate() returned arguments that don't fit the signature: {problem}");
            return;
        }
        var size = Encoding.UTF8.GetByteCount(new JSONValue.Array(args).CompactText);
        if (size > Policy.MaxTestBytes)
        {
            ledger.Issue(Severity.Warning, Code.TestTooLarge, id, $"generated arguments are {size / 1024} KB, over the {Policy.MaxTestBytes / 1024} KB limit");
            ledger.RecordDropped(id, "generated input too large");
            return;
        }
        ledger.AppendGenerated(generated);
    }

    // MARK: - Truth

    /// Runs the optimal references and settles every pending test. Returns false if no
    /// optimal reference could run, in which case the tests stay unverified.
    private async Task<bool> EstablishTruth(Ledger ledger, Action<VerificationStage> progress)
    {
        var optimal = ledger.Dossier.SolutionLadder.Where(s => s.Optimal && s.ReferencePython is not null).ToList();
        if (optimal.Count == 0)
        {
            // The invariants report the missing reference; here the tests just stay unchecked.
            ledger.MarkUnverified("no optimal reference to compute the expected value");
            return false;
        }
        var pending = ledger.PendingTests;

        // The first optimal reference that runs at all becomes the baseline.
        (SolutionStep Step, ReferenceRun Run)? baseline = null;
        var others = new List<SolutionStep>();
        foreach (var step in optimal)
        {
            if (baseline is not null) { others.Add(step); continue; }
            progress(new VerificationStage.RunningReference(step.Id, Optimal: true));
            var run = await RunReference(step, pending, ledger.Dossier);
            if (run.Broken is { } broken) ledger.ReferenceBroken(step, optimal: true, total: pending.Count, broken);
            else baseline = (step, run);
        }
        if (baseline is not { } found)
        {
            ledger.MarkUnverified("no optimal reference ran");
            return false;
        }
        var baselineStep = found.Step;
        var baselineRun = found.Run;
        var bas = baselineStep.Id;

        // What the baseline says each test's answer is.
        var truth = new Dictionary<string, JSONValue>();
        var crashed = new Dictionary<string, string>();
        var timedOut = new List<string>();
        var timeoutMessage = "";
        var notRun = new List<string>();
        foreach (var test in pending)
        {
            switch (baselineRun.Verdicts.GetValueOrDefault(test.Id) ?? new Verdict.Failed("no result", Verdict.FailureType.Crash))
            {
                case Verdict.Agree: truth[test.Id] = test.Expected; break;
                case Verdict.Disagree d: truth[test.Id] = d.Actual; break;
                case Verdict.Failed { Failure: Verdict.FailureType.Crash } f: crashed[test.Id] = f.Message; break;
                case Verdict.Failed { Failure: Verdict.FailureType.Timeout } f:
                    if (timedOut.Count == 0) timeoutMessage = TimeoutReason(f.Message);
                    timedOut.Add(test.Id);
                    break;
                case Verdict.Failed { Failure: Verdict.FailureType.NotRun }: notRun.Add(test.Id); break;
            }
        }
        // A generated test has no written answer to disagree with: any answer counts.
        var recorded = baselineRun with { Verdicts = new Dictionary<string, Verdict>(baselineRun.Verdicts) };
        foreach (var (id, verdict) in baselineRun.Verdicts)
        {
            if (ledger.IsGenerated(id) && verdict is Verdict.Disagree) recorded.Verdicts[id] = new Verdict.Agree();
        }
        ledger.RecordReference(baselineStep, optimal: true, baseline: true, recorded, pending);
        if (crashed.Count > 0)
        {
            var ids = pending.Select(t => t.Id).Where(i => crashed.ContainsKey(i)).ToList();
            ledger.Issue(Severity.Error, Code.ReferenceCrashed, bas,
                $"crashed on {ids.Count} tests ({string.Join(", ", ids.Take(6))}): {crashed.GetValueOrDefault(ids[0]) ?? ""}");
            foreach (var id in ids) ledger.Drop(id, $"optimal reference {bas} crashed: {crashed.GetValueOrDefault(id) ?? ""}");
        }
        if (timedOut.Count > 0)
        {
            // Name the reference, not the test: an optimal solution takes milliseconds on
            // anything the size guidance allows, so a timeout usually means the reference
            // is slower than it claims.
            var message = $"the optimal reference {bas}, which sets the expected values, ran out of time on "
                + $"{Wording.List(timedOut)} ({timeoutMessage}), so they were dropped. An optimal solution takes "
                + $"milliseconds on inputs within the size guidance: check the complexity of {bas} before making the tests smaller.";
            if (notRun.Count > 0) message += $" {Wording.List(notRun)} weren't run after the timeout and were dropped too.";
            ledger.Issue(Severity.Warning, Code.ReferenceTimeout, bas, message);
            foreach (var id in timedOut) ledger.Drop(id, $"optimal reference {bas} timed out");
            foreach (var id in notRun) ledger.Drop(id, $"not run after optimal reference {bas} timed out");
        }
        else if (notRun.Count > 0)
        {
            // Stopped by a memory or output kill, which the crash above already reports.
            foreach (var id in notRun) ledger.Drop(id, $"not run after optimal reference {bas} failed");
        }
        WarnIfSlow(baselineStep, recorded, baseline: true, ledger);

        // Every other optimal reference must give the same answers.
        foreach (var step in others)
        {
            progress(new VerificationStage.RunningReference(step.Id, Optimal: true));
            var tests = new List<TestCase>();
            foreach (var test in ledger.PendingTests)
            {
                if (!truth.TryGetValue(test.Id, out var answer)) continue;
                tests.Add(test with { Expected = answer });
            }
            var run = await RunReference(step, tests, ledger.Dossier);
            if (run.Broken is { } broken)
            {
                ledger.ReferenceBroken(step, optimal: true, total: tests.Count, broken);
                continue;
            }
            ledger.RecordReference(step, optimal: true, baseline: false, run, tests);
            var ids = tests.Select(t => t.Id).ToList();
            var disputed = ids.Where(i => run.Verdicts.GetValueOrDefault(i) is Verdict.Disagree).ToList();
            if (disputed.Count > 0)
            {
                ledger.Issue(Severity.Error, Code.ReferencesDisagree, step.Id,
                    $"disagrees with {bas} on {string.Join(", ", disputed)}; one of them is wrong");
                foreach (var id in disputed) ledger.Drop(id, $"optimal references {bas} and {step.Id} disagree");
            }
            var crashes = ids.Where(i => run.Verdicts.GetValueOrDefault(i) is Verdict.Failed { Failure: Verdict.FailureType.Crash }).ToList();
            if (crashes.Count > 0)
            {
                var message = run.Verdicts.GetValueOrDefault(crashes[0])?.FailureMessage ?? "";
                ledger.Issue(Severity.Error, Code.ReferenceCrashed, step.Id,
                    $"the optimal reference {step.Id} crashed on {Wording.List(crashes)}, which {bas} answers: {message}");
                foreach (var id in crashes) ledger.Drop(id, $"optimal reference {step.Id} crashed where {bas} didn't");
            }
            // A timeout says nothing about the answer, which the baseline settled, so the
            // test stays. But a step marked optimal that can't finish what the baseline
            // finishes is a wrong claim the interviewer would repeat: an error.
            var slow = ids.Where(i => run.Verdicts.GetValueOrDefault(i) is Verdict.Failed { Failure: Verdict.FailureType.Timeout }).ToList();
            if (slow.Count > 0)
            {
                var skipped = ids.Where(i => run.Verdicts.GetValueOrDefault(i) is Verdict.Failed { Failure: Verdict.FailureType.NotRun }).ToList();
                var baseTimes = slow.Where(i => baselineRun.Times.ContainsKey(i)).Select(i => baselineRun.Times[i]).ToList();
                var reason = run.Verdicts.GetValueOrDefault(slow[0])?.FailureMessage is { } failure ? TimeoutReason(failure) : "timed out";
                var message = $"the optimal reference {step.Id} ran out of time on {Wording.List(slow)} ({reason}), which "
                    + $"{bas} finished" + (baseTimes.Count > 0 ? $" in at most {Wording.Duration(baseTimes.Max())}" : "")
                    + ": it is probably slower than optimal.";
                if (skipped.Count > 0) message += $" {Wording.List(skipped)} weren't run after it, so it wasn't compared on them.";
                ledger.Issue(Severity.Error, Code.ReferenceTimeout, step.Id, message);
            }
            WarnIfSlow(step, run, baseline: false, ledger);
        }

        foreach (var test in ledger.PendingTests)
        {
            if (!truth.TryGetValue(test.Id, out var answer)) continue;
            if (ledger.IsGenerated(test.Id))
                ledger.Settle(test.Id, answer, VerificationReport.TestOutcome.KindType.Generated);
            else if (baselineRun.Verdicts.GetValueOrDefault(test.Id) is Verdict.Agree)
                ledger.Settle(test.Id, answer, VerificationReport.TestOutcome.KindType.Verified);
            else
                ledger.Settle(test.Id, answer, VerificationReport.TestOutcome.KindType.Fixed, $"{bas} returns {answer.CompactText}");
        }
        return true;
    }

    /// Warns when an optimal reference spends more than half the per-test limit on a
    /// test. It passed, but a busy machine can push it over, and a candidate's optimal
    /// solution in Python would take about as long.
    private void WarnIfSlow(SolutionStep step, ReferenceRun run, bool baseline, Ledger ledger)
    {
        var limit = Policy.PerTestTimeLimitMs;
        var slow = run.Times.Where(t => t.Value > limit / 2).OrderByDescending(t => t.Value).ThenBy(t => t.Key, StringComparer.Ordinal).ToList();
        if (slow.Count == 0) return;
        var slowest = slow[0];
        var others = slow.Count > 1 ? $" (and {Wording.List(slow.Skip(1).Select(t => t.Key).ToList())})" : "";
        ledger.Issue(Severity.Warning, Code.ReferenceSlow, step.Id,
            $"the optimal reference {step.Id}{(baseline ? ", which sets the expected values," : "")} took "
            + $"{Wording.Duration(slowest.Value)} on {slowest.Key}{others}, more than half the "
            + $"{Wording.Duration(limit)} per-test limit: under load it can time out, and so can a candidate's "
            + "optimal Python. Make the test smaller or check the reference's complexity.");
    }

    /// "took longer than 2 s" from the runner's "Timed out: took longer than 2 s".
    internal static string TimeoutReason(string message)
    {
        const string prefix = "Timed out: ";
        return message.StartsWith(prefix, StringComparison.Ordinal) ? message[prefix.Length..] : message;
    }

    // MARK: - Brute force

    private async Task CheckBruteForce(Ledger ledger, Action<VerificationStage> progress)
    {
        foreach (var step in ledger.Dossier.SolutionLadder.Where(s => !s.Optimal && s.ReferencePython is not null).ToList())
        {
            var small = ledger.KeptTests.Where(t => t.Category != TestCase.CategoryType.Large).ToList();
            if (small.Count == 0) return;
            progress(new VerificationStage.RunningReference(step.Id, Optimal: false));
            var run = await RunReference(step, small, ledger.Dossier);
            if (run.Broken is { } broken)
            {
                ledger.ReferenceBroken(step, optimal: false, total: small.Count, broken);
                continue;
            }
            ledger.RecordReference(step, optimal: false, baseline: false, run, small);

            var wrong = small.Where(t => run.Verdicts.GetValueOrDefault(t.Id) is Verdict.Disagree).ToList();
            // A fixed test where the brute force agrees with what the model first wrote:
            // two independent answers against the optimal reference. Don't trust either.
            var fixedAndWrong = new List<TestCase>();
            foreach (var test in wrong)
            {
                if (ledger.PreviousExpected(test.Id) is not { } previous) continue;
                fixedAndWrong.Add(test with { Expected = previous });
            }
            var sidesWithOriginal = new HashSet<string>();
            if (fixedAndWrong.Count > 0)
            {
                var recheck = await RunReference(step, fixedAndWrong, ledger.Dossier);
                sidesWithOriginal = fixedAndWrong.Select(t => t.Id).Where(i => recheck.Verdicts.GetValueOrDefault(i)?.IsAgreement == true).ToHashSet();
            }
            foreach (var id in wrong.Select(t => t.Id).Where(sidesWithOriginal.Contains))
            {
                ledger.Issue(Severity.Error, Code.DisputedTest, id,
                    $"{step.Id} agrees with the original expected value, the optimal reference doesn't; dropped");
                ledger.Drop(id, $"disputed: {step.Id} and the original expected value disagree with the optimal reference");
            }
            var unexplained = wrong.Select(t => t.Id).Where(i => !sidesWithOriginal.Contains(i)).ToList();
            if (unexplained.Count > 0)
            {
                ledger.Issue(Severity.Error, Code.BruteForceDisagrees, step.Id,
                    $"gives a different answer from the optimal reference on {string.Join(", ", unexplained)}");
            }
            var crashed = small.Where(t => run.Verdicts.GetValueOrDefault(t.Id) is Verdict.Failed { Failure: Verdict.FailureType.Crash }).ToList();
            if (crashed.Count > 0)
            {
                ledger.Issue(Severity.Warning, Code.ReferenceCrashed, step.Id,
                    $"crashed on {string.Join(", ", crashed.Select(t => t.Id).Take(6))}");
            }
            // A slow brute force is normal, but the runner stops a batch at the first
            // timeout, so every small test after it goes unchecked; say how many.
            var timedOut = small.Select(t => t.Id).Where(i => run.Verdicts.GetValueOrDefault(i) is Verdict.Failed { Failure: Verdict.FailureType.Timeout }).ToList();
            if (timedOut.Count > 0)
            {
                var skipped = small.Select(t => t.Id).Where(i => run.Verdicts.GetValueOrDefault(i) is Verdict.Failed { Failure: Verdict.FailureType.NotRun }).ToList();
                var checkedCount = small.Count(t => run.Verdicts.GetValueOrDefault(t.Id)?.Answered == true);
                var reason = run.Verdicts.GetValueOrDefault(timedOut[0])?.FailureMessage is { } failure ? TimeoutReason(failure) : "timed out";
                ledger.Issue(Severity.Warning, Code.ReferenceTimeout, step.Id,
                    $"the reference {step.Id} (not optimal) ran out of time on {Wording.List(timedOut)} ({reason})"
                    + (skipped.Count == 0 ? "" : $"; the {Wording.Count(skipped.Count, "small test")} after it weren't run")
                    + $", so it cross-checked {checkedCount} of {small.Count}. Put tests it finds expensive last, or keep them smaller.");
            }
        }
    }

    // MARK: - Wrong approaches

    private async Task CheckWrongApproaches(List<WrongApproachCheck> checks, Ledger ledger, Action<VerificationStage> progress)
    {
        var approaches = ledger.Dossier.WrongApproaches.ToList();
        if (checks.Count == 0 && approaches.Count > 0)
        {
            // A finished dossier never carries naive implementations, so this is expected
            // there and not worth a warning; a draft gets one line, not one per approach.
            var finished = ledger.Input == VerificationReport.InputType.Dossier;
            foreach (var approach in approaches)
            {
                ledger.RecordWrongApproach(approach.Id, VerificationReport.WrongApproachOutcome.KindType.Unchecked,
                    finished ? "checked from the draft, not the dossier" : "no naive implementation");
            }
            if (!finished)
            {
                ledger.Issue(Severity.Warning, Code.WrongApproachUnchecked,
                    $"the draft has no wrongApproachChecks, so none of its {Wording.Count(approaches.Count, "counterexample")} is proven");
            }
            return;
        }
        var known = approaches.Select(a => a.Id).ToHashSet();
        foreach (var check in checks.Where(c => !known.Contains(c.WrongApproachId)))
            ledger.Issue(Severity.Warning, Code.InvalidCheck, check.WrongApproachId, "a wrong-approach check names an unknown wrong approach");
        foreach (var approach in approaches)
        {
            if (checks.FirstOrDefault(c => c.WrongApproachId == approach.Id) is not { } check)
            {
                ledger.Issue(Severity.Warning, Code.WrongApproachUnchecked, approach.Id, "no naive implementation, so the counterexample is unproven");
                ledger.RecordWrongApproach(approach.Id, VerificationReport.WrongApproachOutcome.KindType.Unchecked, "no naive implementation");
                continue;
            }
            if (ledger.KeptTests.FirstOrDefault(t => t.Id == check.CounterexampleTestId) is not { } test || !ledger.IsSettled(test.Id))
            {
                var missing = ledger.HasTest(check.CounterexampleTestId)
                    ? $"its counterexample test {check.CounterexampleTestId} was dropped or couldn't be verified"
                    : $"its counterexample test {check.CounterexampleTestId} doesn't exist";
                ledger.Issue(Severity.Warning, Code.CounterexampleInconclusive, approach.Id, missing);
                ledger.RecordWrongApproach(approach.Id, VerificationReport.WrongApproachOutcome.KindType.Inconclusive, missing, check.CounterexampleTestId);
                continue;
            }
            progress(new VerificationStage.CheckingWrongApproach(approach.Id));
            var result = await Runner.Run(check.NaivePython, CodeLanguage.Python, ledger.Dossier, [test]);
            if (BrokenRun(result, testCount: 1) is { } broken)
            {
                var reason = $"the naive implementation didn't run: {broken.Message}";
                ledger.Issue(Severity.Warning, Code.CounterexampleInconclusive, approach.Id, reason);
                ledger.RecordWrongApproach(approach.Id, VerificationReport.WrongApproachOutcome.KindType.Inconclusive, reason, test.Id);
                continue;
            }
            switch (Verdicts(result, [test]).GetValueOrDefault(test.Id) ?? new Verdict.Failed("no result", Verdict.FailureType.Crash))
            {
                case Verdict.Agree:
                {
                    var dropped = Policy.DropRefutedWrongApproaches;
                    ledger.Issue(Severity.Warning, Code.CounterexampleRefuted, approach.Id,
                        $"the naive implementation gets {test.Id} right, so the counterexample doesn't break it{(dropped ? "; dropped" : "")}");
                    ledger.RecordWrongApproach(approach.Id, VerificationReport.WrongApproachOutcome.KindType.Refuted,
                        $"returns {DossierInvariants.Preview(test.Expected)}, the right answer, on {test.Id}", test.Id);
                    if (dropped) ledger.Dossier.WrongApproaches.RemoveAll(w => w.Id == approach.Id);
                    break;
                }
                case Verdict.Disagree d:
                    ledger.RecordWrongApproach(approach.Id, VerificationReport.WrongApproachOutcome.KindType.Confirmed,
                        $"returns {DossierInvariants.Preview(d.Actual)} instead of {DossierInvariants.Preview(test.Expected)} on {test.Id}", test.Id);
                    break;
                case Verdict.Failed f:
                {
                    var reason = $"the naive implementation failed on {test.Id}: {f.Message}";
                    ledger.Issue(Severity.Warning, Code.CounterexampleInconclusive, approach.Id, reason);
                    ledger.RecordWrongApproach(approach.Id, VerificationReport.WrongApproachOutcome.KindType.Inconclusive, reason, test.Id);
                    break;
                }
            }
        }
    }

    // MARK: - Running

    internal abstract record Verdict
    {
        private Verdict() { }

        internal enum FailureType
        {
            /// An exception, a crash or a memory kill.
            Crash,
            Timeout,
            /// The runner stopped the batch after an earlier test's timeout (or memory or
            /// output kill) and never ran this one.
            NotRun,
        }

        /// Passed: its answer matched the expected value under the compare mode.
        internal sealed record Agree : Verdict;
        /// Returned a different answer.
        internal sealed record Disagree(JSONValue Actual) : Verdict;
        /// Produced no answer.
        internal sealed record Failed(string Message, FailureType Failure) : Verdict;

        public bool IsAgreement => this is Agree;
        /// It returned something, right or wrong.
        public bool Answered => this is not Failed;
        public string? FailureMessage => this is Failed f ? f.Message : null;
    }

    /// Code that didn't run at all: a syntax error, a missing toolchain, a crash on import.
    internal sealed record BrokenRunType(RunResult.StatusType Status, string Message);

    internal sealed record ReferenceRun
    {
        public Dictionary<string, Verdict> Verdicts { get; set; }
        /// Milliseconds inside the reference, for each test it answered.
        public Dictionary<string, double> Times { get; set; } = [];
        public BrokenRunType? Broken { get; set; }

        public ReferenceRun(Dictionary<string, Verdict> verdicts, Dictionary<string, double>? times = null, BrokenRunType? broken = null)
        {
            Verdicts = verdicts;
            Times = times ?? [];
            Broken = broken;
        }
    }

    /// Runs the small tests together and each large test on its own, so one slow large
    /// input can't hide the results of the others behind a timeout.
    private async Task<ReferenceRun> RunReference(SolutionStep step, List<TestCase> tests, ProblemDossier dossier)
    {
        if (step.ReferencePython is not { } code)
            return new ReferenceRun([], broken: new BrokenRunType(RunResult.StatusType.InternalError, "no code"));
        var small = tests.Where(t => t.Category != TestCase.CategoryType.Large).ToList();
        var batches = new List<List<TestCase>>();
        if (small.Count > 0) batches.Add(small);
        batches.AddRange(tests.Where(t => t.Category == TestCase.CategoryType.Large).Select(t => new List<TestCase> { t }));
        var run = new ReferenceRun([]);
        for (var index = 0; index < batches.Count; index++)
        {
            var batch = batches[index];
            var result = await Runner.Run(code, CodeLanguage.Python, dossier, batch);
            if (index == 0 && BrokenRun(result, batch.Count) is { } broken) return new ReferenceRun([], broken: broken);
            var verdicts = Verdicts(result, batch);
            foreach (var (id, verdict) in verdicts) run.Verdicts[id] = verdict;
            foreach (var outcome in result.Cases)
            {
                if (verdicts.GetValueOrDefault(outcome.TestID)?.Answered == true) run.Times[outcome.TestID] = outcome.TimeMs;
            }
        }
        return run;
    }

    internal static BrokenRunType? BrokenRun(RunResult result, int testCount)
    {
        switch (result.Status)
        {
            case RunResult.StatusType.CompileError or RunResult.StatusType.Unavailable or RunResult.StatusType.InternalError:
                return new BrokenRunType(result.Status, $"{RawEnum.Of(result.Status)}: {result.Message ?? "no details"}");
            case RunResult.StatusType.RuntimeError when testCount > 0 && result.Cases.All(c => c.Status == CaseResult.OutcomeType.NotRun):
                return new BrokenRunType(result.Status, $"runtime error before any test ran: {result.Message ?? "no details"}");
            default:
                return null;
        }
    }

    /// Reads each test's outcome, one per test (`RunResult.covering`): a test the runner gave no
    /// result for was not run. The words of an error are kept for the report, never read.
    internal static Dictionary<string, Verdict> Verdicts(RunResult result, List<TestCase> tests)
    {
        var verdicts = new Dictionary<string, Verdict>();
        foreach (var outcome in result.Covering(tests).Cases)
        {
            switch (outcome.Status)
            {
                case CaseResult.OutcomeType.Passed:
                    verdicts[outcome.TestID] = new Verdict.Agree();
                    break;
                case CaseResult.OutcomeType.NotRun:
                    verdicts[outcome.TestID] = new Verdict.Failed(outcome.Error ?? "not run", Verdict.FailureType.NotRun);
                    break;
                case CaseResult.OutcomeType.Timeout:
                    verdicts[outcome.TestID] = new Verdict.Failed(outcome.Error ?? "timed out", Verdict.FailureType.Timeout);
                    break;
                case CaseResult.OutcomeType.Error or CaseResult.OutcomeType.MemoryLimit or CaseResult.OutcomeType.OutputLimit:
                    verdicts[outcome.TestID] = new Verdict.Failed(outcome.Error ?? result.Message ?? "no output", Verdict.FailureType.Crash);
                    break;
                case CaseResult.OutcomeType.Wrong:
                    if (outcome.Error is { } error) verdicts[outcome.TestID] = new Verdict.Failed(error, Verdict.FailureType.Crash);
                    else if (outcome.Actual is { } actual) verdicts[outcome.TestID] = new Verdict.Disagree(actual);
                    else verdicts[outcome.TestID] = new Verdict.Failed("no output", Verdict.FailureType.Crash);
                    break;
            }
        }
        return verdicts;
    }
}

/// What the verifier is doing, for the UI.
public abstract record VerificationStage
{
    private VerificationStage() { }

    public sealed record CheckingStructure : VerificationStage;
    public sealed record GeneratingLargeTests(int Count) : VerificationStage;
    public sealed record RunningReference(string Id, bool Optimal) : VerificationStage;
    public sealed record CheckingWrongApproach(string Id) : VerificationStage;
    public sealed record Finished : VerificationStage;
}

// MARK: - Ledger

/// The verifier's working state: the dossier being rewritten, each test's fate, and the
/// report. Kept in one place so that "drop", "fix" and "record" can't drift apart.
internal sealed class Ledger
{
    internal abstract record Fate
    {
        private Fate() { }

        public sealed record Pending : Fate;
        public sealed record Verified : Fate;
        public sealed record Fixed(JSONValue Previous) : Fate;
        public sealed record Generated : Fate;
        public sealed record Dropped : Fate;
        public sealed record Unverified : Fate;
    }

    internal sealed class Entry(TestCase test, Fate? fate = null, string? detail = null, bool generated = false)
    {
        public TestCase Test { get; set; } = test;
        public Fate Fate { get; set; } = fate ?? new Fate.Pending();
        public string? Detail { get; set; } = detail;
        public bool Generated { get; set; } = generated;
    }

    public ProblemDossier Dossier { get; set; }
    private readonly List<Entry> entries;
    private readonly VerificationReport report;

    public Ledger(ProblemDossier dossier, VerificationReport.InputType input)
    {
        // Swift copies the value it is given; the dossier and the tests the caller holds stay as they were.
        Dossier = dossier with { WrongApproaches = [.. dossier.WrongApproaches] };
        entries = dossier.Tests.Select(t => new Entry(t with { })).ToList();
        report = new VerificationReport(input);
    }

    public VerificationReport.InputType Input => report.Input;

    // MARK: Tidying

    public void NormalizeTimePlan()
    {
        var plan = Dossier.TimePlan;
        var referenceMinutes = DossierInvariants.ReferenceMinutes;
        if (!(double.IsFinite(plan.Total) && plan.Total > 0 && Math.Abs(plan.Total - referenceMinutes) > 0.5)) return;
        Dossier.TimePlan = plan.Scaled(referenceMinutes);
        Issue(Severity.Info, Code.TimePlan, $"phases added up to {SwiftDouble.Description(plan.Total)} minutes; rescaled to {(int)referenceMinutes}");
    }

    public void RenameDuplicateTests()
    {
        var seen = new HashSet<string>();
        for (var index = 0; index < entries.Count; index++)
        {
            var original = entries[index].Test.Id;
            var id = original.Trimmed.Length == 0 ? $"test-{index + 1}" : original;
            if (seen.Contains(id))
            {
                var counter = 2;
                while (seen.Contains($"{id}-{counter}")) counter++;
                id = $"{id}-{counter}";
            }
            seen.Add(id);
            if (id != original)
            {
                Issue(Severity.Info, Code.RenamedTest, id, $"test id \"{original}\" was already used; renamed");
                entries[index].Test.Id = id;
            }
        }
    }

    public void DropUnrunnableTests(int maxBytes)
    {
        foreach (var entry in entries.ToList())
        {
            if (DossierInvariants.Malformation(entry.Test, Dossier.Signature) is { } problem)
            {
                Drop(entry.Test.Id, $"malformed: {problem}");
                Issue(Severity.Warning, Code.MalformedTest, entry.Test.Id, $"{problem}; dropped");
            }
            else if (Encoding.UTF8.GetByteCount(new JSONValue.Array(entry.Test.Args).CompactText) > maxBytes)
            {
                Drop(entry.Test.Id, $"arguments over {maxBytes / 1024} KB");
                Issue(Severity.Warning, Code.TestTooLarge, entry.Test.Id, $"arguments are over {maxBytes / 1024} KB; dropped");
            }
        }
    }

    /// A figure is optional: one that is unsafe, unreadable or gives the approach away is
    /// removed rather than sent back for a repair round, as an unrunnable test is.
    public void DropBadFigures()
    {
        if (Dossier.Figures is not { Count: > 0 } figures) return;
        var kept = new List<StatementFigure>();
        for (var index = 0; index < figures.Count; index++)
        {
            var figure = figures[index];
            var errors = DossierInvariants.Figure(figure, index + 1, Dossier).Where(i => i.Severity == Severity.Error).ToList();
            if (errors.Count > 0)
            {
                var first = errors[0];
                Issue(Severity.Warning, first.Code, first.Subject, $"{first.Message}; figure dropped");
            }
            else
            {
                kept.Add(figure);
            }
        }
        Dossier.Figures = kept;
    }

    // MARK: Tests

    public List<TestCase> PendingTests => entries.Where(e => e.Fate is Fate.Pending).Select(e => e.Test).ToList();

    public List<TestCase> KeptTests => entries.Where(e => e.Fate is not Fate.Dropped).Select(e => e.Test).ToList();

    public bool HasTest(string id) => entries.Any(e => e.Test.Id == id);

    public bool IsGenerated(string id) => entries.FirstOrDefault(e => e.Test.Id == id)?.Generated ?? false;

    /// Verified, fixed or generated: its expected value is backed by the references.
    public bool IsSettled(string id) => entries.FirstOrDefault(e => e.Test.Id == id)?.Fate is Fate.Verified or Fate.Fixed or Fate.Generated;

    public JSONValue? PreviousExpected(string id) => entries.FirstOrDefault(e => e.Test.Id == id)?.Fate is Fate.Fixed fixedFate ? fixedFate.Previous : null;

    public string UniqueTestID(string @base)
    {
        var taken = entries.Select(e => e.Test.Id).ToHashSet();
        if (!taken.Contains(@base)) return @base;
        var counter = 2;
        while (taken.Contains($"{@base}-{counter}")) counter++;
        return $"{@base}-{counter}";
    }

    public void AppendGenerated(TestCase test) => entries.Add(new Entry(test, generated: true));

    /// A test that never made it into the list (a failed generator), for the record.
    public void RecordDropped(string id, string reason) =>
        entries.Add(new Entry(new TestCase(id, [], JSONValue.NullValue, TestCase.CategoryType.Large), new Fate.Dropped(), reason, generated: true));

    public void GeneratorFailed(string id, string reason)
    {
        Issue(Severity.Warning, Code.GeneratorFailed, id, reason);
        RecordDropped(id, $"generator failed: {reason}");
    }

    public void Drop(string id, string reason)
    {
        if (entries.FirstOrDefault(e => e.Test.Id == id) is not { } entry) return;
        if (entry.Fate is Fate.Dropped) return;
        entry.Fate = new Fate.Dropped();
        entry.Detail = reason;
    }

    public void Settle(string id, JSONValue expected, VerificationReport.TestOutcome.KindType kind, string? detail = null)
    {
        if (entries.FirstOrDefault(e => e.Test.Id == id) is not { } entry) return;
        var previous = entry.Test.Expected;
        entry.Test.Expected = expected;
        entry.Detail = detail;
        entry.Fate = kind switch
        {
            VerificationReport.TestOutcome.KindType.Verified => new Fate.Verified(),
            VerificationReport.TestOutcome.KindType.Fixed => new Fate.Fixed(previous),
            VerificationReport.TestOutcome.KindType.Generated => new Fate.Generated(),
            VerificationReport.TestOutcome.KindType.Dropped => new Fate.Dropped(),
            VerificationReport.TestOutcome.KindType.Unverified => new Fate.Unverified(),
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
    }

    /// Nothing could run: hand-written tests stay as written, generated ones are lost.
    public void MarkUnverified(string generatedReason)
    {
        foreach (var entry in entries)
        {
            if (entry.Fate is not Fate.Pending) continue;
            if (entry.Generated)
            {
                entry.Fate = new Fate.Dropped();
                entry.Detail = generatedReason;
            }
            else
            {
                entry.Fate = new Fate.Unverified();
            }
        }
    }

    // MARK: Report

    public void Issue(Severity severity, Code code, string message) => report.Issues.Add(new VerificationReport.Issue(severity, code, null, message));

    public void Issue(Severity severity, Code code, string? subject, string message) =>
        report.Issues.Add(new VerificationReport.Issue(severity, code, subject, message));

    public void ReferenceBroken(SolutionStep step, bool optimal, int total, DossierVerifier.BrokenRunType broken)
    {
        Issue(Severity.Error, Code.ReferenceBroken, step.Id, $"the reference doesn't run: {broken.Message}");
        report.References.Add(new VerificationReport.ReferenceOutcome(step.Id, optimal, broken.Status, agreed: 0, total, [], baseline: false));
    }

    public void RecordReference(SolutionStep step, bool optimal, bool baseline, DossierVerifier.ReferenceRun run, List<TestCase> tests)
    {
        var verdicts = run.Verdicts;
        var failing = tests.Select(t => t.Id).Where(i => verdicts.GetValueOrDefault(i)?.IsAgreement != true).ToList();
        var timedOut = tests.Any(t => verdicts.GetValueOrDefault(t.Id) is DossierVerifier.Verdict.Failed { Failure: DossierVerifier.Verdict.FailureType.Timeout });
        var crashed = tests.Any(t => verdicts.GetValueOrDefault(t.Id) is DossierVerifier.Verdict.Failed { Failure: DossierVerifier.Verdict.FailureType.Crash });
        var status = timedOut ? RunResult.StatusType.Timeout : crashed ? RunResult.StatusType.RuntimeError : failing.Count == 0 ? RunResult.StatusType.Passed : RunResult.StatusType.Failed;
        // Ties go to the first id alphabetically, so the report is the same on every run.
        KeyValuePair<string, double>? slowest = run.Times.Count == 0
            ? null
            : run.Times.OrderByDescending(t => t.Value).ThenBy(t => t.Key, StringComparer.Ordinal).First();
        report.References.Add(new VerificationReport.ReferenceOutcome(
            step.Id, optimal, status, agreed: tests.Count - failing.Count, total: tests.Count, failing, baseline: baseline,
            slowestTestID: slowest?.Key, slowestMs: slowest?.Value));
    }

    public void RecordWrongApproach(string id, VerificationReport.WrongApproachOutcome.KindType kind, string? detail = null, string? testID = null) =>
        report.WrongApproaches.Add(new VerificationReport.WrongApproachOutcome(id, kind, detail, testID));

    public VerificationResult Finish()
    {
        foreach (var entry in entries)
            if (entry.Fate is Fate.Pending) entry.Fate = new Fate.Unverified();
        report.Tests = entries.Select(entry => entry.Fate switch
        {
            Fate.Verified => new VerificationReport.TestOutcome(entry.Test.Id, VerificationReport.TestOutcome.KindType.Verified, entry.Detail),
            Fate.Fixed f => new VerificationReport.TestOutcome(entry.Test.Id, VerificationReport.TestOutcome.KindType.Fixed, entry.Detail, f.Previous),
            Fate.Generated => new VerificationReport.TestOutcome(entry.Test.Id, VerificationReport.TestOutcome.KindType.Generated, entry.Detail),
            Fate.Dropped => new VerificationReport.TestOutcome(entry.Test.Id, VerificationReport.TestOutcome.KindType.Dropped, entry.Detail),
            _ => new VerificationReport.TestOutcome(entry.Test.Id, VerificationReport.TestOutcome.KindType.Unverified, entry.Detail),
        }).ToList();
        var dropped = report.Tests.Where(t => t.Kind == VerificationReport.TestOutcome.KindType.Dropped).ToList();
        if (dropped.Count > 0)
            Issue(Severity.Warning, Code.DroppedTests, $"{dropped.Count} of {entries.Count} tests dropped: {string.Join(", ", dropped.Select(t => t.TestID).Take(10))}");
        Dossier.Tests = entries.Where(e => e.Fate is not Fate.Dropped).Select(e => e.Test).ToList();
        report.Issues.AddRange(DossierInvariants.Check(Dossier));
        return new VerificationResult(Dossier, report);
    }
}
