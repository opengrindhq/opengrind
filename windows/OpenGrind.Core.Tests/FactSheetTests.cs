namespace OpenGrind.Core.Tests;

/// The report's fact sheet: bugs worked out from quiet checks and their own runs.
public class FactSheetTests
{
    /// A run where the named tests pass and the rest of `tests` fail; "e*" tests are visible examples.
    static RunResult Run(HashSet<string> passing, List<string>? tests = null, CodeLanguage language = CodeLanguage.Python,
                         RunResult.StatusType? status = null, string? error = null, string? message = null)
    {
        tests ??= ["e1", "h1", "h2"];
        var cases = tests.Select((id, i) =>
            new CaseResult(testID: id, passed: passing.Contains(id), visible: id.StartsWith('e'), args: [(JSONValue)(long)(i + 1)],
                           expected: true, actual: error is null ? new JSONValue.Bool(passing.Contains(id)) : null,
                           error: passing.Contains(id) ? null : error)).ToList();
        return new RunResult(status ?? (passing.Count == tests.Count ? RunResult.StatusType.Passed : RunResult.StatusType.Failed), language, cases,
                             wallTimeMs: 30, message: message);
    }

    static QuietCheck Quiet(double at, RunResult result, bool? final = null) =>
        new(at, final: final, language: result.Language, stage: null, brief: new RunBrief(result, Fixtures.Dossier));

    static ReportInput Input(List<(double At, RunResult Result)>? runs = null, List<QuietCheck>? quiet = null, List<LanguageSwitch>? switches = null,
                             string finalCode = "x") =>
        new(
            config: new InterviewConfig(Fixtures.Dossier, language: CodeLanguage.Python), transcript: [],
            codeTimeline: [new CodeSnapshot(at: 0, code: finalCode)],
            testRuns: (runs ?? []).Select(r => new TestRunRecord(r.At, finalCode, r.Result)).ToList(), evidence: [], finalNotebook: null,
            phaseTimeline: [], hintLevelGiven: 0, endReason: EndReason.UserEnded, elapsed: 600, languageSwitches: switches, quietChecks: quiet);

    static FactSheet.Bug BugOf(FactSheet sheet, params string[] tests) => sheet.Bugs.First(b => b.Tests.SequenceEqual(tests));

    [Fact]
    public void ABugAppearsAndGoes()
    {
        // Their run includes h1, which passes; a later quiet check has it failing; a still later one passing.
        var sheet = new FactSheet(Input(runs: [(100, Run(["e1", "h1"]))], quiet:
        [
            Quiet(200, Run(["e1"])), Quiet(300, Run(["e1", "h1"])),
        ]));
        var bug = BugOf(sheet, "h1");
        Assert.True(bug.AppearedAt == 200 && bug.WentAt == 300 && bug.Regression);
        Assert.Equal("h1", bug.Smallest?.TestID);
        Assert.Equal(0, bug.TheirRuns);
        var text = string.Join("\n", sheet.Lines());
        Assert.Contains("h1 (hidden): appeared at 3:20 (it had passed before), went at 5:00.", text);
        Assert.Contains("happened while they were writing, not a bug they found and fixed", text);
    }

    [Fact]
    public void TestsFailingTogetherAreOneBug()
    {
        var sheet = new FactSheet(Input(runs: [(100, Run(["e1", "h1", "h2"]))], quiet:
        [
            Quiet(200, Run(["e1"])), Quiet(300, Run(["e1", "h1", "h2"])),
        ]));
        Assert.Single(sheet.Bugs);
        Assert.Equal(["h1", "h2"], sheet.Bugs[0].Tests);
    }

    [Fact]
    public void TheirOwnRunThatShowedItIsNamed()
    {
        // h2 fails in a run of theirs that shows h1 (the first hidden failure): h2 was only a count.
        var sheet = new FactSheet(Input(runs: [(100, Run(["e1"])), (400, Run(["e1", "h1", "h2"]))], quiet: []));
        var h1 = sheet.Bugs.First(b => b.Tests.Contains("h1"));
        Assert.True(h1.ShownToThemAt == 100 && h1.WentAt == 400 && !h1.Regression);
        Assert.True(h1.Tests.SequenceEqual(["h1", "h2"]), "they appeared and went together");
        var lines = string.Join("\n", new FactSheet(Input(runs:
        [
            (100, Run(["e1", "h1"])), (200, Run(["e1", "h1"], tests: ["e1", "h1"])), (300, Run(["e1", "h1", "h2"])),
        ], quiet: [])).Lines());
        Assert.Contains("showed them this failure with its input", lines);
    }

