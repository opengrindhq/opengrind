// Ported in part: how a company's page says how often things come up, and what the company list sheet says it makes (without the goal
// sentences, which live with the list sheets' views), and the lists beside a question. Missing: the suites that need the app model.
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

public class ListsCompaniesQuestionTests
{
    private static CompanyListDraft Draft(bool atLevel = true, string level = "SDE II") =>
        new("amazon", "Amazon", "swe", "mid", level, atLevel,
            [new WorkKindSection(WorkKind.Coding, ["dsa"], 141), new WorkKindSection(WorkKind.SystemDesign, ["system-design"], 15)], MakeGoal: false);

    [Fact]
    public void TheCompanySheetSaysWhatItMakes()
    {
        Assert.Equal("Amazon SDE II", Draft().SuggestedName);
        Assert.Equal("Every question Amazon asks at SDE II, likeliest first.", Draft().Subtitle);
        Assert.Equal(156, Draft().Total);
        // An empty name is the suggested one.
        Assert.Equal("Amazon SDE II", Draft().Name("  "));
        Assert.Equal("Mine", Draft().Name(" Mine "));
        var whole = Draft(atLevel: false, level: "Principal SDE");
        Assert.Equal("Amazon", whole.SuggestedName);
        Assert.Equal("No report names Principal SDE yet, so this is every Amazon question, at every level.", whole.Subtitle);
        Assert.Equal("Every question Amazon asks, likeliest first.", Draft(atLevel: false, level: "").Subtitle);
        // The goal sentence is its own line.
        Assert.Equal("Later changes to Amazon's questions won't change your copy.", Draft().CopyNote);
        Assert.Equal("Create list", CompanyListDraft.ConfirmTitle(makeGoal: false));
        Assert.Equal("Make this my goal", CompanyListDraft.ConfirmTitle(makeGoal: true));
    }

    private static (ListView List, string? Group) View(string id, int count, string? company = null, bool mine = false) =>
        (new ListView(new CatalogLists.List(id, id, company is null ? CatalogLists.Kind.Path : CatalogLists.Kind.Company, "",
            Items: [.. Enumerable.Range(0, count).Select(i => new CatalogLists.Item($"q{i}"))], RuleValue: company is null ? null : new CatalogLists.Rule(company, "12mo", 100)), mine), null);

    [Fact]
    public void AQuestionsListsLeadWithYoursThenTheMostSpecific()
    {
        List<(ListView List, string? Group)> lists =
        [
            View("big", 500), View("small", 40), View("pinned", 900), View("mine", 300, mine: true), View("tiny-co", 5, "tiny"), View("google", 400, "google"),
            View("amazon", 300, "amazon"), View("wide", 700),
        ];
        var asked = new Dictionary<string, int> { ["google"] = 19, ["tiny"] = 1, ["amazon"] = 2 };
        var ranked = QuestionListOrder.Ranked(lists, ["pinned"], ["amazon"], company => asked.GetValueOrDefault(company));
        // Yours, then a company you follow, then curated lists, then the company that asks it most.
        Assert.Equal(["mine", "pinned", "amazon", "small", "big", "wide", "google", "tiny-co"], ranked.Select(r => r.List.Id));
        Assert.Contains("amazon", QuestionListOrder.ShortListOf(ranked).Select(r => r.List.Id));
        // Hiding one or two saves nothing.
        Assert.Equal(7, QuestionListOrder.ShortListOf([.. ranked.Take(7)]).Count);
    }

    [Fact]
    public void AddToListTicksTheListsThatHaveTheQuestion()
    {
        CatalogLists.List Mine(string id, params string[] questions) => new(id, id, CatalogLists.Kind.Mine, "", Items: [.. questions.Select(q => new CatalogLists.Item(q))]);
        // One in a section counts as well, and the newest list comes first.
        var sections = new CatalogLists.List("sections", "sections", CatalogLists.Kind.Mine, "", [new CatalogLists.Group("Graphs", [new CatalogLists.Item("islands")])]);
        Assert.Equal([new AddToListRow("sections", "sections", true), new AddToListRow("other", "other", false), new AddToListRow("flat", "flat", true)],
            AddToListRow.Of([Mine("flat", "islands"), Mine("other", "two-sum"), sections], "islands"));
        Assert.Empty(AddToListRow.Of([], "islands"));
    }
}

public class LoopWordsTests
{
    [Fact]
    public void BandsAreWords()
    {
        Assert.Equal(LoopWords.Band.Most, LoopWords.BandOf(0.91));
        Assert.Equal(LoopWords.Band.Most, LoopWords.BandOf(0.6));
        Assert.Equal(LoopWords.Band.AboutHalf, LoopWords.BandOf(0.47));
        Assert.Equal(LoopWords.Band.Sometimes, LoopWords.BandOf(0.17));
        Assert.Equal(LoopWords.Band.Sometimes, LoopWords.BandOf(0.1));
        Assert.Equal(LoopWords.Band.Rarely, LoopWords.BandOf(0.09));
    }

