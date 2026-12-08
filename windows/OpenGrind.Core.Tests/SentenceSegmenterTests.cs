namespace OpenGrind.Core.Tests;

public class SentenceSegmenterTests
{
    /// Feeds text in small pieces, the way a model streams, and collects every sentence.
    private static List<string> Segment(string text, int pieceSize = 3)
    {
        var s = new SentenceSegmenter();
        var output = new List<string>();
        var chars = Characters.Of(text);
        for (var i = 0; i < chars.Count; i += pieceSize)
        {
            output.AddRange(s.Feed(string.Concat(chars.Skip(i).Take(pieceSize))));
        }
        output.AddRange(s.Finish());
        return output;
    }

    [Fact]
    public void SplitsOnSentenceEnds()
    {
        Assert.Equal(["Okay.", "What's the complexity?", "Walk me through it!"], Segment("Okay. What's the complexity? Walk me through it!"));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(5)]
    [InlineData(50)]
    public void ResultDoesNotDependOnChunking(int pieceSize)
    {
        var text = "Right. So that's O(n log n). E.g. sorting first works, i.e. it's fine. What about 1.5 or 2.25? Done.";
        Assert.Equal(["Right.", "So that's O(n log n).", "E.g. sorting first works, i.e. it's fine.", "What about 1.5 or 2.25?", "Done."],
            Segment(text, pieceSize));
    }

    [Fact]
    public void DoesNotSplitAbbreviationsOrDecimals()
    {
        Assert.Equal(["Use e.g. a set.", "Values like 3.14 are fine."], Segment("Use e.g. a set. Values like 3.14 are fine."));
        Assert.Equal(["Compare it vs. the brute force."], Segment("Compare it vs. the brute force."));
        Assert.Equal(["Check node.next before you move."], Segment("Check node.next before you move."));
    }

    [Fact]
    public void DoesNotSplitInsideParentheses()
    {
        Assert.Equal(["Try a small case (e.g. one element. Or two) first.", "Then run it."],
            Segment("Try a small case (e.g. one element. Or two) first. Then run it."));
    }

    [Fact]
    public void SplitsAfterClosingParenAndQuotes()
    {
        Assert.Equal(["That's O(n).", "What about space?"], Segment("That's O(n). What about space?"));
        Assert.Equal(["You said \"sorted.\"", "Is it?"], Segment("You said \"sorted.\" Is it?"));
    }

    [Fact]
    public void LowercaseAfterPeriodIsNotABoundary()
    {
        Assert.Equal(["It runs in approx. three passes."], Segment("It runs in approx. three passes."));
    }

    [Fact]
    public void NewlinesSplitAndListMarkersStay()
    {
        Assert.Equal(["First line", "Second line"], Segment("First line\nSecond line"));
        Assert.Equal(["1. Sort it", "2. Scan it"], Segment("1. Sort it\n2. Scan it"));
    }

    [Fact]
    public void WaitsForTheNextWordBeforeSplittingAPeriod()
    {
        var s = new SentenceSegmenter();
        Assert.Empty(s.Feed("Okay."));
        Assert.Empty(s.Feed(" "));
        Assert.Equal(["Okay."], s.Feed("So"));
        Assert.Equal(["So"], s.Finish());
    }

    [Fact]
    public void QuestionMarkSplitsWithoutWaitingForTheNextWord()
    {
        var s = new SentenceSegmenter();
        Assert.Equal(["Is it sorted?"], s.Feed("Is it sorted? "));
    }

    [Fact]
    public void OverlongSentenceSplitsAtAClauseBreak()
    {
        var s = new SentenceSegmenter(softLimit: 80);
        var longText = "So the idea would be that we keep a running window over the array, and every time it grows past the limit we shrink it from the left side until it fits again";
        var output = s.Feed(longText);
        output.AddRange(s.Finish());
        Assert.True(output.Count >= 2);
        Assert.EndsWith(",", output[0]);
        Assert.Equal(longText, string.Join(" ", output));
    }

    [Fact]
    public void EllipsisAndRunsOfPunctuation()
    {
        Assert.Equal(["Hmm... let me see.", "Really?!", "Okay."], Segment("Hmm... let me see. Really?! Okay."));
    }
}
