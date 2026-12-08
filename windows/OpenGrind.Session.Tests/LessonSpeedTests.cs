using OpenGrind.Core;
using OpenGrind.LLM;
using OpenGrind.Session;

namespace OpenGrind.Session.Tests;

/// A lesson's speed from the room: it starts at the speed last chosen, and a change reaches the voice and the teacher's beats. An
/// interview keeps the setting's pace whatever the room asks.
public class LessonSpeedTests
{
    private static InterviewSession Session(SessionKind kind, OpenGrindSettings settings, RecordingSpeechOutput mouth, TemporaryDirectory store)
    {
        var scripted = new ScriptedChatModel(new ScriptedChatModel.Script.ByPurpose(new()
        {
            [ChatRequest.PurposeType.Talker] = [new ScriptedChatModel.Response("Hi, the problem is on your screen.")],
            [ChatRequest.PurposeType.Thinker] = [new ScriptedChatModel.Response(Fixtures.NotebookJSON())],
        }), exhaustion: ScriptedChatModel.Exhaustion.RepeatLast);
        var services = new SessionServices(
            new SessionServices.ModelsSource.Provided(new ChatModels(scripted, scripted, scripted)),
            speechPorts: (_, _) => Task.FromResult(new SpeechPorts(new FakeSpeechInput(), mouth, OutputRoute.Headphones)),
            runner: new FakeCodeRunner(), store: new SessionStore(store.Url), clock: new ManualClock());
        return new InterviewSession(new InterviewSetup(Fixtures.Dossier(), CodeLanguage.Python, mode: IOMode.Voice, kind: kind), settings, services);
    }

    [Fact]
    public async Task ALessonStartsAtTheLastSpeedAndAChangeReachesTheVoiceAndTheBeats()
    {
        using var temp = new TemporaryDirectory();
        var settings = new OpenGrindSettings { LessonSpeed = 1.25, SpeakingSpeed = SpeakingSpeed.Faster };
        var mouth = new RecordingSpeechOutput();
        var lesson = Session(SessionKind.Learn, settings, mouth, temp);
        Assert.Equal(1.25, lesson.EngineSettings.Silence.LessonSpeed);
        await lesson.Prepare();
        await lesson.Start();
        await FixtureWaiting.Eventually("opening", () => mouth.Spoken.Count > 0);
        await lesson.SetLessonSpeed(2);
        Assert.Equal([new SpeakingPace(2, 0.16)], mouth.Paces);
        try { _ = await lesson.End(generateReport: false); } catch { }
    }

    [Fact]
    public async Task AnInterviewIgnoresTheLessonSpeed()
    {
        using var temp = new TemporaryDirectory();
        var settings = new OpenGrindSettings { LessonSpeed = 2 };
        var mouth = new RecordingSpeechOutput();
        var interview = Session(SessionKind.Interview, settings, mouth, temp);
        Assert.Equal(1, interview.EngineSettings.Silence.LessonSpeed);
        await interview.Prepare();
        await interview.Start();
        await FixtureWaiting.Eventually("opening", () => mouth.Spoken.Count > 0);
        await interview.SetLessonSpeed(1.5);
        Assert.Empty(mouth.Paces);
        try { _ = await interview.End(generateReport: false); } catch { }
    }
}
