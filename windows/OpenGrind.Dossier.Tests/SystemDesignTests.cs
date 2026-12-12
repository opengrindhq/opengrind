using System.Text;
using OpenGrind.Core;

namespace OpenGrind.Dossier.Tests;

public class SystemDesignListingTests
{
    private static readonly List<SystemDesignListing> Listing =
    [
        new("hld-ride-sharing", "Ride Sharing", ["Uber", "Lyft"], "hld", "maps", SystemDesignDifficulty.Hard, hasSolution: true),
        new("hld-url-shortener", "URL Shortener", ["TinyURL"], "hld", "building", SystemDesignDifficulty.Easy),
        new("hld-stock-exchange", "Stock Exchange", track: "hld", category: "money", difficulty: SystemDesignDifficulty.Expert),
        new("lld-parking-lot", "Parking Lot", track: "lld", category: "apps", difficulty: SystemDesignDifficulty.Easy),
        new("ml-churn", "Churn Prediction", track: "ml", category: "forecast", difficulty: SystemDesignDifficulty.Medium),
    ];

    /// No filter lists everything, easiest first and by title within a level.
    [Fact]
    public void Order()
    {
        var rows = new SystemDesignFilter().Apply(Listing);
        Assert.Equal(["lld-parking-lot", "hld-url-shortener", "ml-churn", "hld-ride-sharing", "hld-stock-exchange"], rows.Select(r => r.Id));
        Assert.False(new SystemDesignFilter().IsFiltering);
    }

    /// Expert is a level of its own, and levels combine.
    [Fact]
    public void Levels()
    {
        Assert.Equal(["hld-stock-exchange"], new SystemDesignFilter(difficulties: [SystemDesignDifficulty.Expert]).Apply(Listing).Select(r => r.Id));
        Assert.Equal(2, new SystemDesignFilter(difficulties: [SystemDesignDifficulty.Hard, SystemDesignDifficulty.Expert]).Apply(Listing).Count);
        Assert.Equal(["Easy", "Medium", "Hard", "Expert"], Enum.GetValues<SystemDesignDifficulty>().Select(d => d.Title));
    }

    /// A track narrows, and works with a level.
    [Fact]
    public void Tracks()
    {
        Assert.Equal(3, new SystemDesignFilter(track: "hld").Apply(Listing).Count);
        Assert.Equal(["hld-url-shortener"], new SystemDesignFilter(track: "hld", difficulties: [SystemDesignDifficulty.Easy]).Apply(Listing).Select(r => r.Id));
        Assert.Empty(new SystemDesignFilter(track: "genai").Apply(Listing));
    }

    /// Search matches the title and the other names, ignoring case and accents, every word.
    [Fact]
    public void Search()
    {
        Assert.Equal(["hld-ride-sharing"], new SystemDesignFilter(search: "uber").Apply(Listing).Select(r => r.Id));
        Assert.Equal(["hld-url-shortener"], new SystemDesignFilter(search: "TINY").Apply(Listing).Select(r => r.Id));
        Assert.Equal(["hld-stock-exchange"], new SystemDesignFilter(search: "stock exch").Apply(Listing).Select(r => r.Id));
        Assert.Empty(new SystemDesignFilter(search: "stock uber").Apply(Listing));
        Assert.Equal(5, new SystemDesignFilter(search: "  ").Apply(Listing).Count);
        Assert.False(new SystemDesignFilter(search: "  ").IsFiltering);
    }

    /// Tracks are shown in the order of the catalog, an unknown one last.
    [Fact]
    public void TrackOrder()
    {
        var tracks = new[] { "mobile", "xyz", "hld", "ml" }.ToDictionary(t => t, t => new SystemDesignIndex.Track(t.ToUpperInvariant(), []));
        var index = new SystemDesignIndex(tracks, []);
        Assert.Equal(["hld", "ml", "mobile", "xyz"], index.OrderedTracks.Select(t => t.Id));
        Assert.True(index.TrackName("hld") == "HLD" && index.TrackName("none") == "none");
    }
}

/// The six solutions in the built catalog (`scripts/bundle-catalog.sh` writes `build/catalog`).
public class BuiltSystemDesignTests
{
    private static ProblemLibrary Library => BuiltCatalog.Library();

    private static void Need() =>
        TestInputs.Require(File.Exists(Path.Combine(BuiltCatalog.Directory, "system-design.json")), "the built catalog", "mac/scripts/bundle-catalog.sh");

    /// The listing has every question, four levels, and the tracks
    [Fact]
    public void Listing()
    {
        Need();
        var index = Assert.IsType<SystemDesignIndex>(Library.SystemDesignIndex());
        Assert.True(index.Questions.Count >= 436);
        Assert.True(index.Questions.Count(q => q.HasSolution) >= 6);
        Assert.Equal(Enum.GetValues<SystemDesignDifficulty>().ToHashSet(), index.Questions.Select(q => q.Difficulty).ToHashSet());
        Assert.Equal("hld", index.OrderedTracks.First().Id);
        foreach (var q in index.Questions)
            Assert.True(index.Tracks.GetValueOrDefault(q.Track)?.Categories.ContainsKey(q.Category) == true, $"{q.Id} has an unknown category");
        Assert.Equal(index.Questions.Count, index.Questions.Select(q => q.Id).Distinct().Count());
    }

