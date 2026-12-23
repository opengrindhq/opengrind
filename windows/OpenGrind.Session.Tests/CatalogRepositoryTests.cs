using System.Text;
using System.Text.Json.Nodes;
using OpenGrind.Data;
using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

public class CatalogRepositoryTests
{
    public static (CatalogRepository Repo, TemporaryDirectory Temp) Repo()
    {
        var temp = new TemporaryDirectory("opengrind-repo");
        var repo = ReadModelBudgetTests.Build(1, temp.Url);
        using var db = new SQLiteDatabase(Path.Combine(temp.Url, "catalog.db"));
        db.ExecuteScript("""
            INSERT INTO category VALUES ('build', 'Build', 'design', 2, 1);
            INSERT INTO track VALUES ('lld', 'build', 'Low-level design', 1, 1);
            INSERT INTO topic VALUES ('lld/parking-lot', 'lld', 'Parking lot');
            INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
              VALUES (900001, 'design-a-parking-lot', 'build', 'lld', 'lld/parking-lot', 'Design a Parking Lot', 'A discussion', '', 3, 'design', 'verified', 7);
            INSERT INTO question_former VALUES ('old-two-sum', 'q-1');
            INSERT INTO question_fts(question_fts) VALUES ('rebuild');
            """);
        return (repo, temp);
    }

    private static void Script(TemporaryDirectory temp, string script)
    {
        using var db = new SQLiteDatabase(Path.Combine(temp.Url, "catalog.db"));
        db.ExecuteScript(script);
    }

    [Fact]
    public void ABuildQuestionAnsweredByDesignIsADiscussionWithNoCodeJudge()
    {
        var (repo, temp) = Repo();
        using var _ = temp;
        var lld = repo.Entry("design-a-parking-lot");
        Assert.NotNull(lld);
        Assert.Equal("system-design", lld.Domain);
        Assert.False(lld.HasCodeJudge);
        Assert.True(lld.Category == "build" && lld.Answer == "design");
        var code = repo.Entry("q-5");
        Assert.NotNull(code);
        Assert.True(code.HasCodeJudge && code.Domain == "dsa");
        var designOnly = new CatalogRepository.ExploreQuery { Domain = "system-design" };
        Assert.Equal(["design-a-parking-lot"], repo.Explore(designOnly).Select(r => r.Id));
        var codeOnly = new CatalogRepository.ExploreQuery { Domain = "dsa" };
        Assert.DoesNotContain(repo.Explore(codeOnly), r => r.Id == "design-a-parking-lot");
    }

    [Fact]
    public void OnlyCodeSQLAndCodebaseQuestionsShowTheirSummaryAsAnOverview()
    {
        static CatalogEntry Entry(string domain, string summary = "Find the two positions that add up to the target.") =>
            new("q", "Q", Difficulty.Easy, [], summary: summary, domain: domain);
        foreach (var domain in new[] { "dsa", "sql", "codebase" })
            Assert.Equal("Find the two positions that add up to the target.", Entry(domain).Overview);
        foreach (var domain in new[] { "behavioural", "fundamentals", "system-design", "build" })
            Assert.Null(Entry(domain).Overview);
        Assert.Null(Entry("dsa", summary: "").Overview);
    }

    [Fact]
    public void TheRoomsOfAListAreTheOnesSomePlayableQuestionOnItHas()
    {
        var (repo, temp) = Repo();
        using var _ = temp;
        var build = new CatalogRepository.ExploreQuery { Category = "build" };
        Assert.Equal(SessionKind.AllCases.ToHashSet(), repo.ExploreModes(build));
        using (var db = new SQLiteDatabase(temp.File("catalog.db")))
        {
            // Core questions, which is what all of Build is today, have Practice only; a reported one has no room at all.
            db.ExecuteScript("""
                UPDATE question SET modes = 1 WHERE id = 'design-a-parking-lot';
                INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
                  VALUES (900002, 'design-a-reported-one', 'build', 'lld', 'lld/parking-lot', 'Design a Reported One', '', '', 3, 'design', 'reported', 7);
                """);
        }
        Assert.Equal([SessionKind.Practice], repo.ExploreModes(build));
        var nothing = build.Copy();
        nothing.Search = "zzzzqq";
        Assert.Empty(repo.ExploreModes(nothing));
    }

