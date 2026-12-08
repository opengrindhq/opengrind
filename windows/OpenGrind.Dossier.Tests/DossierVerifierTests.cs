using System.Text;
using OpenGrind.Core;
using Program = OpenGrind.Dossier.Tests.FakeCodeRunner.Program;
using Code = OpenGrind.Dossier.VerificationReport.Code;
using Severity = OpenGrind.Dossier.VerificationReport.Severity;
using Kind = OpenGrind.Dossier.VerificationReport.TestOutcome.KindType;
using WrongKind = OpenGrind.Dossier.VerificationReport.WrongApproachOutcome.KindType;

namespace OpenGrind.Dossier.Tests;

// Dossier verifier.
public class DossierVerifierTests
{
    private static async Task<(VerificationResult Result, FakeCodeRunner Runner)> Verify(
        DossierDraft draft, List<(string, Program)>? extra = null, List<CodeLanguage>? languages = null,
        DossierVerifier.PolicyType? policy = null, bool reportsSkippedTests = false)
    {
        var runner = new FakeCodeRunner([.. extra ?? [], .. Fixtures.ClosestPairPrograms()], languages, reportsSkippedTests);
        var result = await new DossierVerifier(runner, policy).Verify(draft);
        return (result, runner);
    }

    private static DossierDraft Draft(Action<DossierDraft> change)
    {
        var draft = Fixtures.ClosestPairDraft with
        {
            Dossier = Fixtures.ClosestPair.Copy(),
            LargeTests = [],
            WrongApproachChecks = Fixtures.ClosestPairDraft.WrongApproachChecks.Select(c => c with { }).ToList(),
        };
        change(draft);
        return draft;
    }

    private static JSONValue J(string json) => JSONValue.Parse(json);

    /// The optimal reference with a deliberate mistake on inputs matching `when`.
    private static (string, Program) Buggy(string name, Func<List<long>, long, bool> when, long answer = 99) =>
        ($"def closest_pair_sum(nums, target):  # {name}", new Program.Function(args =>
        {
            var (nums, target) = Fixtures.Arguments(args);
            return when(nums, target) ? answer : Fixtures.ClosestPairSum(nums, target);
        }));

    private static SolutionStep Optimal(string id, string name, string python, string timeComplexity = "", string spaceComplexity = "") =>
        new(id, name, "", timeComplexity, spaceComplexity, optimal: true, keyInsight: "", referencePython: python);

    // MARK: - Truth

    /// a correct dossier verifies cleanly
    [Fact]
    public async Task CleanDossier()
    {
        var (result, runner) = await Verify(Fixtures.ClosestPairDraft);
        var report = result.Report;
        Assert.True(report.Issues.Count == 0, string.Join("\n", report.Issues.Select(i => i.Description)));
        Assert.True(report.Passed);
        Assert.Equal(17, report.Count(Kind.Verified));
        Same.As(Fixtures.ClosestPair, result.Dossier);
        Assert.Equal([WrongKind.Confirmed, WrongKind.Confirmed], report.WrongApproaches.Select(w => w.Kind).ToList());
        Assert.Equal(["sort_two_pointers", "brute_force"], report.References.Select(r => r.SolutionID).ToList());
        Assert.All(report.References, r => Assert.True(r.Agreed == 17 && r.Status == RunResult.StatusType.Passed));
        // One batch for the optimal reference, one for the brute force, one per check.
        Assert.Equal(4, runner.Calls.Count);
        Assert.Equal("17 tests kept (17 verified, 0 corrected, 0 generated); 2/2 wrong approaches confirmed; 0 errors, 0 warnings", report.Summary);
    }

    /// a wrong expected value is corrected from the optimal reference
    [Fact]
    public async Task FixesExpected()
    {
        var wrong = Draft(d => d.Dossier = d.Dossier.ReplacingTest("mixed-1", t => t.Expected = 99));
        var (result, _) = await Verify(wrong);
        var outcome = Assert.IsType<VerificationReport.TestOutcome>(result.Report.Outcome("mixed-1"));
        Assert.Equal(Kind.Fixed, outcome.Kind);
        Assert.Equal<JSONValue?>(99, outcome.PreviousExpected);
        Assert.Equal(Fixtures.ClosestPair.Test("mixed-1")?.Expected, result.Dossier.Test("mixed-1")?.Expected);
        Assert.True(result.Report.Passed, string.Join("\n", result.Report.Errors.Select(e => e.Description)));
        Assert.Equal(["mixed-1"], result.Report.References[0].Failing);
    }

