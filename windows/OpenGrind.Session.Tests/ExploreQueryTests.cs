using System.Diagnostics;
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session.Tests;

/// Explore reads ids first and rows near the screen after: the two must agree with the one-shot read in every order.
public class ExploreQueryTests
{
    private static List<CatalogRepository.ExploreQuery> Queries()
    {
        var all = new List<CatalogRepository.ExploreQuery>();
        foreach (var sort in new[] { CatalogRepository.ExploreQuery.SortType.LastAsked, CatalogRepository.ExploreQuery.SortType.TimesAsked,
            CatalogRepository.ExploreQuery.SortType.Difficulty, CatalogRepository.ExploreQuery.SortType.Title, CatalogRepository.ExploreQuery.SortType.Relevance })
        {
            foreach (var reversed in new[] { false, true }) all.Add(new CatalogRepository.ExploreQuery { Sort = sort, Reversed = reversed });
        }
        all.Add(new CatalogRepository.ExploreQuery { Company = "amazon", Sort = CatalogRepository.ExploreQuery.SortType.TimesAsked });
        all.Add(new CatalogRepository.ExploreQuery { Search = "question 12", Sort = CatalogRepository.ExploreQuery.SortType.Relevance });
        all.Add(new CatalogRepository.ExploreQuery { Difficulties = [Difficulty.Hard], Status = new CatalogRepository.ExploreQuery.StatusType.NotSolved() });
        return all;
    }

    [Fact]
    public void IdsAndRowsReadBackWhatTheWholeListWouldShow()
    {
        var (repo, temp) = CatalogRepositoryTests.Repo();
        using var _ = temp;
        foreach (var query in Queries())
        {
            var whole = repo.Explore(query);
            var ids = repo.ExploreIDs(query);
            Assert.True(ids.SequenceEqual(whole.Select(r => r.Rid)), $"ids in the same order for {query.Sort}, reversed {query.Reversed}");
            if (ids.Count <= 250) continue;
            var block = ids.GetRange(200, 100);
            Assert.Equivalent(whole.GetRange(200, 100), repo.ExploreRows(block, query), strict: true);
        }
    }

    [Fact]
    public void ReversedTurnsTheFirstKeyAround()
    {
        var (repo, temp) = CatalogRepositoryTests.Repo();
        using var _ = temp;
        var byTitle = new CatalogRepository.ExploreQuery { Sort = CatalogRepository.ExploreQuery.SortType.Title };
        var forward = repo.Explore(byTitle).Select(r => r.Title).ToList();
        byTitle.Reversed = true;
        var back = repo.Explore(byTitle).Select(r => r.Title).ToList();
        Assert.Equal(forward[0], back[^1]);
        Assert.Equal(forward.OrderBy(t => t, StringComparer.OrdinalIgnoreCase), forward);
    }

    [Fact]
    public void TheBestMatchComesFirst()
    {
        var (repo, temp) = CatalogRepositoryTests.Repo();
        using var _ = temp;
        var query = new CatalogRepository.ExploreQuery { Search = "longest sub", Sort = CatalogRepository.ExploreQuery.SortType.Relevance };
        Assert.Equal("Longest Increasing Subsequence", repo.ExploreRows(repo.ExploreIDs(query), query).First().Title);
    }

    /// Most asked first counts the last six months only; rows asked as often then go by score, and rows level on both by name. The Mac's
    /// order to the row (`exploreSQL`): a list that read differently from the Mac's was a newer catalog's counts, not this order.
    [Fact]
    public void MostAskedBreaksTiesOnScoreThenName()
    {
        var (repo, temp) = CatalogRepositoryTests.Repo();
        using var _ = temp;
        using (var db = new SQLiteDatabase(temp.File("catalog.db")))
        {
            static string Row(int rid, string title, int sixMonths, int all, double score) => $"""
                INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
                  VALUES ({rid}, 'tie-{rid}', 'dsa', 'arrays', 'arrays/two-pointers', '{title}', '', '', 2, 'code', 'verified', 7);
                INSERT OR REPLACE INTO q_stats (rid, n_all, n_90d, n_6mo, n_12mo, score) VALUES ({rid}, {all}, 0, {sixMonths}, {sixMonths}, {score});

                """;
            db.ExecuteScript(
                Row(920001, "Trapping Tie", 90_047, 457, 17.36)
                    + Row(920002, "Rotting Tie", 90_047, 373, 22.62)
                    + Row(920003, "Path Sum Tie", 90_037, 9_999, 6.5)
                    + Row(920004, "Ancestor Tie", 90_038, 367, 13.26)
                    + Row(920005, "Beta Level", 90_037, 1, 6.18)
                    + Row(920006, "Alpha Level", 90_037, 1, 6.18));
        }
        var query = new CatalogRepository.ExploreQuery { Sort = CatalogRepository.ExploreQuery.SortType.TimesAsked };
        var titles = repo.ExploreRows(repo.ExploreIDs(query), query).Select(r => r.Title).Where(t => t.EndsWith(" Tie") || t.EndsWith(" Level")).ToList();
        Assert.Equal(["Rotting Tie", "Trapping Tie", "Ancestor Tie", "Path Sum Tie", "Alpha Level", "Beta Level"], titles);
    }

