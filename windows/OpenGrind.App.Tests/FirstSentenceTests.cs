// The headline's first sentence, from two of the Mac's suites: `eachThingIsSaidOnce` in ReportPicturesAppTests (its first half; the rest
// is History's practice facts) and `theHeadlinesFirstSentenceEndsAtAQuestionOrAnExclamationToo` in LearnPicturesAppTests.
namespace OpenGrind.App.Tests;

public class FirstSentenceTests
{
    [Fact]
    public void EachThingIsSaidOnce()
    {
        var headline = "Fixed both bugs. Ran out of time on the last phase.";
        Assert.Equal("Fixed both bugs.", CodebaseAttemptReview.FirstSentence(headline));
        Assert.Equal("Ran out of time on the last phase.", CodebaseAttemptReview.AfterFirstSentence(headline));
        Assert.Null(CodebaseAttemptReview.AfterFirstSentence("One sentence only."));
        // An abbreviation ends no sentence.
        Assert.Equal("Solid on data structures, e.g. hash maps, but weak on testing.",
            CodebaseAttemptReview.FirstSentence("Solid on data structures, e.g. hash maps, but weak on testing. Then more."));
        Assert.Equal("Chose a heap vs. a sorted list well.", CodebaseAttemptReview.FirstSentence("Chose a heap vs. a sorted list well. Then more."));
        Assert.Equal("Spent 3.5 minutes on the edge case.", CodebaseAttemptReview.FirstSentence("Spent 3.5 minutes on the edge case. Then more."));
        Assert.Equal("Used approx. ten minutes.", CodebaseAttemptReview.FirstSentence("Used approx. ten minutes. Then more."));
        // A lowercase word after a stop goes on.
        Assert.Equal("Used a stack. then a queue.", CodebaseAttemptReview.FirstSentence("Used a stack. then a queue."));
        Assert.Equal("No full stop at all", CodebaseAttemptReview.FirstSentence("No full stop at all"));
        Assert.Null(CodebaseAttemptReview.AfterFirstSentence("No full stop at all"));
        Assert.Equal("Did it pass?", CodebaseAttemptReview.FirstSentence("Did it pass? Yes."));
    }

    [Fact]
    public void TheHeadlinesFirstSentenceEndsAtAQuestionOrAnExclamationToo()
    {
        Assert.Equal("Why does it work?", CodebaseAttemptReview.FirstSentence("Why does it work? Because the minimum carries."));
        Assert.Equal("Nice work!", CodebaseAttemptReview.FirstSentence("Nice work! You found it."));
        Assert.Equal("One line.", CodebaseAttemptReview.FirstSentence("One line.\nAnother."));
        Assert.Equal("Only one sentence.", CodebaseAttemptReview.FirstSentence("  Only one sentence.  "));
        Assert.Equal("O(n) time.", CodebaseAttemptReview.FirstSentence("O(n) time. Then space."));
    }
}
