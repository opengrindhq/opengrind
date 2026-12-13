namespace OpenGrind.Core.Tests;

public class TurnPolicyTests
{
    private readonly TurnPolicy policy = new();

    /// The turn-taking table for a question (the fast path).
    [Theory]
    [InlineData(0.95, Phase.Approach, 0.2)]
    [InlineData(0.85, Phase.Approach, 0.2)]
    [InlineData(0.84, Phase.Approach, 0.7)]
    [InlineData(0.5, Phase.Approach, 0.7)]
    [InlineData(0.49, Phase.Approach, 1.6)]
    [InlineData(0.1, Phase.Clarify, 1.6)]
    [InlineData(0.1, Phase.Coding, 2.5)]
    [InlineData(0.1, Phase.Testing, 2.5)]
    [InlineData(0.9, Phase.Coding, 0.2)]
    public void RequiredSilenceByScoreAndPhase(double score, Phase phase, double expected) =>
        Assert.Equal(expected, policy.RequiredSilence(score, "Is that my plan?", phase));

    /// A full stop at a high score waits the mid-score silence: Smart Turn scores sentence ends
    /// high mid-explanation. Below the high band, statements and questions are treated alike.
    [Theory]
    [InlineData("That's my plan.", 0.95, 0.7)]
    [InlineData("That's my plan!", 0.9, 0.7)]
    [InlineData("Is that my plan?", 0.95, 0.2)]
    [InlineData("that's my plan", 0.95, 0.2)]
    [InlineData("That's my plan.", 0.6, 0.7)]
    [InlineData("That's my plan.", 0.3, 1.6)]
    public void StatementsAtAHighScoreWaitTheMidScoreSilence(string text, double score, double expected) =>
        Assert.Equal(expected, policy.RequiredSilence(score, text, Phase.Approach));

    [Fact]
    public void TheStatementRuleFollowsTheSensitivityAndCanBeTurnedOff()
    {
        var snappy = new TurnPolicy { MidScoreSilence = 0.45 };
        Assert.Equal(0.45, snappy.RequiredSilence(0.95, "Okay.", Phase.Approach));
        var off = new TurnPolicy { StatementsWaitForMidScoreSilence = false };
        Assert.Equal(0.2, off.RequiredSilence(0.95, "Okay.", Phase.Approach));
        Assert.False(policy.EndsStatement("Wait..."));
        Assert.True(policy.EndsStatement("Done."));
    }

    [Fact]
    public void UnknownScoreCountsAsLow() => Assert.Equal(1.6, policy.RequiredSilence(null, "Okay.", Phase.Approach));

    [Fact]
    public void ContinuationAddsPenalty()
    {
        Assert.True(Math.Abs(policy.RequiredSilence(0.9, "so we sort it in", Phase.Approach) - 1.0) < 1e-9);
        Assert.True(Math.Abs(policy.RequiredSilence(0.2, "I think what it is", Phase.Coding) - 3.3) < 1e-9);
    }

    /// A recorded interview: "Then we" got a new question 4 s later, "We" a repeated one.
    [Theory]
    [InlineData("Then we")]
    [InlineData("We")]
    [InlineData("So")]
    [InlineData("because")]
    [InlineData("and")]
    [InlineData("I'd keep…")]
    [InlineData("I’d")]
    [InlineData("so it goes to the")]
    [InlineData("Then we.")]
    [InlineData("I would, um")]
    [InlineData("We don't do anything, but if it's bigger, then")]
    [InlineData("so the idea is,")]
    [InlineData("Okay, so.")]
    public void MidThoughtWaitsLong(string text)
    {
        Assert.True(policy.EndsMidThought(text));
        Assert.Equal(12, policy.RequiredSilence(0.97, text, Phase.Approach));
        Assert.Equal(12, policy.RequiredSilence(0.1, text, Phase.Coding));
    }

    /// Words that can end a finished sentence keep the short penalty.
    [Theory]
    [InlineData("I know what it is.")]
    [InlineData("That's the one I was thinking of.")]
    [InlineData("It depends on when.")]
    [InlineData("Then we're done.")]
    [InlineData("So that's it?")]
    [InlineData("Is it sorted or?")]
    [InlineData("I'd use a heap.")]
    [InlineData("let me think")]
    public void FinishedSentencesAreNotMidThought(string text)
    {
        Assert.False(policy.EndsMidThought(text));
        Assert.True(policy.RequiredSilence(0.2, text, Phase.Approach) < 3);
    }

    [Theory]
    [InlineData("so I loop and")]
    [InlineData("then we, um")]
    [InlineData("because")]
    [InlineData("and then I take the")]
    [InlineData("it's kind of")]
    [InlineData("let me think")]
    [InlineData("I would compare it with")]
    [InlineData("so the idea is,")]
    [InlineData("wait —")]
    [InlineData("maybe...")]
    public void Continuations(string text) => Assert.True(policy.EndsWithContinuation(text));

    [Theory]
    [InlineData("That's my approach.")]
    [InlineData("Can the list be empty?")]
    [InlineData("I think that's it")]
    [InlineData("Done")]
    [InlineData("Is it sorted or?")]
    [InlineData("")]
    public void NotContinuations(string text) => Assert.False(policy.EndsWithContinuation(text));