    /// Rows whose names and summaries try every way a search can go wrong, with how often each was asked.
    private static (CatalogRepository, TemporaryDirectory) SearchRepo()
    {
        var (repo, temp) = CatalogRepositoryTests.Repo();
        using var db = new SQLiteDatabase(temp.File("catalog.db"));
        static string Row(int rid, string title, string summary, int times, string known = "") => $"""
            INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
              VALUES ({rid}, 'search-{rid}', 'dsa', 'arrays', 'arrays/two-pointers', '{title}', '{summary}', '{known}', 1, 'code', 'verified', 7);
            INSERT OR REPLACE INTO q_stats (rid, n_all, n_90d, n_6mo, n_12mo, score) VALUES ({rid}, {times}, {times}, {times}, {times}, {times});

            """;
        db.ExecuteScript(
            Row(910001, "Two Sum", "Find a pair that adds to the target.", 500)
                + Row(910002, "Two-Sided Marketplace and Networks", "Matching buyers with sellers.", 4)
                + Row(910003, "Pair Hunt", "two", 9_000)
                + Row(910004, "Twofold Counting", "Count everything again.", 8_000)
                + Row(910005, "Add Numbers", "Adding up.", 2, known: "Two Number Addition")
                + "INSERT INTO question_fts(question_fts) VALUES ('rebuild');");
        return (repo, temp);
    }

    private static List<string> Titles(CatalogRepository repo, string text)
    {
        var query = new CatalogRepository.ExploreQuery { Search = text, Sort = CatalogRepository.ExploreQuery.SortType.Relevance };
        return [.. repo.ExploreRows(repo.ExploreIDs(query), query).Select(r => r.Title)];
    }

    [Fact]
    public void AWordInTheNameBeatsAWordInAShortSummary()
    {
        var (repo, temp) = SearchRepo();
        using var _ = temp;
        var found = Titles(repo, "two");
        Assert.Equal(["Two Sum", "Two-Sided Marketplace and Networks", "Add Numbers"], found.Take(3));
        Assert.Equal(3, found.IndexOf("Twofold Counting"));
        Assert.Equal(4, found.IndexOf("Pair Hunt"));
    }

    [Fact]
    public void TheExactNameComesFirstAndEveryWordCounts()
    {
        var (repo, temp) = SearchRepo();
        using var _ = temp;
        Assert.Equal("Two-Sided Marketplace and Networks", Titles(repo, "two-sided marketplace and networks")[0]);
        Assert.Equal("Two Sum", Titles(repo, "tw su")[0]);
        Assert.Equal("Two Sum", Titles(repo, "two sum")[0]);
    }

    [Fact]
    public void ASearchSortedByBestMatchStillAnswersWhichRoomsItHas()
    {
        var (repo, temp) = SearchRepo();
        using var _ = temp;
        var query = new CatalogRepository.ExploreQuery { Search = "two", Sort = CatalogRepository.ExploreQuery.SortType.Relevance };
        Assert.NotEmpty(repo.ExploreModes(query));
    }

    [Fact]
    public void RowsComeInTheOrderAskedAndUnknownIDsAreLeftOut()
    {
        var (repo, temp) = CatalogRepositoryTests.Repo();
        using var _ = temp;
        var query = new CatalogRepository.ExploreQuery();
        var rows = repo.ExploreRows([30L, 999_999_999L, 4L, 12L], query);
        Assert.Equal([30L, 4L, 12L], rows.Select(r => r.Rid));
        Assert.All(rows, r => Assert.InRange(r.Level, 1, 4));
        Assert.Empty(repo.ExploreRows([], query));
    }