    [Fact]
    public void ACompanysQuestionsAreCountedAtTheLevelAskedFor()
    {
        var (repo, temp) = Repo();
        using var _ = temp;
        var script = "INSERT INTO company (cid, id, name) VALUES (990002, 'level-test', 'Level Test');\n";
        for (var n = 1; n <= 30; n++)
        {
            script += $"INSERT INTO qc (cid, rid, n_all, score) VALUES (990002, (SELECT rid FROM question WHERE id = 'q-{n}'), 1, {n});\n";
            if (n <= 27) script += $"INSERT INTO qc_level (cid, family, band, rid, n, score) VALUES (990002, 'swe', 'mid', (SELECT rid FROM question WHERE id = 'q-{n}'), 1, {n});\n";
        }
        Script(temp, script);
        var category = repo.Entry("q-1")?.Category ?? throw new InvalidOperationException("no entry");
        // A level with reports has its own count, which a level without them doesn't borrow.
        Assert.Equal(27, repo.CompanyQuestionCounts("level-test", "swe", "mid")[category]);
        Assert.Equal(30, repo.CompanyQuestionCounts("level-test", "swe", "staff")[category]);
        Assert.Equal(30, repo.CompanyQuestionCounts("level-test")[category]);
        var first = repo.CompanyQuestions("level-test", category, "swe", "mid");
        Assert.True(first.AtLevel && first.Rows.Count == 25, "25 until Show all, which the count says is more");
        Assert.Equal(27, repo.CompanyQuestions("level-test", category, "swe", "mid", limit: null).Rows.Count);
    }

    [Fact]
    public void ACompanysPostsAreReadOnTheirOwn()
    {
        var (repo, temp) = Repo();
        using var _ = temp;
        var script = """
            INSERT INTO company (cid, id, name) VALUES (990003, 'quiet-test', 'Quiet Test');
            INSERT INTO company (cid, id, name) VALUES (990004, 'busy-test', 'Busy Test');
            INSERT INTO post (post_id, cid, role, on_date, posted_at) VALUES (800, 990003, 'Engineer', '2024-01-10', '2024-01-12T10:00:00Z');

            """;
        for (var n = 0; n < 5; n++) script += $"INSERT INTO post (post_id, cid, role, on_date, posted_at) VALUES ({810 + n}, 990004, 'Engineer', '2026-10-0{n + 1}', '2026-10-1{n}T10:00:00Z');\n";
        Script(temp, script);
        // The quiet company's only post is older than the newest posts of all companies.
        Assert.All(repo.Posts(limit: 3), post => Assert.Equal("busy-test", post.Company));
        Assert.Equal([800], repo.Posts("quiet-test", 100).Select(p => p.Id));
        Assert.Equal(1, repo.PostCount("quiet-test"));
        Assert.Equal([814, 813], repo.Posts("busy-test", 2).Select(p => p.Id)); // newest first, up to the limit
        Assert.Equal(5, repo.PostCount("busy-test")); // the count isn't the limit
        Assert.True(repo.LevelBandNames().Count == 0 || repo.LevelBandNames().ContainsKey("mid"));
    }