    [Fact]
    public void EndOfTurnDecision()
    {
        Assert.False(policy.IsEndOfTurn(0.6, 0.6, "Yes.", Phase.Approach));
        Assert.True(policy.IsEndOfTurn(0.7, 0.6, "Yes.", Phase.Approach));
        Assert.False(policy.IsEndOfTurn(2.4, 0.3, "Yes.", Phase.Coding));
        Assert.True(policy.IsEndOfTurn(2.5, 0.3, "Yes.", Phase.Coding));
    }

    [Fact]
    public void SpeculativeStart()
    {
        Assert.True(policy.ShouldStartSpeculatively(0.6, "Can it be empty?", Phase.Clarify));
        Assert.False(policy.ShouldStartSpeculatively(0.59, "Can it be empty?", Phase.Clarify));
        Assert.False(policy.ShouldStartSpeculatively(0.9, "so I take the", Phase.Clarify));
        Assert.False(policy.ShouldStartSpeculatively(null, "Done.", Phase.Clarify));
        Assert.False(policy.ShouldStartSpeculatively(0.9, "  ", Phase.Clarify));
    }

    [Fact]
    public void ThinkingTimeRequests()
    {
        Assert.True(policy.AsksForThinkingTime("Okay, let me think about this."));
        Assert.True(policy.AsksForThinkingTime("Give me a minute."));
        Assert.True(policy.AsksForThinkingTime("Hold on, one sec."));
        Assert.False(policy.AsksForThinkingTime("I think it's linear."));
        Assert.False(policy.AsksForThinkingTime("Let me see the example again: what is k?"));
        Assert.False(policy.AsksForThinkingTime("Um, so over what span. Let me think. The window is six buckets, so it's really fifty to sixty seconds, and I don't think that's a real per-minute guarantee."));   // a whole answer after it asks for no time
    }
}

public class BargeInPolicyTests
{
    private readonly BargeInPolicy policy = new();
    private const string Line = "So the first thing to notice is that the numbers can repeat.";

    [Fact]
    public void BackchannelsNeverTakeOver()
    {
        foreach (var text in new[] { "mm-hm", "yeah", "okay", "right", "sure", "got it", "uh-huh", "okay yeah right", "I see", "makes sense" })
        {
            Assert.Equal(BargeInPolicy.Decision.Backchannel, policy.Decide(OutputRoute.Speakers, 2, text, Line));
            Assert.Equal(BargeInPolicy.Decision.Backchannel, policy.Decide(OutputRoute.Headphones, 2, text, Line));
            Assert.True(policy.IsBackchannel(text));
        }
    }

    [Fact]
    public void SpeakersNeedTwoNovelWordsAndTime()
    {
        Assert.Equal(BargeInPolicy.Decision.KeepListening, policy.Decide(OutputRoute.Speakers, 1, "wait", Line));
        Assert.Equal(BargeInPolicy.Decision.KeepListening, policy.Decide(OutputRoute.Speakers, 0.3, "wait negative", Line));
        Assert.Equal(BargeInPolicy.Decision.TakeOver, policy.Decide(OutputRoute.Speakers, 0.4, "wait negative", Line));
    }

    [Fact]
    public void EchoOfTheInterviewersLineIsIgnoredOnSpeakers()
    {
        Assert.Equal(BargeInPolicy.Decision.Echo, policy.Decide(OutputRoute.Speakers, 1, "the numbers can repeat", Line));
        Assert.Equal(BargeInPolicy.Decision.Echo, policy.Decide(OutputRoute.Unknown, 1, "numbers repeat", Line));
        // One novel word among echoes is not enough on speakers.
        Assert.Equal(BargeInPolicy.Decision.KeepListening, policy.Decide(OutputRoute.Speakers, 1, "the numbers sorted", Line));
    }

    /// A recorded Learn session: "all the days up to and including" came back as
    /// "all the ways out" and stopped the line.
    [Fact]
    public void AMisheardEchoIsStillTheLines()
    {
        var line = "\"So far\" just means all the days up to and including today.";
        Assert.Equal(BargeInPolicy.Decision.KeepListening, policy.Decide(OutputRoute.Speakers, 1.6, "all the ways out", line));
        Assert.Equal(BargeInPolicy.Decision.Echo, policy.Decide(OutputRoute.Speakers, 1, "all the ways", line));
    }

    [Fact]
    public void HeadphonesAreQuicker()
    {
        Assert.Equal(BargeInPolicy.Decision.KeepListening, policy.Decide(OutputRoute.Headphones, 0.2, "wait", Line));
        Assert.Equal(BargeInPolicy.Decision.TakeOver, policy.Decide(OutputRoute.Headphones, 0.25, "wait", Line));
        // No echo guard on headphones: repeating a word of the line is real speech.
        Assert.Equal(BargeInPolicy.Decision.TakeOver, policy.Decide(OutputRoute.Headphones, 0.3, "repeat", Line));
    }

    [Fact]
    public void NoWordsYetMeansKeepListening()
    {
        Assert.Equal(BargeInPolicy.Decision.KeepListening, policy.Decide(OutputRoute.Headphones, 2, "", Line));
        Assert.False(policy.IsBackchannel(""));
    }
}
