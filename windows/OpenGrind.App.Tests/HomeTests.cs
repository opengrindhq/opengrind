// Ported in part. Missing: the suites that open Home and the goal's list on the real catalog, which need the app and its screens, and where a
// card goes (`CardPopover`, a WinUI view).

namespace OpenGrind.App.Tests;

/// What a goal's page and a company's tiles count and say, and how Home shares its page.
public class HomeNumbersTests
{
    [Fact]
    public void ACardSaysNothingAboutDoneUntilSomethingIs()
    {
        Assert.Null(HomeProgress.DoneWords(0));
        Assert.Equal("1,200 done", HomeProgress.DoneWords(1_200));
    }

    [Fact]
    public void TheGoalsCompanyLinkSaysTheRoleAtTheCompany()
    {
        Assert.Equal("Software engineer at Amazon", HomeProgress.CompanyLink("Software engineer", "Amazon"));
        Assert.Equal("Amazon", HomeProgress.CompanyLink(null, "Amazon"));
        Assert.Equal("Amazon", HomeProgress.CompanyLink("  ", "Amazon"));
    }

    [Fact]
    public void TilesShareARowWhenTheyFitAndWrapWhenTheyDoNot()
    {
        Assert.Equal(4, HomeProgress.TileColumns(4, 1700));
        Assert.Equal(7, HomeProgress.TileColumns(7, 1700));
        // Two even rows, not six and one.
        Assert.Equal(4, HomeProgress.TileColumns(7, 760));
        Assert.Equal(1, HomeProgress.TileColumns(7, 100));
    }

    /// The page's own width at 1100, 1440 and 1920: the window less the sidebar and the margins.
    [Theory]
    [InlineData(804, true, 328, 56, 236)]
    [InlineData(1144, false, 328, 56, 236)]
    [InlineData(1624, false, 340, 84, 330)]
    public void HomesListsGoUnderTheQuestionsOnlyInASmallWindow(double width, bool isStacked, double rail, double gap, double companies)
    {
        var layout = new HomeLayout(width);
        Assert.Equal((isStacked, rail, gap, companies), (layout.IsStacked, layout.Rail, layout.Gap, layout.CompanyWidth));
        // A tighter row keeps its name's room.
        Assert.True(new HomeLayout(960).CompanyWidth < 236);
    }

    [Fact]
    public void EveryKindOfWorkFitsOneRowAtTheSmallestWindow()
    {
        const double smallest = 804;
        for (var tiles = 2; tiles <= 7; tiles++) Assert.Equal(tiles, HomeProgress.TileColumns(tiles, smallest));
        Assert.True(HomeProgress.TilesAreCompact(5, smallest));
        Assert.False(HomeProgress.TilesAreCompact(4, smallest));
        Assert.False(HomeProgress.TilesAreCompact(5, 1700));
        Assert.True(HomeProgress.TilesAreCompactInColumns(4, 448));
        Assert.False(HomeProgress.TilesAreCompactInColumns(4, 811));
        Assert.Equal(HomeProgress.TilesAreCompactInColumns(1, 811), HomeProgress.TilesAreCompactInColumns(0, 811));
    }

    [Fact]
    public void AFractionNeverPassesAWholeOrDividesByNothing()
    {
        Assert.Equal(0, HomeProgress.Fraction(0, 0));
        Assert.Equal(1, HomeProgress.Fraction(5, 4));
        Assert.Equal(0.25, HomeProgress.Fraction(1, 4));
    }
}
