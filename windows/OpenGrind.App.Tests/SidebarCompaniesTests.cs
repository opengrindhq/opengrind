// Ported in part: the Companies page's rules. Missing: the goal-days words, the sidebar's width and the Explore row menu, which come with their screens.
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

public class SidebarCompaniesTests
{
    private static CompanyBrowse.Entry Entry(string name, int questions = 10, int weight = 0) => new(name.ToLowerInvariant(), name, questions, weight);

    private static List<string> Names(IEnumerable<CompanyBrowse.Entry> entries) => [.. entries.Select(e => e.Name)];

    [Fact]
    public void TheCompaniesSearchPutsTheClosestNameFirstAndKeepsOtherNames()
    {
        var all = new List<CompanyBrowse.Entry> { Entry("Metaverse Labs", 900), Entry("Meta", 40), Entry("Facebook", 2_000) };
        Assert.Equal(["Meta", "Metaverse Labs", "Facebook"], Names(CompanyBrowse.SearchResults(all, "meta")));
    }

    [Fact]
    public void MostAskedFollowsTheNumberOnTheRow()
    {
        var all = new List<CompanyBrowse.Entry> { Entry("Amazon", 2_372, 900), Entry("Google", 2_412, 100), Entry("Accenture", 296, 800), Entry("TCS", 497, 10) };
        Assert.Equal(["Google", "Amazon", "TCS", "Accenture"], Names(CompanyBrowse.Ordered(all, CompanyBrowse.Order.MostAsked)));
        Assert.Equal([2_412, 2_372, 497, 296], CompanyBrowse.ByQuestions(all).Select(e => e.Questions));
        var tied = new List<CompanyBrowse.Entry> { Entry("Zeta", 5, 1), Entry("Alpha", 5, 1), Entry("Mid", 5, 9) };
        // A tie goes to the weight, then the name.
        Assert.Equal(["Mid", "Alpha", "Zeta"], Names(CompanyBrowse.Ordered(tied, CompanyBrowse.Order.MostAsked)));
    }

    // The Companies page

    private static List<CompanyBrowse.Entry> Sample =>
        [Entry("Google", 2_412, 100), Entry("amazon", 2_372, 900), Entry("Meta", 1_556), Entry("Bravo", 12), Entry("Ghost Co", 0)];

    private static List<CompanyBrowse.Entry> WithQuestions => [.. Sample.Where(e => e.Questions > 0)];

    /// The page with `order` picked before `search` was typed, or, with `pickedDuringSearch`, after.
    private static CompanyBrowse.Page Page(HashSet<string>? pinned = null, CompanyBrowse.Show show = CompanyBrowse.Show.All, CompanyBrowse.Order order = CompanyBrowse.Order.MostAsked,
        string? search = null, bool pickedDuringSearch = false)
    {
        var choices = new CompanyBrowse.Choices { Show = show };
        choices = choices.Pick(order);
        if (search is not null) choices = choices.Type(search);
        if (pickedDuringSearch) choices = choices.Pick(order);
        List<CompanyBrowse.Entry>? matches = search is null ? null
            : CompanyBrowse.SearchResults([.. Sample.Where(e => CatalogRepository.SearchWords(search).All(e.Name.ToLowerInvariant().Contains))], search);
        return CompanyBrowse.MakePage(CompanyBrowse.Ordered(WithQuestions, order), Sample, pinned ?? [], choices, matches);
    }

    [Fact]
    public void TheOrderIsMostAskedOrAToZAndTheSameInBothCards()
    {
        Assert.Equal(["Google", "amazon", "Meta", "Bravo"], Names(Page().All));
        Assert.Equal(["amazon", "Bravo", "Google", "Meta"], Names(Page(order: CompanyBrowse.Order.Name).All));
        HashSet<string> pins = ["meta", "amazon"];
        Assert.Equal(["amazon", "Meta"], Names(Page(pins).Pinned));
        Assert.Equal(["amazon", "Meta"], Names(Page(pins, order: CompanyBrowse.Order.Name).Pinned));
        Assert.Equal(["Bravo", "Google", "Meta"], Names(Page(["meta", "bravo", "google"], order: CompanyBrowse.Order.Name).Pinned));
        Assert.Equal(["Google", "Meta", "Bravo"], Names(Page(["meta", "bravo", "google"]).Pinned));
        var twins = new List<CompanyBrowse.Entry> { new("b", "Same", 1), new("a", "same", 1) };
        // One name keeps a fixed place.
        Assert.Equal(["a", "b"], CompanyBrowse.Ordered(twins, CompanyBrowse.Order.Name).Select(e => e.Id));
    }

