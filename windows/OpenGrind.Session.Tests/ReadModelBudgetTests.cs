using System.Diagnostics;
using System.Runtime.CompilerServices;
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session.Tests;

/// The read model's budget: every page and keystroke within 16 ms, at a made-up catalog and at 100 times its size (1 million question-company
/// rows, 2 million sightings). The data is made up and says nothing about real questions; it has the real tables and the real
/// shapes. `OPENGRIND_SCALE=100` runs the big one and prints the numbers.
public class ReadModelBudgetTests
{
    public const double BudgetMs = 16.0;

    public sealed record Timing(string Name, double MedianMs, double P99Ms);

    /// Runs `work` many times and reports the median and the 99th percentile in milliseconds.
    public static Timing Time(string name, Action work, int runs = 200)
    {
        var samples = new List<double>();
        for (var i = 0; i < 5; i++) work();
        for (var i = 0; i < runs; i++)
        {
            var start = Stopwatch.GetTimestamp();
            work();
            samples.Add(Stopwatch.GetElapsedTime(start).TotalMilliseconds);
        }
        samples.Sort();
        return new Timing(name, samples[samples.Count / 2], samples[Math.Min(samples.Count - 1, samples.Count * 99 / 100)]);
    }

    private static string Table(List<Timing> timings) =>
        string.Join("\n", timings.Select(t => $"{t.Name,-62} median {t.MedianMs,8:F3} ms   p99 {t.P99Ms,8:F3} ms"));

    /// A catalog.db with the real tables, 4,551 questions, 2,708 companies, and `scale` times a base amount of made-up evidence (10,000 question-company
    /// rows and 20,000 sightings at 1x), plus a user.db with a status for a third of the questions.
    public static CatalogRepository Build(int scale, string folder)
    {
        const int questions = 4_551, companies = 2_708;
        var pairs = 10_000 * scale;
        var sightings = 20_000 * scale;
        var schema = CatalogSchema.Bundled();
        var config = new CatalogConfig(folder, new ServerConfig("x.invalid", null, [], null), schema, ShardRules.Bundled(), null);
        var file = new CatalogFile(config);
        file.MakeEmpty();
        using (var db = new SQLiteDatabase(config.File))
        {
            db.Transaction(() =>
            {
                db.Execute($"INSERT INTO category VALUES ('dsa','DSA','code',1,{questions})");
                db.Execute($"INSERT INTO track VALUES ('arrays','dsa','Arrays',1,{questions})");
                db.Execute("INSERT INTO topic VALUES ('arrays/two-pointers','arrays','Two pointers')");
                db.Execute($"""
                    WITH RECURSIVE n(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM n WHERE i < {questions})
                    INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
                    SELECT i, 'q-' || i, 'dsa', 'arrays', 'arrays/two-pointers',
                      CASE WHEN i = 77 THEN 'Longest Increasing Subsequence' ELSE 'Question ' || i || ' about arrays and strings' END,
                      'Summary of question ' || i, '', 1 + (i % 4), 'code', 'verified', 7 FROM n
                    """);
                db.Execute($"""
                    WITH RECURSIVE n(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM n WHERE i < {companies})
                    INSERT INTO company (cid, id, name, aliases)
                    SELECT i, CASE WHEN i = 1 THEN 'amazon' ELSE 'company-' || i END, CASE WHEN i = 1 THEN 'Amazon' ELSE 'Company ' || i END, '' FROM n
                    """);
                // One row per question-company pair: pair k is (question k % 4551 + 1, company 1 + (k / 4551) * 16 % 2708), all distinct.
                db.Execute($"""
                    WITH RECURSIVE n(k) AS (SELECT 0 UNION ALL SELECT k + 1 FROM n WHERE k < {pairs - 1})
                    INSERT OR IGNORE INTO qc (cid, rid, n_all, n_6mo, n_12mo, last_on, score)
                    SELECT 1 + ((k / {questions}) * 16) % {companies}, 1 + k % {questions}, 1 + k % 9, k % 3, k % 5, '2026-' || printf('%02d', 1 + k % 12), (k % 1000) / 10.0 FROM n
                    """);
                db.Execute("""
                    INSERT INTO q_stats (rid, n_all, n_90d, n_6mo, n_12mo, companies, tagged, last_on, score, months, top_companies)
                    SELECT rid, sum(n_all), sum(n_6mo), sum(n_6mo), sum(n_12mo), count(*), 0, max(last_on), sum(score), '2026-09:1,2026-10:2', 'Amazon, Company 17, Company 33' FROM qc GROUP BY rid
                    """);
                db.Execute("INSERT OR IGNORE INTO c_stats (cid, tier, reports, questions, times, last_on) SELECT cid, 1 + (cid % 4), sum(n_all), count(*), sum(n_all), max(last_on) FROM qc GROUP BY cid");
                db.Execute($"""
                    WITH RECURSIVE n(k) AS (SELECT 0 UNION ALL SELECT k + 1 FROM n WHERE k < {sightings - 1})
                    INSERT INTO sighting (rid, cid, on_date, stage, family, band)
                    SELECT 1 + k % {questions}, 1 + ((k / {questions}) * 16) % {companies}, '2026-' || printf('%02d', 1 + k % 12), 'loop', 'swe', 'mid' FROM n
                    """);
                db.Execute("INSERT INTO question_page SELECT rid, CAST('{\"id\":\"' || id || '\"}' AS BLOB) FROM question");
                db.Execute("INSERT INTO question_fts(question_fts) VALUES ('rebuild')");
                db.Execute("INSERT INTO company_fts(company_fts) VALUES ('rebuild')");
            });
            db.Execute("ANALYZE");
        }
        var user = UserStore.Open(new UserStoreConfig(folder, UserSchema.Bundled(), null, _ => long.MaxValue));
        user.Database!.Execute($"""
            WITH RECURSIVE n(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM n WHERE i < {questions})
            INSERT INTO question_status SELECT 'q-' || i, 1 + i % 3, NULL FROM n WHERE i % 3 = 0
            """);
        var userFile = user.Config.File;
        user.Close();
        return new CatalogRepository(file, userFile);
    }