    /// a test the optimal references disagree on is dropped
    [Fact]
    public async Task OptimalReferencesDisagree()
    {
        var second = Buggy("second optimal", (nums, _) => nums.SequenceEqual([9, -2, 14, 3, 6, -7]));
        var input = Draft(d => d.Dossier.SolutionLadder.Add(Optimal("hash_scan", "Second optimal", second.Item1, "O(n log n)", "O(n)")));
        var (result, _) = await Verify(input, [second]);
        Assert.Equal(Kind.Dropped, result.Report.Outcome("unsorted")?.Kind);
        Assert.Null(result.Dossier.Test("unsorted"));
        Assert.Contains(result.Report.Errors, e => e.Code == Code.ReferencesDisagree && e.Subject == "hash_scan");
        Assert.Equal(16, result.Report.Count(Kind.Verified));
    }

    /// all optimal references must agree before a test is corrected
    [Fact]
    public async Task AgreeingReferencesFix()
    {
        var second = ("def closest_pair_sum(nums, target):  # twin", new Program.Function(args =>
        {
            var (nums, target) = Fixtures.Arguments(args);
            return Fixtures.ClosestPairSum(nums, target);
        }));
        var input = Draft(d =>
        {
            d.Dossier = d.Dossier.ReplacingTest("zeros", t => t.Expected = 5);
            d.Dossier.SolutionLadder.Add(Optimal("twin", "Twin", second.Item1));
        });
        var (result, _) = await Verify(input, [second]);
        Assert.Equal(Kind.Fixed, result.Report.Outcome("zeros")?.Kind);
        Assert.Equal<JSONValue?>(1, result.Dossier.Test("zeros")?.Expected);
        Assert.True(result.Report.Passed);
    }

    /// a brute force that agrees with the original answer against the optimal reference disputes the fix
    [Fact]
    public async Task DisputedFix()
    {
        var bug = Buggy("off on duplicates", (nums, _) => nums.SequenceEqual([2, 2, 3, 3]));
        var input = Draft(d => d.Dossier.SolutionLadder[1].ReferencePython = bug.Item1);
        var (result, _) = await Verify(input, [bug]);
        Assert.Equal(Kind.Dropped, result.Report.Outcome("duplicates")?.Kind);
        Assert.Contains(result.Report.Errors, e => e.Code == Code.DisputedTest && e.Subject == "duplicates");
        Assert.False(result.Report.Has(Code.BruteForceDisagrees));
    }

    /// a brute force that disagrees on a verified test is an error but the test stays
    [Fact]
    public async Task BuggyBruteForce()
    {
        var bug = Buggy("brute off on zeros", (nums, _) => nums.SequenceEqual([0, 0, 0]), answer: 7);
        var input = Draft(d => d.Dossier.SolutionLadder[0].ReferencePython = bug.Item1);
        var (result, _) = await Verify(input, [bug]);
        Assert.Equal(Kind.Verified, result.Report.Outcome("zeros")?.Kind);
        Assert.Contains(result.Report.Errors, e => e.Code == Code.BruteForceDisagrees && e.Message.Contains("zeros", StringComparison.Ordinal));
        Assert.Equal(["zeros"], result.Report.References.First(r => r.SolutionID == "brute_force").Failing);
    }

    /// a test the optimal reference crashes on is dropped
    [Fact]
    public async Task ReferenceCrash()
    {
        var crashing = ("def closest_pair_sum(nums, target):  # crashes", new Program.Function(args =>
        {
            var (nums, target) = Fixtures.Arguments(args);
            if (nums.Contains(1_000_000_000)) throw new FakeCodeRunner.Failure.Crash("OverflowError");
            return Fixtures.ClosestPairSum(nums, target);
        }));
        var input = Draft(d => d.Dossier.SolutionLadder[1].ReferencePython = crashing.Item1);
        var (result, _) = await Verify(input, [crashing]);
        Assert.Equal(Kind.Dropped, result.Report.Outcome("extremes")?.Kind);
        Assert.Contains(result.Report.Errors, e => e.Code == Code.ReferenceCrashed && e.Message.Contains("OverflowError", StringComparison.Ordinal));
        Assert.Equal(16, result.Report.Count(Kind.Verified));
    }

