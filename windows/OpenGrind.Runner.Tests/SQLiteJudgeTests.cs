using System.Diagnostics;
using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

/// SQL judge: one query, tables compared.
public class SQLiteJudgeTests
{
    private const string Schema = "CREATE TABLE t (id INTEGER PRIMARY KEY, v TEXT, n REAL);";
    private const string Rows = "INSERT INTO t VALUES (1, 'b', 2.5), (2, 'a', NULL), (3, 'c', 4);";

    private static JSONValue Table(List<string> columns, List<List<JSONValue>> rows) => SQLiteJudge.Json(columns, rows);

    private static RunResult Run(
        string query, List<List<JSONValue>> expected, List<string>? columns = null, bool ordered = false, TimeSpan? timeout = null)
    {
        columns ??= ["v"];
        var task = new SQLTask(Schema, columns, ordered);
        var test = new TestCase("t1", [Rows], Table(columns, expected), visible: true);
        return new SQLiteJudge { PerTestTimeout = timeout ?? TimeSpan.FromSeconds(2) }.Run(query, task, [test]);
    }

    private static List<List<JSONValue>> Rows3 => [["b"], ["a"], ["c"]];

    [Fact]
    public void ARightQueryPasses()
    {
        var r = Run("SELECT v FROM t ORDER BY id;", Rows3);
        Assert.Equal(RunResult.StatusType.Passed, r.Status);
        Assert.Equal(CodeLanguage.Sql, r.Language);
        Assert.True(r.Cases.Count == 1 && r.Cases[0].Passed);
    }

    [Fact]
    public void RowsAreABagUnlessTheStatementFixesTheOrder()
    {
        List<List<JSONValue>> wanted = [["a"], ["b"], ["c"]];
        Assert.Equal(RunResult.StatusType.Passed, Run("SELECT v FROM t ORDER BY id DESC", wanted).Status);
        var strict = Run("SELECT v FROM t ORDER BY id DESC", wanted, ordered: true);
        Assert.Equal(RunResult.StatusType.Failed, strict.Status);
        Assert.True(strict.Cases[0].Error?.Contains("Row 1", StringComparison.Ordinal) == true);
    }

    [Fact]
    public void ColumnNamesMustMatchCaseAside()
    {
        Assert.Equal(RunResult.StatusType.Passed, Run("SELECT v AS V FROM t", Rows3).Status);
        var wrong = Run("SELECT v AS letter FROM t", Rows3);
        Assert.Equal(RunResult.StatusType.Failed, wrong.Status);
        Assert.True(wrong.Cases[0].Error?.Contains("letter", StringComparison.Ordinal) == true);
    }

    [Fact]
    public void NumbersAreEqualByValueAndNullIsOnlyNull()
    {
        Assert.Equal(RunResult.StatusType.Passed, Run("SELECT 2.0 AS n", [[2]], columns: ["n"]).Status);
        Assert.Equal(RunResult.StatusType.Passed, Run("SELECT 0.1 + 0.2 AS n", [[0.3]], columns: ["n"]).Status);
        Assert.Equal(RunResult.StatusType.Failed, Run("SELECT 0 AS n", [[JSONValue.NullValue]], columns: ["n"]).Status);
        Assert.Equal(RunResult.StatusType.Passed, Run("SELECT NULL AS n", [[JSONValue.NullValue]], columns: ["n"]).Status);
        Assert.Equal(RunResult.StatusType.Failed, Run("SELECT '2' AS n", [[2]], columns: ["n"]).Status);
    }

    [Fact]
    public void AWrongRowCountSaysSo()
    {
        var r = Run("SELECT v FROM t WHERE id < 3", Rows3);
        Assert.Equal(RunResult.StatusType.Failed, r.Status);
        Assert.Equal("Your query returned 2 rows; expected 3.", r.Cases[0].Error);
    }

