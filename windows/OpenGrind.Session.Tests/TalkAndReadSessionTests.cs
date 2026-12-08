using OpenGrind.Core;
using OpenGrind.LLM;
using StepKind = OpenGrind.Session.PreparationProgress.StepKind;

namespace OpenGrind.Session.Tests;

/// Talk and read through a whole session: supplied ears, and a mouth that must never be used.
public class TalkAndReadSessionTests
{
    private const string Intro = InterviewSessionTests.Intro;
    private const string Answer = InterviewSessionTests.Answer;

    [Fact]
    public void TheStepsAreTheEarsAndNoVoice()
    {
        Assert.Equal([StepKind.ChatModels, StepKind.ModelCheck, StepKind.Connection, StepKind.PromptCache, StepKind.SpeechModels, StepKind.Runner, StepKind.Microphone],
            new PreparationProgress(IOMode.VoiceInTextOut).Steps.Select(s => s.Kind));
        Assert.Equal([StepKind.ChatModels, StepKind.ModelCheck, StepKind.Connection, StepKind.PromptCache, StepKind.SpeechModels, StepKind.Voice, StepKind.Phrases,
            StepKind.Runner, StepKind.Microphone],
            new PreparationProgress(IOMode.Voice).Steps.Select(s => s.Kind));
        Assert.Equal([StepKind.ChatModels, StepKind.ModelCheck, StepKind.Connection, StepKind.PromptCache, StepKind.Voice, StepKind.Phrases, StepKind.Runner],
            new PreparationProgress(IOMode.TextInVoiceOut).Steps.Select(s => s.Kind));
    }

    [Fact]
    public void NoSpeechModelsAreNeededBeyondTheEars()
    {
        Assert.Equal(SpeechStack.RequiredModels(IOMode.Voice), SpeechStack.RequiredModels(IOMode.VoiceInTextOut));
        var voice = new VoiceSettings { Engine = VoiceEngine.Kokoro };
        var talkAndRead = SpeechStack.RecommendedModels(IOMode.VoiceInTextOut, voice);
        Assert.Equal([ModelManager.Model.StreamingASR], talkAndRead); // no voice model: nothing is spoken
        Assert.Contains(ModelManager.Model.Kokoro, SpeechStack.RecommendedModels(IOMode.Voice, voice));
    }

    [Fact]
    public void HoldToTalkAppliesBecauseThePersonTalks()
    {
        var settings = new OpenGrindSettings();
        settings.Hearing.HoldToTalk = true;
        var services = new SessionServices(new SessionServices.ModelsSource.Provided(new ChatModels(
            new ScriptedChatModel(), new ScriptedChatModel(), new ScriptedChatModel())));
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), CodeLanguage.Python, mode: IOMode.VoiceInTextOut), settings, services);
        Assert.True(session.EngineSettings.PushToTalk);
    }

    /// A turn spoken in is answered in text, and the supplied mouth is given nothing: no line, no phrases to prepare.
    [Fact]
    public async Task ATurnSpokenInGetsATextReplyAndNoSynthesis()
    {
        using var temp = new TemporaryDirectory();
        var clock = new ManualClock();
        var ears = new FakeSpeechInput();
        var mouth = new RecordingSpeechOutput();
        var gate = new Lock();
        var made = new List<IOMode>();
        var scripted = new ScriptedChatModel(new ScriptedChatModel.Script.ByPurpose(new()
        {
            [ChatRequest.PurposeType.Talker] = [new ScriptedChatModel.Response(Intro), new ScriptedChatModel.Response(Answer)],
            [ChatRequest.PurposeType.Thinker] = [new ScriptedChatModel.Response(Fixtures.NotebookJSON())],
        }), exhaustion: ScriptedChatModel.Exhaustion.RepeatLast);
        var services = new SessionServices(
            new SessionServices.ModelsSource.Provided(new ChatModels(scripted, scripted, scripted)),
            speechPorts: (mode, _) =>
            {
                lock (gate) made.Add(mode);
                return Task.FromResult(new SpeechPorts(ears, mouth, OutputRoute.Speakers));
            },
            runner: new FakeCodeRunner(), store: new SessionStore(temp.Url), clock: clock);
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), CodeLanguage.Python, mode: IOMode.VoiceInTextOut), new OpenGrindSettings(), services);

        await session.Prepare();
        // No voice to load and no microphone permission needed for supplied ears.
        Assert.IsType<SessionStatus.Ready>(session.State.Status);
        await session.Start();
        lock (gate) Assert.Equal([IOMode.VoiceInTextOut], made);
        await FixtureWaiting.Eventually("the intro is on screen", () =>
            session.LatestSnapshot?.Transcript.Any(e => e.Speaker == Speaker.Interviewer && e.Text == Intro) == true);
        await FixtureWaiting.Eventually("the ears were started", () => ears.CallLog.Contains("start"));

        var t = clock.Now;
        ears.Send(new SpeechInputEvent.SpeechStarted(t));
        ears.Send(new SpeechInputEvent.Partial("can the list be empty", t + 0.5));
        // The decoded words go in before the pause is told. The engine reads the ears in order, however late it gets to them, so the turn it
        // ends has the final words; told the other way round, a clock that had moved on by the time the engine read the pause ended the
        // turn on the partial ones (the test failed under load that way).
        ears.Send(new SpeechInputEvent.Transcript("Can the list be empty?", t, t + 1));
        ears.Send(new SpeechInputEvent.Paused(t + 1));
        ears.Send(new SpeechInputEvent.TurnScore(0.95, t + 1));
        // Time moves while the answer is awaited, and only then: the engine's own waits (the turn's end, the reply) are the clock's, and the
        // answer shows however slowly it gets to them.
        await FixtureWaiting.Eventually("the answer is on screen", async () =>
        {
            if (session.LatestSnapshot?.Transcript.Any(e => e.Speaker == Speaker.Interviewer && e.Text == Answer) == true) return true;
            clock.Advance(0.25);
            await FixtureWaiting.Settle(5); // waits: inside Eventually's poll, it lets the engine run between ticks of the fake clock
            return false;
        });
        Assert.True(session.LatestSnapshot?.Transcript.Any(e => e.Speaker == Speaker.Candidate && e.Text == "Can the list be empty?") == true);

        Assert.Empty(mouth.Spoken); // nothing was handed to the voice
        Assert.Null(mouth.Prepared); // and no stock lines were prepared for it
        Assert.Null(session.State.Voice); // no voice is recorded for the session
        _ = await session.End(generateReport: false);
    }

    [Fact]
    public async Task ATalkAndReadSessionNeedsEarsFromTheSuppliedPorts()
    {
        var scripted = new ScriptedChatModel();
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.VoiceInTextOut), new OpenGrindSettings(),
            new SessionServices(
                new SessionServices.ModelsSource.Provided(new ChatModels(scripted, scripted, scripted)),
                speechPorts: (_, _) => Task.FromResult(new SpeechPorts(null, new RecordingSpeechOutput()))));
        await Assert.ThrowsAnyAsync<SessionError>(() => session.Start());
    }
}