    /// if the first optimal reference doesn't run, the next one becomes the baseline
    [Fact]
    public async Task BrokenReferenceFallsBack()
    {
        var broken = ("def closest_pair_sum(nums, target) # missing colon", (Program)new Program.CompileError("SyntaxError: expected ':'"));
        var input = Draft(d => d.Dossier.SolutionLadder.Insert(1, Optimal("broken", "Broken", broken.Item1)));
        var (result, _) = await Verify(input, [broken]);
        Assert.Equal([Code.ReferenceBroken], result.Report.Errors.Select(e => e.Code).ToList());
        Assert.Equal(RunResult.StatusType.CompileError, result.Report.References.First().Status);
        Assert.Equal(17, result.Report.Count(Kind.Verified));
    }

    /// without Python nothing is dropped and nothing is verified
    [Fact]
    public async Task NoPython()
    {
        var (result, runner) = await Verify(Fixtures.ClosestPairDraft, languages: []);
        Assert.Empty(runner.Calls);
        Assert.Equal(17, result.Report.Count(Kind.Unverified));
        Assert.True(result.Report.Has(Code.PythonUnavailable, Severity.Error));
        Same.As(Fixtures.ClosestPair.Tests, result.Dossier.Tests);
    }

    /// without an optimal reference the tests stay unverified
    [Fact]
    public async Task NoOptimalReference()
    {
        var input = Draft(d => d.Dossier.SolutionLadder[1].ReferencePython = null);
        var (result, _) = await Verify(input);
        Assert.Equal(17, result.Report.Count(Kind.Unverified));
        Assert.True(result.Report.Has(Code.NoOptimalReference, Severity.Error));
    }

    // MARK: - Large tests

    private const string BigGenerator = "def generate():\n    return [list(range(20000)), 7]";
    private static readonly List<JSONValue> BigArgs = [new JSONValue.Array(Enumerable.Range(0, 20_000).Select(i => (JSONValue)i).ToList()), 7];

    private static (string, Program) GeneratorProgram(string code, List<JSONValue> args) =>
        (code, new Program.Function(_ => new JSONValue.String(new JSONValue.Array(args).CompactText)));

    /// large tests come from their generator and take the expected value from the reference
    [Fact]
    public async Task GeneratesLargeTests()
    {
        var input = Draft(d => d.LargeTests = [new LargeTestSpec("big-range", "20,000 ascending", BigGenerator)]);
        var (result, runner) = await Verify(input, [GeneratorProgram(BigGenerator, BigArgs)]);
        var big = Assert.IsType<TestCase>(result.Dossier.Test("big-range"));
        Assert.Equal(BigArgs, big.Args);
        Assert.Equal<JSONValue>(0, big.Expected);  // 0 + 7
        Assert.Equal(TestCase.CategoryType.Large, big.Category);
        Assert.False(big.Visible);
        Assert.Equal("20,000 ascending", big.Note);
        Assert.Equal(Kind.Generated, result.Report.Outcome("big-range")?.Kind);
        Assert.True(result.Report.Passed);
        Assert.True(result.Report.References[0].Failing.Count == 0, "a generated test has nothing to disagree with");

        // The generator ran wrapped so its output comes back as a JSON string.
        var generatorCall = runner.Calls.First(c => c.Code.Contains(BigGenerator, StringComparison.Ordinal));
        Assert.Contains($"def {DossierVerifier.GeneratorEntryPoint}():", generatorCall.Code);
        // The large test ran on its own; the brute force never saw it.
        Assert.Equal([17, 1], runner.CallsRunning(Fixtures.OptimalPython).Select(c => c.Tests.Count).ToList());
        Assert.All(runner.CallsRunning(Fixtures.BrutePython), c => Assert.DoesNotContain(c.Tests, t => t.Id == "big-range"));
    }

