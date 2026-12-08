namespace OpenGrind.Core.Tests;

/// A room's Search view and Go to file: the hits grouped by file with their lines, the three toggles, the cap, and the ranking of paths.
public class ProjectSearchTests
{
    [Fact]
    public void ASearchGroupsHitsByFileInPathOrder()
    {
        var files = new Dictionary<string, string> { ["b/two.py"] = "x = 1\ny = x + x\n", ["a.py"] = "nothing\n", ["c.py"] = "X\n" };
        var found = ProjectSearch.Run("x", null, files);
        Assert.Equal(["b/two.py", "c.py"], found.Files.Select(f => f.Path));
        Assert.True(found.Total == 4 && found.FileCount == 2 && !found.Capped && found.Problem is null);
        Assert.Equal("4 results in 2 files", found.Summary);
        var two = found.Files[0];
        Assert.True(two.Name == "two.py" && two.Folder == "b" && two.Count == 3);
        Assert.Equal([1, 2], two.Matches.Select(m => m.Line));
        Assert.Equal("y = x + x", two.Matches[1].Preview);
        Assert.Equal([new ProjectSearch.Span(4, 1), new ProjectSearch.Span(8, 1)], two.Matches[1].Spans);
        Assert.True(two.Matches[1].Column == 4 && two.Matches[1].Length == 1);
        Assert.Equal("", found.Files[1].Folder);
        Assert.Equal("1 result in 1 file", ProjectSearch.Run("y =", null, files).Summary);
    }

    [Fact]
    public void MatchCaseWholeWordAndRegexNarrowIt()
    {
        var files = new Dictionary<string, string> { ["a.py"] = "total = Total + subtotal\n" };
        int Hits(string query, ProjectSearch.Options options) => ProjectSearch.Run(query, options, files).Total;
        Assert.Equal(3, Hits("total", new()));
        Assert.Equal(2, Hits("total", new(MatchCase: true)));
        Assert.Equal(2, Hits("total", new(WholeWord: true)));
        Assert.Equal(1, Hits("total", new(MatchCase: true, WholeWord: true)));
        Assert.Equal(3, Hits("t[a-z]+l", new(Regex: true)));
        Assert.Equal(1, Hits("sub\\w+", new(WholeWord: true, Regex: true)));
        Assert.Equal(0, Hits("t[a-z]+l", new()));
        var bad = ProjectSearch.Run("to(", new(Regex: true), files);
        Assert.True(bad.Problem == "Not a valid regular expression" && bad.Summary == "Not a valid regular expression" && bad.Files.Count == 0);
        Assert.Equal("No results", ProjectSearch.Run("to(", null, files).Summary);
    }

    [Fact]
    public void ALongLineIsCutAroundItsFirstHit()
    {
        var @long = "    " + new string('a', 100) + "needle" + new string('b', 300);
        var match = ProjectSearch.Run("needle", null, new() { ["a.py"] = @long + "\n    find me\n" }).Files[0].Matches;
        Assert.True(match[0].Column == 104 && match[0].Length == 6);
        Assert.True(match[0].Preview.StartsWith("…a", StringComparison.Ordinal) && match[0].Preview.EndsWith("b…", StringComparison.Ordinal));
        Assert.Equal(202, match[0].Preview.Length);
        Assert.Equal([new ProjectSearch.Span(11, 6)], match[0].Spans);
        var indented = ProjectSearch.Run("find", null, new() { ["a.py"] = "    find me\n" }).Files[0].Matches[0];
        Assert.True(indented.Preview == "find me" && indented.Column == 4);
        Assert.Equal([new ProjectSearch.Span(0, 4)], indented.Spans);
    }

    [Fact]
    public void AHitOfNoLengthIsNoHitInTheSearchView()
    {
        var found = ProjectSearch.Run("^$", new(Regex: true), new() { ["a.py"] = "a\n\nb\n" });
        Assert.True(found.Total == 0 && found.Files.Count == 0 && found.Summary == "No results");
    }

    [Fact]
    public void ASearchThatTakesTooLongStopsAndSaysSo()
    {
        var files = new Dictionary<string, string> { ["a.py"] = new string('a', 30) + "!\n" };
        var found = ProjectSearch.Run("(a+)+$", new(Regex: true), files, budget: 0.05);
        Assert.True(found.Problem == "The search took too long" && found.Summary == "The search took too long" && found.Files.Count == 0);
    }

