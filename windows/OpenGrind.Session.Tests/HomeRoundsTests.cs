namespace OpenGrind.Session.Tests;

/// What Home and Lists make of `shared/home.json`. The Mac app's `HomeRoundsTests` holds the same cases.
public class HomeRoundsTests
{
    private static readonly HomeFile Home = HomeFile.Shared;
    private static readonly List<string> Everything = [.. Home.Choices.Select(c => c.Id)];

    private static Preparing Preparing(List<string> choices, string years = "3-5") => new() { Choices = choices, Years = years };
    private static List<HomeFile.Round> Rounds(params string[] choices) => Home.TabsFor(Preparing([.. choices]));
    private static List<string> Tabs(List<string> choices, string years = "3-5") => [.. Home.TabsFor(Preparing(choices, years)).Select(r => r.Id)];
    private static List<string> L(params string[] items) => [.. items];

    [Fact]
    public void EveryIdTheFileNamesIsOneItHas()
    {
        var rounds = Home.Rounds.Select(r => r.Id).ToHashSet();
        var groups = Home.Groups.Concat(Home.Folded).ToList();
        Assert.Subset(rounds, new HashSet<string>([.. Home.Everyone, .. Home.AlsoHere, .. Home.Plan.SelectMany(s => s.Tabs), .. groups.SelectMany(g => g.Rounds), .. Home.Years.SelectMany(y => y.Without ?? [])]));
        Assert.Subset(Everything.ToHashSet(), new HashSet<string>([.. Home.Undecided, .. Home.Plan.SelectMany(s => s.Choices)]));
        Assert.Subset(groups.SelectMany(g => g.Rounds).ToHashSet(), rounds);
        Assert.Subset(groups.SelectMany(g => g.Lists).ToHashSet(), Home.Rounds.SelectMany(r => r.Lists).ToHashSet());
        foreach (var round in Home.Rounds)
        {
            Assert.Equal(round.Shows == HomeFile.ShowsType.Picks, round.Picks?.Count == 10);
            Assert.Contains(Home.Names, n => n.Category == round.Category);
        }
    }

    [Fact]
    public void EachChoiceBringsItsRoundsAfterCodingOnceAndSystemDesignWaitsForThreeYears()
    {
        Assert.Equal(L("coding", "system-design", "low-level-design"), Tabs(["swe"]));
        Assert.Equal(L("coding", "low-level-design"), Tabs(["swe"], "0-2"));
        Assert.Equal(L("coding", "frontend-design", "system-design"), Tabs(["frontend"]));
        Assert.Equal(L("coding", "mobile-design"), Tabs(["mobile"], "0-2"));
        Assert.Equal(L("coding", "frontend-design", "mobile-design", "system-design"), Tabs(["mobile", "frontend"]));
        Assert.Equal(L("coding", "system-design", "low-level-design", "frontend-design"), Tabs(["frontend", "swe"]));
        Assert.Equal(L("coding", "sql", "data-design"), Tabs(["data"]));
        Assert.Equal(L("coding", "ml-design", "ml-theory"), Tabs(["ml"]));
        Assert.Equal(L("coding", "genai-design", "ai-infrastructure"), Tabs(["genai"]));
        Assert.Equal(L("coding", "system-design", "low-level-design", "frontend-design", "mobile-design", "sql", "data-design", "ml-design", "ml-theory", "genai-design",
            "ai-infrastructure"), Tabs(Everything));
        Assert.Equal(L("coding", "system-design", "low-level-design"), Tabs([], "")); // just looking around
        Assert.Equal(L("coding", "system-design", "low-level-design"), Tabs(["embedded"])); // a choice the file no longer has is none
    }

    [Fact]
    public void TheLineSaysWhoHomeIsFor()
    {
        Assert.Equal("Software engineering, 3–5 years", Home.LineFor(Preparing(["swe"])));
        Assert.Equal("Frontend and mobile, 10+ years", Home.LineFor(Preparing(["mobile", "frontend"], "10")));
        Assert.Equal("Data engineering, machine learning and GenAI, 3–5 years", Home.LineFor(Preparing(["ml", "genai", "data"])));
        Assert.Equal("Software engineering, frontend and 2 more, 3–5 years", Home.LineFor(Preparing(["swe", "frontend", "mobile", "data"])));
        Assert.Equal("All six, 6–9 years", Home.LineFor(Preparing(Everything, "6-9")));
        Assert.Equal("Frontend", Home.LineFor(Preparing(["frontend"], "")));
        Assert.Null(Home.LineFor(new Preparing()));
    }

    [Fact]
    public void NamesInASentenceKeepTheCapitalsThatArePartOfThem()
    {
        Assert.Equal("Coding, system design and SQL", HomeFile.Joined(["Coding", "System design", "SQL"]));
        Assert.Equal("ML design, GenAI design, AI-assisted rounds and CS basics", HomeFile.Joined(["ML design", "GenAI design", "AI-assisted rounds", "CS basics"]));
        Assert.Equal("Coding", HomeFile.Joined(["Coding"]));
        Assert.Equal("", HomeFile.Joined([]));
        Assert.Equal("Coding", Home.PresentName("DSA"));
        Assert.Equal("Arrays", Home.PresentName("Arrays"));
        Assert.Equal("New", Home.NameOfCategory("new", "New"));
    }