    /// a large test that times out is dropped without hiding the others
    [Fact]
    public async Task LargeTestTimeout()
    {
        var slow = ("def closest_pair_sum(nums, target):  # quadratic", new Program.Function(args =>
        {
            var (nums, target) = Fixtures.Arguments(args);
            if (nums.Count > 1_000) throw new FakeCodeRunner.Failure.Timeout();
            return Fixtures.ClosestPairSum(nums, target);
        }));
        var input = Draft(d =>
        {
            d.Dossier.SolutionLadder[1].ReferencePython = slow.Item1;
            d.LargeTests = [new LargeTestSpec("big-range", "", BigGenerator)];
        });
        var (result, _) = await Verify(input, [slow, GeneratorProgram(BigGenerator, BigArgs)]);
        Assert.Equal(Kind.Dropped, result.Report.Outcome("big-range")?.Kind);
        Assert.True(result.Report.Has(Code.ReferenceTimeout, Severity.Warning));
        Assert.Equal(17, result.Report.Count(Kind.Verified));
        Assert.True(result.Report.Passed);
    }

    /// generators that fail, misfit the signature or produce too much are dropped
    [Fact]
    public async Task BadGenerators()
    {
        var crashing = "def generate():\n    raise ValueError('nope')";
        var misfit = "def generate():\n    return [[1, 2, 3]]";
        var input = Draft(d => d.LargeTests =
        [
            new LargeTestSpec("crash", "", crashing),
            new LargeTestSpec("misfit", "", misfit),
            new LargeTestSpec("huge", "", BigGenerator),
            new LargeTestSpec("example-1", "", "def generate():\n    return [[5, 6], 11]"),
        ]);
        List<(string, Program)> extra =
        [
            (crashing, new Program.Function(_ => throw new FakeCodeRunner.Failure.Crash("ValueError: nope"))),
            GeneratorProgram(misfit, [J("[1, 2, 3]")]),
            GeneratorProgram(BigGenerator, BigArgs),
            GeneratorProgram("def generate():\n    return [[5, 6], 11]", [J("[5, 6]"), 11]),
        ];
        var (result, _) = await Verify(input, extra, policy: new DossierVerifier.PolicyType(maxTestBytes: 10_000));
        var report = result.Report;
        Assert.Equal(Kind.Dropped, report.Outcome("crash")?.Kind);
        Assert.Equal(Kind.Dropped, report.Outcome("misfit")?.Kind);
        Assert.Equal(Kind.Dropped, report.Outcome("huge")?.Kind);
        Assert.Equal(["crash", "misfit"], report.Issues.Where(i => i.Code == Code.GeneratorFailed).Select(i => i.Subject!).ToList());
        Assert.True(report.Has(Code.TestTooLarge, Severity.Warning));
        // A generator whose id collides with a hand-written test gets a fresh id.
        Assert.Equal(Kind.Generated, report.Outcome("example-1-2")?.Kind);
        Assert.Equal(18, result.Dossier.Tests.Count);
    }

    // MARK: - Timing

    /// A program that takes `slow` ms on the test whose numbers are `on`, and 2 ms otherwise.
    private static (string, Program) Timed(string name, double slow, List<long> on) =>
        ($"def closest_pair_sum(nums, target):  # {name}", new Program.Timed(args =>
        {
            var (n, t) = Fixtures.Arguments(args);
            return (Fixtures.ClosestPairSum(n, t), n.SequenceEqual(on) ? slow : 2);
        }));

    private static (string, Program) TimingOut(string name, Func<List<long>, bool> when) =>
        ($"def closest_pair_sum(nums, target):  # {name}", new Program.Function(args =>
        {
            var (nums, target) = Fixtures.Arguments(args);
            if (when(nums)) throw new FakeCodeRunner.Failure.Timeout();
            return Fixtures.ClosestPairSum(nums, target);
        }));

