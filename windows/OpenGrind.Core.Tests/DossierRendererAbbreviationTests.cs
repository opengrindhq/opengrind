namespace OpenGrind.Core.Tests;

public class DossierRendererAbbreviationTests
{
    [Fact]
    public void ShortValuesAreUnchanged()
    {
        Assert.Equal("[1,2,3]", DossierRenderer.Abbreviated(new List<JSONValue> { 1, 2, 3 }));
    }

    [Fact]
    public void LongArraysAreSummarised()
    {
        JSONValue big = Enumerable.Range(0, 20_000).Select(i => (JSONValue)i).ToList();
        var text = DossierRenderer.Abbreviated(big);
        Assert.StartsWith("[20000 items: 0, 1, 2, 3, 4", text);
        Assert.True(text.Length < 60);
    }

    /// A design test's arguments: the first operation's arguments hold the whole starting array.
    [Fact]
    public void NestedLargeValuesAreSummarisedToo()
    {
        JSONValue start = new List<JSONValue> { 10_000, Enumerable.Range(0, 10_000).Select(i => (JSONValue)i).ToList() };
        JSONValue opArgs = new List<JSONValue> { start }.Concat(Enumerable.Range(0, 4_800).Select(i => (JSONValue)new List<JSONValue> { i })).ToList();
        var text = DossierRenderer.Abbreviated(opArgs);
        Assert.StartsWith("[4801 items: [2 items: 10000, [10000 items: 0, 1, 2, 3, 4, …], …], [0], [1]", text);
        Assert.True(text.Length < 200);
    }

    [Fact]
    public void LongStringsAreSummarised()
    {
        var text = DossierRenderer.Abbreviated(new string('a', 500));
        Assert.EndsWith("(500 chars)", text);
    }
}

/// A dossier's fields: a deep dive's second push and figures, a lesson's steps, and safe words.
public class DossierRendererFigureFieldsTests
{
    private static ProblemDossier Dossier
    {
        get
        {
            var d = Fixtures.DesignDossier;
            d.Design!.DeepDives = [new FollowUp("What happens when the cache dies?", "It falls back.",
                figures: ["decide", "merge"], push: "It restarted at the peak. What does the first second look like?")];
            d.Clarifications = [new Clarification("How long is a code?", "Seven characters.", figures: ["hash:addresses"])];
            d.SafeWords = [new SafeWord("blocks of numbers", "the numbers a server holds")];
            d.Teaching = new TeachingNotes("", lesson: [new TeachingNotes.LessonStep("What hurts first?", "Splits reads from writes.", figures: ["diagram:start"])]);
            return d;
        }
    }

    [Fact]
    public void ATeacherSeesThePushTheFiguresTheLessonAndTheSafeWords()
    {
        var text = DossierRenderer.Render(Dossier, DossierRenderer.Audience.Teacher);
        Assert.Contains("- What happens when the cache dies?\n  Good answer: It falls back.\n  If the answer stays at the surface, push: It restarted at the peak. What does the first second look like?\n  Figures: decide, merge", text);
        Assert.Contains("  A: Seven characters.\n  Figures: hash:addresses", text);
        Assert.Contains("1. Ask: What hurts first?\n   Goal: Splits reads from writes.\n   Figures: diagram:start", text);
        Assert.Contains("- for \"blocks of numbers\": the numbers a server holds", text);
    }

    [Fact]
    public void AnInterviewerGetsThePushAndTheSafeWordsButNoFigureOrLesson()
    {
        var text = DossierRenderer.Render(Dossier, DossierRenderer.Audience.Talker);
        Assert.Contains("If the answer stays at the surface, push:", text);
        Assert.Contains("the numbers a server holds", text);
        Assert.True(!text.Contains("Figures:") && !text.Contains("Ask: What hurts first?"));
    }
}
