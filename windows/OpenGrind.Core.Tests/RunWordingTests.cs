namespace OpenGrind.Core.Tests;

/// What a run that never reached the tests is called comes from why it stopped and the language, in one table, and every place
/// that says it goes by that table.
public class RunWordingTests
{
    static RunResult Stopped(CodeLanguage language, RunResult.Rejection? rejected = null) =>
        new RunResult(RunResult.StatusType.CompileError, language, [], message: "line 3: bad", wallTimeMs: 4, rejected: rejected)
            .Covering(Fixtures.Dossier.Tests);

    [Fact]
    public void Table()
    {
        Assert.True(CodeLanguage.Java.Kind == CodeLanguageKind.Compiled && CodeLanguage.Cpp.Kind == CodeLanguageKind.Compiled);
        Assert.True(CodeLanguage.Python.Kind == CodeLanguageKind.Script && CodeLanguage.JavaScript.Kind == CodeLanguageKind.Script
                    && CodeLanguage.Sql.Kind == CodeLanguageKind.Query);
        Assert.Equal("it did not compile", new RunWording(CodeLanguage.Java).NotStarted);
        Assert.Equal("it did not start: an error before any test ran", new RunWording(CodeLanguage.Python).NotStarted);
        Assert.Equal("it was rejected before it ran", new RunWording(CodeLanguage.Sql).NotStarted);
        Assert.True(new RunWording(CodeLanguage.Sql).Noun == "query error" && new RunWording(CodeLanguage.Sql).MessageLabel == "SQLite");
        foreach (var language in Enum.GetValues<CodeLanguage>())
        {
            Assert.Equal("project not accepted", new RunWording(language, RunResult.Rejection.Project).Noun);
            Assert.Equal("it had nothing to run", new RunWording(language, RunResult.Rejection.Empty).NotStarted);
        }
        // No two kinds share a phrase.
        RunWording[] all =
        [
            new(CodeLanguage.Java), new(CodeLanguage.Python), new(CodeLanguage.Sql),
            new(CodeLanguage.Java, RunResult.Rejection.Project), new(CodeLanguage.Sql, RunResult.Rejection.Empty),
        ];
        Assert.True(all.Select(w => w.Verb).Distinct().Count() == all.Length && all.Select(w => w.Headline).Distinct().Count() == all.Length);
    }

    [Fact]
    public void AppTestReadsAsItsMessage()
    {
        var failed = new CaseResult("books-the-next-slot", passed: false, visible: true, args: [], expected: JSONValue.NullValue, actual: null,
            error: "AssertionError: Status expected:<201> but was:<409>", outcome: CaseResult.OutcomeType.Wrong);
        var run = new RunResult(RunResult.StatusType.Failed, CodeLanguage.Java, [failed], wallTimeMs: 4);
        Assert.Equal("AssertionError: Status expected:<201> but was:<409>", failed.OnlyMessage);
        Assert.Equal("0/1 tests passed; failing: books-the-next-slot (AssertionError: Status expected:<201> but was:<409>)", run.Summary);
        // A crash on a test that expects null keeps its expected value.
        var crashed = new CaseResult("empty-list", passed: false, visible: true, args: [new JSONValue.Array([])], expected: JSONValue.NullValue, actual: null,
            error: "NameError: x", outcome: CaseResult.OutcomeType.Error);
        Assert.Null(crashed.OnlyMessage);
        Assert.Equal("0/1 tests passed; failing: empty-list (expected null got NameError: x)",
            new RunResult(RunResult.StatusType.Failed, CodeLanguage.Python, [crashed], wallTimeMs: 4).Summary);
    }

    [Theory]
    [InlineData(CodeLanguage.Java)]
    [InlineData(CodeLanguage.Python)]
    [InlineData(CodeLanguage.Sql)]
    public void EveryReader(CodeLanguage language)
    {
        var run = Stopped(language);
        var words = new RunWording(run);
        Assert.Equal($"{words.Headline}: line 3: bad", run.Summary);
        Assert.Equal(words.Noun, InterviewEngine.ShortSummary(run));
        Assert.Equal(words.Verb, TalkerTurnState.Outcome(run));
        var facts = new PhaseFacts(phase: Phase.Testing, elapsed: 600, total: 2700, phaseStartedAt: 500, plan: TimePlan.Standard45,
            timeLimits: new TimeLimitSettings());
        facts.LastRun = run;
        Assert.Equal($"their last run {words.Verb}", PhaseGuards.RunState(facts));

        var brief = new RunBrief(run, Fixtures.Dossier, Fixtures.Dossier.Tests);
        Assert.Equal(words.NotStarted, brief.Tally(language));
        var check = new QuietCheck(at: 60, language: language, stage: null, brief: brief);
        var lines = new QuietCheckNote(check, ofCurrentCode: true, examples: []).Lines();
        Assert.EndsWith($"{words.NotStarted}.", lines[0], StringComparison.Ordinal);
        Assert.Contains($"  {words.MessageLabel}: line 3: bad", lines);
        Assert.Equal(words.NotStarted, FactSheet.Describe(check, switched: false));
    }

    /// A SQL run that never ran reads as a query's, never as a compiler's.
    [Fact]
    public void SqlReadsAsAQuery()
    {
        var run = Stopped(CodeLanguage.Sql);
        var brief = new RunBrief(run, Fixtures.Dossier);
        var note = new QuietCheckNote(new QuietCheck(at: 1, language: CodeLanguage.Sql, stage: null, brief: brief), ofCurrentCode: true, examples: []);
        var text = string.Join("\n", note.Lines()) + run.Summary + InterviewEngine.ShortSummary(run);
        Assert.True(text.Contains("query", StringComparison.Ordinal) && !text.ToLowerInvariant().Contains("compil", StringComparison.Ordinal));
    }

    [Fact]
    public void RejectionsAreTheirOwn()
    {
        Assert.StartsWith("Project not accepted:", Stopped(CodeLanguage.Java, RunResult.Rejection.Project).Summary);
        Assert.Equal("it had nothing to run", new RunBrief(Stopped(CodeLanguage.Sql, RunResult.Rejection.Empty), Fixtures.Dossier).Tally(CodeLanguage.Sql));
    }
}