    [Fact]
    public void APostIsReadOnItsOwnAndASightingKnowsWhetherItsPostIsKept()
    {
        var (repo, temp) = Repo();
        using var _ = temp;
        Script(temp, """
            INSERT INTO company (cid, id, name) VALUES (990001, 'acme-test', 'Acme Test');
            INSERT INTO post (post_id, cid, role, on_date, posted_at) VALUES (701, 990001, 'Engineer', '2026-09-14', '2026-09-20T10:00:00Z');
            INSERT INTO post (post_id, cid, role, on_date, posted_at) VALUES (702, 990001, 'Engineer', '2026-10-02', '2026-10-05T10:00:00Z');
            INSERT INTO post_round (post_id, pos, stage, kind) VALUES (701, 0, 'onsite', 'coding');
            INSERT INTO post_round (post_id, pos, stage, kind) VALUES (702, 0, 'loop', 'sql');
            INSERT INTO sighting (rid, cid, on_date, post_id) VALUES ((SELECT rid FROM question WHERE id = 'q-1'), 990001, '2026-09-14', 701);
            INSERT INTO sighting (rid, cid, on_date, post_id) VALUES ((SELECT rid FROM question WHERE id = 'q-1'), 990001, '2026-08-01', 650);
            """);
        // The posts themselves are read by the feed, not ported yet.
        var sightings = repo.Sightings("q-1").Where(s => s.Company == "acme-test").ToList();
        Assert.True(sightings.FirstOrDefault(s => s.PostID == 701)?.PostKept == true);
        Assert.True(sightings.FirstOrDefault(s => s.PostID == 650)?.PostKept == false, "a post the catalog no longer keeps can't be opened");
    }

    [Fact]
    public void ACompanysMonthsAreCountedFromItsSightings()
    {
        var (repo, temp) = Repo();
        using var _ = temp;
        Script(temp, """
            INSERT INTO company (cid, id, name) VALUES (990002, 'monthly-test', 'Monthly Test');
            INSERT INTO company (cid, id, name) VALUES (990003, 'no-split-test', 'No Split Test');
            INSERT INTO qc (cid, rid, n_all, n_6mo, n_12mo, last_on) VALUES (990002, (SELECT rid FROM question WHERE id = 'q-1'), 3, 3, 3, '2026-10');
            INSERT INTO qc (cid, rid, n_all, n_6mo, n_12mo, last_on) VALUES (990003, (SELECT rid FROM question WHERE id = 'q-1'), 2, 2, 2, '2026-10');
            INSERT INTO sighting (rid, cid, on_date) VALUES ((SELECT rid FROM question WHERE id = 'q-1'), 990002, '2026-09');
            INSERT INTO sighting (rid, cid, on_date) VALUES ((SELECT rid FROM question WHERE id = 'q-1'), 990002, '2026-10');
            INSERT INTO sighting (rid, cid, on_date) VALUES ((SELECT rid FROM question WHERE id = 'q-1'), 990002, '2026-10');
            """);
        var companies = Assert.IsType<CatalogRepository.QuestionFacts>(repo.Facts("q-1")).Companies;
        Assert.Equivalent(new Dictionary<string, int> { ["2026-09"] = 1, ["2026-10"] = 2 }, companies.First(c => c.Id == "monthly-test").Months, strict: true);
        Assert.Empty(companies.First(c => c.Id == "no-split-test").Months);  // a company with no sightings has no split
    }