    [Fact]
    public void AHiddenFailureThatWasNotFirstWasNotShown()
    {
        // At 100, h1 and h2 fail; the room showed h1 in full, h2 only as a tick.
        var sheet = new FactSheet(Input(runs: [(100, Run(["e1"])), (200, Run(["e1", "h2"])), (300, Run(["e1", "h1", "h2"]))], quiet: []));
        var h2 = BugOf(sheet, "h2");
        Assert.True(h2.ShownToThemAt is null && h2.CountedForThemAt == 100 && h2.WentAt == 200);
        var h1 = BugOf(sheet, "h1");
        Assert.True(h1.ShownToThemAt == 100 && h1.WentAt == 300);
        Assert.Contains("showed it only as a failing count (first at 1:40), never with its input", string.Join("\n", sheet.Lines()));
    }

    [Fact]
    public void AHiddenFailurePastTheSmallestTenIsStillHidden()
    {
        var tests = Enumerable.Range(1, 10).Select(i => $"e{i}").Concat(["h1", "h2", "h3"]).ToList();
        var sheet = new FactSheet(Input(runs: [(100, Run([], tests: tests))], quiet: []));
        var bug = sheet.Bugs.First();
        Assert.Equivalent(new HashSet<string> { "h1", "h2", "h3" }, bug.Hidden, strict: true);
        Assert.Contains("e9, h1 (hidden), h2 (hidden), h3 (hidden)", string.Join("\n", sheet.Lines()));
    }

    /// Two tests in one bug with inputs of the same size: the earlier test is named, every time.
    [Fact]
    public void TheSmallestInputOfATieIsFixed()
    {
        var input = Input(runs: [(100, Run(["e1", "h1", "h2"]))], quiet: [Quiet(200, Run(["e1"]))]);
        var first = new FactSheet(input).Lines();
        for (var i = 0; i < 40; i++)
        {
            var sheet = new FactSheet(input);
            Assert.Equal("h1", sheet.Bugs.First().Smallest?.TestID);
            Assert.Equal(first, sheet.Lines());
        }
    }

    [Fact]
    public void CompileErrorsCarryNoBugInformation()
    {
        var broken = new RunResult(RunResult.StatusType.CompileError, CodeLanguage.Python, [], wallTimeMs: 5, message: "SyntaxError");
        var sheet = new FactSheet(Input(runs: [(100, Run(["e1", "h1", "h2"]))], quiet:
        [
            Quiet(200, broken), Quiet(300, Run(["e1", "h1", "h2"])),
        ]));
        Assert.Empty(sheet.Bugs);
        Assert.True(sheet.Lines().Contains("- 3:20: it did not start: an error before any test ran"), "a script is not compiled");
    }

    [Fact]
    public void ALoadErrorCarriesNoBugInformation()
    {
        var load = Run([], status: RunResult.StatusType.RuntimeError, error: "NameError: x", message: "NameError: x");
        var sheet = new FactSheet(Input(runs: [(100, Run(["e1", "h1", "h2"]))], quiet:
        [
            Quiet(200, load), Quiet(300, Run(["e1", "h1", "h2"])),
        ]));
        Assert.Empty(sheet.Bugs);
    }

    /// The first checks of half-written code fail everything; that is not a bug that appeared and went.
    [Fact]
    public void UnfinishedCodeIsNotABug()
    {
        var sheet = new FactSheet(Input(quiet:
        [
            Quiet(100, Run([])), Quiet(200, Run(["e1"])), Quiet(300, Run(["e1", "h1", "h2"])),
        ]));
        Assert.Empty(sheet.Bugs);
        Assert.Contains(sheet.Lines(), l => l.StartsWith("When each test first passed: e1 3:20, h1 5:00, h2 5:00", StringComparison.Ordinal));
    }

