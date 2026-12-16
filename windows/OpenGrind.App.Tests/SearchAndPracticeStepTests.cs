// Ported in part: the keys and the recent places. The rest of the Mac's file drives the app model, which is WinUI's here.
namespace OpenGrind.App.Tests;

/// The search box's rules.
public class SearchBoxRulesTests
{
    /// The moving keys and Enter are the box's, the field keeps its editing keys, any other command closes the box.
    [Fact]
    public void Keys()
    {
        Assert.IsType<SearchKey.Up>(SearchKey.Of("Up", false));
        Assert.IsType<SearchKey.Down>(SearchKey.Of("Down", false));
        Assert.IsType<SearchKey.Open>(SearchKey.Of("Enter", false));
        Assert.IsType<SearchKey.Practice>(SearchKey.Of("Enter", true));
        Assert.IsType<SearchKey.Close>(SearchKey.Of("Escape", false));
        Assert.IsType<SearchKey.Nothing>(SearchKey.Of("A", false));
        Assert.IsType<SearchKey.Nothing>(SearchKey.Of("A", true));
        Assert.IsType<SearchKey.Nothing>(SearchKey.Of("K", true));
        Assert.IsType<SearchKey.Leave>(SearchKey.Of("N", true));
        foreach (var key in new[] { "Left", "Right", "Back", "Delete" }) Assert.IsType<SearchKey.Nothing>(SearchKey.Of(key, true));
    }

    /// Windows reports a modifier as a key of its own, with itself already down. Ctrl closed the box before the Enter of Ctrl+Enter came.
    [Theory]
    [InlineData("Control")]
    [InlineData("LeftControl")]
    [InlineData("RightControl")]
    [InlineData("Shift")]
    [InlineData("Menu")]
    public void AModifierOnItsWayToAnotherKeyLeavesTheBoxOpen(string key) => Assert.IsType<SearchKey.Nothing>(SearchKey.Of(key, true));

    /// Newest first, once each, kept short, and they survive being stored.
    [Fact]
    public void Recent()
    {
        var places = new RecentPlaces();
        for (var n = 0; n < 12; n++) places.Note(new SearchHit.TargetType.Question($"q{n}"));
        places.Note(new SearchHit.TargetType.List("l"));
        places.Note(new SearchHit.TargetType.Question("q10"));
        Assert.Equal(RecentPlaces.Limit, places.Targets.Count);
        Assert.Equal(new SearchHit.TargetType.Question("q10"), places.Targets[0]);
        Assert.Equal(new SearchHit.TargetType.List("l"), places.Targets[1]);
        Assert.Single(places.Targets, t => t == new SearchHit.TargetType.Question("q10"));
        Assert.Equal(places.Targets, new RecentPlaces((IEnumerable<string>)places.Stored).Targets);
        Assert.Equal([new SearchHit.TargetType.Company("acme:east")], new RecentPlaces((IEnumerable<string>)["c:acme:east", "nonsense"]).Targets);
    }
}