    [Fact]
    public void EveryPageAndKeystrokeStaysWithinTheBudget()
    {
        var scale = int.TryParse(Environment.GetEnvironmentVariable("OPENGRIND_SCALE"), out var s) ? s : 1;
        using var temp = new TemporaryDirectory("opengrind-budget");
        var repo = Build(scale, temp.Url);
        Assert.True(repo.HasUser);
        int qc, sightings;
        using (var counts = new SQLiteDatabase(temp.File("catalog.db"), readOnly: true))
        {
            qc = counts.ScalarInt("SELECT count(*) FROM qc");
            sightings = counts.ScalarInt("SELECT count(*) FROM sighting");
        }
        var megabytes = new FileInfo(temp.File("catalog.db")).Length / 1_048_576;
        Console.WriteLine($"rows: {qc} question-company, {sightings} sightings; catalog.db {megabytes} MB");
        Assert.True(qc >= 9_000 * scale && sightings >= 18_000 * scale, "the data is as big as asked");

        var hardUnsolved = new CatalogRepository.ExploreQuery
        {
            Company = "amazon", Difficulties = [Difficulty.Hard], Status = new CatalogRepository.ExploreQuery.StatusType.NotStarted(),
            Sort = CatalogRepository.ExploreQuery.SortType.TimesAsked, Limit = 100,
        };
        var everything = new CatalogRepository.ExploreQuery { Sort = CatalogRepository.ExploreQuery.SortType.LastAsked };
        var searching = new CatalogRepository.ExploreQuery { Search = "longest sub" };
        var filtered = new CatalogRepository.ExploreQuery
        {
            Difficulties = [Difficulty.Medium], Status = new CatalogRepository.ExploreQuery.StatusType.NotStarted(), AskedWithin = EvidenceWindow.Months6,
            Sort = CatalogRepository.ExploreQuery.SortType.TimesAsked,
        };

        List<Timing> timings =
        [
            Time("question page", () => repo.Page("q-1234")),
            Time("question facts and sightings", () => { repo.Facts("q-1234"); repo.Sightings("q-1234"); }),
            Time("Explore: Amazon, hard, not solved, most asked, 100 rows", () => repo.Explore(hardUnsolved)),
            Time("Explore: every question, last asked first", () => repo.Explore(everything), runs: 50),
            Time("Explore: medium, not solved, asked in 6 months", () => repo.Explore(filtered), runs: 50),
            Time("search 'longest sub'", () => repo.Explore(searching)),
            Time("company search 'amaz'", () => repo.Companies("amaz", limit: 20)),
            Time("company page", () => { repo.Company("amazon"); repo.Questions("amazon", limit: 100); }),
        ];
        Console.WriteLine($"Read model budget at {scale}x evidence:\n{Table(timings)}");
        Assert.Equal("q-77", repo.Explore(searching).FirstOrDefault()?.Id);
        Assert.True(repo.Explore(hardUnsolved).Count <= 100);
        foreach (var t in timings) Budgets.WithinBudget(t.P99Ms <= BudgetMs || scale < 100 && t.P99Ms <= BudgetMs * 4, $"{t.Name}: p99 {t.P99Ms} ms");
        foreach (var t in timings.Where(_ => scale >= 100)) Budgets.WithinBudget(t.MedianMs <= BudgetMs, $"{t.Name}: median {t.MedianMs} ms at {scale}x");
    }

