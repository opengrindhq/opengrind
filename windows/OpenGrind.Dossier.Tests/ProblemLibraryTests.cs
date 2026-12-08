using OpenGrind.Core;

namespace OpenGrind.Dossier.Tests;

// Problem library.
public class ProblemLibraryTests
{
    /// A fresh catalog directory under the system temp folder, removed afterwards.
    private static void WithLibrary(Action<ProblemLibrary, string> body)
    {
        var root = Path.Combine(Path.GetTempPath(), $"opengrind-library-{Guid.NewGuid()}");
        var catalog = Path.Combine(root, "catalog");
        Directory.CreateDirectory(catalog);
        try { body(new ProblemLibrary([catalog]), catalog); }
        finally { try { Directory.Delete(root, recursive: true); } catch { } }
    }

    /// the first catalog directory with a file wins; the bundle fills in the rest
    [Fact]
    public void CatalogDirectoryOrder()
    {
        var root = Path.Combine(Path.GetTempPath(), $"opengrind-library-{Guid.NewGuid()}");
        try
        {
            var downloaded = Path.Combine(root, "downloaded");
            var bundled = Path.Combine(root, "bundled");
            CatalogFixtures.Write(
                [CatalogFixtures.Question("add-up", "Add Up"), CatalogFixtures.Question("add-more", "Add More", "hard")],
                bundled);
            // The download cache has a newer index and add-up's file; add-more hasn't been opened yet.
            CatalogFixtures.Write(
                [
                    CatalogFixtures.Question("add-up", "Add Up (new)"),
                    new CatalogFixtures.QuestionType("add-more", "Add More", "hard", File: null),
                ],
                downloaded);
            var library = new ProblemLibrary([downloaded, bundled]);

            Assert.Equal(["Add Up (new)", "Add More"], library.List().Problems.Select(p => p.Title).ToList());
            Assert.Equal("Add Up (new)", library.Load("add-up").Title);
            Assert.Equal("Add More", library.Load("add-more").Title);
            Assert.Equal("bundled", Path.GetFileName(Path.GetDirectoryName(Path.GetDirectoryName(library.CatalogFile("add-more")))));
            Assert.Equal(new ProblemLibraryError.NotFound("missing"), Assert.Throws<ProblemLibraryError.NotFound>(() => library.Load("missing")));
        }
        finally { try { Directory.Delete(root, recursive: true); } catch { } }
    }

    /// a question listed without its file says it hasn't been downloaded
    [Fact]
    public void ListedButNotDownloaded() => WithLibrary((library, catalog) =>
    {
        CatalogFixtures.Write(
            [CatalogFixtures.Question("add-up", "Add Up"), new CatalogFixtures.QuestionType("add-more", "Add More", File: null)],
            catalog);
        Assert.Equal(["add-more", "add-up"], library.List().Problems.Select(p => p.Id).ToList());
        Assert.Equal("Add Up", library.Load("add-up").Title);
        Assert.Equal(new ProblemLibraryError.NotDownloaded("add-more"), Assert.Throws<ProblemLibraryError.NotDownloaded>(() => library.Load("add-more")));
        Assert.Equal(new ProblemLibraryError.NotDownloaded("add-more"), Assert.Throws<ProblemLibraryError.NotDownloaded>(() => library.CatalogQuestion("add-more")));
        Assert.Equal(new ProblemLibraryError.NotFound("missing"), Assert.Throws<ProblemLibraryError.NotFound>(() => library.CatalogQuestion("missing")));
        Assert.Equal("This question hasn't been downloaded yet. Connect to the internet to open it.", new ProblemLibraryError.NotDownloaded("add-more").Message);
    });

