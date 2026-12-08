
using OpenGrind.Core;
using static OpenGrind.LLM.Tests.Collection;

namespace OpenGrind.LLM.Tests;

public class ScriptedChatModelTests
{
    private static ChatRequest Request(ChatRequest.PurposeType purpose, string text = "hi") =>
        new("fake", [], [ChatMessage.User(text)], maxTokens: 10, purpose);

    private static List<JSONValue> TextBlock(string text) => [new Dictionary<string, JSONValue> { ["type"] = "text", ["text"] = text }];

    [Fact]
    public async Task PlaysRepliesInOrderAndRecordsRequests()
    {
        var model = new ScriptedChatModel("Okay.", "What's the time complexity?");
        var first = await Collect(model.Stream(Request(ChatRequest.PurposeType.Talker, "one")));
        var second = await Collect(model.Stream(Request(ChatRequest.PurposeType.Talker, "two")));
        Assert.Equal("Okay.", first.Completion?.Text);
        Assert.Equal(["What's ", "the ", "time ", "complexity?"], second.Deltas);
        Assert.Equal(TextBlock("What's the time complexity?"), second.Completion?.RawContent);
        Assert.Equal(["one", "two"], model.Requests.Select(r => r.Messages.LastOrDefault()?.Text).ToList());
        Assert.True(first.FirstByteCameFirst);
    }

    [Fact]
    public async Task QueuesPerPurposeInterleave()
    {
        var model = new ScriptedChatModel(new ScriptedChatModel.Script.ByPurpose(new()
        {
            [ChatRequest.PurposeType.Talker] = [new("T1"), new("T2")],
            [ChatRequest.PurposeType.Thinker] = [new("""{"notes":1}""")],
        }));
        Assert.Equal("T1", (await model.Complete(Request(ChatRequest.PurposeType.Talker))).Text);
        Assert.Equal("""{"notes":1}""", (await model.Complete(Request(ChatRequest.PurposeType.Thinker))).Text);
        Assert.Equal("T2", (await model.Complete(Request(ChatRequest.PurposeType.Talker))).Text);
        var error = await Assert.ThrowsAsync<ScriptedChatModel.ScriptError.Exhausted>(
            () => model.Complete(Request(ChatRequest.PurposeType.Thinker)));
        Assert.Equal(new ScriptedChatModel.ScriptError.Exhausted(ChatRequest.PurposeType.Thinker), error);
    }

    [Fact]
    public async Task RepeatLastKeepsAnswering()
    {
        var model = new ScriptedChatModel(
            new ScriptedChatModel.Script.Sequence([new("a"), new("b")]), exhaustion: ScriptedChatModel.Exhaustion.RepeatLast);
        var texts = new List<string>();
        for (var i = 0; i < 4; i++) texts.Add((await model.Complete(Request(ChatRequest.PurposeType.Other))).Text);
        Assert.Equal(["a", "b", "b", "b"], texts);
    }

    [Fact]
    public async Task HandlerSeesRequestAndIndex()
    {
        var model = new ScriptedChatModel(new ScriptedChatModel.Script.Handler((request, index) =>
            Task.FromResult(new ScriptedChatModel.Response(
                $"{index}: {request.Messages.LastOrDefault()?.Text ?? ""}", ChatCompletion.StopReasonType.MaxTokens, new Usage(outputTokens: 3)))));
        await model.Complete(Request(ChatRequest.PurposeType.Talker, "x"));
        var c = await model.Complete(Request(ChatRequest.PurposeType.Talker, "y"));
        Assert.Equal("1: y", c.Text);
        Assert.Equal(ChatCompletion.StopReasonType.MaxTokens, c.StopReason);
        Assert.Equal(3, c.Usage.OutputTokens);
    }

    [Fact]
    public async Task PacingDelaysFirstTokenAndSpacesTheRest()
    {
        var pacing = new ScriptedChatModel.Pacing(TimeSpan.FromMilliseconds(60), TimeSpan.FromMilliseconds(20));
        var model = new ScriptedChatModel(pacing: pacing, "one two three four");
        var @out = await Collect(model.Stream(Request(ChatRequest.PurposeType.Talker)));
        var completion = Assert.IsType<ChatCompletion>(@out.Completion);
        Assert.True(@out.FirstByteLatency >= 0.06);
        Assert.True(completion.TimeToFirstToken >= 0.06);
        Assert.True(completion.TotalTime >= 0.06 + 3 * 0.02);
        Assert.Equal("one two three four", string.Concat(@out.Deltas));
    }

    [Fact]
    public async Task ScriptedFailureIsThrown()
    {
        var model = new ScriptedChatModel(new ScriptedChatModel.Script.Sequence(
            [ScriptedChatModel.Response.Failure(new ChatModelError.Http(529, "overloaded_error", "x"))]));
        var error = await Assert.ThrowsAsync<ChatModelError.Http>(() => model.Complete(Request(ChatRequest.PurposeType.Talker)));
        Assert.Equal(new ChatModelError.Http(529, "overloaded_error", "x"), error);
    }

    [Fact]
    public async Task CancellationStopsPlayback()
    {
        var model = new ScriptedChatModel(
            new ScriptedChatModel.Pacing(TimeSpan.Zero, TimeSpan.FromSeconds(600)), "a b c d e f g");
        var started = System.Diagnostics.Stopwatch.GetTimestamp();
        var deltas = 0;
        await foreach (var @event in model.Stream(Request(ChatRequest.PurposeType.Talker)))
        {
            if (@event is ChatEvent.TextDelta) { deltas++; break; }
        }
        Assert.Equal(1, deltas);
        Assert.True(System.Diagnostics.Stopwatch.GetElapsedTime(started) < TimeSpan.FromSeconds(60), "not the 600 s to the next word");
    }

    [Fact]
    public void TokensJoinBackExactly()
    {
        foreach (var text in new[] { "", "  leading", "trailing  ", "a\n\nb  c", "one" })
        {
            Assert.Equal(text, string.Concat(ScriptedChatModel.Tokens(text)));
        }
    }
}
