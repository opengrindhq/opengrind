namespace OpenGrind.Core.Tests;

/// A chat model that answers every request with one text, as a completion for the model the request names (the part of Swift's
/// `ScriptedChatModel` the report tests use; the engine tests' fuller fake is in Fakes.cs).
internal sealed class ReportScriptedChatModel(string text) : IChatModel
{
    public string ProviderName => "scripted";

    public List<ChatRequest> Requests { get; } = [];

    public async IAsyncEnumerable<ChatEvent> Stream(ChatRequest request)
    {
        Requests.Add(request);
        await Task.Yield();
        yield return new ChatEvent.TextDelta(text);
        yield return new ChatEvent.Completed(new ChatCompletion(
            text, ChatCompletion.StopReasonType.EndTurn, new Usage(inputTokens: 200, outputTokens: 20, cacheReadTokens: 3000, cacheWriteTokens: 0),
            totalTime: 1, model: request.Model));
    }
}