    [Fact]
    public void AStoryAndACardKnowTheirCompaniesAndACompanyListsThemByName()
    {
        var (repo, temp) = Repo();
        using var _ = temp;
        Script(temp, """
            INSERT INTO category VALUES ('behavioural', 'Behavioural', 'story', 5, 2);
            INSERT INTO category VALUES ('fundamentals', 'Fundamentals', 'card', 6, 1);
            INSERT INTO track VALUES ('past-work', 'behavioural', 'Past work', 1, 2);
            INSERT INTO track VALUES ('networks', 'fundamentals', 'Networks', 1, 1);
            INSERT INTO topic VALUES ('past-work/conflict', 'past-work', 'Conflict');
            INSERT INTO topic VALUES ('networks/tcp', 'networks', 'TCP');
            INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
              VALUES (900011, 'a-story', 'behavioural', 'past-work', 'past-work/conflict', 'A story', '', '', 2, 'story', 'verified', 1);
            INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
              VALUES (900012, 'a-card', 'fundamentals', 'networks', 'networks/tcp', 'A card', '', '', 2, 'card', 'verified', 1);
            INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
              VALUES (900013, 'a-quiet-story', 'behavioural', 'past-work', 'past-work/conflict', 'A quiet story', '', '', 2, 'story', 'verified', 1);
            INSERT INTO company (cid, id, name) VALUES (990010, 'asks-test', 'Asks Test');
            INSERT INTO qc (cid, rid, n_all, n_6mo, n_12mo, last_on) VALUES (990010, 900011, 2, 2, 2, '2026-10');
            INSERT INTO qc (cid, rid, n_all, tag) VALUES (990010, 900012, 0, 1);
            """);
        var story = Assert.IsType<CatalogRepository.QuestionFacts>(repo.Facts("a-story")).Companies;
        Assert.True(story.Select(c => c.Id).SequenceEqual(["asks-test"]) && story[0].Total == 2 && story[0].LastOn == "2026-10");
        var card = Assert.IsType<CatalogRepository.QuestionFacts>(repo.Facts("a-card")).Companies;
        Assert.True(card.Select(c => c.Id).SequenceEqual(["asks-test"]) && card[0].Total == 0 && card[0].Tagged);
        Assert.Empty(Assert.IsType<CatalogRepository.QuestionFacts>(repo.Facts("a-quiet-story")).Companies);  // no company has it

        var sections = WorkKindWords.Sections(repo.Categories(), repo.CompanyQuestionCounts("asks-test"));
        Assert.Equal(["Behavioural", "CS basics"], sections.Select(s => s.Name));
        Assert.Equal([1, 1], sections.Select(s => s.Count));
    }

    [Fact]
    public void AFormerIDAnswersWithTheQuestionThatStayed()
    {
        var (repo, temp) = Repo();
        using var _ = temp;
        Assert.Equal("q-1", repo.CanonicalID("old-two-sum"));
        Assert.Equal("q-2", repo.CanonicalID("q-2"));
        Assert.Equivalent(new Dictionary<string, string> { ["old-two-sum"] = "q-1" }, repo.FormerIDs(), strict: true);
    }

    [Fact]
    public void AQuestionRemovedFromTheCatalogIsNotFoundAndItsProgressStays()
    {
        var (repo, temp) = Repo();
        using var _ = temp;
        Assert.Null(repo.Entry("gone-question"));
        Assert.Null(repo.Page("gone-question"));
        Assert.Null(repo.Facts("gone-question"));
        // A joined query still returns every question when user.db has nothing for it.
        Assert.Equal(4_552, repo.Explore(new CatalogRepository.ExploreQuery()).Count);
    }

    [Fact]
    public void AMissingUserDBLeavesTheRowsWithoutStatus()
    {
        using var temp = new TemporaryDirectory("opengrind-repo");
        var built = ReadModelBudgetTests.Build(1, temp.Url);
        var alone = new CatalogRepository(built.File, temp.File("no-such-user.db"));
        Assert.False(alone.HasUser);
        var solved = new CatalogRepository.ExploreQuery { Status = new CatalogRepository.ExploreQuery.StatusType.NotStarted() };
        Assert.Equal(4_551, alone.Explore(solved).Count); // everything is unsolved when user.db can't be joined
        Assert.All(alone.Explore(new CatalogRepository.ExploreQuery()), row => Assert.Equal(QuestionStatus.None, row.Status));
    }

    [Fact]
    public void APageJoinsItsHiddenTestsAndReadsWithoutThem()
    {
        var page = Encoding.UTF8.GetBytes("""{"id":"x","tests":{"examples":[{"args":[1],"expected":1}]}}""");
        var with = CatalogRepository.Joined(page, Encoding.UTF8.GetBytes("""[{"args":[2],"expected":2}]"""));
        var without = CatalogRepository.Joined(page, null);
        Assert.Single(JsonNode.Parse(with)!["tests"]!["hidden"]!.AsArray());
        Assert.Empty(JsonNode.Parse(without)!["tests"]!["hidden"]!.AsArray());
    }
}
