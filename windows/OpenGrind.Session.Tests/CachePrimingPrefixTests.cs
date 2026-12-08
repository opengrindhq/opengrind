using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session.Tests;

/// The prime writes the cache for the prefix the first talker call reads. A prefix is everything the cache key covers: the system
/// prompt (which carries the mode's words, the board and the names), the model, the effort and thinking settings. A typed
/// simulation once primed with the voice prompt, so its first call wrote the whole cache again.
public class CachePrimingPrefixTests
{
    internal static ScriptedChatModel Scripted() => new(
        new ScriptedChatModel.Script.ByPurpose(new()
        {
            [ChatRequest.PurposeType.Talker] = [new ScriptedChatModel.Response(InterviewSessionTests.Intro)],
            [ChatRequest.PurposeType.Thinker] = [new ScriptedChatModel.Response(Fixtures.NotebookJSON())],
            [ChatRequest.PurposeType.Report] = [new ScriptedChatModel.Response(Fixtures.ReportJSON)],
        }),
        exhaustion: ScriptedChatModel.Exhaustion.RepeatLast);

    /// A session through preparation and its first talker call; returns what priming sent and what the talker sent first.
    internal static async Task<(ChatRequest Prime, ChatRequest First, FakeCacheClient Cache)> Prefixes(SessionKind kind, IOMode mode)
    {
        using var temp = new TemporaryDirectory();
        var clock = new ManualClock();
        var scripted = Scripted();
        var cache = new FakeCacheClient();
        SessionServices.SpeechPortsFactoryType ports = (_, _) =>
            Task.FromResult(new SpeechPorts(new FakeSpeechInput(), new RecordingSpeechOutput(), OutputRoute.Headphones));
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), CodeLanguage.Python, strictness: Strictness.Demanding, mode: mode, kind: kind),
            new OpenGrindSettings(),
            new SessionServices(
                new SessionServices.ModelsSource.Provided(new ChatModels(scripted, scripted, scripted, talkerCache: cache)),
                speechPorts: mode == IOMode.Text ? null : ports, runner: new FakeCodeRunner(), store: new SessionStore(temp.Url), clock: clock));
        await session.Prepare();
        await session.Start();
        await FixtureWaiting.Eventually("the first talker call", () => scripted.Requests.Any(r => r.Purpose == ChatRequest.PurposeType.Talker));
        var first = scripted.Requests.First(r => r.Purpose == ChatRequest.PurposeType.Talker);
        var prime = cache.Primes.FirstOrDefault() ?? throw new InvalidOperationException("nothing was primed");
        try { _ = await session.End(generateReport: false); } catch { }
        return (prime, first, cache);
    }

    public static TheoryData<SessionKind, IOMode> KindsAndModes()
    {
        var data = new TheoryData<SessionKind, IOMode>();
        foreach (var kind in new[] { SessionKind.Interview, SessionKind.Learn })
        foreach (var mode in new[] { IOMode.Text, IOMode.Voice, IOMode.TextInVoiceOut })
            data.Add(kind, mode);
        return data;
    }

    [Theory]
    [MemberData(nameof(KindsAndModes))]
    public async Task TheFirstTalkerCallReadsWhatThePrimeWrote(SessionKind kind, IOMode mode)
    {
        var (prime, first, cache) = await Prefixes(kind, mode);
        Assert.Single(cache.Primes);
        Assert.Equal(first.System, prime.System); // the system prompt, its words for the mode and its cache breakpoint
        Assert.Equal(first.Model, prime.Model);
        Assert.Equal(first.Effort, prime.Effort);
        Assert.Equal(first.Thinking, prime.Thinking);
        Assert.Equal(first.MaxTokens, prime.MaxTokens);
        Assert.True(prime.System.FirstOrDefault()?.Cache == true);
    }

    [Fact]
    public async Task TheModesGiveDifferentPrefixesSoAPrimeMadeForOneCannotServeAnother()
    {
        var typed = await Prefixes(SessionKind.Interview, IOMode.Text);
        var voice = await Prefixes(SessionKind.Interview, IOMode.Voice);
        Assert.False(typed.Prime.System.SequenceEqual(voice.Prime.System), "this is why the prime must be built with the session's own mode");
    }

    [Fact]
    public async Task ThePrimesUsageIsInTheCostSummaryAndTheLog()
    {
        using var temp = new TemporaryDirectory();
        var cache = new FakeCacheClient(new Usage(inputTokens: 30, cacheWriteTokens: 9000));
        var scripted = Scripted();
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Text), new OpenGrindSettings(),
            new SessionServices(
                new SessionServices.ModelsSource.Provided(new ChatModels(scripted, scripted, scripted, talkerCache: cache)),
                runner: new FakeCodeRunner(), store: new SessionStore(temp.Url)));
        await session.Prepare();
        Assert.True((await session.CostSummary()).Lines.FirstOrDefault(l => l.Purpose == ChatRequest.PurposeType.Warmup)?.Calls == 1,
            "counted before the start");
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        var result = await session.End(generateReport: false);

        var warmup = result.Outcome.Cost.Lines.FirstOrDefault(l => l.Purpose == ChatRequest.PurposeType.Warmup);
        Assert.NotNull(warmup);
        Assert.Equal(1, warmup.Calls);
        var logged = new SessionStore(temp.Url).Load(result.Directory!.Id).Events()
            .Select(e => e.Kind is SessionEvent.KindType.ModelCall { Purpose: ChatRequest.PurposeType.Warmup } call ? call.Usage : null)
            .OfType<Usage>().ToList();
        Assert.Equal([cache.Usage], logged); // the preparation's prime is in events.jsonl too
    }
}
