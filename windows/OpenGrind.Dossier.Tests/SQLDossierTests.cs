using System.Text.Json;
using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Dossier.Tests;

internal static class SQLDist
{
    internal static string Directory =>
        Environment.GetEnvironmentVariable("OPENGRIND_SQL_DIST") is { } path ? path : Path.Combine(BuiltCatalog.Root, "dist");

    internal static List<string> Ids
    {
        get
        {
            var folder = Path.Combine(Directory, "q");
            if (!System.IO.Directory.Exists(folder)) return [];
            return System.IO.Directory.GetFiles(folder).Select(Path.GetFileName)
                .Where(n => n!.StartsWith("sql-", StringComparison.Ordinal) && n.EndsWith(".json", StringComparison.Ordinal))
                .Select(n => n![..^5]).Order(StringComparer.Ordinal).ToList();
        }
    }

    internal static void Need() => TestInputs.Require(Ids.Count > 0, "the SQL questions built into dist/", "jobs/build/build.py");
}

/// A SQL question from the catalog, to a dossier, to a verdict. The built questions are the ones the
/// verifier checked (`jobs/build/build.py <dir> --only=sql`; the directory in `OPENGRIND_SQL_DIST`, else `dist/`).
public class SQLDossierTests
{
    public static TheoryData<string> Ids => new(SQLDist.Ids is { Count: > 0 } ids ? ids : ["none"]);

    [Theory, MemberData(nameof(Ids))]
    public async Task AQuestionBecomesADossierTheRunnerJudges(string id)
    {
        SQLDist.Need();
        var library = new ProblemLibrary([SQLDist.Directory]);
        var question = library.CatalogQuestion(id);
        Assert.True(question.IsPlayable);
        var dossier = library.Load(id);
        var task = Assert.IsType<SQLTask>(dossier.Sql);
        Assert.Equal((question.Tests?.Examples.Count ?? 0) + (question.Tests?.Hidden.Count ?? 0), dossier.Tests.Count);
        Assert.Equal(question.Tests?.Examples.Count, dossier.Tests.Count(t => t.Visible));
        Assert.True(task.Columns.Count > 0 && task.Schema.Contains("CREATE TABLE", StringComparison.Ordinal));

        // The statement shows the tables before it says what to return, and the examples show them as tables.
        var statement = dossier.Statement;
        var tables = statement.IndexOf("## Tables", StringComparison.Ordinal);
        var output = statement.IndexOf("## Output", StringComparison.Ordinal);
        Assert.True(tables >= 0 && output >= 0 && tables < output);
        var example = dossier.Examples.First();
        Assert.True(example.Input.Contains("-+-", StringComparison.Ordinal) && example.Output.Contains(task.Columns[0], StringComparison.Ordinal));

        // The reference solution passes every dataset, in the language SQL.
        var reference = question.Solutions!.Approaches.First(a => a.Optimal).Code["sql"];
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests());
        var result = await runner.Run(reference, CodeLanguage.Sql, dossier, dossier.Tests);
        Assert.True(result.Status == RunResult.StatusType.Passed, $"{id}: {result.Summary} {result.Message}");
        // And a Python answer to a SQL question is refused, as is SQL for a DSA question.
        var python = await runner.Run("x = 1", CodeLanguage.Python, dossier, dossier.Tests);
        Assert.Equal(RunResult.StatusType.Unavailable, python.Status);
        Assert.Equal("", LocalCodeRunner.StarterCode(dossier, CodeLanguage.Python));
        Assert.EndsWith("SELECT ", LocalCodeRunner.StarterCode(dossier, CodeLanguage.Sql));
    }

    [Fact]
    public void TheListingJoinsDSAAndSQLAndNamesTheTopics()
    {
        SQLDist.Need();
        var library = new ProblemLibrary([SQLDist.Directory]);
        var index = Assert.IsType<CatalogIndex>(library.CatalogIndex());
        var sql = index.Questions.Where(q => q.Domain == "sql").ToList();
        Assert.Equal(SQLDist.Ids.Count, sql.Count);
        Assert.All(sql, q => Assert.StartsWith("sql-", q.Id));
        Assert.Contains(library.List().Problems, p => p.Id == SQLDist.Ids[0]);
        var topics = DossierJson.Read<CatalogTopics>(File.ReadAllBytes(Path.Combine(SQLDist.Directory, "topics.json")));
        Assert.Equal("Ranking and ties", topics.NameOf("window-functions/ranking"));
        Assert.Equal("Joins", topics.GroupName("joins/outer"));
    }

    [Fact]
    public void TablesLineUp()
    {
        var text = CatalogQuestion.TableText(["id", "name", "score"], [[1, "Ada", 2.5], [10, "Bo", JSONValue.NullValue]]);
        Assert.Equal("id | name | score\n---+------+------\n 1 | Ada  |   2.5\n10 | Bo   |  NULL", text);
        Assert.EndsWith("(no rows)", CatalogQuestion.TableText(["a"], []));
    }
}

/// The statement's tables come from the build (`schema_tables`, `example_tables`), so they have to reach the dossier whole.
public class SQLStatementDataTests
{
    [Theory, MemberData(nameof(SQLDossierTests.Ids), MemberType = typeof(SQLDossierTests))]
    public void TheSchemaAndExamplesArriveAsTables(string id)
    {
        SQLDist.Need();
        var library = new ProblemLibrary([SQLDist.Directory]);
        var dossier = library.Load(id);
        var task = Assert.IsType<SQLTask>(dossier.Sql);
        var tables = Assert.IsType<List<SQLSchemaTable>>(task.Tables);
        Assert.NotEmpty(tables);
        foreach (var table in tables)
        {
            Assert.True(table.Columns.Count > 0 && task.Schema.Contains(table.Name, StringComparison.Ordinal));
            foreach (var column in table.Columns) Assert.True(task.Schema.Contains(column.Name, StringComparison.Ordinal) && column.Type.Length > 0);
        }
        // The block the page replaces is in the statement, or the page would show the definitions and no tables.
        Assert.Contains(SQLTask.TablesBlock(task.Schema), dossier.Statement);
        var example = dossier.Examples.First();
        var shown = Assert.IsType<List<SQLRows>>(example.InputTables);
        Assert.True(shown.Select(r => r.Name).OfType<string>().ToHashSet().SetEquals(tables.Select(t => t.Name)));
        Assert.Equal(task.Columns, example.OutputTable?.Columns);
        foreach (var row in shown.SelectMany(r => r.Rows).Concat(example.OutputTable?.Rows ?? [])) Assert.NotEmpty(row);
    }

    [Fact]
    public void ValuesReadAsTheyShould()
    {
        Assert.True(SQLRows.Text(JSONValue.NullValue) == "NULL" && SQLRows.Text(2.0) == "2.0" && SQLRows.Text(2.5) == "2.5" && SQLRows.Text(2) == "2");
        var rows = new SQLRows(["a", "b", "c"], [[1, "x", JSONValue.NullValue], [JSONValue.NullValue, "y", JSONValue.NullValue]]);
        Assert.True(rows.IsNumeric(0) && !rows.IsNumeric(1) && rows.IsNumeric(2));
        Assert.False(new SQLRows(["a"], []).IsNumeric(0));
    }
}