    [Fact]
    public void RoundsAreSaidInPlainWords()
    {
        Assert.Equal("one", LoopWords.Count(0.91));
        Assert.Equal("one", LoopWords.Count(1.1));
        Assert.Equal("one or two", LoopWords.Count(1.5));
        Assert.Equal("one or two", LoopWords.Count(1.3));
        Assert.Equal("two", LoopWords.Count(2));
        Assert.Equal("two or three", LoopWords.Count(2.6));
        // Under three quarters of one the band says it.
        Assert.Null(LoopWords.Count(0.6));
        List<(string Name, double PerLoop)> kinds = [("Coding", 1.5), ("System design", 0.91), ("Low-level design", 0.62), ("Behavioural", 0.3), ("Machine learning", 0.4), ("Other", 0.05)];
        Assert.Equal("Usually one or two coding rounds, then system design", LoopWords.Headline(kinds));
        Assert.Equal("Usually 4 rounds in all. Low-level design comes up in most loops, behavioural sometimes, machine learning in about half.", LoopWords.Detail(4, kinds));
        // A kind that comes up rarely is in the legend only.
        Assert.Null(LoopWords.Detail(null, [("Other", 0.05)]));
        Assert.Null(LoopWords.Headline([("Behavioural", 0.3)]));
        Assert.Equal("one or two", LoopWords.Legend(1.5));
        Assert.Equal("most loops", LoopWords.Legend(0.91));
        Assert.Equal("sometimes", LoopWords.Legend(0.3));
        // No kind counted, so none leads.
        Assert.Equal("Usually one coding round and one SQL round", LoopWords.Headline([("Coding", 1), ("SQL", 0.9)]));
    }

    /// Amazon SDE II as the catalog describes it: each coding, design and low-level design round carries behavioural questions (`also`), and a round of only
    /// behavioural questions is in about three loops in ten. Figures are a fixture; `also` is set the way the catalog sets it.
    private static readonly List<(string Name, double PerLoop, List<string> Also)> AmazonRounds =
        [("Coding", 1.65, ["Behavioural"]), ("System design", 0.89, ["Behavioural"]), ("Low-level design", 0.58, ["Behavioural"]), ("Behavioural", 0.31, [])];

    [Fact]
    public void AmazonsBehaviouralQuestionsAreCountedInsideTheOtherRounds()
    {
        var inside = LoopWords.InsideKinds(AmazonRounds);
        Assert.Single(inside);
        Assert.Equal("Behavioural", inside[0].Name);
        Assert.Equal(["Coding", "System design", "Low-level design"], inside[0].Hosts);
        // Its own rounds plus a fifth of each round that carries it.
        Assert.True(Math.Abs(inside[0].PerLoop - 0.934) < 0.001);
        Assert.Equal(LoopWords.Band.Most, LoopWords.BandOf(inside[0].PerLoop));
        // The own-round figure alone was the old reading.
        Assert.Equal(LoopWords.Band.Sometimes, LoopWords.BandOf(0.31));
        var mix = AmazonRounds.Select(r => (r.Name, r.PerLoop)).ToList();
        Assert.Equal("Usually one or two coding rounds, then system design", LoopWords.Headline(mix));
        Assert.Equal("Usually 4 rounds in all. Low-level design comes up in about half. Behavioural questions come up in most loops, inside the coding, system design and low-level design rounds.",
            LoopWords.Detail(4, mix, inside));
        Assert.Equal("most loops", LoopWords.Legend(0.31, inside[0].PerLoop));
        Assert.Equal("one or two", LoopWords.Legend(1.65, null));
    }

    [Fact]
    public void RoundsSayWhatElseTheyAsk()
    {
        Assert.Equal("Also asks behavioural questions", LoopWords.AlsoAsks(["Behavioural"]));
        Assert.Equal("Also asks behavioural and SQL questions", LoopWords.AlsoAsks(["Behavioural", "SQL"]));
        Assert.Null(LoopWords.AlsoAsks([]));
        // Other says nothing to prepare for.
        Assert.Null(LoopWords.AlsoAsks(["Other"]));
    }

    [Fact]
    public void OtherCompaniesReadAsBefore()
    {
        // Google L4, Meta E5 and Microsoft SWE II: rounds with no `also` change nothing.
        List<(string Name, double PerLoop, List<string> Also)> google = [("Coding", 2.12, []), ("Behavioural", 0.93, []), ("System design", 0.1, [])];
        Assert.Empty(LoopWords.InsideKinds(google));
        var googleMix = google.Select(r => (r.Name, r.PerLoop)).ToList();
        Assert.Equal("Usually two coding rounds, then behavioural", LoopWords.Headline(googleMix));
        Assert.Equal(LoopWords.Detail(4, googleMix), LoopWords.Detail(4, googleMix, []));
        List<(string Name, double PerLoop)> meta = [("Coding", 1.5), ("System design", 1.0), ("Behavioural", 1.0)];
        Assert.Equal("Usually one or two coding rounds, then system design and behavioural", LoopWords.Headline(meta));
        List<(string Name, double PerLoop)> microsoft = [("Coding", 1.55), ("System design", 1.28), ("Low-level design", 0.38), ("Behavioural", 0.28)];
        Assert.Contains("behavioural sometimes", LoopWords.Detail(4, microsoft));
        // The same Microsoft figures where system design carries behavioural questions: said once, inside that round.
        List<(string Name, double PerLoop, List<string> Also)> carrying = [("Coding", 1.55, []), ("System design", 1.28, ["Behavioural"]), ("Low-level design", 0.38, []), ("Behavioural", 0.28, [])];
        var inside = LoopWords.InsideKinds(carrying);
        var detail = LoopWords.Detail(4, microsoft, inside);
        Assert.EndsWith("Behavioural questions come up in about half, inside the system design round.", detail);
        Assert.DoesNotContain("behavioural sometimes", detail);
    }
}
