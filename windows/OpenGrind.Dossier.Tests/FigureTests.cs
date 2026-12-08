using System.Text;
using System.Text.Json;
using OpenGrind.Core;

namespace OpenGrind.Dossier.Tests;

/// Statement figures: what the sanitiser lets through, what the invariants say about a figure
/// that gives the approach away, and that a generated figure goes from the model's answer to
/// the dossier (or is dropped) through the real builder with a fake model.
public class FigureTests
{
    internal const string Plain = """<svg viewBox="0 0 400 100"><rect class="bar" x="10" y="10" width="20" height="80"/><text class="label" x="40" y="50">height 4</text></svg>""";

    internal static StatementFigure Figure(string svg = Plain, string caption = "Example 1 as columns.", string alt = "Four columns.") =>
        new("example-1", svg, caption, alt);

    internal static ProblemDossier DossierWith(List<StatementFigure> figures)
    {
        var dossier = Fixtures.ClosestPair.Copy();
        dossier.Figures = figures;
        return dossier;
    }

    // MARK: - Sanitiser

    /// a themed figure passes untouched in meaning, written back out clean
    [Fact]
    public void CleanFigurePasses()
    {
        var result = FigureSanitizer.Sanitize(Plain);
        Assert.Empty(result.Problems);
        Assert.Empty(result.StyleProblems);
        Assert.Equal(["height 4"], result.Text);
        var clean = Assert.IsType<string>(result.Clean);
        Assert.StartsWith("""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 400 100">""", clean);
        Assert.Contains("""<rect class="bar" height="80" width="20" x="10" y="10"></rect>""", clean);
    }

    public static TheoryData<string, string, string> UnsafeCases => new()
    {
        { """<svg viewBox="0 0 1 1"><script>alert(1)</script></svg>""", "<script>", "alert" },
        { """<svg viewBox="0 0 1 1"><foreignObject><div>hi</div></foreignObject></svg>""", "<foreignObject>", "div" },
        { """<svg viewBox="0 0 1 1" onload="alert(1)"><rect/></svg>""", "event handler", "onload" },
        { """<svg viewBox="0 0 1 1"><a href="https://example.com"><text>x</text></a></svg>""", "<a>", "example.com" },
        { """<svg viewBox="0 0 1 1" xmlns:xlink="http://www.w3.org/1999/xlink"><use xlink:href="#a"/></svg>""", "<use>", "use" },
        { """<svg viewBox="0 0 1 1"><image href="https://example.com/x.png"/></svg>""", "<image>", "example.com" },
        { """<svg viewBox="0 0 1 1"><rect style="fill:url(https://example.com/x)"/></svg>""", "style attribute", "example.com" },
        { """<svg viewBox="0 0 1 1"><style>@import url(https://example.com/a.css);</style></svg>""", "<style>", "import" },
        { """<svg viewBox="0 0 1 1"><line marker-end="url(https://example.com/m.svg#a)"/></svg>""", "marker-end", "example.com" },
        { """<svg viewBox="0 0 1 1"><rect fill="#ff0000"/></svg>""", "fixed colour", "ff0000" },
    };

    /// anything that could run, load, link or restyle is removed and reported
    [Theory, MemberData(nameof(UnsafeCases))]
    public void UnsafeContentIsRemoved(string svg, string reason, string gone)
    {
        var result = FigureSanitizer.Sanitize(svg);
        Assert.True(result.Problems.Any(p => p.Contains(reason, StringComparison.Ordinal)), string.Join("\n", result.Problems));
        var clean = Assert.IsType<string>(result.Clean);
        Assert.DoesNotContain(gone, clean);
    }

    /// documents that aren't one plain SVG aren't drawn at all
    [Fact]
    public void UnreadableFigures()
    {
        foreach (var svg in new[]
        {
            """<!DOCTYPE svg [<!ENTITY x "boom">]><svg viewBox="0 0 1 1"><text>&x;</text></svg>""",
            """<?xml-stylesheet href="https://example.com/a.css"?><svg viewBox="0 0 1 1"/>""",
            """<html><body/></html>""",
            "<svg viewBox=\"0 0 1 1\"><rect></svg>",
        })
        {
            var result = FigureSanitizer.Sanitize(svg);
            Assert.True(result.Clean is null, svg);
            Assert.NotEmpty(result.Problems);
        }
    }

    /// size and element caps
    [Fact]
    public void Caps()
    {
        var rects = string.Concat(Enumerable.Repeat("""<rect class="bar" x="1" y="1" width="1" height="1"/>""", 700));
        var result = FigureSanitizer.Sanitize("""<svg viewBox="0 0 1 1">""" + rects + "</svg>");
        Assert.Contains(result.Problems, p => p.Contains("KB", StringComparison.Ordinal));
        Assert.Contains(result.Problems, p => p.Contains("elements", StringComparison.Ordinal));
    }

    /// a class the app doesn't theme is a style problem, not a safety one
    [Fact]
    public void UnthemedClass()
    {
        var result = FigureSanitizer.Sanitize("""<svg viewBox="0 0 1 1"><rect class="bar heap-node"/></svg>""");
        Assert.Empty(result.Problems);
        Assert.Equal(["""class "heap-node" isn't one the app themes"""], result.StyleProblems);
    }

    // MARK: - Invariants

