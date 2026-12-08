// Ported in part: the feed's narrowing and the count line. Missing: the settings panes, the share draft and the saved-posts read on the app model,
// which come with their screens.
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

public class FeedAndPagesTests
{
    private static Experience Post(int id, string company, List<Experience.Round> rounds, string? level = null) =>
        new(id, company, DateTimeOffset.FromUnixTimeSeconds(1_790_000_000), "month", DateTimeOffset.UtcNow, rounds, level: level);

    private static List<Experience> Feed =>
    [
        Post(1, "amazon", [new(1, "other", stage: "loop", category: "sql")]),
        Post(2, "google", [new(1, "online-assessment", stage: "oa", category: "dsa")], "L4"),
        // An older post knows only its word: a coding round in the loop.
        Post(3, "amazon", [new(1, "coding")]),
    ];

    [Fact]
    public void TheSavedScopeKeepsOnlyWhatYouSaved()
    {
        var saved = new FeedFilter { Scope = FeedFilter.ScopeKind.Saved };
        Assert.Equal([2], saved.Posts(Feed, ["amazon"], [Feed[1]]).Select(p => p.Id));
        Assert.Empty(saved.InScope(Feed, [], []));
        var older = Post(99, "amazon", []);
        // A saved post needn't be among the newest the feed lists.
        Assert.Equal([99], saved.InScope(Feed, [], [older]).Select(p => p.Id));
        // The page's memo brings it back.
        Assert.Equal(FeedFilter.ScopeKind.Saved, FeedScopeWords.Parse(FeedFilter.ScopeKind.Saved.Raw()));
        Assert.Equal("Saved", FeedFilter.ScopeKind.Saved.Title());
    }

    [Fact]
    public void AKindOfRoundIsFoundByItsCategoryEvenFromAnOlderWord()
    {
        List<int> Ids(FeedFilter.KindType kind) => [.. new FeedFilter { Scope = FeedFilter.ScopeKind.All, Kind = kind }.Posts(Feed, []).Select(p => p.Id)];
        // SQL and DSA are both coding; the older coding round counts too.
        Assert.Equal([1, 2, 3], Ids(FeedFilter.KindType.Coding));
        Assert.Empty(Ids(FeedFilter.KindType.SystemDesign));
        // The page's memo brings it back.
        Assert.Equal(FeedFilter.KindType.SystemDesign, FeedKindWords.Parse(FeedFilter.KindType.SystemDesign.Raw()));
    }

    [Fact]
    public void TheLevelsOfferedAreTheOnesInView()
    {
        List<Experience> more = [.. Feed, Post(4, "meta", [], "E5"), Post(5, "meta", [], "E5")];
        // The most common first.
        Assert.Equal(["E5", "L4"], FeedFilter.Levels(more));
        Assert.Equal([2], new FeedFilter { Scope = FeedFilter.ScopeKind.All, Level = "L4" }.Posts(more, []).Select(p => p.Id));
    }

    [Fact]
    public void AChoiceTheNarrowerScopeCannotOfferIsDropped()
    {
        var filter = new FeedFilter { Scope = FeedFilter.ScopeKind.Yours, Level = "L4" };
        var inScope = filter.InScope(Feed, ["amazon"]);
        Assert.Equal([1, 3], inScope.Select(p => p.Id));
        filter = filter.KeepOnlyWhatIsIn(inScope);
        // No Amazon post is at L4.
        Assert.Null(filter.Level);
    }

    [Fact]
    public void ACountLineShowsOnlyWhileAFilterNarrowsTheList()
    {
        Assert.Null(FilteredCount.Line(12, 12, "post"));
        Assert.Null(FilteredCount.Line(0, 12, "post"));
        Assert.Null(FilteredCount.Line(0, 0, "post"));
        Assert.Equal("2 of 1,204 posts", FilteredCount.Line(2, 1_204, "post"));
        Assert.Equal("1 of 2 sessions", FilteredCount.Line(1, 2, "session"));
    }
}
