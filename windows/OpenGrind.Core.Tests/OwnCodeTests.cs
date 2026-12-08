namespace OpenGrind.Core.Tests;

/// The candidate's own lines are their code less the starter, both read the same way, with no rule
/// that knows a language.
public class OwnCodeTests
{
    private const string Starter = "class Solution {\n    public int f(int[] a) {\n\n    }\n}\n";

    /// The starter itself is nobody's code, however it is indented or spaced.
    [Fact]
    public void StarterIsZero()
    {
        var respaced = Starter.Replace("    ", "\t") + "\n\n";
        Assert.Equal(0, OwnCode.Count(respaced, Starter));
    }

    /// A typed line counts, and so does a comment or a line of plan they wrote.
    [Fact]
    public void TypedLinesCount()
    {
        var one = Starter.Replace("{\n\n    }", "{\n        return a.length;\n    }");
        Assert.Equal(["return a.length;"], OwnCode.Lines(one, Starter));
        var planned = Starter.Replace("{\n\n    }", "{\n        // sort, then walk\n        -- two pointers\n    }");
        Assert.Equal(2, OwnCode.Count(planned, Starter));
    }

    /// A starter line they changed is theirs.
    [Fact]
    public void ChangedLineCounts()
    {
        var changed = Starter.Replace("int[] a", "int[] nums");
        Assert.Equal(["public int f(int[] nums) {"], OwnCode.Lines(changed, Starter));
    }

    /// Starter lines moved or pasted again stay the starter's, each taken once.
    [Fact]
    public void MovedAndRepasted()
    {
        var moved = "}\n}\npublic int f(int[] a) {\nclass Solution {\n";
        Assert.Equal(0, OwnCode.Count(moved, Starter));
        // The starter has two "}" lines: a third is theirs.
        var extra = Starter + "}\n";
        Assert.Equal(["}"], OwnCode.Lines(extra, Starter));
        var twice = Starter + Starter;
        Assert.Equal(4, OwnCode.Count(twice, Starter)); // the second copy's lines are each a line more than the starter has
    }

    /// A Build project's file headers are the app's marker, never code.
    [Fact]
    public void HeadersIgnored()
    {
        var project = "=== shelf.py ===\nclass Shelf:\n    pass\n=== book.py ===\nclass Book:\n    pass\n";
        Assert.Equal(["class Book:", "pass"], OwnCode.Lines(project, "class Shelf:\n    pass\n"));
    }

    /// With an empty starter every line that isn't blank counts.
    [Fact]
    public void NoStarter()
    {
        Assert.Equal(2, OwnCode.Count("# a note\n\nx = 1\n   \n", ""));
        Assert.Equal(7, OwnCode.Count(Fixtures.Solution, ""));
    }
}
