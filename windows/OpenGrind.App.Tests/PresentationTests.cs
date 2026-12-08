// Ported in part: formatting, the interview room's presentation rules (the clock's tone, the captions, the run summary, setup's language, the
// latency waterfall), the printed output and a run that never reached the tests. Missing: the Launch options suite (Windows' arguments and data
// root are its own), the Library filters suite, the results strip (drawn in EditorArea, not a pure file) and the toolchain report (Windows' rows
// carry downloads).
using OpenGrind.Core;

namespace OpenGrind.App.Tests;

public class FormatTests
{
    [Fact]
    public void ClockShowsMinutesAndSecondsAndNeverGoesNegative()
    {
        Assert.Equal("0:00", Format.Clock(0));
        Assert.Equal("0:59", Format.Clock(59.9));
        Assert.Equal("10:00", Format.Clock(600));
        Assert.Equal("45:00", Format.Clock(45 * 60));
        Assert.Equal("1:02:05", Format.Clock(3725));
        Assert.Equal("0:00", Format.Clock(-3));
    }

    [Fact]
    public void DurationsReadAsWords()
    {
        Assert.Equal("40 s", Format.Duration(40));
        Assert.Equal("12 min", Format.Duration(12 * 60 + 20));
        Assert.Equal("1 h", Format.Duration(3600));
        Assert.Equal("1 h 5 min", Format.Duration(3900));
    }

    [Fact]
    public void LatencyCostAndTitles()
    {
        Assert.Equal("640 ms", Format.Latency(0.64));
        Assert.Equal("1.24 s", Format.Latency(1.244));
        Assert.Equal("$0.042", Format.Cost(0.0421));
        Assert.Equal("$1.37", Format.Cost(1.372));
    }
}

/// A run of the given cases, as the Mac's `AppFixtures.run` makes one.
internal static class RunFixtures
{
    public static RunResult Run(List<(string Id, bool Passed, bool Visible)> cases, RunResult.StatusType status, string? message = null) =>
        new(status, CodeLanguage.Python, [.. cases.Select(c => new CaseResult(c.Id, c.Passed, c.Visible, [new JSONValue.Int(1)], new JSONValue.Int(1),
            new JSONValue.Int(c.Passed ? 1 : 2)))], 1500, message);
}

/// Interview room presentation.
public class RoomPresentationTests
{
    [Fact]
    public void RunSummarySplitsVisibleAndHiddenTests()
    {
        var failed = new RunSummary(RunFixtures.Run(
            [("ex1", true, true), ("ex2", false, true), ("h1", true, false), ("h2", false, false), ("h3", true, false)], RunResult.StatusType.Failed));
        Assert.Equal("3 of 5 tests passed", failed.Headline);
        Assert.Equal(RunSummary.ToneType.Failure, failed.Tone);
        Assert.Equal(["ex1", "ex2"], failed.Visible.Select(c => c.TestID));
        Assert.True(failed.HiddenPassed == 2 && failed.HiddenTotal == 3);
        Assert.Equal("Hidden tests: 2 of 3 passed", failed.HiddenSummary);

        var passed = new RunSummary(RunFixtures.Run([("ex1", true, true), ("h1", true, false)], RunResult.StatusType.Passed));
        Assert.Equal("All 2 tests passed", passed.Headline);
        Assert.Equal(RunSummary.ToneType.Success, passed.Tone);

        var compile = new RunSummary(RunFixtures.Run([], RunResult.StatusType.CompileError, "line 3: expected ':'\n"));
        Assert.Equal("Error before running", compile.Headline); // a script is not compiled
        Assert.Equal("line 3: expected ':'\n", compile.Message);
        Assert.Null(compile.HiddenSummary);

        var blank = new RunSummary(RunFixtures.Run([], RunResult.StatusType.RuntimeError, "  \n"));
        Assert.Null(blank.Message); // an empty message isn't shown
        Assert.Equal("Timed out after 1.50 s", new RunSummary(RunFixtures.Run([], RunResult.StatusType.Timeout)).Headline);
        Assert.Equal(RunSummary.ToneType.Neutral, new RunSummary(RunFixtures.Run([], RunResult.StatusType.Unavailable)).Tone);
    }

