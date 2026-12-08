using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// The line under a question's start strip: each rule, the order they win in, and when there is nothing to say.
public class StartNudgeTests
{
    private static bool All(SessionKind kind) => true;

    [Fact]
    public void SolvedOnYourOwnPointsToTheInterview()
    {
        var line = StartNudge.Next(QuestionStatus.Solved, [SessionKind.Practice], All);
        Assert.Equal(SessionKind.Interview, line?.Kind);
        Assert.Equal("Solved on your own. Next: try it as an interview.", line?.Text);
    }

    [Fact]
    public void SolvedAndAlreadyInterviewedSaysNothing()
    {
        Assert.Null(StartNudge.Next(QuestionStatus.Solved, [SessionKind.Interview, SessionKind.Practice], All));
    }

    [Fact]
    public void SolvedWithoutAnInterviewRoomSaysNothing()
    {
        Assert.Null(StartNudge.Next(QuestionStatus.Solved, [SessionKind.Practice], k => k != SessionKind.Interview));
    }

    [Fact]
    public void ALessonLastPointsToPractice()
    {
        var line = StartNudge.Next(QuestionStatus.None, [SessionKind.Learn], All);
        Assert.Equal(SessionKind.Practice, line?.Kind);
        Assert.Equal("You learned this. Next: practice it on your own.", line?.Text);
        // Tried and then learned: the lesson is the newest, so practice is next.
        Assert.Equal(SessionKind.Practice, StartNudge.Next(QuestionStatus.Attempted, [SessionKind.Learn, SessionKind.Practice], All)?.Kind);
    }

    [Fact]
    public void ALessonThatIsNotTheNewestRowDoesNotCount()
    {
        Assert.Null(StartNudge.Next(QuestionStatus.Attempted, [SessionKind.Practice, SessionKind.Learn], All));
    }

    [Fact]
    public void ALessonOnASolvedQuestionLeavesTheInterviewRule()
    {
        // Solved wins first while no interview has been done; once there is one, a lesson row doesn't ask for practice again.
        Assert.Equal(SessionKind.Interview, StartNudge.Next(QuestionStatus.Solved, [SessionKind.Learn], All)?.Kind);
        Assert.Null(StartNudge.Next(QuestionStatus.Solved, [SessionKind.Learn, SessionKind.Interview], All));
    }

    [Fact]
    public void SolvedWithHelpPointsToPractice()
    {
        var line = StartNudge.Next(QuestionStatus.SolvedWithHelp, [SessionKind.Practice], All);
        Assert.Equal(SessionKind.Practice, line?.Kind);
        Assert.Equal("Solved with help. Next: solve it on your own.", line?.Text);
    }

    [Fact]
    public void ALessonLastBeatsSolvedWithHelp()
    {
        var line = StartNudge.Next(QuestionStatus.SolvedWithHelp, [SessionKind.Learn, SessionKind.Practice], All);
        Assert.Equal(SessionKind.Practice, line?.Kind);
        Assert.Equal("You learned this. Next: practice it on your own.", line?.Text);
    }

    [Fact]
    public void TriedWithoutALessonPointsToLearn()
    {
        var line = StartNudge.Next(QuestionStatus.Attempted, [SessionKind.Practice], All);
        Assert.Equal(SessionKind.Learn, line?.Kind);
        Assert.Equal("Tried, not solved yet. Next: learn it with a mentor.", line?.Text);
    }

    [Fact]
    public void TriedWithoutALearnRoomSaysNothing()
    {
        Assert.Null(StartNudge.Next(QuestionStatus.Attempted, [SessionKind.Practice], k => k != SessionKind.Learn));
    }

    [Fact]
    public void TriedAfterALessonSaysNothing()
    {
        Assert.Null(StartNudge.Next(QuestionStatus.Attempted, [SessionKind.Practice, SessionKind.Learn, SessionKind.Practice], All));
    }

    [Fact]
    public void AQuestionNotStartedSaysNothing()
    {
        Assert.Null(StartNudge.Next(QuestionStatus.None, [], All));
    }

    [Fact]
    public void PracticeMissingStopsThePracticeRules()
    {
        Assert.Null(StartNudge.Next(QuestionStatus.SolvedWithHelp, [SessionKind.Learn], k => k != SessionKind.Practice));
    }

    [Fact]
    public void ADesignLessonWithoutAnInterviewPointsToTheInterview()
    {
        var line = StartNudge.NextOnDesign([SessionKind.Learn], All);
        Assert.Equal(SessionKind.Interview, line?.Kind);
        Assert.Equal("You learned this. Next: try it as an interview.", line?.Text);
    }

    [Fact]
    public void ADesignQuestionOtherwiseSaysNothing()
    {
        Assert.Null(StartNudge.NextOnDesign([], All));
        Assert.Null(StartNudge.NextOnDesign([SessionKind.Interview, SessionKind.Learn], All));
        Assert.Null(StartNudge.NextOnDesign([SessionKind.Learn], _ => false));
    }

    [Fact]
    public void TheTilesAreInTheFixedOrderWithOneSymbolEach()
    {
        Assert.Equal([SessionKind.Learn, SessionKind.Practice, SessionKind.Interview], SessionKind.AllCases);
        Assert.Equal("pencil.and.scribble", SessionKindTiles.Symbol(SessionKind.Practice));
        Assert.Equal("Just you and the board, no AI", SessionKindTiles.Detail(SessionKind.Practice, "Sam", design: true));
        Assert.Equal("Just you and the tests, no AI", SessionKindTiles.Detail(SessionKind.Practice, "Sam"));
    }
}