    [Fact]
    public void ACompanyOpensAtTheRolesChosenAndTheYearsLevel()
    {
        var (families, band) = Home.CompanyStart(Preparing(["genai", "ml", "frontend"], "6-9"));
        Assert.Equal(L("frontend", "ml"), families);
        Assert.Equal("senior", band);
        Assert.Empty(Home.CompanyStart(new Preparing()).Families);
        // A company without the level opens at the nearest it has, and with no years chosen at mid.
        Assert.Equal("senior", HomeFile.LevelNear("staff", ["intern", "entry", "senior"]));
        Assert.Equal("mid", HomeFile.LevelNear("entry", ["mid", "senior"]));
        Assert.Equal("mid", HomeFile.LevelNear(null, ["entry", "mid", "senior"]));
        Assert.Null(HomeFile.LevelNear("staff", []));
    }

    [Fact]
    public void HomesLastLineLeadsToTheRoundsWithNoTab()
    {
        Assert.Equal(L("sql", "ai-assisted", "behavioural", "cs-basics"), Home.AlsoHereBesides(Rounds("swe")).Select(r => r.Id));
        Assert.Equal(L("system-design", "low-level-design", "ai-assisted", "behavioural", "cs-basics"), Home.AlsoHereBesides(Rounds("data")).Select(r => r.Id));
    }

    [Fact]
    public void TabsThatDontFitGoUnderMore()
    {
        Assert.Equal(3, HomeFile.TabsThatFit([50, 50, 50], 10, 40, 170));
        Assert.Equal(2, HomeFile.TabsThatFit([50, 50, 50], 10, 40, 169));
        Assert.Equal(1, HomeFile.TabsThatFit([50, 50, 50], 10, 40, 150));
        Assert.Equal(1, HomeFile.TabsThatFit([50, 50], 10, 40, 60));
        Assert.Equal(0, HomeFile.TabsThatFit([], 10, 40, 60));
    }

    [Fact]
    public void AQuestionFinishedTodayKeepsItsPlaceAndOneFromBeforeMakesRoom()
    {
        var now = DateTimeOffset.FromUnixTimeSeconds(1_798_000_000);
        var before = now.AddDays(-2);
        var lead = Enumerable.Range(1, 6).Select(n => $"q{n}").ToList();
        List<string> Shown(Dictionary<string, DateTimeOffset> done, int count = 4, List<string>? rest = null) => HomeFile.Shown(lead, () => rest ?? [], done, now, count);
        Assert.Equal(L("q1", "q2", "q3", "q4"), Shown([]));
        Assert.Equal(L("q1", "q2", "q4", "q5"), Shown(new() { ["q2"] = now, ["q3"] = before }));
        // The rest of the round fills it.
        Assert.Equal(L("q2", "q3", "q4", "q5", "q6", "r1", "r2"), Shown(new() { ["q1"] = before }, 7, ["q2", "r1", "q1", "r2"]));
        // Finished ones only when nothing else is left.
        Assert.Equal(L("q2", "q3", "q4", "q5", "q6", "q1", "r1"), Shown(new() { ["q1"] = before, ["r1"] = before }, 7, ["r1"]));
        // Done at an unknown time is done before today.
        Assert.Equal("q2", Shown(new() { ["q1"] = DateTimeOffset.MinValue })[0]);
    }

    [Fact]
    public void RandomTakesOneYouHaventDoneAndNotTheOneOnScreen()
    {
        for (var i = 0; i < 20; i++)
        {
            Assert.Equal("c", HomeFile.Random(["a", "b", "c"], id => id == "a", "b"));
            Assert.Equal("b", HomeFile.Random(["a", "b"], _ => true, "a")); // all done: any other
        }
        Assert.Equal("a", HomeFile.Random(["a"], _ => false, "a"));
        Assert.Null(HomeFile.Random([], _ => false, null));
    }

    [Fact]
    public void YourGoalComesFirstOnListsThenPinnedListsThenYoursAndOurPicksFillTheFirstRow()
    {
        var picks = HomeFile.PicksFor(Rounds("swe"));
        Assert.Equal(L("blind-75", "system-design-hld-core", "build-core"), picks);
        List<string> Shelf(string? goal, List<string> pinned, List<string> mine) => [.. HomeFile.Shelf(goal, pinned, mine, picks).Select(c => $"{c.Kind} {c.Id}")];
        Assert.Equal(L("Pick blind-75", "Pick system-design-hld-core", "Pick build-core"), Shelf(null, [], []));
        Assert.Equal(L("Goal g", "Pinned blind-75", "Mine new", "Mine old"), Shelf("g", ["blind-75", "g"], ["old", "g", "new"]));
        Assert.Equal(L("Pinned blind-75", "Pick system-design-hld-core", "Pick build-core"), Shelf(null, ["blind-75"], []));
        Assert.Equal(L("Mine old", "Pick blind-75", "Pick system-design-hld-core"), Shelf(null, [], ["old"]));
        Assert.Equal(6, HomeFile.PicksFor(Home.TabsFor(Preparing(Everything))).Count);
    }