    /// a timeout names the reference that was slow and says it is the optimal one, rather than blaming the test
    [Fact]
    public async Task TimeoutNamesTheReference()
    {
        var slow = TimingOut("quadratic", n => n.Count > 1_000);
        var input = Draft(d =>
        {
            d.Dossier.SolutionLadder[1].ReferencePython = slow.Item1;
            d.LargeTests = [new LargeTestSpec("big-range", "", BigGenerator)];
        });
        var (result, _) = await Verify(input, [slow, GeneratorProgram(BigGenerator, BigArgs)], reportsSkippedTests: true);
        var warning = result.Report.Issues.First(i => i.Code == Code.ReferenceTimeout);
        Assert.Equal(Severity.Warning, warning.Severity);
        Assert.Equal("sort_two_pointers", warning.Subject);
        Assert.StartsWith(
            "the optimal reference sort_two_pointers, which sets the expected values, ran out of time on big-range (took longer than 2 s)", warning.Message);
        Assert.DoesNotContain("too big", warning.Message);
        Assert.Equal(Kind.Dropped, result.Report.Outcome("big-range")?.Kind);
    }

    /// tests the runner skipped after a timeout are dropped, not reported as crashes
    [Fact]
    public async Task SkippedAfterTimeout()
    {
        var slow = TimingOut("stalls on duplicates", n => n.SequenceEqual([2, 2, 3, 3]));
        var input = Draft(d => d.Dossier.SolutionLadder[1].ReferencePython = slow.Item1);
        var (result, _) = await Verify(input, [slow], reportsSkippedTests: true);
        Assert.True(result.Report.Errors.Count == 0, string.Join("\n", result.Report.Errors.Select(e => e.Description)));
        Assert.Equal(Kind.Dropped, result.Report.Outcome("duplicates")?.Kind);
        Assert.Equal("not run after optimal reference sort_two_pointers timed out", result.Report.Outcome("below-all")?.Detail);
        var warning = result.Report.Issues.First(i => i.Code == Code.ReferenceTimeout);
        Assert.EndsWith("below-all weren't run after the timeout and were dropped too.", warning.Message);
        Assert.Equal(15, result.Report.Count(Kind.Verified));
    }

    /// an optimal reference that takes more than half the per-test limit is flagged as flaky under load
    [Fact]
    public async Task SlowReferenceWarning()
    {
        var slow = Timed("slow", 1_500, [9, -2, 14, 3, 6, -7]);
        var input = Draft(d => d.Dossier.SolutionLadder[1].ReferencePython = slow.Item1);
        var (result, _) = await Verify(input, [slow]);
        var warning = result.Report.Issues.First(i => i.Code == Code.ReferenceSlow);
        Assert.Equal("sort_two_pointers", warning.Subject);
        Assert.Contains("took 1.50 s on unsorted, more than half the 2 s per-test limit", warning.Message);
        var baseline = result.Report.References.First();
        Assert.True(baseline.Baseline && baseline.SlowestTestID == "unsorted" && baseline.SlowestMs == 1_500);
        // It depends on the machine's load, so it doesn't fail --strict.
        Assert.True(result.Report.StrictFailures.Count == 0, string.Join("\n", result.Report.StrictFailures));

        var fine = Timed("fine", 900, [9, -2, 14, 3, 6, -7]);
        var quick = Draft(d => d.Dossier.SolutionLadder[1].ReferencePython = fine.Item1);
        var (ok, _) = await Verify(quick, [fine]);
        Assert.False(ok.Report.Has(Code.ReferenceSlow));
        var (strictLimit, _) = await Verify(quick, [fine], policy: new DossierVerifier.PolicyType(perTestTimeLimit: TimeSpan.FromSeconds(1)));
        Assert.True(strictLimit.Report.Has(Code.ReferenceSlow, Severity.Warning));
    }

    /// a second optimal reference that runs out of time is an error, and the baseline's tests stay
    [Fact]
    public async Task SecondOptimalTimesOut()
    {
        var twin = TimingOut("twin", n => n.Count > 1_000);
        var input = Draft(d =>
        {
            d.Dossier.SolutionLadder.Add(Optimal("twin", "Twin", twin.Item1));
            d.LargeTests = [new LargeTestSpec("big-range", "", BigGenerator)];
        });
        var (result, _) = await Verify(input, [twin, GeneratorProgram(BigGenerator, BigArgs)], reportsSkippedTests: true);
        var error = result.Report.Errors.First();
        Assert.True(error.Code == Code.ReferenceTimeout && error.Subject == "twin");
        Assert.StartsWith("the optimal reference twin ran out of time on big-range (took longer than 2 s), which sort_two_pointers finished", error.Message);
        Assert.Equal(Kind.Generated, result.Report.Outcome("big-range")?.Kind);
    }