    /// The catalog's `rid`s can pass 2^31, as the published ones do: a 32-bit read would find no row for them.
    [Fact]
    public void RidsPastTwoToTheThirtyFirstAreRead()
    {
        var (repo, temp) = CatalogRepositoryTests.Repo();
        using var _ = temp;
        using (var db = new SQLiteDatabase(temp.File("catalog.db")))
        {
            db.ExecuteScript("""
                INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
                  VALUES (5000000001, 'big-rid', 'dsa', 'arrays', 'arrays/two-pointers', 'A big rid', 's', '', 1, 'code', 'verified', 7);
                """);
        }
        var query = new CatalogRepository.ExploreQuery { Sort = CatalogRepository.ExploreQuery.SortType.Title, Search = "" };
        var ids = repo.ExploreIDs(query);
        Assert.Contains(5000000001L, ids);
        Assert.Equal("big-rid", repo.ExploreRows([5000000001L], query).Single().Id);
        Assert.Equal(["big-rid"], repo.QuestionIDs([5000000001L]));
        Assert.Equal(5000000001L, repo.Rid("big-rid"));
    }

    [Fact]
    public void AnEmptyRestrictionMatchesNothing()
    {
        var (repo, temp) = CatalogRepositoryTests.Repo();
        using var _ = temp;
        var query = new CatalogRepository.ExploreQuery { RestrictTo = [] };
        Assert.Empty(repo.ExploreIDs(query));
        Assert.Empty(repo.Explore(query));
    }

    /// The numbers: the whole list's ids, and 100 rows near the screen. Bounds are loose so a busy machine passes.
    [Fact]
    public void IdsAndAHundredRowsAreFast()
    {
        var (repo, temp) = CatalogRepositoryTests.Repo();
        using var _ = temp;
        var query = new CatalogRepository.ExploreQuery { Sort = CatalogRepository.ExploreQuery.SortType.TimesAsked };
        static double Median(int runs, Action body)
        {
            var times = new List<double>();
            for (var i = 0; i < runs; i++)
            {
                var watch = Stopwatch.StartNew();
                body();
                times.Add(watch.Elapsed.TotalMilliseconds);
            }
            times.Sort();
            return times[runs / 2];
        }
        var ids = new List<long>();
        var idsMS = Median(21, () => ids = repo.ExploreIDs(query));
        var block = ids.GetRange(1_000, 100);
        var rowsMS = Median(51, () => repo.ExploreRows(block, query));
        var search = new CatalogRepository.ExploreQuery { Search = "longest sub", Sort = CatalogRepository.ExploreQuery.SortType.Relevance };
        var searchMS = Median(51, () => repo.ExploreIDs(search));
        Console.WriteLine($"Explore timings: ids of {ids.Count} {idsMS} ms, 100 rows {rowsMS} ms, search {searchMS} ms");
        Budgets.WithinBudget(idsMS < 60, $"ids {idsMS} ms");
        Budgets.WithinBudget(rowsMS < 15, $"rows {rowsMS} ms");
        Budgets.WithinBudget(searchMS < 15, $"search {searchMS} ms");
    }

    [Fact]
    public void TheShareSearchReachesStoriesAndCards()
    {
        var (repo, temp) = CatalogRepositoryTests.Repo();
        using var _ = temp;
        using (var db = new SQLiteDatabase(temp.File("catalog.db")))
        {
            db.ExecuteScript("""
                INSERT INTO category VALUES ('behavioural', 'Behavioural', 'story', 4, 1);
                INSERT INTO track VALUES ('stories', 'behavioural', 'Stories', 1, 1);
                INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
                  VALUES (900002, 'beh-conflict', 'behavioural', 'stories', 'stories/conflict', 'A conflict with a teammate', 'A story', '', 2, 'story', 'verified', 1);
                INSERT INTO question_fts(question_fts) VALUES ('rebuild');
                """);
        }
        var query = new CatalogRepository.ExploreQuery { Search = "conflict teammate", Sort = CatalogRepository.ExploreQuery.SortType.Relevance };
        Assert.Empty(repo.Explore(query));
        query.EveryCategory = true;
        Assert.Equal(["beh-conflict"], repo.Explore(query).Select(r => r.Id));
    }