    /// A Build stage just opened: its tests fail until the new methods exist. Not armed, so not a bug.
    [Fact]
    public void ANewStagesMissingMethodsAreNotABug()
    {
        List<string> stage1 = ["e1", "h1"], both = ["e1", "h1", "s2"];
        var sheet = new FactSheet(Input(runs: [(100, Run(stage1.ToHashSet(), tests: stage1))], quiet:
        [
            Quiet(200, Run(stage1.ToHashSet(), tests: both)), Quiet(300, Run(both.ToHashSet(), tests: both)),
        ]));
        Assert.Empty(sheet.Bugs);
    }

    [Fact]
    public void ARegressionIsMarked()
    {
        var sheet = new FactSheet(Input(quiet:
        [
            Quiet(100, Run(["e1", "h1", "h2"])), Quiet(200, Run(["e1", "h2"])),
        ]));
        var bug = sheet.Bugs.First();
        Assert.True(bug.Regression && bug.WentAt is null);
        Assert.Contains("still failing at the end", string.Join("\n", sheet.Lines()));
    }

    [Fact]
    public void ALanguageSwitchIsNotAFix()
    {
        var sheet = new FactSheet(Input(runs: [(100, Run(["e1"]))], quiet:
        [
            Quiet(300, Run(["e1", "h1", "h2"], language: CodeLanguage.Java)),
        ], switches: [new LanguageSwitch(at: 200, from: CodeLanguage.Python, to: CodeLanguage.Java)]));
        var bug = sheet.Bugs.First();
        Assert.True(bug.Language == CodeLanguage.Python && bug.WentAt is null && bug.LeftAtSwitch == 200);
        Assert.Contains("still failing when they switched language at 3:20; not fixed, left behind.", string.Join("\n", sheet.Lines()));
    }

    [Fact]
    public void UnchangedChecksCollapse()
    {
        var sheet = new FactSheet(Input(quiet:
        [
            Quiet(100, Run(["e1"])), Quiet(200, Run(["e1"])), Quiet(300, Run(["e1"])),
            Quiet(400, Run(["e1", "h1"])),
        ]));
        Assert.True(sheet.Checks.Count == 2 && sheet.Checks[0].Count == 3);
        Assert.Contains("- 1:40–5:00: 1 of 3 passed (failing h1, h2), the same each time (3 checks)", sheet.Lines());
    }

    [Fact]
    public void TheFinalRunIsTheFinalCheck()
    {
        var theirs = Run(["e1", "h1"]);
        var sheet = new FactSheet(Input(runs: [(500, theirs)], quiet:
        [
            Quiet(200, Run(["e1"])),
            new QuietCheck(at: 600, final: true, fromTheirRun: true, language: CodeLanguage.Python, stage: null, brief: new RunBrief(theirs, Fixtures.Dossier)),
        ]));
        Assert.True(sheet.FinalRun?.At == 600 && sheet.FinalAlsoTheirRunAt == 500);
        Assert.True(sheet.Checks.Count == 1, "the final check is not listed among the others");
        var text = string.Join("\n", sheet.Lines());
        Assert.Contains("Final run, on the code as it stood at the end (10:00): 2 of 3 passed (failing h2).", text);
        Assert.Contains("Their own last run, at 8:20, ran this same code.", text);
        Assert.Contains(new FactSheet(Input(quiet: [])).Lines(), l => l.StartsWith("Final run: none was recorded", StringComparison.Ordinal));
        Assert.Contains(new FactSheet(Input(quiet: [])).Lines(), l => l.StartsWith("- None: their code never stayed unchanged", StringComparison.Ordinal));
    }

    /// Older inputs, Learn, design, and interviews with checks off render exactly as before.
    [Fact]
    public void AnOldInputRendersNoSection()
    {
        var old = Input(runs: [(100, Run(["e1"]))], quiet: null);
        Assert.Empty(new FactSheet(old).Lines());
        var text = ReportGenerator.RenderSession(old);
        Assert.DoesNotContain("Facts worked out by code", text);
        var withChecks = old with { QuietChecks = [] };
        var longer = ReportGenerator.RenderSession(withChecks);
        var section = string.Join("\n", new FactSheet(withChecks).Lines());
        Assert.Contains("## Test runs\n- 1:40: 1/3 tests passed", longer);
        var after = longer.IndexOf(section, StringComparison.Ordinal) + section.Length;
        Assert.StartsWith("\n\n## Observations", longer[after..]);  // right after the test runs
        Assert.True(longer.Replace("\n" + section, "") == text, "and nothing else changes");
    }
}