    [Fact]
    public void SetupKeepsTheLanguageOnlyIfItCanRun()
    {
        Assert.Equal(CodeLanguage.Java, SetupModel.ResolvedLanguage(CodeLanguage.Java, null)); // unknown yet: keep it
        Assert.Equal(CodeLanguage.Python, SetupModel.ResolvedLanguage(CodeLanguage.Java, [CodeLanguage.Python, CodeLanguage.Cpp]));
        Assert.Equal(CodeLanguage.Cpp, SetupModel.ResolvedLanguage(CodeLanguage.Cpp, [CodeLanguage.Python, CodeLanguage.Cpp]));
        Assert.Equal(CodeLanguage.Java, SetupModel.ResolvedLanguage(CodeLanguage.Java, [])); // nothing installed: nothing better
    }

    [Fact]
    public void TheClockTurnsAmberAtTenMinutesAndRedAtFive()
    {
        Assert.Equal(ClockTone.Normal, ClockTone.Of(45 * 60));
        Assert.Equal(ClockTone.Normal, ClockTone.Of(600.5));
        Assert.Equal(ClockTone.Warning, ClockTone.Of(600));
        Assert.Equal(ClockTone.Warning, ClockTone.Of(300.5));
        Assert.Equal(ClockTone.Critical, ClockTone.Of(300));
        Assert.Equal(ClockTone.Critical, ClockTone.Of(0));
    }

    private static TranscriptEntry Line(Speaker speaker, string text, double start, double? end) => new(speaker, text, start, end: end);

    [Fact]
    public void ALineOnTheCaptionIsNotAlsoInTheTranscript()
    {
        var question = new TranscriptEntry(Speaker.Interviewer, "Walk me through it.", 10, end: 13);
        var answer = new TranscriptEntry(Speaker.Candidate, "Sure.", 14, end: 15);
        var up = Captions.Current([question], InterviewerState.Listening, 14);
        Assert.Empty(Captions.Transcript([question], up)); // a finished line, inside its linger
        var gone = Captions.Current([question], InterviewerState.Listening, 13 + Captions.Linger + 1);
        Assert.Equal([question], Captions.Transcript([question], gone)); // once the caption has gone it reads in the transcript
        Assert.Equal([question], Captions.Transcript([question], null)); // captions off
        Assert.Equal([question, answer], Captions.Transcript([question, answer], null)); // an answer clears the caption
        var run = new TranscriptEntry(Speaker.Event, "[ran the tests: 2/2 passed]", 14, end: 14);
        var during = Captions.Current([question, run], InterviewerState.Listening, 14);
        Assert.Equal(question, during); // a test run doesn't take the caption down
        Assert.Equal([run], Captions.Transcript([question, run], during)); // the line isn't said twice when a run lands after it
        Assert.Equal([question, run], Captions.Transcript([question, run], null)); // and it reads in its place once the caption has gone
    }

    [Fact]
    public void CaptionsFollowTheInterviewersCurrentLine()
    {
        var question = Line(Speaker.Interviewer, "What's the first approach?", 10, 13);
        Assert.Null(Captions.Current([], InterviewerState.Listening, 0));
        // Speaking: shown even before it has an end.
        var speaking = Line(Speaker.Interviewer, "Okay. So", 20, null);
        Assert.Equal(speaking, Captions.Current([question, speaking], InterviewerState.Speaking, 21));
        // Finished: lingers, then goes.
        Assert.Equal(question, Captions.Current([question], InterviewerState.Listening, 13 + Captions.Linger));
        Assert.Null(Captions.Current([question], InterviewerState.Listening, 13 + Captions.Linger + 0.1));
        // Cleared as soon as the candidate answers.
        var answer = Line(Speaker.Candidate, "Two pointers.", 14, 16);
        Assert.Null(Captions.Current([question, answer], InterviewerState.Thinking, 16));
        // Test-run events don't clear it.
        var e = Line(Speaker.Event, "[candidate ran the tests]", 13.5, 13.5);
        Assert.Equal(question, Captions.Current([question, e], InterviewerState.Listening, 14));
        // An empty line is no caption.
        var empty = Line(Speaker.Interviewer, "  ", 30, null);
        Assert.Null(Captions.Current([question, empty], InterviewerState.Speaking, 30));
    }

    [Fact]
    public void LatencyStagesLayEndToEnd()
    {
        var turn = new TurnLatency("candidateTurn")
        {
            SpeechEndedAt = 10.0, PauseDetectedAt = 10.2, EndOfTurnAt = 10.5, RequestSentAt = 10.5, FirstTokenAt = 10.9, FirstAudioAt = 11.1,
        };
        var bars = LatencyBar.Bars(turn);
        Assert.Equal(["pause detected", "end of turn", "request sent", "first token", "first audio"], bars.Select(b => b.Name));
        Assert.True(Math.Abs(bars[0].Start) < 1e-9);
        Assert.True(Math.Abs(bars[1].Start - 0.2) < 1e-9);
        Assert.True(Math.Abs(bars[3].Start - 0.5) < 1e-9 && Math.Abs(bars[3].Duration - 0.4) < 1e-9);
        var end = bars.Count > 0 ? bars[^1].Start + bars[^1].Duration : 0;
        Assert.True(Math.Abs(end - (turn.Total ?? 0)) < 1e-9, "the waterfall spans the turn's total");
    }

