using System.Runtime.CompilerServices;
using OpenGrind.Core;
using OpenGrind.Data;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// Every question the bundled catalog lists opens its page: read the way the page reads it (`QuestionPageSource`), a Codebase question as one,
/// with its brief in each of its languages, and every other kind as a catalog question.
public class QuestionPageLoadTests
{
    private static string Here([CallerFilePath] string path = "") => path;

    [Fact]
    public void EveryListedQuestionLoadsTheWayItsPageDoes()
    {
        var root = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Here())!, "..", ".."));
        // The Mac's bundle folder, the one copy; made by mac/scripts/bundle-shards.sh, so not in a fresh checkout.
        var shards = Path.Combine(root, "mac", "Sources", "OpenGrindData", "Resources", "Shards");
        Assert.SkipUnless(File.Exists(Path.Combine(shards, "latest.json")), "no bundle: run mac/scripts/bundle-shards.sh");
        var server = ServerConfig.Decode(File.ReadAllBytes(Path.Combine(root, "formats", "server.json"))) ?? throw new InvalidOperationException("no server file");
        var temp = Path.Combine(Path.GetTempPath(), "opengrind-pages-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temp);
        try
        {
            var config = new CatalogConfig(temp, server, CatalogSchema.Bundled(), ShardRules.Bundled(), new BundledShards(shards));
            var file = new CatalogFile(config);
            file.EnsureUsable();
            var repo = new CatalogRepository(file, null);
            List<string> failures = [];
            List<string> codebase = [];
            var read = 0;
            foreach (var row in repo.Explore(new CatalogRepository.ExploreQuery { EveryCategory = true }))
            {
                var entry = repo.Entry(row.Id) ?? throw new InvalidOperationException($"{row.Id} is listed with no entry");
                // These open pages of their own (`PageRoute`): a story's, a card's panel, a System Design question's.
                if (entry.Domain is "behavioural" or "fundamentals" or "system-design") continue;
                read++;
                try
                {
                    switch (QuestionPageSource.Of(entry))
                    {
                        case QuestionPageSource.Codebase:
                            codebase.Add(entry.Id);
                            var question = repo.CodebaseQuestionFor(entry.Id, null);
                            foreach (var language in question.Languages.Where(l => question.Rendered(l).Statement.Length == 0))
                            {
                                failures.Add($"{entry.Id}: no brief in {RawEnum.Of(language)}");
                            }
                            break;
                        case QuestionPageSource.CatalogQuestion:
                            _ = repo.CatalogQuestionFor(entry.Id, null);
                            break;
                    }
                }
                catch (Exception error)
                {
                    failures.Add($"{entry.Id}: {error.Message}");
                }
            }
            Assert.True(read > 1_000);
            Assert.True(failures.Count == 0, $"{failures.Count} pages don't read: {string.Join("; ", failures.Take(20))}");
            Assert.True(codebase.Contains("clinic-month-end"), "an app task is read as a Codebase question");
        }
        finally
        {
            try { Directory.Delete(temp, recursive: true); } catch (IOException) { }
        }
    }
}