    /// The app ships the catalog's small files and no question: each downloads when first
    /// opened. The listing is still whole.
    /// the bundle lists every question and holds none of their files
    [Fact]
    public void BundleHasNoQuestions()
    {
        BuiltCatalog.Need();
        var bundled = BuiltCatalog.Bundled;
        Assert.True(File.Exists(Path.Combine(bundled, "index.json")), "run scripts/bundle-catalog.sh first");
        Assert.False(Directory.Exists(Path.Combine(bundled, "q")));
        foreach (var name in new[] { "manifest.json", "index.json", "topics.json", "companies.json", "lists.json" })
            Assert.True(File.Exists(Path.Combine(bundled, name)), name);
        var library = new ProblemLibrary([bundled]);
        var listed = library.List().Problems.Select(p => p.Id).Order(StringComparer.Ordinal).ToList();
        Assert.Equal(BuiltCatalog.Library().List().Problems.Select(p => p.Id).Order(StringComparer.Ordinal).ToList(), listed);
        Assert.True(BundledIDs.ToHashSet().IsSubsetOf(listed));
        foreach (var id in listed)
            Assert.Equal(new ProblemLibraryError.NotDownloaded(id), Assert.Throws<ProblemLibraryError.NotDownloaded>(() => library.Load(id)));
        // The manifest still names every question's file, so a download can be checked.
        var manifest = File.ReadAllText(Path.Combine(bundled, "manifest.json"));
        foreach (var id in listed) Assert.Contains($"\"q/{id}.json\"", manifest);
    }

    /// a Reported catalog question lists but doesn't load as a dossier
    [Fact]
    public void ReportedCatalogQuestion() => WithLibrary((library, catalog) =>
    {
        var reported = CatalogFixtures.Question("rumoured", "Rumoured") with
        {
            Status = "reported",
            File = """{"id": "rumoured", "title": "Rumoured", "summary": "", "difficulty": "easy", "topics": {"primary": "arrays"}, "status": "reported", "stub": true}""",
        };
        CatalogFixtures.Write([reported], catalog);
        Assert.Equal(["rumoured"], library.List().Problems.Select(p => p.Id).ToList());
        Assert.False(library.CatalogQuestion("rumoured").IsPlayable);
        Assert.ThrowsAny<ProblemLibraryError>(() => library.Load("rumoured"));
    });

    /// ids that aren't slugs are refused, so nothing escapes the directory
    [Fact]
    public void InvalidIDs() => WithLibrary((library, _) =>
    {
        Assert.Equal(new ProblemLibraryError.InvalidID("../escape"), Assert.Throws<ProblemLibraryError.InvalidID>(() => library.Load("../escape")));
        Assert.Equal(new ProblemLibraryError.InvalidID("../escape"), Assert.Throws<ProblemLibraryError.InvalidID>(() => library.CatalogQuestion("../escape")));
    });

    public static TheoryData<string, string> SlugCases => new()
    {
        { "Two Sum II", "two-sum-ii" }, { "  LRU   cache!! ", "lru-cache" }, { "Naïve Café", "naive-cafe" },
        { "k-th largest (stream)", "k-th-largest-stream" }, { "日本", "" }, { "closest-pair-sum", "closest-pair-sum" },
    };

    /// slugs
    [Theory, MemberData(nameof(SlugCases))]
    public void Slugs(string text, string slug) => Assert.Equal(slug, ProblemLibrary.Slug(text));

    public static readonly string[] BundledIDs =
    [
        "best-time-to-buy-and-sell-stock", "coin-change", "coin-change-ii", "container-with-most-water",
        "kth-largest-element-in-a-stream", "trapping-rain-water",
    ];

    /// Runs on the built catalog (`scripts/bundle-catalog.sh` writes it to `build/catalog`): each
    /// question must convert to a dossier and pass the static invariants.
    /// every catalog question loads and has no invariant errors
    [Fact]
    public void BundledDossiers()
    {
        BuiltCatalog.Need();
        Assert.True(File.Exists(Path.Combine(BuiltCatalog.Directory, "index.json")), "run scripts/bundle-catalog.sh first");
        var library = BuiltCatalog.Library();
        var listing = library.List();
        Assert.True(BundledIDs.ToHashSet().IsSubsetOf(listing.Problems.Select(p => p.Id)));
        foreach (var (id, errors) in BuiltCatalog.EachDossier(true, d => (d.Id, CatalogSafety.Issues(d, CatalogSafety.Rule.Invariants))))
            Assert.True(errors.Count == 0, $"{id}: [{string.Join(", ", errors)}]");
    }
}