    /// Every solution is a finished page: its steps in order, no placeholder left, nothing that loads
    [Fact]
    public void Solutions()
    {
        Need();
        var index = Assert.IsType<SystemDesignIndex>(Library.SystemDesignIndex());
        // Build questions share the listing but are pages of their own, tested in the Build suites.
        foreach (var listing in index.Questions.Where(l => l.HasSolution && l.Track != "lld"))
        {
            var q = Library.SystemDesignQuestion(listing.Id);
            var chapter = Assert.IsType<SystemDesignChapterHTML>(q.Chapter);
            // Five steps, or more for a question written as a story: its question, its steps and what follows them.
            var steps = chapter.Steps.Select(s => s.StepNumber).ToList();
            Assert.True(steps.Count >= 5, $"{listing.Id} has {steps.Count} steps");
            Assert.Equal(Enumerable.Range(1, steps.Count).ToList(), steps);
            var html = string.Concat(chapter.Steps.Select(s => s.Html));
            Assert.False(html.Contains("{{", StringComparison.Ordinal), $"{listing.Id} has an unreplaced number");
            // A story's pictures may be drawn by hand, as class "sd sketch".
            Assert.True(html.Contains("<svg class=\"sd", StringComparison.Ordinal), $"{listing.Id} has no figure");
            Assert.True(!html.Contains("<script", StringComparison.Ordinal) && !html.Contains(" src=", StringComparison.Ordinal));
        }
    }

    /// A question without a solution opens with its statement alone
    [Fact]
    public void StatementOnly()
    {
        Need();
        var index = Assert.IsType<SystemDesignIndex>(Library.SystemDesignIndex());
        var listing = index.Questions.First(l => !l.HasSolution);
        var q = Library.SystemDesignQuestion(listing.Id);
        Assert.True(q.Chapter is null && q.Statement.Length > 0);
        Assert.ThrowsAny<ProblemLibraryError>(() => Library.SystemDesignQuestion("no-such-question"));
    }
}

public class SystemDesignRoomTests
{
    private const string Json = """
        {"id":"hld-sample","title":"Sample","track":"hld","category":"x","difficulty":"expert","statement":"Design it.","domain":"system-design",
         "dossier":{"scale":["A million a day."],"clarifications":[{"question":"q","answer":"a","volunteer":false}],
          "approaches":[{"id":"a","name":"Simple","idea":"i","keyInsight":"k"},{"id":"b","name":"Strong","idea":"i","keyInsight":"k","strong":true,"commonMistakes":["m"]}],
          "wrongApproaches":[{"id":"w","idea":"i","whyWrong":"y","counterexample":"c","probe":"p"}],
          "hints":[{"level":1,"text":"t","when":"w"}],"deepDives":[{"question":"q","goodAnswer":"g"}],"followUps":[{"question":"q","goodAnswer":"g"}],
          "rubric":[{"dimension":"deepDive","strong":"s","weak":"w"}],"neverReveal":["secret"],"interviewerNotes":"notes",
          "teaching":{"intuition":"i"},"referenceDesign":"the design","commonMistakes":["forgot"],"vocabulary":["cache"]}}
        """;

    /// A question's dossier becomes one the engine can run: nothing to run, level kept.
    [Fact]
    public void Conversion()
    {
        var question = SystemDesignQuestion.Decode(Encoding.UTF8.GetBytes(Json));
        var dossier = Assert.IsType<ProblemDossier>(question.InterviewDossier(trackName: "High-level design"));
        Assert.True(dossier.IsDesign && dossier.Format == SessionFormat.SystemDesign);
        Assert.True(dossier.Tests.Count == 0 && dossier.Examples.Count == 0);
        Assert.Equal(Difficulty.Hard, dossier.Difficulty);  // a session's record has three levels
        Assert.Equal("expert", dossier.Design?.Level);
        Assert.Equal("High-level design", dossier.Design?.Track);
        Assert.Equal(["b"], dossier.SolutionLadder.Where(s => s.Optimal).Select(s => s.Id));
        Assert.Contains("forgot", dossier.InterviewerNotes);
        Assert.Equal(45, dossier.TimePlan.Total);
        Assert.Equal("i", dossier.Teaching?.Intuition);
    }

    /// A question with no dossier has no rooms.
    [Fact]
    public void None()
    {
        const string plain = """{"id":"hld-a","title":"A","track":"hld","category":"x","difficulty":"easy","statement":"s"}""";
        var question = SystemDesignQuestion.Decode(Encoding.UTF8.GetBytes(plain));
        Assert.Null(question.InterviewDossier());
        Assert.False(new SystemDesignListing("a", "A", track: "hld", category: "x", difficulty: SystemDesignDifficulty.Easy, modes: ["practice"]).HasRooms);
        Assert.True(new SystemDesignListing("a", "A", track: "hld", category: "x", difficulty: SystemDesignDifficulty.Easy, modes: ["practice", "learn", "interview"]).HasRooms);
        Assert.False(new SystemDesignListing("a", "A", track: "hld", category: "x", difficulty: SystemDesignDifficulty.Easy).HasRooms);  // an older listing
    }

    /// The library loads a system design question the way it loads any other
    [Fact]
    public void Library()
    {
        var root = Path.Combine(Path.GetTempPath(), $"sd-{Guid.NewGuid()}");
        try
        {
            Directory.CreateDirectory(Path.Combine(root, "q"));
            File.WriteAllBytes(Path.Combine(root, "q", "hld-sample.json"), Encoding.UTF8.GetBytes(Json));
            var library = new ProblemLibrary([root]);
            Assert.True(library.Load("hld-sample").IsDesign);
        }
        finally { try { Directory.Delete(root, recursive: true); } catch { } }
    }
}