    /// the invariants turn an unsafe or unlabelled figure into errors
    [Fact]
    public void InvariantsReportFigures()
    {
        var unsafeFigure = Figure("""<svg viewBox="0 0 1 1"><script>x()</script></svg>""");
        var issues = DossierInvariants.Check(DossierWith([unsafeFigure, Figure(alt: "")]));
        Assert.Contains(issues, i => i.Code == VerificationReport.Code.UnsafeFigure && i.Severity == VerificationReport.Severity.Error && i.Message.Contains("<script>", StringComparison.Ordinal));
        Assert.Contains(issues, i => i.Code == VerificationReport.Code.DuplicateID && i.Subject == "example-1");
        Assert.Contains(issues, i => i.Code == VerificationReport.Code.Figure && i.Severity == VerificationReport.Severity.Error && i.Message.Contains("alt text", StringComparison.Ordinal));
        Assert.Empty(DossierInvariants.Check(DossierWith([Figure()])).Where(i => i.Severity == VerificationReport.Severity.Error));
    }

    /// The rule: a figure shows the input and what is asked, never the technique.
    /// a figure's words may not name the technique or a neverReveal phrase
    [Fact]
    public void FiguresDontLeak()
    {
        // closest-pair-sum's neverReveal: "two pointers", "sort the array first".
        (StatementFigure, string)[] cases =
        [
            (Figure(caption: "Two pointers walking inward."), "two pointers"),
            (Figure(alt: "Sort the array first, then scan."), "sort the array first"),
            (Figure("""<svg viewBox="0 0 1 1"><text class="label">min-heap of size k</text></svg>"""), "heap"),
            (Figure("""<svg viewBox="0 0 1 1"><g aria-label="the dp table"><rect class="bar"/></g></svg>"""), "table"),
            (Figure(caption: "The stack after each step."), "stack"),
        ];
        foreach (var (figure, word) in cases)
        {
            var issues = DossierInvariants.Check(DossierWith([figure]));
            Assert.True(
                issues.Any(i => i.Code == VerificationReport.Code.RevealsInsight && i.Severity == VerificationReport.Severity.Error && i.Message.Contains(word, StringComparison.Ordinal)),
                $"{word}: {string.Join("\n", issues.Select(i => i.Description))}");
        }
    }

    /// a technique word the problem itself says is no leak
    [Fact]
    public void ProblemsOwnWordsAreFine()
    {
        var dossier = DossierWith([Figure(caption: "The stack of plates in example 1.")]);
        dossier.Statement += " Plates are kept in a stack.";
        Assert.DoesNotContain(DossierInvariants.Check(dossier), i => i.Code == VerificationReport.Code.RevealsInsight);
    }

    // MARK: - Decoding

    /// dossiers from before figures load; a figure missing its words still decodes
    [Fact]
    public void LenientDecoding()
    {
        var old = DossierJSON.Encode(Fixtures.ClosestPair);
        Assert.DoesNotContain("figures", Encoding.UTF8.GetString(old));
        Assert.Empty(DossierJSON.DecodeDossier(old).StatementFigures);

        var bare = JsonSerializer.Deserialize("""{"svg": "<svg/>"}""", CoreJson.Default.StatementFigure)!;
        Assert.True(bare.Id.Length == 0 && bare.Caption.Length == 0 && bare.Alt.Length == 0);
    }

    /// figures survive the file format, written after the constraints
    [Fact]
    public void FileRoundTrip()
    {
        var dossier = DossierWith([Figure()]);
        var text = Encoding.UTF8.GetString(DossierJSON.Encode(dossier));
        var constraints = text.IndexOf("\"constraints\"", StringComparison.Ordinal);
        var figures = text.IndexOf("\"figures\"", StringComparison.Ordinal);
        var signature = text.IndexOf("\"signature\"", StringComparison.Ordinal);
        Assert.True(constraints >= 0 && figures >= 0 && signature >= 0);
        Assert.True(constraints < figures && figures < signature);
        Same.As(dossier, DossierJSON.DecodeDossier(Encoding.UTF8.GetBytes(text)));
    }

    // MARK: - Generated figures

    /// the schema asks for figures
    [Fact]
    public void SchemaHasFigures()
    {
        var properties = Assert.IsType<JSONValue.Object>(DossierSchema.Dossier["properties"]).Value;
        Assert.True(properties.ContainsKey("figures"));
    }

    // MARK: - Bundled

    /// every bundled problem has a clean, themed figure that gives nothing away
    [Fact]
    public void BundledFigures()
    {
        BuiltCatalog.Need();
        var dossiers = BuiltCatalog.EachDossier(false, d => (d.Id, Figures: d.StatementFigures.Count));
        Assert.True(ProblemLibraryTests.BundledIDs.ToHashSet().IsSubsetOf(dossiers.Select(d => d.Id)));
        foreach (var dossier in dossiers)
        {
            // The five ported problems carry one hand-drawn SVG each. Container With Most Water's second figure, which drew
            // the answer before the lesson reached it, was taken out.
            if (ProblemLibraryTests.BundledIDs.Contains(dossier.Id))
                Assert.True(dossier.Figures == 1, dossier.Id);
        }
        NeverRevealTests.ExpectNoIssues(CatalogSafety.Rule.Figures);
    }
}
