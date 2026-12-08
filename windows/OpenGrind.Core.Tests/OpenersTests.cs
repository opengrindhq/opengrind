namespace OpenGrind.Core.Tests;

/// 44% of the interviewer's lines opened with "Okay" in eight recorded sessions.
public class OpenersTests
{
    [Fact]
    public void ARepeatedOpenerIsSwappedForAnUnusedOne()
    {
        string[] recent = ["Okay. What's your first idea?", "Okay, and the space?"];
        var varied = Openers.Vary("Okay. What about an empty list?", recent);
        Assert.False(varied.ToLowerInvariant().StartsWith("okay"));
        Assert.EndsWith(". What about an empty list?", varied);
        Assert.False(varied.StartsWith("Right"), "Right says they're right");
    }

    [Fact]
    public void AFreshOpenerIsKept()
    {
        Assert.Equal("Hmm. What does the sort cost?", Openers.Vary("Hmm. What does the sort cost?", ["Okay. Go on.", "Got it. And then?"]));
        Assert.Equal("What does the sort cost?", Openers.Vary("What does the sort cost?", ["What does it cost?"]));
    }

    [Fact]
    public void OnlyTheLastTwoLinesCount()
    {
        string[] recent = ["Okay. One.", "Hmm. Two.", "I see. Three."];
        Assert.Equal("Okay. Four.", Openers.Vary("Okay. Four.", recent));
    }

    [Fact]
    public void SpellingsOfTheSameReactionCountAsTheSame()
    {
        Assert.False(Openers.Vary("OK, and the edge cases?", ["Okay. Go on."]).StartsWith("OK"));
        Assert.False(Openers.Vary("Mm-hmm. Keep going.", ["Mm-hm. And then?"]).ToLowerInvariant().StartsWith("mm"));
    }

    [Fact]
    public void MmHmCountsAsOkayBecauseThatIsHowItIsSaid()
    {
        var varied = Openers.Vary("Mm-hm. Keep going.", ["Okay. And then?"]);
        Assert.True(!varied.ToLowerInvariant().StartsWith("mm") && !varied.ToLowerInvariant().StartsWith("okay"));
        Assert.False(Openers.Vary("Okay. Go on.", ["Mhm. And then?"]).ToLowerInvariant().StartsWith("okay"));
    }

    [Fact]
    public void AWordThatOnlyStartsLikeAnOpenerIsLeftAlone()
    {
        Assert.Equal("Surely there's a faster way?", Openers.Vary("Surely there's a faster way?", ["Sure. Go ahead."]));
        Assert.Equal("Rightmost index first?", Openers.Vary("Rightmost index first?", ["Right. And then?"]));
    }

    [Fact]
    public void TheCommaFormKeepsItsComma()
    {
        var varied = Openers.Vary("Okay, so what's the loop doing?", ["Okay. Go on."]);
        Assert.EndsWith(", so what's the loop doing?", varied);
    }
}