    [Fact]
    public void MicrophoneLevelIsOnADecibelScaleWithSlowRelease()
    {
        Assert.Equal(0, MicrophoneLevelMeter.NormalizedLevel(0));
        Assert.True(MicrophoneLevelMeter.NormalizedLevel(0.001f) < 1e-6, "−60 dBFS is silence");
        Assert.Equal(1, MicrophoneLevelMeter.NormalizedLevel(1));
        var speech = MicrophoneLevelMeter.NormalizedLevel(0.03f); // about −30 dBFS
        Assert.True(speech > 0.5 && speech < 0.75);
        Assert.Equal(0.9, MicrophoneLevelMeter.Smoothed(0.2, 0.9)); // attack is immediate
        Assert.True(Math.Abs(MicrophoneLevelMeter.Smoothed(0.9, 0) - 0.72) < 1e-9, "release decays");
    }
}

public class PrintedOutputTests
{
    private static CaseResult Test(string id, bool passed = true, bool visible = true, string stdout = "") =>
        new(id, passed, visible, [], new JSONValue.Int(1), new JSONValue.Int(1), stdout);

    [Fact]
    public void ExamplesAreNumberedByPositionAndAHiddenFailureIsNamedPlainly()
    {
        var result = new RunResult(RunResult.StatusType.Failed, CodeLanguage.Python,
            [Test("a"), Test("b", stdout: "two\n"), Test("h1", visible: false, stdout: "private"), Test("h2", passed: false, visible: false, stdout: "why")], 1);
        Assert.Equal([new RunSummary.PrintedType("Example 2", "two"), new RunSummary.PrintedType("Hidden test", "why")], new RunSummary(result).Printed);
    }

    [Fact]
    public void ARunThatPrintedNothingHasNoSection() =>
        Assert.Empty(new RunSummary(new RunResult(RunResult.StatusType.Passed, CodeLanguage.Python, [Test("a")], 1)).Printed);
}

/// A run that never reached the tests has every test not run, and the room shows it exactly as it showed a run with no cases: no rows, no ticks,
/// and a headline in the language's own words.
public class NotRunPresentationTests
{
    private static readonly List<TestCase> Tests =
        [.. Enumerable.Range(1, 4).Select(i => new TestCase(i == 1 ? "ex1" : $"h{i}", [new JSONValue.Int(1)], new JSONValue.Int(1), visible: i == 1))];

    [Theory]
    [InlineData(RunResult.StatusType.CompileError)]
    [InlineData(RunResult.StatusType.Unavailable)]
    [InlineData(RunResult.StatusType.InternalError)]
    public void NothingShown(RunResult.StatusType status)
    {
        var run = new RunResult(status, CodeLanguage.Java, [], 1, "x").Covering(Tests);
        Assert.Equal(4, run.Cases.Count);
        var summary = new RunSummary(run);
        Assert.True(summary.Visible.Count == 0 && summary.HiddenTicks.Count == 0 && summary.HiddenTotal == 0 && summary.FirstFailure is null);
        Assert.True(summary.HiddenSummary is null && summary.ExamplesCount is null);
    }

    [Fact]
    public void HeadlineByLanguage()
    {
        static string Headline(CodeLanguage language, RunResult.Rejection? rejected = null) =>
            new RunSummary(new RunResult(RunResult.StatusType.CompileError, language, [], 1, rejected: rejected).Covering(Tests)).Headline;
        Assert.True(Headline(CodeLanguage.Java) == "Compile error" && Headline(CodeLanguage.Cpp) == "Compile error");
        Assert.True(Headline(CodeLanguage.Python) == "Error before running" && Headline(CodeLanguage.JavaScript) == "Error before running");
        Assert.Equal("Query error", Headline(CodeLanguage.Sql));
        Assert.True(Headline(CodeLanguage.Java, RunResult.Rejection.Project) == "Project not accepted" && Headline(CodeLanguage.Sql, RunResult.Rejection.Empty) == "Nothing to run");
    }
}
