namespace OpenGrind.Core.Tests;

/// A recorded Learn session on laptop speakers: four echoes of Sam's line were
/// answered as the candidate's, and one real answer began over the line.
public class EchoFilterTests
{
    private readonly EchoFilter filter = new();
    private const string Line = "On day three the price is two. What is the lowest price so far there?";

    private static SpeechEvidence Evidence(float confidence) =>
        new(speechSeconds: 0.9, voicedSeconds: 0.8, peakVoice: 1, meanVoice: 1, peakAboveFloorDB: 74, recognizerConfidence: confidence);

    private string? Reason(string text, float confidence, bool began = true, double ended = -0.05, OutputRoute route = OutputRoute.Speakers) =>
        filter.EchoReason(route, began, ended, text, Evidence(confidence), Line);

    [Fact]
    public void AnUnsureTurnThatEndsWithTheLineIsEcho()
    {
        Assert.NotNull(Reason("Which time so far they have?", 0.70f));
        Assert.NotNull(Reason("Eight round.", 0.44f, ended: -0.02));
        Assert.NotNull(Reason("That's free of rock.", 0.70f, ended: 0.05));
    }

    [Fact]
    public void TheLinesOwnWordsAreEchoHoweverSure()
    {
        Assert.NotNull(Reason("lowest price so far", 0.95f));
        Assert.NotNull(Reason("Lowest prize so far", 0.95f)); // one letter off is the line's word
        Assert.Null(Reason("Lowest is four", 0.95f));
    }

    /// "The final class, what was the most lowest one, hundred percent?" began 1.7 s before the
    /// line ended and ran 1.8 s past it: the candidate's own answer.
    [Fact]
    public void AnAnswerThatRunsPastTheLineCounts() =>
        Assert.Null(Reason("The most lowest one, hundred percent?", 0.68f, ended: 1.82));

    /// Echo stops with the line: a turn that paused with the line still going isn't its tail.
    [Fact]
    public void ATurnThatPausedWellBeforeTheLineEndedIsNotATail()
    {
        Assert.Null(Reason("Which time so far they have?", 0.70f, ended: -2.5));
        Assert.Null(Reason("lowest price so far", 0.95f, ended: -2.5));
        Assert.NotNull(Reason("Which time so far they have?", 0.70f, ended: -0.5));
    }

    [Fact]
    public void SpeechAfterTheLineAndHeadphonesAreUntouched()
    {
        Assert.Null(Reason("Eight.", 0.44f, began: false, ended: 9.2));
        Assert.Null(Reason("Two.", 0.5f, began: false, ended: 0.3));
        Assert.Null(Reason("Which time so far they have?", 0.70f, route: OutputRoute.Headphones));
    }

    /// Another recorded Learn session, on speakers: "If you open the dollar, we've got a lot
    /// of red or third one." over the line, with no partial, re-decoded at 0.59.
    [Fact]
    public void WordsOnlyTheRedecodeHeardAndIsUnsureOfAreEchoOverTheLine()
    {
        static SpeechEvidence Evidence(bool live, float? confidence) =>
            new(speechSeconds: 2.1, voicedSeconds: 1.4, peakVoice: 0.85f, meanVoice: 0.85f, peakAboveFloorDB: 69,
                recognizerConfidence: confidence, streamingHeard: live);
        Assert.NotNull(filter.OverLineReason(OutputRoute.Speakers, Evidence(live: false, 0.59f)));
        Assert.NotNull(filter.OverLineReason(OutputRoute.Unknown, Evidence(live: false, 0.76f)));
        Assert.NotNull(filter.OverLineReason(OutputRoute.Speakers, Evidence(live: false, null))); // no score is no surer
        Assert.Null(filter.OverLineReason(OutputRoute.Speakers, Evidence(live: false, 0.82f))); // "My category.": sure
        Assert.Null(filter.OverLineReason(OutputRoute.Speakers, Evidence(live: true, 0.59f))); // the live recogniser heard words
        Assert.Null(filter.OverLineReason(OutputRoute.Headphones, Evidence(live: false, 0.59f)));
        Assert.Null(filter.OverLineReason(OutputRoute.Speakers, null));
    }

    [Fact]
    public void SoundsLike()
    {
        HashSet<string> words = ["all", "the", "days", "up", "to"];
        Assert.True(EchoFilter.IsInLine("ways", words));
        Assert.True(EchoFilter.IsInLine("day", words));
        Assert.False(EchoFilter.IsInLine("out", words));
        Assert.False(EchoFilter.IsInLine("at", words)); // two-letter words must match exactly
    }
}