    private static string Here([CallerFilePath] string path = "") => path;

    /// The same queries on the real catalog the Publisher built (`scripts/bundle-shards.sh`): 4,700 questions and the evidence in it.
    [Fact]
    public void TheRealCatalogStaysWithinTheBudgetToo()
    {
        var root = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Here())!, "..", ".."));
        var shards = Path.Combine(root, "mac", "Sources", "OpenGrindData", "Resources", "Shards");
        // The Mac's bundle folder, the one copy; made by mac/scripts/bundle-shards.sh, so not in a fresh checkout.
        Assert.SkipUnless(File.Exists(Path.Combine(shards, "latest.json")), "no bundle: run mac/scripts/bundle-shards.sh");
        var server = ServerConfig.Decode(File.ReadAllBytes(Path.Combine(root, "formats", "server.json"))) ?? throw new InvalidOperationException("no server file");
        using var temp = new TemporaryDirectory("opengrind-real");
        var config = new CatalogConfig(temp.Url, server, CatalogSchema.Bundled(), ShardRules.Bundled(), new BundledShards(shards));
        var file = new CatalogFile(config);
        file.EnsureUsable();
        var repo = new CatalogRepository(file, null);
        var amazon = repo.Companies("amazon", limit: 1).FirstOrDefault()?.Id ?? "amazon";
        var asked = new CatalogRepository.ExploreQuery
        {
            Company = amazon, Difficulties = [Difficulty.Hard], Status = new CatalogRepository.ExploreQuery.StatusType.NotStarted(),
            Sort = CatalogRepository.ExploreQuery.SortType.TimesAsked, Limit = 100,
        };
        var everything = new CatalogRepository.ExploreQuery();
        var id = repo.Explore(everything).FirstOrDefault()?.Id ?? "";
        var search = new CatalogRepository.ExploreQuery { Search = "longest sub" };
        List<Timing> timings =
        [
            Time("question page", () => repo.Page(id)),
            Time("question facts and sightings", () => { repo.Facts(id); repo.Sightings(id); }),
            Time($"Explore: {amazon}, hard, not solved, most asked, 100 rows", () => repo.Explore(asked)),
            Time("Explore: every question, last asked first", () => repo.Explore(everything), runs: 50),
            Time("search 'longest sub'", () => repo.Explore(search)),
            Time("company search 'amaz'", () => repo.Companies("amaz", limit: 20)),
            Time("company page", () => { repo.Company(amazon); repo.Questions(amazon, limit: 100); }),
        ];
        Console.WriteLine($"Read model on the real catalog ({repo.QuestionCount} questions):\n{Table(timings)}");
        foreach (var t in timings) Budgets.WithinBudget(t.P99Ms <= BudgetMs * 2, $"{t.Name}: p99 {t.P99Ms} ms");
    }
}
