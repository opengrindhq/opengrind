// Ported in part: the Connecting card's rows, the transcript's events in words, the results strip's failure line, constraints and dates.
// The phase timeline's three tests are in `ReportPicturesTests`. Missing: the transcript's dividers (TranscriptItem is in InterviewModel.cs,
// which needs the whole room).
using OpenGrind.Core;
using OpenGrind.Session;
using Step = OpenGrind.Session.PreparationProgress.StepKind;
using StepState = OpenGrind.Session.PreparationProgress.StepState;

namespace OpenGrind.App.Tests;

/// The rules behind what the redesigned screens draw: the Connecting card's rows, the time timeline, transcript dividers and events, the results
/// strip's failure line, filters.
public class DesignPresentationTests
{
    [Fact]
    public void TheConnectingCardFoldsTheStepsIntoThreeRows()
    {
        var text = new PreparationProgress(IOMode.Text);
        Assert.Equal([ConnectingRow.KindType.Speech, ConnectingRow.KindType.Claude, ConnectingRow.KindType.Runner], ConnectingRow.Rows(text).Select(r => r.Kind));
        // How the prompt is warmed up is no row of its own.
        Assert.DoesNotContain(ConnectingRow.Rows(text), r => r.Title.Contains("cache", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(new ConnectingRow.StateType.Skipped("Not needed in text mode"), ConnectingRow.Rows(text)[0].State);
        Assert.Equal(new ConnectingRow.StateType.Pending(), ConnectingRow.Rows(text)[1].State);
        text[Step.ChatModels] = new StepState.Done(null);
        text[Step.ModelCheck] = new StepState.Done(null);
        text[Step.Connection] = new StepState.Running(null);
        Assert.Equal(new ConnectingRow.StateType.Running(), ConnectingRow.Rows(text)[1].State);
        text[Step.Connection] = new StepState.Skipped("local talker");
        // The prompt's warm-up is part of connecting.
        Assert.Equal(new ConnectingRow.StateType.Running(), ConnectingRow.Rows(text)[1].State);
        text[Step.PromptCache] = new StepState.Done(null);
        // Done plus skipped is done.
        Assert.Equal(new ConnectingRow.StateType.Done(), ConnectingRow.Rows(text)[1].State);

        var voice = new PreparationProgress(IOMode.Voice);
        voice[Step.SpeechModels] = new StepState.Done(null);
        // Some speech steps still pending.
        Assert.Equal(new ConnectingRow.StateType.Running(), ConnectingRow.Rows(voice)[0].State);
        voice[Step.Voice] = new StepState.Warning("fell back to the system voice");
        voice[Step.Phrases] = new StepState.Done(null);
        voice[Step.Microphone] = new StepState.Done(null);
        Assert.Equal(new ConnectingRow.StateType.Warning("fell back to the system voice"), ConnectingRow.Rows(voice)[0].State);
        voice[Step.Microphone] = new StepState.Failed("denied");
        // A failure outranks a warning.
        Assert.Equal(new ConnectingRow.StateType.Failed("denied"), ConnectingRow.Rows(voice)[0].State);
        Assert.Equal("denied", ConnectingRow.Rows(voice)[0].Reason);
    }

    [Fact]
    public void TestRunEventsReadAsSentences()
    {
        var passed = new TranscriptEvent("[ran the tests: 24/24 passed]");
        Assert.Equal("You ran the tests · 24 of 24 passed", passed.Text);
        Assert.True(passed.Passed);
        var failed = new TranscriptEvent("[ran the tests: runtime error, 3/5 passed]");
        Assert.Equal("You ran the tests · runtime error, 3 of 5 passed", failed.Text);
        Assert.False(failed.Passed);
        Assert.False(new TranscriptEvent("[ran the tests: compile error]").Passed);
        var other = new TranscriptEvent("[silent for 45 s]");
        Assert.True(other.Text == "Silent for 45 s" && other.Passed is null);
    }

    [Fact]
    public void TheFailureLineNamesTheArguments()
    {
        var result = RunFixtures.Run([("ex1", true, true), ("ex2", false, true), ("h1", true, false), ("h2", false, false)], RunResult.StatusType.Failed);
        result.Cases[1].Args = [new JSONValue.Array([new JSONValue.Int(10), new JSONValue.Int(9)]), new JSONValue.Int(2)];
        var signature = new Signature.Function(new FunctionSignature("has_pair_with_gap",
            [new Param("nums", new OpenGrind.Core.ValueType.List(new OpenGrind.Core.ValueType.Int())), new Param("k", new OpenGrind.Core.ValueType.Int())],
            new OpenGrind.Core.ValueType.Bool()));
        var summary = new RunSummary(result, signature);
        Assert.Equal("ex2", summary.FirstFailure?.TestID); // a visible failure is shown before a hidden one
        Assert.Contains(summary.FailureInput, new[] { "nums = [10,9], k = 2", "nums = [10, 9], k = 2" });
        Assert.Equal("Examples 1/2", summary.ExamplesCount);
        Assert.Equal("Hidden 1/2", summary.HiddenCount);
        Assert.Equal([true, false], summary.HiddenTicks);
        Assert.EndsWith(", 2", RunSummary.Input(result.Cases[1], null)); // no names without a signature
    }

    [Fact]
    public void ConstraintsReadAsMaths()
    {
        Assert.Equal("1 ≤ prices.length ≤ 10⁵", Format.Constraint("1 <= `prices.length` <= 10^5"));
        Assert.Equal("-10⁴ ≤ nums[i] ≠ 2³¹", Format.Constraint("-10^4 <= nums[i] != 2^31"));
    }

    [Fact]
    public void DatesHaveNoLocaleCommas()
    {
        var date = new DateTimeOffset(new DateTime(2026, 10, 27, 21, 40, 0, DateTimeKind.Local));
        Assert.Contains("2026 at ", Format.LongDateTime(date));
        Assert.Equal("38 of 45 min", Format.MinutesUsed(38 * 60 + 10, 45));
        Assert.Equal("1 of 45 min", Format.MinutesUsed(5, 45)); // never 0
    }
}