    /// a brute force that runs out of time says how much it cross-checked
    [Fact]
    public async Task BruteForceTimeout()
    {
        var slow = TimingOut("exponential brute", n => n.SequenceEqual([-10, -4, 0, 3, 9, 12]));
        var input = Draft(d => d.Dossier.SolutionLadder[0].ReferencePython = slow.Item1);
        var (result, _) = await Verify(input, [slow], reportsSkippedTests: true);
        var warning = result.Report.Issues.First(i => i.Code == Code.ReferenceTimeout);
        Assert.Equal("the reference brute_force (not optimal) ran out of time on mixed-2 (took longer than 2 s); "
            + "the 5 small tests after it weren't run, so it cross-checked 11 of 17. Put tests it finds expensive last, or keep them smaller.", warning.Message);
        Assert.True(result.Report.Passed);
        Assert.Empty(result.Report.StrictFailures);
    }

    // MARK: - Wrong approaches

    /// a counterexample that doesn't break its approach removes the approach
    [Fact]
    public async Task RefutedCounterexample()
    {
        var input = Draft(d => d.WrongApproachChecks[1].CounterexampleTestId = "two-equal");
        var (result, _) = await Verify(input);
        Assert.Equal([WrongKind.Confirmed, WrongKind.Refuted], result.Report.WrongApproaches.Select(w => w.Kind).ToList());
        Assert.Equal(["adjacent_after_sort"], result.Dossier.WrongApproaches.Select(w => w.Id).ToList());
        Assert.True(result.Report.Has(Code.CounterexampleRefuted, Severity.Warning));
        Assert.True(result.Report.Passed);

        var (kept, _) = await Verify(input, policy: new DossierVerifier.PolicyType(dropRefutedWrongApproaches: false));
        Assert.Equal(2, kept.Dossier.WrongApproaches.Count);
    }

    /// missing and broken checks are reported, not fatal
    [Fact]
    public async Task MissingChecks()
    {
        var input = Draft(d => d.WrongApproachChecks =
        [
            new WrongApproachCheck("adjacent_after_sort", "no-such-test", Fixtures.AdjacentPython),
            new WrongApproachCheck("ghost", "adjacent-trap", Fixtures.AdjacentPython),
        ]);
        var (result, _) = await Verify(input);
        Assert.Equal([WrongKind.Inconclusive, WrongKind.Unchecked], result.Report.WrongApproaches.Select(w => w.Kind).ToList());
        Assert.True(result.Report.Has(Code.InvalidCheck, Severity.Warning));
        Assert.True(result.Report.Has(Code.WrongApproachUnchecked, Severity.Warning));
        Assert.Equal(2, result.Dossier.WrongApproaches.Count);
    }

    /// a naive implementation that doesn't run is inconclusive
    [Fact]
    public async Task BrokenNaive()
    {
        var input = Draft(d => d.WrongApproachChecks[0].NaivePython = "def closest_pair_sum(:");
        var (result, _) = await Verify(input);
        Assert.Equal(WrongKind.Inconclusive, result.Report.WrongApproaches.First().Kind);
        Assert.Equal(2, result.Dossier.WrongApproaches.Count);
        Assert.Equal(["1 wrong approach inconclusive: adjacent_after_sort"], result.Report.StrictFailures);
    }

    // MARK: - Evidence and the bar for shipping

    /// a refuted wrong approach passes verification but not the bar for shipping
    [Fact]
    public async Task RefutedFailsStrict()
    {
        var input = Draft(d => d.WrongApproachChecks[1].CounterexampleTestId = "two-equal");
        var (result, _) = await Verify(input);
        Assert.True(result.Report.Passed);
        Assert.Equal(["1 wrong approach refuted: nearest_to_half"], result.Report.StrictFailures);
        Assert.Equal(
        [
            "wrong approaches: 1 of 2 confirmed",
            "  adjacent_after_sort: confirmed, returns 1 instead of 0 on adjacent-trap",
            "  nearest_to_half: refuted, returns 0, the right answer, on two-equal",
        ], result.Report.EvidenceLines.TakeLast(3).ToList());
    }