    /// Behavioural and Fundamentals rows say whether a story answers them and how well each card was known, with the topic's name, and
    /// filter on both; reading rows near the screen agrees with reading the whole list.
    [Fact]
    public void StoriesAndCardsCarryTheirStatus()
    {
        var (repo, temp) = CatalogRepositoryTests.Repo();
        using var _ = temp;
        using (var db = new SQLiteDatabase(temp.File("catalog.db")))
        {
            db.ExecuteScript("""
                INSERT INTO category VALUES ('behavioural', 'Behavioural', 'story', 4, 2);
                INSERT INTO category VALUES ('fundamentals', 'Fundamentals', 'card', 5, 2);
                INSERT INTO track VALUES ('past-work', 'behavioural', 'Stories from your work', 1, 2);
                INSERT INTO track VALUES ('os', 'fundamentals', 'Operating Systems', 1, 2);
                INSERT INTO topic VALUES ('past-work/conflict', 'past-work', 'Conflict with a colleague');
                INSERT INTO topic VALUES ('os/memory', 'os', 'Memory');
                INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes) VALUES
                  (900010, 'beh-one', 'behavioural', 'past-work', 'past-work/conflict', 'A disagreement', 's', '', 2, 'story', 'verified', 1),
                  (900011, 'beh-two', 'behavioural', 'past-work', 'past-work/conflict', 'Another disagreement', 's', '', 2, 'story', 'verified', 1),
                  (900020, 'card-one', 'fundamentals', 'os', 'os/memory', 'Paging', 's', '', 1, 'card', 'verified', 1),
                  (900021, 'card-two', 'fundamentals', 'os', 'os/memory', 'Segments', 's', '', 1, 'card', 'verified', 1);
                """);
        }
        using (var user = new SQLiteDatabase(temp.File("user.db")))
        {
            user.ExecuteScript("""
                INSERT INTO story VALUES ('s1', 'The review fight', 'a', 'b', 'c', '2026-11-01T10:00:00Z', '2026-11-01T10:00:00Z');
                INSERT INTO story_use VALUES ('s1', 'beh-one', '2026-11-01T10:00:00Z');
                INSERT INTO card_mark VALUES ('card-one', 'partly', 2, '2026-11-01T10:00:00Z');
                """);
        }

        List<string> Ids(string category, CatalogRepository.ExploreQuery.StatusType status) =>
            [.. repo.Explore(new CatalogRepository.ExploreQuery { Category = category, Status = status, Sort = CatalogRepository.ExploreQuery.SortType.Title }).Select(r => r.Id)];
        Assert.Equal(["beh-one"], Ids("behavioural", new CatalogRepository.ExploreQuery.StatusType.StoryWritten()));
        Assert.Equal(["beh-two"], Ids("behavioural", new CatalogRepository.ExploreQuery.StatusType.NoStory()));
        Assert.Equal(["card-one"], Ids("fundamentals", new CatalogRepository.ExploreQuery.StatusType.Marked(CardMark.Partly)));
        Assert.Empty(Ids("fundamentals", new CatalogRepository.ExploreQuery.StatusType.Marked(CardMark.Knew)));
        Assert.Equal(["card-two"], Ids("fundamentals", new CatalogRepository.ExploreQuery.StatusType.Unmarked()));

        var cards = new CatalogRepository.ExploreQuery { Category = "fundamentals", Sort = CatalogRepository.ExploreQuery.SortType.Title };
        var whole = repo.Explore(cards);
        Assert.Equal([CardMark.Partly, null], whole.Select(r => r.CardMark));
        Assert.All(whole, r => Assert.True(r.TopicName == "Memory" && !r.HasStory));
        Assert.Equivalent(whole, repo.ExploreRows(repo.ExploreIDs(cards), cards), strict: true);
        var stories = new CatalogRepository.ExploreQuery { Category = "behavioural", Sort = CatalogRepository.ExploreQuery.SortType.Title };
        Assert.Equal([true, false], repo.Explore(stories).Select(r => r.HasStory));

        Assert.Equal(["card-two", "beh-one"], repo.QuestionIDs([900021L, 123_456_789L, 900010L]));
        Assert.Empty(repo.QuestionIDs([]));
    }
}
