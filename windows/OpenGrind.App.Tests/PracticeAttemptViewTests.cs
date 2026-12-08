using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// A practice attempt's page: the facts in its header and its one figure (mac/Tests/OpenGrindAppTests/ReportPicturesAppTests.swift, whose twin
/// reads them from the report-look tour's saved samples; here the record and the outcome are made directly).
public class PracticeAttemptViewTests
{
    private static ProblemDossier Dossier() => new(
        id: "pair-gap", title: "Pair With Gap", difficulty: Difficulty.Easy, topics: [], statement: "S", examples: [], constraints: [],
        signature: new Signature.Function(new FunctionSignature("has_pair_with_gap", [], new OpenGrind.Core.ValueType.Bool())), clarifications: [], solutionLadder: [],
        wrongApproaches: [], hints: [], tests: [], followUps: [], timePlan: TimePlan.Standard45, rubric: [], neverReveal: [], vocabulary: [],
        interviewerNotes: "", provenance: "test fixture");

    private static SessionRecord Record() =>
        SessionRecord.Practice(DateTimeOffset.UtcNow, Dossier(), false, CodeLanguage.Python, 30, null, new OpenGrindSettings());

    private static PracticeOutcome Outcome() => new(
        DateTimeOffset.UtcNow, timeTaken: 600, timerUsed: true, targetMinutes: 30, lastRun: null, lastSubmit: null, runs: 0, submits: 0, finalCode: "",
        hintsRevealed: [], solutionShown: false, solutionShownAt: null, continuedFrom: null);

    private static PracticeRunTally Tally(int examplesPassed, int examplesTotal, int hiddenPassed, int hiddenTotal)
    {
        var cases = new List<CaseResult>();
        for (var i = 0; i < examplesTotal; i++) cases.Add(new CaseResult($"e{i}", passed: i < examplesPassed, visible: true, args: [], expected: JSONValue.NullValue, actual: JSONValue.NullValue));
        for (var i = 0; i < hiddenTotal; i++) cases.Add(new CaseResult($"h{i}", passed: i < hiddenPassed, visible: false, args: [], expected: JSONValue.NullValue, actual: JSONValue.NullValue));
        var passed = examplesPassed + hiddenPassed == examplesTotal + hiddenTotal;
        return new PracticeRunTally(new RunResult(passed ? RunResult.StatusType.Passed : RunResult.StatusType.Failed, CodeLanguage.Python, cases, 40), 300);
    }

    [Fact]
    public void AnAttemptsHeaderSaysOnlyWhatIsTrueOfIt()
    {
        var practice = Outcome();
        Assert.Equal("Python 3", PracticeAttemptView.Facts(Record(), practice, "Python 3", reviewed: false).Last()); // a plain practice says nothing about what it lacked

        var helped = Outcome();
        helped.HelpSessions = ["help-1"];
        Assert.Equal("with help", PracticeAttemptView.Facts(Record(), helped, "Python 3", reviewed: false).Last());

        var interview = Record();
        interview.CodebaseFormat = CodebaseFormat.InheritedProject;
        var interviewed = Outcome();
        interviewed.CodebaseInterview = true;
        Assert.Equal("with an interviewer", PracticeAttemptView.Facts(interview, interviewed, "Java", reviewed: false).Last());

        var withAI = Record();
        withAI.CodebaseFormat = CodebaseFormat.InheritedProject;
        Assert.Equal("not reviewed yet", PracticeAttemptView.Facts(withAI, Outcome(), "Java", reviewed: false).Last());
        Assert.Equal("reviewed", PracticeAttemptView.Facts(withAI, Outcome(), "Java", reviewed: true).Last());

        var own = Record();
        own.CodebaseFormat = CodebaseFormat.OnYourOwn;
        var facts = PracticeAttemptView.Facts(own, Outcome(), "Java", reviewed: false);
        Assert.Equal("On your own", facts.First());
        Assert.Equal(2, facts.Count); // the format already says it
        Assert.DoesNotContain("no ", string.Join("", facts));
    }

    [Fact]
    public void TheTestsFigureNamesExamplesAndHiddenTestsApart()
    {
        var practice = Outcome();
        Assert.Equal("never run", PracticeFacts.TestsDetail(practice));
        practice.LastSubmit = Tally(3, 3, 0, 0);
        Assert.Equal("examples 3/3", PracticeFacts.TestsDetail(practice)); // no "hidden 0/0" for a question with no hidden tests
        practice.LastSubmit = Tally(3, 3, 19, 19);
        Assert.Equal("examples 3/3 · hidden 19/19", PracticeFacts.TestsDetail(practice));
    }

    [Fact]
    public void AHelpSessionsLineSaysWhichWhenHowLongAndHowMuch()
    {
        Assert.Equal("Help 2", PracticeHelpSessions.Heading(1, 3, Saved()).Split(" · ")[0]);
        var single = PracticeHelpSessions.Heading(0, 1, Saved()).Split(" · ");
        Assert.DoesNotContain("Help", single[0]);
        Assert.EndsWith("1 line", string.Join(" · ", single));
    }

    private static SavedSession Saved()
    {
        var record = Record();
        var entry = new SessionHistoryEntry("id", "dir", record, null, null);
        return new SavedSession(entry, [new TranscriptEntry(Speaker.Interviewer, "Hello.", 0, end: 2)], [], null, null);
    }
}
