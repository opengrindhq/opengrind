using System.Text;
using System.Text.Json;
using OpenGrind.Core;

namespace OpenGrind.Dossier.Tests;

/// A converted question's page, as jobs/build writes it, in our own words.
public class BuildCatalogQuestionTests
{
    internal const string Page = """
        {"id": "lld-shelf", "title": "Shelf", "summary": "Hold books.", "difficulty": "easy", "domain": "build", "status": "verified",
         "topics": {"primary": "lld/apps"}, "statement": "A shelf holds books.", "formats": ["classic", "implementation", "a-later-format"],
         "signature": {"kind": "class", "name": "Shelf", "constructor": [],
           "methods": [{"name": "put", "params": [], "returns": "int", "stage": "fill", "about": "Adds a book."},
                       {"name": "take", "params": [], "returns": "int", "stage": "empty", "about": "Takes one."}]},
         "compare": {"mode": "exact"}, "hints": [],
         "build": {"scenario": {"opener": "Design a shelf.", "brief": "A shelf."},
           "requirements": [{"id": "r", "stage": "fill", "text": "t", "ask": "a", "answer": "b", "volunteer": true}],
           "stages": [{"id": "fill", "title": "Fill", "goal": "g", "minutes": {"implementation": 20}}, {"id": "empty", "title": "Empty", "goal": "g"}],
           "twists": [{"id": "tw", "say": "s", "listenFor": ["x"], "stage": "empty"}],
           "design": {"overview": "o", "classes": [{"name": "Shelf", "role": "r"}], "flows": [{"name": "f", "steps": ["s"]}], "choices": [{"choice": "c", "why": "w", "instead": "i"}]}},
         "tests": {"examples": [{"id": "fill-a", "stage": "fill", "args": {"calls": ["Shelf", "put"], "inputs": [[], []]}, "expected": [null, 1], "explain": "One book goes on."}],
                   "hidden": [{"id": "empty-a", "stage": "empty", "args": {"calls": ["Shelf", "take"], "inputs": [[], []]}, "expected": [null, 0], "covers": ["typical"]}]},
         "solutions": {"approaches": [{"id": "reference", "name": "Reference design", "idea": "o", "optimal": true,
            "code": {"python": "class Shelf: pass\n"},
            "files": {"python": {"solution.py": "class Shelf: pass\n", "books.py": "x = 1\n"}}}], "wrongApproaches": []}, "editorial": null}
        """;

    /// A coding page keeps its solution's pictures and the text that places them apart from figures and editorial, which an
    /// app released before them reads; this app reads them back together.
    [Fact]
    public void PlacedFiguresAndTextAreReadBackTogether()
    {
        const string page = """
            {"id": "q", "title": "Q", "summary": "S.", "difficulty": "easy", "topics": {"primary": "dsa/arrays"}, "statement": "S.",
             "figures": [],
             "placedFigures": [{"id": "s", "kind": "drawn", "caption": "", "alt": "", "svg": "<svg/>", "at": "statement"},
                               {"id": "walk", "kind": "drawn", "caption": "", "alt": "", "svg": "<svg/>", "at": "solution", "steps": 3}],
             "editorial": "Idea.", "editorialPlaced": "Idea.\n\n<figure data-figure=\"walk\"></figure>"}
            """;
        var q = CatalogQuestion.Decode(Encoding.UTF8.GetBytes(page));
        Assert.Equal("Idea.\n\n<figure data-figure=\"walk\"></figure>", q.SolutionText);
        Assert.Equal(["walk"], q.SolutionFigures.Select(f => f.Id).ToList());
        Assert.Equal(["s"], q.StatementFigures.Select(f => f.Id).ToList());
        Assert.Equal("Idea.", q.Editorial);  // the text without figure tags, which Sam reads
    }

    [Fact]
    public void APageBecomesARoomsDossierWithItsBlueprint()
    {
        var dossier = CatalogQuestion.Decode(Encoding.UTF8.GetBytes(Page)).Dossier();
        var build = Assert.IsType<BuildBlueprint>(dossier.Build);
        // a format this version doesn't know is dropped, never fatal
        Assert.Equal([BuildFormat.Classic, BuildFormat.Implementation], build.Formats);
        Assert.Equal(new Dictionary<string, string> { ["put"] = "fill", ["take"] = "empty" }, build.MethodStages);
        Assert.Equal("Adds a book.", build.MethodNotes["put"]);
        Assert.Equal("x = 1\n", build.Reference["python"]["books.py"]);
        Assert.Equal(["fill", "empty"], dossier.Tests.Select(t => t.Stage).ToList());
        Assert.Equal(["fill"], dossier.Examples.Select(e => e.Stage).ToList());
        Assert.Empty(dossier.StatementFigures);  // no drawing is made of a class's first example here
        Assert.Equal("class Shelf: pass\n", dossier.SolutionLadder.First().ReferencePython);  // the entry file's text
        Assert.Equal(SessionFormat.Coding, dossier.Format);
    }

    [Fact]
    public void NarrowingKeepsOnlyTheStagesReached()
    {
        var dossier = CatalogQuestion.Decode(Encoding.UTF8.GetBytes(Page)).Dossier();
        var fill = dossier.ForBuildStage("fill");
        var design = Assert.IsType<Signature.Design>(fill.Signature).Value;
        Assert.Equal(["put"], design.Methods.Select(m => m.Name).ToList());
        Assert.Equal(["fill-a"], fill.Tests.Select(t => t.Id).ToList());
    }

    /// The same page in the current form: the design keeps only its overview, and the chapter has parts for each format.
    internal static readonly string ChapterPage = MakeChapterPage();

