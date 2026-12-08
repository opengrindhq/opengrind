using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session.Tests;

public class HearingSettingsTests
{
    [Fact]
    public void DefaultsAndOlderFiles()
    {
        var settings = SettingsTests.Decode("""{"turnTaking": "patient"}""");
        Assert.Equal(new HearingSettings(), settings.Hearing);
        Assert.True(settings.Hearing.Room == RoomSensitivity.Normal && !settings.Hearing.HoldToTalk && settings.Hearing.TalkKey == TalkKey.RightOption);
    }

    [Fact]
    public void AValueThisBuildDoesntKnowFallsBackAlone()
    {
        var settings = SettingsTests.Decode("""{"hearing": {"room": "studio", "holdToTalk": true, "talkKey": "capsLock"}}""");
        Assert.Equal(RoomSensitivity.Normal, settings.Hearing.Room);
        Assert.True(settings.Hearing.HoldToTalk);
        Assert.Equal(TalkKey.RightOption, settings.Hearing.TalkKey);
    }

    [Fact]
    public void TheRoomMovesTheGateAndTheFilter()
    {
        Assert.Equal(new VoiceActivityConfiguration(), RoomSensitivity.Normal.InputConfiguration.VoiceActivity);
        Assert.True(RoomSensitivity.Quiet.InputConfiguration.VoiceActivity.MarginDB < 10);
        var noisy = RoomSensitivity.Noisy.InputConfiguration.VoiceActivity;
        Assert.True(noisy.MarginDB > 10 && noisy.SpeechThreshold > 0.5 && noisy.OnsetFrames > 3);
        var settings = new OpenGrindSettings();
        Assert.Equal(new NoiseFilter(), settings.EngineSettings().NoiseFilter);
        settings.Hearing.Room = RoomSensitivity.Quiet;
        Assert.True(settings.EngineSettings().NoiseFilter.MinVoicedSeconds < new NoiseFilter().MinVoicedSeconds);
        settings.Hearing.HoldToTalk = true;
        Assert.True(settings.EngineSettings().PushToTalk);
    }

    [Fact]
    public void HoldToTalkIsForVoiceInterviewsOnly()
    {
        var settings = new OpenGrindSettings();
        settings.Hearing.HoldToTalk = true;
        var services = new SessionServices(new SessionServices.ModelsSource.Provided(new ChatModels(
            new ScriptedChatModel(), new ScriptedChatModel(), new ScriptedChatModel())));
        foreach (var (mode, expected) in new[] { (IOMode.Voice, true), (IOMode.TextInVoiceOut, false), (IOMode.Text, false) })
        {
            var session = new InterviewSession(new InterviewSetup(Fixtures.Dossier(), CodeLanguage.Python, mode: mode), settings, services);
            Assert.True(session.EngineSettings.PushToTalk == expected, $"{mode}");
        }
    }

    [Fact]
    public async Task AHeldKeyOpensTheEarsAndTheReleaseEndsTheTurn()
    {
        using var temp = new TemporaryDirectory();
        var clock = new ManualClock();
        var ears = new FakeSpeechInput();
        var mouth = new RecordingSpeechOutput();
        var scripted = new ScriptedChatModel(new ScriptedChatModel.Script.ByPurpose(new()
        {
            [ChatRequest.PurposeType.Talker] = [new ScriptedChatModel.Response("Hi, the problem is on your screen."), new ScriptedChatModel.Response("Good question: yes.")],
            [ChatRequest.PurposeType.Thinker] = [new ScriptedChatModel.Response(Fixtures.NotebookJSON())],
        }), exhaustion: ScriptedChatModel.Exhaustion.RepeatLast);
        var settings = new OpenGrindSettings();
        settings.Hearing.HoldToTalk = true;
        settings.Hearing.TalkKey = TalkKey.RightCommand;
        var services = new SessionServices(
            new SessionServices.ModelsSource.Provided(new ChatModels(scripted, scripted, scripted)),
            speechPorts: (_, _) => Task.FromResult(new SpeechPorts(ears, mouth, OutputRoute.Headphones)),
            runner: new FakeCodeRunner(), store: new SessionStore(temp.Url), clock: clock);
        var session = new InterviewSession(new InterviewSetup(Fixtures.Dossier(), CodeLanguage.Python, mode: IOMode.Voice), settings, services);
        await session.Prepare();
        await session.Start();
        Assert.Equal(TalkKey.RightCommand, session.State.TalkKey);
        await FixtureWaiting.Eventually("intro", () => mouth.Spoken.Contains("Hi, the problem is on your screen."));

        // Not held: heard by the ears, never by the interviewer.
        ears.Send(new SpeechInputEvent.SpeechStarted(clock.Now));
        ears.Send(new SpeechInputEvent.Paused(clock.Now + 0.3));
        ears.Send(new SpeechInputEvent.Transcript("Some five.", clock.Now, clock.Now + 0.3));
        for (var i = 0; i < 8; i++) { clock.Advance(0.25); await FixtureWaiting.Settle(5); } // quiet: no candidate line while nothing was said
        Assert.False(session.LatestSnapshot?.Transcript.Any(e => e.Speaker == Speaker.Candidate));

        await session.SetTalkHeld(true);
        Assert.True(session.State.IsTalkHeld);
        var t = clock.Now;
        ears.Send(new SpeechInputEvent.SpeechStarted(t));
        ears.Send(new SpeechInputEvent.Partial("can it be empty", t + 0.5));
        await FixtureWaiting.Eventually(() => session.LatestSnapshot?.CandidateSpeaking == true);
        clock.Advance(1);
        await session.SetTalkHeld(false);
        Assert.Contains("endSpeech", ears.CallLog);
        ears.Send(new SpeechInputEvent.Paused(t + 1));
        ears.Send(new SpeechInputEvent.TurnScore(0.3, t + 1));
        ears.Send(new SpeechInputEvent.Transcript("Can it be empty?", t, t + 1));
        // No clock movement: a low score's 1.6 s of silence never passes, the release ends it.
        await FixtureWaiting.Eventually("answered", () => mouth.Spoken.Count == 2);
        Assert.True(session.LatestSnapshot?.Transcript.Any(e => e.Speaker == Speaker.Candidate && e.Text == "Can it be empty?"));
        await session.End(generateReport: false);
    }
}