    /// a finished dossier's wrong approaches are unchecked by design: one line, no warnings, strict passes
    [Fact]
    public async Task FinishedDossier()
    {
        var runner = new FakeCodeRunner(Fixtures.ClosestPairPrograms());
        var report = (await new DossierVerifier(runner).Verify(Fixtures.ClosestPair)).Report;
        Assert.Equal(VerificationReport.InputType.Dossier, report.Input);
        Assert.True(report.Issues.Count == 0, string.Join("\n", report.Issues.Select(i => i.Description)));
        Assert.Equal([WrongKind.Unchecked, WrongKind.Unchecked], report.WrongApproaches.Select(w => w.Kind).ToList());
        Assert.Empty(report.StrictFailures);
        Assert.Equal("wrong approaches: 2 unchecked, as expected for a finished dossier: "
            + "the naive implementations that prove them live in its draft, so verify the draft", report.EvidenceLines.Last());
        Assert.Equal("17 tests kept (17 verified, 0 corrected, 0 generated); 2 wrong approaches not rechecked (no draft); 0 errors, 0 warnings", report.Summary);
    }

    /// a draft without naive implementations gets one warning, and fails the bar for shipping
    [Fact]
    public async Task DraftWithoutChecks()
    {
        var (result, _) = await Verify(Draft(d => d.WrongApproachChecks = []));
        var report = result.Report;
        Assert.Equal(VerificationReport.InputType.Draft, report.Input);
        Assert.Equal(["the draft has no wrongApproachChecks, so none of its 2 counterexamples is proven"], report.Warnings.Select(w => w.Message).ToList());
        Assert.Equal(["2 wrong approaches unchecked: adjacent_after_sort, nearest_to_half"], report.StrictFailures);
        Assert.Equal("  nearest_to_half: unchecked, no naive implementation", report.EvidenceLines.Last());
    }

    /// other warnings, corrected tests and errors fail the bar for shipping
    [Fact]
    public async Task StrictCountsTheRest()
    {
        var crashingBrute = ("def closest_pair_sum(nums, target):  # brute crashes", new Program.Function(args =>
        {
            var (nums, target) = Fixtures.Arguments(args);
            if (nums.Count == 0 || nums.Count == 2) throw new FakeCodeRunner.Failure.Crash("IndexError");
            return Fixtures.ClosestPairSum(nums, target);
        }));
        var input = Draft(d =>
        {
            d.Dossier.SolutionLadder[0].ReferencePython = crashingBrute.Item1;
            d.Dossier = d.Dossier.ReplacingTest("mixed-1", t => t.Expected = 99);
        });
        var (result, _) = await Verify(input, [crashingBrute]);
        Assert.True(result.Report.Passed);
        Assert.Equal(["1 test corrected: mixed-1", "1 warning (referenceCrashed)"], result.Report.StrictFailures);
    }

    /// the evidence lists every reference with what it agreed on and its slowest test
    [Fact]
    public async Task ReferenceEvidence()
    {
        var slow = Timed("timed optimal", 12, [9, -2, 14, 3, 6, -7]);
        var (result, _) = await Verify(Draft(d => d.Dossier.SolutionLadder[1].ReferencePython = slow.Item1), [slow]);
        Assert.Equal(
        [
            "references:",
            "  sort_two_pointers (optimal, sets the expected values): passed, agreed on 17/17, slowest 12 ms on unsorted",
            "  brute_force (not optimal): passed, agreed on 17/17, slowest 0 ms on adjacent-trap",
        ], result.Report.EvidenceLines.Take(3).ToList());
    }

    /// the report round-trips through JSON, as --report writes it
    [Fact]
    public async Task ReportJSON()
    {
        var (result, _) = await Verify(Draft(d => d.WrongApproachChecks[1].CounterexampleTestId = "two-equal"));
        var data = Encoding.UTF8.GetBytes(DossierJSON.Compact(result.Report));
        Same.As(result.Report, DossierJson.Read<VerificationReport>(data));
    }