    [Fact]
    public void PinnedShowsOnlyThePinnedAndAllStillHasThem()
    {
        var all = Page(["meta", "ghost co"]);
        // A pinned company with no questions is still in Pinned.
        Assert.Equal(["Meta", "Ghost Co"], Names(all.Pinned));
        Assert.Contains(all.All, e => e.Id == "meta");
        Assert.DoesNotContain(all.All, e => e.Id == "ghost co");
        var pinned = Page(["meta", "ghost co"], CompanyBrowse.Show.Pinned);
        Assert.Empty(pinned.All);
        Assert.Equal(["meta", "ghost co"], pinned.Pinned.Select(e => e.Id));
    }

    [Fact]
    public void TheSearchFiltersBothCardsClosestNameFirst()
    {
        var found = Page(["google"], order: CompanyBrowse.Order.Name, search: "g");
        // Closest name first, the order waiting; a company with no questions is found.
        Assert.Equal(["Google", "Ghost Co"], Names(found.All));
        Assert.Equal(["Google"], Names(found.Pinned));
        Assert.Empty(Page(["meta"], search: "g").Pinned);
        Assert.Empty(Page(["google"], CompanyBrowse.Show.Pinned, search: "g").All);
        var none = Page(search: "zzz");
        Assert.Empty(none.Pinned);
        Assert.Empty(none.All);
    }

    [Fact]
    public void AnOrderPickedDuringASearchSortsItsMatchesAndTheMenuSaysSo()
    {
        Assert.Equal(["Ghost Co", "Google"], Names(Page(["google"], order: CompanyBrowse.Order.Name, search: "g", pickedDuringSearch: true).All));
        Assert.Equal(["Ghost Co", "Google"], Names(Page(["google", "ghost co"], order: CompanyBrowse.Order.Name, search: "g", pickedDuringSearch: true).Pinned));
        var choices = new CompanyBrowse.Choices().Pick(CompanyBrowse.Order.Name);
        Assert.Equal("A to Z", choices.OrderTitle);
        choices = choices.Type("g");
        // A search begun leads with the closest name, and the menu says so.
        Assert.True(choices.SortsByBestMatch);
        Assert.Equal("Best match", choices.OrderTitle);
        choices = choices.Pick(CompanyBrowse.Order.Name);
        Assert.False(choices.SortsByBestMatch);
        Assert.Equal("A to Z", choices.OrderTitle);
        choices = choices.Type("go");
        // Typing more keeps the order picked for this search.
        Assert.False(choices.SortsByBestMatch);
        choices = choices.PickBestMatch();
        Assert.True(choices.SortsByBestMatch);
        choices = choices.Pick(CompanyBrowse.Order.MostAsked).Type("");
        // A cleared search shows the order.
        Assert.False(choices.SortsByBestMatch);
        Assert.Equal("Most asked first", choices.OrderTitle);
        choices = choices.Type("a");
        // A new search starts at the closest name again.
        Assert.True(choices.SortsByBestMatch);
        var back = CompanyBrowse.Choices.FromMemo(choices.Memo);
        // The memo holds every choice.
        Assert.Equal(choices, back);
    }

    [Fact]
    public void NothingPinnedHasNoPinnedCard()
    {
        Assert.Empty(Page().Pinned);
        Assert.NotEmpty(Page().All);
        var pinned = Page(show: CompanyBrowse.Show.Pinned);
        Assert.Empty(pinned.Pinned);
        Assert.Empty(pinned.All);
    }

    [Fact]
    public void SetAGoalFindsEveryMatchingCompanyWithQuestionsAndNoneForNothingTyped()
    {
        var all = new List<CompanyBrowse.Entry>
        {
            Entry("Bear Bank", weight: 1), Entry("Amazon", weight: 9), Entry("Cabana", weight: 50), Entry("Amazing Co", weight: 3), Entry("Ambar", 0, 99), Entry("Adama", weight: 2),
            Entry("Mama Mia", weight: 4), Entry("Alabama", weight: 5), Entry("Zed"),
        };
        Assert.Empty(CompanyBrowse.Search(all, ""));
        Assert.Empty(CompanyBrowse.Search(all, "   "));
        // The starts of words, heaviest first; a match inside a word is no match; none without questions.
        Assert.Equal(["Amazon", "Amazing Co"], Names(CompanyBrowse.Search(all, "ama")));
        var many = Enumerable.Range(1, 7).Select(i => Entry($"Bank {i}", weight: i)).Concat([Entry("Bank", weight: 0), Entry("Banker Co", weight: 99), Entry("Citibank", weight: 99)]).ToList();
        // The name typed, then whole words, then the starts of words; nothing is cut off.
        Assert.Equal(["Bank", "Bank 7", "Bank 6", "Bank 5", "Bank 4", "Bank 3", "Bank 2", "Bank 1", "Banker Co"], Names(CompanyBrowse.Search(many, "bank")));
        Assert.Equal(["Amazon", "Amazing Co"], Names(CompanyBrowse.Search(all, "AMAZ")));
        Assert.Empty(CompanyBrowse.Search(all, "ambar"));
        Assert.Empty(CompanyBrowse.Search(all, "nothing"));
    }
}