    [Fact]
    public void ASyntaxErrorSaysWhere()
    {
        var r = Run("SELECT v\nFORM t", []);
        Assert.Equal(RunResult.StatusType.CompileError, r.Status);
        Assert.True(r.Message?.Contains("line 2", StringComparison.Ordinal) == true);
        Assert.True(r.Cases.Count > 0 && r.Cases.All(c => c.Status == CaseResult.OutcomeType.NotRun) && r.Rejected is null, "every test, none run");
    }

    [Fact]
    public void OnlyOneReadOnlyStatementRuns()
    {
        Assert.Equal(RunResult.StatusType.CompileError, Run("SELECT v FROM t; SELECT v FROM t", []).Status);
        Assert.Equal(RunResult.StatusType.Passed, Run("SELECT v FROM t;", Rows3).Status);
        foreach (var sneaky in new[]
        {
            "DELETE FROM t", "UPDATE t SET v = 'x'", "DROP TABLE t", "PRAGMA table_info(t)", "ATTACH ':memory:' AS x",
            "INSERT INTO t VALUES (9, 'z', 1)", "CREATE TABLE u (a)",
        })
        {
            var r = Run(sneaky, []);
            Assert.True(r.Status == RunResult.StatusType.CompileError, $"{sneaky} should be refused");
        }
        Assert.NotEqual(RunResult.StatusType.Passed, Run("SELECT load_extension('x')", []).Status);
        Assert.Equal(RunResult.StatusType.CompileError, Run("", []).Status);
        Assert.Equal(RunResult.StatusType.CompileError, Run("   -- nothing here", []).Status);
    }

    [Fact]
    public void AQueryThatNeverEndsIsStopped()
    {
        const string forever = "WITH RECURSIVE r(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM r) SELECT count(*) AS c FROM r";
        var r = Run(forever, [[1]], columns: ["c"], timeout: TimeSpan.FromMilliseconds(300));
        Assert.Equal(RunResult.StatusType.Timeout, r.Status);
    }

    /// One result per test: a timeout is that test's, the tests after it are not run, and the total
    /// is every test, not the ones reached.
    [Fact]
    public void ATimeoutGivesEveryTestAResult()
    {
        const string forever = "WITH RECURSIVE r(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM r) SELECT count(*) AS c FROM r";
        var task = new SQLTask(Schema, ["c"], ordered: false);
        var tests = Enumerable.Range(1, 4).Select(i => new TestCase($"t{i}", [Rows], Table(["c"], [[1]]))).ToList();
        var r = new SQLiteJudge { PerTestTimeout = TimeSpan.FromMilliseconds(200) }.Run(forever, task, tests);
        Assert.Equal(RunResult.StatusType.Timeout, r.Status);
        Assert.Equal(["t1", "t2", "t3", "t4"], r.Cases.Select(c => c.TestID).ToList());
        Assert.Equal(
            [CaseResult.OutcomeType.Timeout, CaseResult.OutcomeType.NotRun, CaseResult.OutcomeType.NotRun, CaseResult.OutcomeType.NotRun],
            r.Cases.Select(c => c.Status).ToList());
        Assert.Equal(4, new RunBrief(r, Fixtures.TwoSum).Total);
    }

    [Fact]
    public void ARejectedOrEmptyQueryRunsNoTest()
    {
        var tests = Enumerable.Range(1, 3).Select(i => new TestCase($"t{i}", [Rows], Table(["v"], []))).ToList();
        var task = new SQLTask(Schema, ["v"], ordered: false);
        foreach (var query in new[] { "SELECT v\nFORM t", "", "UPDATE t SET v = 'x'" })
        {
            var r = new SQLiteJudge().Run(query, task, tests);
            Assert.True(r.Status == RunResult.StatusType.CompileError, query);
            Assert.True(r.Cases.Count == 3 && r.Cases.All(c => c.Status == CaseResult.OutcomeType.NotRun), query);
        }
        Assert.True(new SQLiteJudge().Run("  ", task, tests).Rejected == RunResult.Rejection.Empty, "nothing to run, in any language's words");
    }

