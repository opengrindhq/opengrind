// Ported in full.
using System.Runtime.CompilerServices;
using System.Text.Json;
using OpenGrind.App;
using OpenGrind.Core;

namespace OpenGrind.App.Tests;

/// The reference figure a design or Build report shows beside your board: the board's main figure named by its title, cut from the chapter by
/// its caption, never guessed.
public class ReferenceFigureTests
{
    private const string Figure = """<figure class="sketch"><div class="plate"><svg class="sd" viewBox="0 0 10 10" aria-label="The whole system"><g><svg class="inner"></svg></g></svg></div><figcaption><b>Figure 3.</b> The whole system</figcaption></figure>""";

    private static byte[] Page(object figures, object chapter) =>
        JsonSerializer.SerializeToUtf8Bytes(new Dictionary<string, object> { ["id"] = "q", ["board"] = new { format = 1, figures }, ["chapter"] = chapter });

    private static object Steps(params string[] html) =>
        new { steps = html.Select((h, i) => new { step = i + 1, title = "Step", minutes = "5", html = h }).ToArray() };

    private static object[] Figures(params (string Id, string? Title)[] figures) =>
        figures.Select(f => f.Title is null ? (object)new { id = f.Id } : new { id = f.Id, title = f.Title }).ToArray();

    [Fact]
    public void ADesignTakesTheBoardsDiagramABuildRoundItsClassesAnythingElseNone()
    {
        Assert.Equal("diagram", ReferenceFigure.BoardFigureID(SessionFormat.SystemDesign));
        Assert.Equal("classes", ReferenceFigure.BoardFigureID(SessionFormat.Build));
        Assert.Null(ReferenceFigure.BoardFigureID(SessionFormat.Coding));
        Assert.Null(ReferenceFigure.BoardFigureID(SessionFormat.Codebase));
    }

    [Fact]
    public void TheFigureCaptionedWithTheDiagramsTitleIsCutWholeAndItsDrawingTakenFromIt()
    {
        const string other = """<figure><div class="plate"><svg class="sd"><rect/></svg></div><figcaption><b>Figure 2.</b> A batch arrives</figcaption></figure>""";
        var data = Page(Figures(("land", "A batch arrives"), ("diagram", "The whole system")), Steps($"<p>Intro</p>{other}", $"<h2>Design</h2>{Figure}<p>After</p>"));
        var svg = ReferenceFigure.Svg(data, SessionFormat.SystemDesign);
        Assert.NotNull(svg);
        Assert.StartsWith("<svg class=\"sd\" viewBox=\"0 0 10 10\"", svg);
        Assert.True(svg.EndsWith("</svg>") && svg.Contains("""<svg class="inner"></svg></g></svg>"""), "to the drawing's own end, past one inside it");
        Assert.Equal(Figure, ReferenceFigure.Figure("The whole system", [$"x{Figure}y"]));
    }

    [Fact]
    public void ACaptionsEntitiesAreReadBeforeItIsCompared()
    {
        const string html = """<figure><svg class="sd"></svg><figcaption><b>Figure 1.</b> The game&#x27;s classes &amp; their links</figcaption></figure>""";
        var data = Page(Figures(("classes", "The game's classes & their links")), new { classic = new { parts = new[] { new { part = 1, title = "Part", html } } } });
        Assert.Equal("""<svg class="sd"></svg>""", ReferenceFigure.Svg(data, SessionFormat.Build));
        Assert.Equal("""A <b> "c" 'd'""", ReferenceFigure.Caption("<b>Figure 12.</b>  A &lt;b&gt; &quot;c&quot; &#39;d&#39; "));
    }

    [Fact]
    public void ABoardFiguresCaptionIsWhatTheChapterCaptionsItWithItsTitleOnlyWhenItHasNone()
    {
        var chapter = Steps(Figure);
        var data = Page(new object[] { new { id = "diagram", title = "Short name", caption = "The whole system" } }, chapter);
        Assert.NotNull(ReferenceFigure.Svg(data, SessionFormat.SystemDesign));
        var blank = Page(new object[] { new { id = "diagram", title = "The whole system", caption = " " } }, chapter);
        Assert.NotNull(ReferenceFigure.Svg(blank, SessionFormat.SystemDesign));
    }

    [Fact]
    public void NoBoardFigureNoTitleNoCaptionThatMatchesExactlyNoReference()
    {
        var chapter = Steps(Figure);
        Assert.Null(ReferenceFigure.Svg(Page(Figures(), chapter), SessionFormat.SystemDesign));
        Assert.Null(ReferenceFigure.Svg(Page(Figures(("diagram", null)), chapter), SessionFormat.SystemDesign));
        // A caption that only starts with the title isn't it.
        Assert.Null(ReferenceFigure.Svg(Page(Figures(("diagram", "The whole")), chapter), SessionFormat.SystemDesign));
        // A Build round looks for its classes, not a diagram.
        Assert.Null(ReferenceFigure.Svg(Page(Figures(("diagram", "The whole system")), chapter), SessionFormat.Build));
        Assert.Null(ReferenceFigure.Svg("not json"u8.ToArray(), SessionFormat.SystemDesign));
        Assert.Null(ReferenceFigure.Svg(Page(Figures(("diagram", "The whole system")), new { }), SessionFormat.SystemDesign));
    }

    [Fact]
    public void ADesignsTopShowsTheBoardTheReferenceOrBothBehindTheToggle()
    {
        Assert.Equal(DesignBoardSides.Both, DesignBoardSidesWords.Of(true, true));
        Assert.Equal(DesignBoardSides.Yours, DesignBoardSidesWords.Of(true, false));
        Assert.Equal(DesignBoardSides.Reference, DesignBoardSidesWords.Of(false, true));
        Assert.Null(DesignBoardSidesWords.Of(false, false));
        Assert.Equal("Reference", DesignBoardSidesWords.Title(DesignBoardPairSide.Reference, build: false));
        Assert.Equal("Your design", DesignBoardSidesWords.Title(DesignBoardPairSide.Yours, build: false));
        Assert.Equal("Your classes", DesignBoardSidesWords.Title(DesignBoardPairSide.Yours, build: true));
    }

    private static string Here([CallerFilePath] string path = "") => path;

    [Fact]
    public void EverySystemDesignChapterHasItsDiagram() => EveryChapterHasItsFigure("hld-*.json", "diagram", SessionFormat.SystemDesign);

    [Fact]
    public void EveryBuildChapterHasItsClasses() => EveryChapterHasItsFigure("lld-*.json", "classes", SessionFormat.Build);

    private static void EveryChapterHasItsFigure(string pattern, string id, SessionFormat format)
    {
        var folder = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Here())!, "..", "..", "mac", "build", "catalog", "q"));
        Assert.SkipUnless(Directory.Exists(folder), "the built catalog: run mac/scripts/bundle-catalog.sh");
        var files = Directory.GetFiles(folder, pattern);
        Assert.NotEmpty(files);
        var found = 0;
        foreach (var file in files)
        {
            var data = File.ReadAllBytes(file);
            using var document = JsonDocument.Parse(data);
            if (ReferenceFigure.BoardFigureTitle(id, document.RootElement) is null || !document.RootElement.TryGetProperty("chapter", out _)) continue;
            var svg = ReferenceFigure.Svg(data, format);
            Assert.True(svg is not null && svg.StartsWith("<svg") && svg.EndsWith("</svg>"), file);
            found++;
        }
        Assert.True(found > 0);
    }
}