    private static string MakeChapterPage()
    {
        var page = Page.Replace(
            """"
            "design": {"overview": "o", "classes": [{"name": "Shelf", "role": "r"}], "flows": [{"name": "f", "steps": ["s"]}], "choices": [{"choice": "c", "why": "w", "instead": "i"}]}
            """",
            """"
            "design": {"overview": "o"}
            """", StringComparison.Ordinal);
        const string chapter = """"
            "chapter": {"classic": {"parts": [{"part": "checks", "title": "What a classic round checks", "html": "<ul><li>a</li></ul>"}, {"part": "clarify", "title": "Ask before you design", "html": "<p>q</p>"}]}, "implementation": {"parts": [{"part": "checks", "title": "What an implementation round checks", "html": "<ul><li>b</li></ul>"}]}, "a-later-format": {"parts": [{"part": "checks", "title": "x", "html": "y"}]}}, "tests":
            """";
        return page.Replace("\"tests\":", chapter, StringComparison.Ordinal);
    }

    [Fact]
    public void APageWithAChapterCarriesItIntoTheBlueprint()
    {
        var dossier = CatalogQuestion.Decode(Encoding.UTF8.GetBytes(ChapterPage)).Dossier();
        var build = Assert.IsType<BuildBlueprint>(dossier.Build);
        Assert.Equal("o", build.Design.Overview);
        var chapter = Assert.IsType<BuildChapter>(build.Chapter);
        // a format this version doesn't know is never offered
        Assert.Equal([BuildFormat.Classic, BuildFormat.Implementation], chapter.Offered);
        // checks first, as the build wrote them
        Assert.Equal(["checks", "clarify"], build.ChapterParts(BuildFormat.Classic).Select(p => p.PartName).ToList());
        Assert.Empty(build.ChapterParts(BuildFormat.MachineCoding));
        // The blueprint is stored with the draft's dossier: the chapter survives a round trip.
        var data = JsonSerializer.SerializeToUtf8Bytes(build, CoreJson.Default.BuildBlueprint);
        var again = JsonSerializer.Deserialize(data, CoreJson.Default.BuildBlueprint)!;
        Assert.Equal(Encoding.UTF8.GetString(data), Encoding.UTF8.GetString(JsonSerializer.SerializeToUtf8Bytes(again, CoreJson.Default.BuildBlueprint)));
    }

    [Fact]
    public void APageWrittenAsAStoryCarriesItBesideTheChapter()
    {
        const string Story = """{"format": 1, "wayIn": "grow-by-requirement", "checkYourself": [], "map": {"figure": "classes-map", "stages": ["fill"]}, "sections": [{"id": "fill", "kind": "step", "title": "Step 1: Fill", "number": 1, "html": "", "figures": []}, {"id": "plan", "kind": "deeper", "title": "A two-hour round", "html": "", "figures": [], "formats": ["machine-coding"]}]}""";
        var question = CatalogQuestion.Decode(Encoding.UTF8.GetBytes(ChapterPage.Replace("\"chapter\":", $"\"story\": {Story}, \"chapter\":", StringComparison.Ordinal)));
        Assert.NotNull(question.Chapter);
        Assert.Equal("classes-map", question.BuildStory?.Map?.Figure);
        Assert.Equal(["fill"], question.BuildStory!.Shown("classic").Sections.Select(s => s.Id));
        Assert.Equal(["fill", "plan"], question.BuildStory.Shown("machine-coding").Sections.Select(s => s.Id));
        var chapterOnly = CatalogQuestion.Decode(Encoding.UTF8.GetBytes(
            ChapterPage.Replace("\"chapter\":", "\"story\": {\"format\": \"two\"}, \"chapter\":", StringComparison.Ordinal)));
        Assert.Null(chapterOnly.BuildStory);   // a story it can't read leaves the chapter
        Assert.NotNull(chapterOnly.Chapter);
    }

    /// A page in the old form still decodes; its old text design is dropped, and it reads as having no solution yet.
    [Fact]
    public void APageWithoutAChapterHasNoSolutionYet()
    {
        var dossier = CatalogQuestion.Decode(Encoding.UTF8.GetBytes(Page)).Dossier();
        var build = Assert.IsType<BuildBlueprint>(dossier.Build);
        Assert.Null(build.Chapter);
        Assert.Empty(build.ChapterParts(BuildFormat.Classic));
        Assert.Equal(new BuildDesign("o"), build.Design);
    }

    [Fact]
    public void TheChapterShowsTheFormatAskedForWhenItHasIt()
    {
        var part = new BuildChapter.Part("checks", "t", "h");
        var chapter = new BuildChapter(new Dictionary<BuildFormat, List<BuildChapter.Part>>
        {
            [BuildFormat.Classic] = [part], [BuildFormat.Implementation] = [part],
        });
        Assert.Equal(BuildFormat.Implementation, chapter.Format(BuildFormat.Implementation));
        Assert.Equal(BuildFormat.Classic, chapter.Format(BuildFormat.MachineCoding));  // a format it lacks falls to the first it has
        Assert.Equal(BuildFormat.Classic, chapter.Format(null));
        Assert.Null(new BuildChapter(new Dictionary<BuildFormat, List<BuildChapter.Part>>()).Format(BuildFormat.Classic));
    }

    [Fact]
    public void CodeIsShownInTheReadersLanguageOrPython()
    {
        Assert.Equal("java", BuildChapter.CodeLanguage("java"));
        Assert.Equal("python", BuildChapter.CodeLanguage("python"));
        Assert.Equal("python", BuildChapter.CodeLanguage("cpp"));  // the reference has no C++
        Assert.Equal("python", BuildChapter.CodeLanguage("javascript"));
    }
}