    [Fact]
    public async Task ASQLQuestionAskedInAnotherLanguageRunsNoTest()
    {
        var dossier = Fixtures.TwoSum with { Sql = new SQLTask(Schema, ["v"], ordered: false) };
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(), toolchains: []);
        var r = await runner.Run("x = 1", CodeLanguage.Python, dossier, Fixtures.TwoSumTests);
        Assert.True(r.Status == RunResult.StatusType.Unavailable && r.Cases.Count == Fixtures.TwoSumTests.Count
            && r.Cases.All(c => c.Status == CaseResult.OutcomeType.NotRun));
        var missing = await runner.Run("x = 1", CodeLanguage.Python, Fixtures.TwoSum, Fixtures.TwoSumTests);
        Assert.True(missing.Status == RunResult.StatusType.Unavailable && missing.Cases.Count == Fixtures.TwoSumTests.Count && missing.TestedCases.Count == 0);
    }

    /// An interview's quiet check is cancelled when the candidate runs their own code.
    [Fact]
    public async Task CancellingASQLRunStopsIt()
    {
        const string forever = "WITH RECURSIVE r(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM r) SELECT count(*) AS c FROM r";
        var dossier = Fixtures.TwoSum with { Sql = new SQLTask(Schema, ["c"], ordered: false) };
        var tests = Enumerable.Range(1, 3).Select(i => new TestCase($"t{i}", [Rows], Table(["c"], [[1]]), visible: true)).ToList();
        var runner = new LocalCodeRunner(
            LocalCodeRunner.ConfigurationType.ForTests(perTestTimeout: TimeSpan.FromSeconds(600), totalTimeout: TimeSpan.FromSeconds(1200)), toolchains: []);
        var started = Stopwatch.GetTimestamp();
        using var cancel = new CancellationTokenSource();
        var task = Task.Run(() => runner.Run(forever, CodeLanguage.Sql, dossier, tests, cancel.Token));
        await Task.Delay(200);  // waits: lets the query start before the cancel; a cancel before it starts ends the same way
        cancel.Cancel();
        var result = await task;
        Assert.True(Stopwatch.GetElapsedTime(started) < TimeSpan.FromSeconds(60), "stopped by the cancel, not by its 600 s limit");
        Assert.True(result.Status == RunResult.StatusType.InternalError && result.Message == "cancelled");
    }

    [Fact]
    public void AHugeResultIsCut()
    {
        const string many = "WITH RECURSIVE r(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM r WHERE i < 50000) SELECT i FROM r";
        var r = Run(many, [], columns: ["i"]);
        Assert.Equal(RunResult.StatusType.RuntimeError, r.Status);
        Assert.True(r.Cases[0].Error?.Contains("10000", StringComparison.Ordinal) == true);
    }

    [Fact]
    public void ABrokenDatasetIsNotTheCandidatesMistake()
    {
        var task = new SQLTask(Schema, ["v"], ordered: false);
        var test = new TestCase("bad", ["INSERT INTO nowhere VALUES (1)"], Table(["v"], []));
        var r = new SQLiteJudge().Run("SELECT v FROM t", task, [test]);
        Assert.Equal(RunResult.StatusType.InternalError, r.Status);
    }

    [Fact]
    public void TheStarterNamesTheColumns()
    {
        var ordered = StarterCode.Sql(new SQLTask("", ["a", "b"], ordered: true));
        Assert.True(ordered.Contains("a, b", StringComparison.Ordinal) && ordered.Contains("in the order the statement gives", StringComparison.Ordinal)
            && ordered.EndsWith("SELECT ", StringComparison.Ordinal));
        Assert.Contains("in any row order", StarterCode.Sql(new SQLTask("", ["a"], ordered: false)));
    }
}
