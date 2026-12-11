using System.Runtime.CompilerServices;
using System.Text.Json;

namespace OpenGrind.Core.Tests;

/// Links that open the app: every address in `shared/fixtures/core/links.json` reads as recorded, and every page `formats/links.json`
/// lists reads back as itself. The Mac's test records the file (`OPENGRIND_RECORD_LINKS=1 swift test --filter AppLinkTests`), so when this
/// passes Windows reads every address as the Mac does.
public class AppLinkTests
{
    private static string Root([CallerFilePath] string file = "") => Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file)!, "..", ".."));

    [Fact]
    public void ReadsEveryRecordedAddress()
    {
        using var file = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root(), "shared", "fixtures", "core", "links.json")));
        var cases = file.RootElement.GetProperty("cases").EnumerateArray().ToList();
        Assert.True(cases.Count > 40);
        foreach (var item in cases)
        {
            var address = item.GetProperty("address").GetString()!;
            string? path = item.TryGetProperty("path", out var p) && p.ValueKind == JsonValueKind.String ? p.GetString() : null;
            bool? exact = item.TryGetProperty("exact", out var e) && e.ValueKind is JsonValueKind.True or JsonValueKind.False ? e.GetBoolean() : null;
            var link = AppLink.Parse(address);
            Assert.True(path == link?.Page.Path, $"{address}: {link?.Page.Path ?? "null"}, recorded {path ?? "null"}");
            Assert.True(exact == link?.IsExact, $"{address}: exact {link?.IsExact}, recorded {exact}");
        }
    }

    [Fact]
    public void EveryPageTheFormatListsReadsBackAsItself()
    {
        using var format = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root(), "formats", "links.json")));
        var root = format.RootElement;
        Assert.Equal(AppLink.Scheme, root.GetProperty("scheme").GetString());
        Assert.Equal(AppLink.WebHost, root.GetProperty("webHost").GetString());
        Assert.True(AppLink.Claimed.SetEquals(root.GetProperty("claimed").EnumerateArray().Select(x => x.GetString()!)));
        Assert.True(AppLink.WebHosts.SetEquals(root.GetProperty("otherHosts").EnumerateArray().Select(x => x.GetString()!).Append(AppLink.WebHost)));
        var names = root.GetProperty("listNames").EnumerateObject().Where(x => x.Name != "description").ToDictionary(x => x.Name, x => x.Value.GetString()!);
        Assert.Equal(AppLink.ListNames.OrderBy(x => x.Key), names.OrderBy(x => x.Key));
        var pages = root.GetProperty("pages").EnumerateArray().ToList();
        Assert.Equal(15, pages.Count);
        foreach (var page in pages)
        {
            var example = page.GetProperty("example").GetString()!;
            foreach (var address in new[] { $"https://opengrind.dev/{example}", $"opengrind://{example}" })
            {
                var link = AppLink.Parse(address);
                Assert.NotNull(link);
                Assert.True(link.IsExact, address);
                // `topics` alone is Explore, which writes itself as `questions`.
                Assert.Equal(example == "topics" ? "questions" : example, link.Page.Path);
            }
        }
    }

    [Fact]
    public void AListTheSiteRenamedOpensByEitherIDAndWritesTheSites()
    {
        foreach (var (site, catalog) in AppLink.ListNames)
        {
            Assert.Equal(new AppLink.PageType.List(catalog), AppLink.Parse($"https://opengrind.dev/lists/{site}")?.Page);
            Assert.Equal(new AppLink.PageType.List(catalog), AppLink.Parse($"opengrind://lists/{catalog}")?.Page);
            Assert.Equal($"lists/{site}", new AppLink.PageType.List(catalog).Path);
        }
    }

    [Fact]
    public void APageWritesTheAddressesThatReadBackAsIt()
    {
        AppLink.PageType[] pages =
        [
            new AppLink.PageType.Home(), new AppLink.PageType.Question("two-sum"), new AppLink.PageType.Questions(null), new AppLink.PageType.Questions("sql"),
            new AppLink.PageType.Track("dynamic-programming"), new AppLink.PageType.Topic("dynamic-programming", "knapsack"), new AppLink.PageType.Companies(),
            new AppLink.PageType.Company("google", null, null), new AppLink.PageType.Company("google", "swe", null), new AppLink.PageType.Company("google", "swe", "senior"),
            new AppLink.PageType.Lists(), new AppLink.PageType.List("dsa-essential-150"), new AppLink.PageType.Experiences(), new AppLink.PageType.Experience(42),
            new AppLink.PageType.Share(),
        ];
        foreach (var page in pages)
        {
            Assert.Equal(new AppLink(page), AppLink.Parse(page.AppAddress));
            if (page is not AppLink.PageType.Home) Assert.Equal(new AppLink(page), AppLink.Parse(page.WebAddress));
        }
        Assert.Equal("https://opengrind.dev/companies/google/swe/senior", new AppLink.PageType.Company("google", "swe", "senior").WebAddress);
        Assert.Equal("opengrind://q/two-sum", new AppLink.PageType.Question("two-sum").AppAddress);
    }
}
