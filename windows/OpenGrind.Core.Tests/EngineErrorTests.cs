using static OpenGrind.Core.Tests.EngineGuardTests;

namespace OpenGrind.Core.Tests;

/// What a person reads when a model fails, and what the candidate hears when a reply has nothing
/// to say.
public class EngineErrorTests
{
    /// The thinker's notice used to read "returned something unreadable: The model refused to write
    /// the Notebook" for a refusal, a cut-off reply and an unreadable one alike.
    [Fact]
    public async Task AnUnreadableNotebookSaysWhy()
    {
        (ScriptedChatModel.Reply, string)[] cases =
        [
            (new ScriptedChatModel.Reply([], stopReason: ChatCompletion.StopReasonType.Refusal), "declined to answer (a refusal)"),
            (ScriptedChatModel.Reply.Text("{\"summary\": \"They are", stopReason: ChatCompletion.StopReasonType.MaxTokens), "was cut off"),
            (ScriptedChatModel.Reply.Text("I think they're doing fine."), "had no JSON object in it"),
        ];
        foreach (var (reply, says) in cases)
        {
            var h = new Harness(mode: IOMode.Text, thinkerEnabled: true);
            await h.StartThroughIntro();
            h.Thinker.Enqueue(reply);
            await h.Typed("Can the list be empty?", "No, there's at least one value.");
            await h.Advance(1.25);
            await Fakes.Eventually("a notice", async () => (await h.Snapshot()).Notices.Any(n => n.Kind == EngineNotice.KindType.ModelError));
            var notice = (await h.Snapshot()).Notices.LastOrDefault();
            Assert.NotNull(notice);
            Assert.True(notice.Message.StartsWith("The thinker model", StringComparison.Ordinal), notice.Message);
            Assert.True(notice.Message.Contains(says, StringComparison.Ordinal), notice.Message);
            await h.Engine.End();
        }
    }

    /// A rejected key pauses the interview with the failure sorted, rather than a stock line
    /// that covers for a model that will fail again.
    [Fact]
    public async Task AFailedTalkerPausesTheInterviewWithTheFailure()
    {
        var h = new Harness(mode: IOMode.Text);
        await h.StartThroughIntro();
        h.Talker.Enqueue(ScriptedChatModel.Reply.Failure(new ChatModelError.Http(401, "authentication_error", "invalid x-api-key")));
        await h.Engine.CandidateTyped("Can k be zero?");
        await Fakes.Eventually(async () => (await h.Snapshot()).TalkerFailure is not null);
        var snap = await h.Snapshot();
        Assert.True(snap.IsPaused);
        Assert.Equal(InterviewerState.Idle, snap.Interviewer);
        Assert.Equal(ModelFailureKind.KeyRejected, snap.TalkerFailure?.Kind);
        Assert.Equal(ChatRequest.PurposeType.Talker, snap.TalkerFailure?.Purpose);
        Assert.Equal("HTTP 401 authentication_error: invalid x-api-key", snap.TalkerFailure?.Detail);
        Assert.True(snap.Transcript.LastOrDefault()?.Text == "Can k be zero?", "nothing is said in the model's place");
    }

    /// A reply that reached the output limit inside a code fence has nothing to say. It used to be
    /// treated as [WAIT], leaving a candidate who asked something in silence.
    [Fact]
    public async Task AReplyCutOffBeforeAnythingSayableGetsAStockLine()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings());
        await h.StartThroughIntro();
        var fence = "```python\ndef has_pair_with_gap(nums, k):\n    seen = set()\n";
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text(fence, stopReason: ChatCompletion.StopReasonType.MaxTokens));
        await h.Typed("How would you start?");
        Assert.Equal(OutputFilter.FallbackLine(Phase.Clarify), (await InterviewerLines(h)).LastOrDefault());
        Assert.Contains(GuardNotes(h), n => n.Contains("reached the token limit (250) with nothing to say", StringComparison.Ordinal));
        Assert.Equal(ChatCompletion.StopReasonType.MaxTokens, h.ReplyRecords.LastOrDefault()?.StopReason);
    }

    [Fact]
    public async Task AnIntroCutOffBeforeAnythingSayableStillPresentsTheProblem()
    {
        var h = new Harness(mode: IOMode.Text, settings: QuietSettings());
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text("[NOTE: greet them warmly and then present the problem on their screen", stopReason: ChatCompletion.StopReasonType.MaxTokens));
        await h.Engine.Start();
        await Fakes.Eventually(async () => await h.Phase() == Phase.Clarify);
        Assert.Equal(new EngineSettings().Lines.IntroFallback, (await InterviewerLines(h)).FirstOrDefault());
        Assert.True((await h.Snapshot()).ProblemRevealed);
    }
}