    [Fact]
    public void TheListStopsAt500LinesAndSaysSo()
    {
        var many = string.Concat(Enumerable.Repeat("hit\n", 600));
        var found = ProjectSearch.Run("hit", null, new() { ["a.py"] = many, ["b.py"] = "hit hit\n" });
        Assert.True(found.Capped && found.Total == 602 && found.FileCount == 2);
        Assert.Equal(["a.py"], found.Files.Select(f => f.Path));
        Assert.True(found.Files[0].Matches.Count == 500 && found.Files[0].Count == 600);
        Assert.Equal("Only the first 500 lines are listed. Narrow the search to see the rest.", found.CappedNote);
        Assert.Null(ProjectSearch.Run("b", null, new() { ["a.py"] = many }).CappedNote);
    }

    [Fact]
    public void AnEmptyQueryFindsNothing()
    {
        var found = ProjectSearch.Run("", null, new() { ["a.py"] = "x\n" });
        Assert.True(found.Files.Count == 0 && found.Total == 0 && found.Summary == "No results");
    }

    [Fact]
    public void FindUsagesListsTheUsesByFileWithEachLineOnce()
    {
        var line = "        return a.overlaps(b) || b.overlaps(a);";
        var found = ProjectSearch.Usages([
            new("src/Slot.java", 9, 34, 8, line),
            new("src/Slot.java", 9, 17, 8, line),
            new("src/Booking.java", 4, 4, 8, "    overlaps();"),
            new("src/Booking.java", 2, 0, 0, "overlaps"),
        ]);
        Assert.Equal(["src/Booking.java", "src/Slot.java"], found.Files.Select(f => f.Path));
        Assert.True(found.Total == 3 && found.FileCount == 2 && found.UsageSummary == "3 usages in 2 files");
        var slot = found.Files[1];
        Assert.True(slot.Count == 2 && slot.Matches.Count == 1);
        Assert.True(slot.Matches[0].Line == 9 && slot.Matches[0].Column == 17 && slot.Matches[0].Length == 8);
        Assert.Equal("return a.overlaps(b) || b.overlaps(a);", slot.Matches[0].Preview);
        Assert.Equal([new ProjectSearch.Span(9, 8), new ProjectSearch.Span(26, 8)], slot.Matches[0].Spans);
        Assert.Equal("No usages", ProjectSearch.Usages([]).UsageSummary);
        var one = ProjectSearch.Usages([new("a.py", 1, 0, 1, "f()")]);
        Assert.Equal("1 usage in 1 file", one.UsageSummary);
    }

    [Fact]
    public void FindUsagesStopsAt500LinesAsASearchDoes()
    {
        var many = Enumerable.Range(1, 600).Select(n => new ProjectSearch.Usage("a.py", n, 0, 1, "f")).ToList();
        var found = ProjectSearch.Usages([.. many, new("b.py", 1, 0, 1, "f")]);
        Assert.True(found.Capped && found.Total == 601 && found.FileCount == 2);
        Assert.Equal(["a.py"], found.Files.Select(f => f.Path));
        Assert.True(found.Files[0].Matches.Count == 500 && found.Files[0].Count == 600);
    }

    internal static List<string> Paths =>
    [
        "src/main/java/com/example/clinic/booking/BookingService.java",
        "src/main/java/com/example/clinic/booking/BookingController.java",
        "src/test/java/BookingServiceTest.java",
        "README.md",
        "src/bs/Other.java",
    ];

    [Fact]
    public void GoToFilePrefersTheFilesOwnName()
    {
        Assert.Equal(Paths[0], QuickOpen.Rank("BookingService", Paths).First());
        Assert.Equal([Paths[0], Paths[2]], QuickOpen.Rank("bookser", Paths).Take(2));
        Assert.Equal(Paths[1], QuickOpen.Rank("bc", Paths).First());
        Assert.Equal(["README.md"], QuickOpen.Rank("readme", Paths));
        Assert.Equal([Paths[2]], QuickOpen.Rank("test/", Paths));
        Assert.Empty(QuickOpen.Rank("zzz", Paths));
    }

    [Fact]
    public void GoToFileWithNothingTypedKeepsTheOrderGiven()
    {
        Assert.Equal(Paths, QuickOpen.Rank("", Paths));
        Assert.Equal(Paths.Take(2), QuickOpen.Rank(" ", Paths, limit: 2));
    }
}