    [Fact]
    public void YourRoundsGroupsComeFirstAndAListTheFileDoesntNameStillHasAPlace()
    {
        List<(string, string?)> lists =
        [
            ("blind-75", "dsa"), ("sql-complete", "sql"), ("system-design-data", "system-design"), ("cs-core", "fundamentals"), ("fundamentals-ml-theory", "fundamentals"),
            ("fundamentals-os", "fundamentals"), ("codebase-core", "debug-review"), ("codebase-complete", "debug-review"), ("dsa-new", "dsa"),
        ];
        var (open, folded) = Home.GroupsOf(lists, Rounds("data"), (a, b) => a == "codebase-complete" && b == "codebase-core");
        Assert.Equal(L("Coding", "SQL and data", "ML and GenAI", "AI-assisted"), open.Select(g => g.Name)); // groups with no list are left out
        Assert.Equal(L("blind-75", "dsa-new"), open[0].Lists);
        Assert.Equal(L("sql-complete", "system-design-data"), open[1].Lists);
        Assert.Equal(L("codebase-core"), open[3].Lists); // a list with the same questions isn't said twice
        Assert.Equal(L("cs-core", "fundamentals-os"), Assert.Single(folded).Lists);
    }

    [Fact]
    public void AListsQuestionsAreCountedByRoundInTheTabsOrder()
    {
        var rounds = new Dictionary<string, string> { ["a"] = "coding", ["b"] = "coding", ["d"] = "system-design", ["s"] = "sql" };
        var tallies = RoundTally.Of(["s", "a", "d", "a", "b", "gone"], rounds.GetValueOrDefault, id => id == "b");
        Assert.Equal(L("coding", "system-design", "sql"), tallies.Select(t => t.Round));
        Assert.Equal(L("a", "b"), tallies[0].Questions);
        Assert.True(tallies[0].Done == 1 && tallies[1].Total == 1);
    }

    [Fact]
    public void AQuestionBelongsToItsTracksRoundElseToItsCategorys()
    {
        Assert.Equal("coding", Home.RoundOf("dsa", "arrays")?.Id);
        Assert.Equal("genai-design", Home.RoundOf("system-design", "genai")?.Id);
        Assert.Equal("system-design", Home.RoundOf("system-design", "new")?.Id);
        Assert.Equal("ml-theory", Home.RoundOf("fundamentals", "ml-theory")?.Id);
        Assert.Equal("cs-basics", Home.RoundOf("fundamentals", "os")?.Id);
        Assert.Null(Home.RoundOf("nothing", ""));
    }

    [Fact]
    public void TheCatalogsRowsForARoundAreTheMostAskedLatelyAndItsCategoriesAreNamedAndOrderedByTheFile()
    {
        var (repo, temp) = CatalogRepositoryTests.Repo();
        using var _ = temp;
        var coding = Home.RoundOf("coding")!;
        var lld = Home.RoundOf("low-level-design")!;
        var lead = repo.LeadIDs(coding);
        Assert.NotEmpty(lead);
        Assert.Subset(repo.AllIDs(coding).ToHashSet(), lead.ToHashSet());
        Assert.Equal(lead.Take(10), repo.HomeRows(coding, new Dictionary<string, DateTimeOffset>()).Select(r => r.Id));
        Assert.Equal(lead[1], repo.HomeRows(coding, new Dictionary<string, DateTimeOffset> { [lead[0]] = DateTimeOffset.MinValue })[0].Id);
        // With nothing asked lately, the round's own.
        Assert.Equal(L("design-a-parking-lot"), repo.HomeRows(lld, new Dictionary<string, DateTimeOffset>()).Select(r => r.Id));
        Assert.Equal(L("design-a-parking-lot"), repo.RandomPool(lld));
        Assert.Equal(1, repo.QuestionCountOf(lld));
        Assert.Equal("low-level-design", repo.QuestionRounds()["design-a-parking-lot"]);
        Assert.Equal("coding", repo.QuestionRounds()["q-1"]);
        Assert.Equal(L("Coding", "Low-level design"), repo.Categories().Select(c => c.Name));
        Assert.Equal("Low-level design", repo.Tracks().First(t => t.Id == "lld").Name);
    }

    [Fact]
    public void WhatYouPrepareForIsKeptInSettings()
    {
        var settings = new OpenGrindSettings { Preparing = Preparing(["ml", "swe"], "6-9") };
        Assert.Equal(settings.Preparing, settings.Copy().Preparing);
        Assert.True(settings.Preparing.IsComplete && !new OpenGrindSettings().Preparing.IsComplete);
    }
}