    // MARK: - Tidying

    /// malformed tests are dropped before anything runs and duplicate ids are renamed
    [Fact]
    public async Task TidiesTests()
    {
        var input = Draft(d =>
        {
            d.Dossier.Tests.Add(new TestCase("bad-arity", [J("[1, 2]")], 0));
            d.Dossier.Tests.Add(new TestCase("example-1", [J("[1, 1]"), 2], 0));
        });
        var (result, runner) = await Verify(input);
        Assert.Equal(Kind.Dropped, result.Report.Outcome("bad-arity")?.Kind);
        Assert.All(runner.Calls, c => Assert.DoesNotContain(c.Tests, t => t.Id == "bad-arity"));
        Assert.Equal(Kind.Verified, result.Report.Outcome("example-1-2")?.Kind);
        Assert.True(result.Report.Has(Code.RenamedTest, Severity.Info));
        Assert.True(result.Report.Has(Code.MalformedTest, Severity.Warning));
        Assert.True(result.Report.Has(Code.DroppedTests, Severity.Warning));
    }

    /// a time plan written for another length is rescaled to 45 minutes
    [Fact]
    public async Task RescalesTimePlan()
    {
        var input = Draft(d => d.Dossier.TimePlan = TimePlan.Standard45.Scaled(60));
        var (result, _) = await Verify(input);
        Assert.True(Math.Abs(result.Dossier.TimePlan.Total - 45) < 1e-9);
        Assert.True(result.Report.Has(Code.TimePlan, Severity.Info));
        Assert.False(result.Report.Has(Code.TimePlan, Severity.Warning));
    }

    // MARK: - Design problems and progress

    /// design problems verify through the op-list format
    [Fact]
    public async Task DesignProblem()
    {
        var tally = new Program.Function(args =>
        {
            if (args[0].ArrayValue is not { } ops || args[1].ArrayValue is not { } opArgs) return JSONValue.NullValue;
            var counts = new Dictionary<JSONValue, long>();
            var results = new List<JSONValue>();
            foreach (var (op, arguments) in ops.Zip(opArgs))
            {
                switch (op.StringValue)
                {
                    case "add":
                        counts[arguments.ArrayValue![0]] = counts.GetValueOrDefault(arguments.ArrayValue![0]) + 1;
                        results.Add(JSONValue.NullValue);
                        break;
                    case "count":
                        results.Add(counts.GetValueOrDefault(arguments.ArrayValue![0]));
                        break;
                    default:
                        results.Add(JSONValue.NullValue);
                        break;
                }
            }
            return new JSONValue.Array(results);
        });
        var dossier = Fixtures.Tally.Copy();
        dossier.Tests[1].Expected = J("[null, 3]");
        var runner = new FakeCodeRunner([(Fixtures.TallyPython, tally)]);
        var result = await new DossierVerifier(runner).Verify(dossier);
        Assert.Equal(Kind.Verified, result.Report.Outcome("example-1")?.Kind);
        Assert.Equal(Kind.Fixed, result.Report.Outcome("example-2")?.Kind);
        Assert.Equal(J("[null, 0]"), result.Dossier.Tests[1].Expected);
        Assert.True(result.Report.Passed);
    }

    /// progress names each stage in order
    [Fact]
    public async Task ProgressStages()
    {
        var stages = new Recorder<VerificationStage>();
        var input = Draft(d => d.LargeTests = [new LargeTestSpec("big", "", BigGenerator)]);
        var runner = new FakeCodeRunner([GeneratorProgram(BigGenerator, BigArgs), .. Fixtures.ClosestPairPrograms()]);
        _ = await new DossierVerifier(runner).Verify(input, stages.Append);
        Assert.Equal(
        [
            new VerificationStage.CheckingStructure(),
            new VerificationStage.GeneratingLargeTests(Count: 1),
            new VerificationStage.RunningReference("sort_two_pointers", Optimal: true),
            new VerificationStage.RunningReference("brute_force", Optimal: false),
            new VerificationStage.CheckingWrongApproach("adjacent_after_sort"),
            new VerificationStage.CheckingWrongApproach("nearest_to_half"),
            new VerificationStage.Finished(),
        ], stages.Values);
    }
}
