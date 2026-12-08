using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session.Tests;

/// A Codebase practice kept to resume: what `resume.json` and `codebase.json` keep, what History reads of them, older records, Finish into
/// the kept folder, and a session brought back as it was.
public class CodebaseResumeTests
{
    /// Passes every example, so a run opens the next phase.
    private sealed class PassingRunner : ICodeRunner
    {
        public Task<List<CodeLanguage>> AvailableLanguages() => Task.FromResult<List<CodeLanguage>>([CodeLanguage.Python]);

        public Task<RunResult> Run(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests) =>
            Task.FromResult(new RunResult(RunResult.StatusType.Passed, language,
                tests.Select(t => new CaseResult(t.Id, passed: true, visible: t.Visible, args: t.Args, expected: t.Expected, actual: t.Expected)).ToList(), wallTimeMs: 2));
    }

    /// Explain two questions, then fix, then build.
    private static CodebaseQuestion Question()
    {
        var dossier = Fixtures.Dossier(id: "cb-resume", title: "Resume fixture") with
        {
            Tests =
            [
                new TestCase("fix-example", [new JSONValue.Int(1)], new JSONValue.String("one"), visible: true, stage: "fix"),
                new TestCase("build-example", [new JSONValue.Int(2)], new JSONValue.String("two"), visible: true, stage: "build"),
            ],
        };
        return new CodebaseQuestion(
            "cb-resume", "Resume fixture", "", Difficulty.Medium, "projects", "engines", "The brief.",
            [CodebaseFormat.CodeReading, CodebaseFormat.Assessment, CodebaseFormat.OnYourOwn],
            [
                new CodebasePhase("explain", "Explain the code", CodebasePhaseKind.Explain, "Answer them."),
                new CodebasePhase("fix", "Fix the bugs", CodebasePhaseKind.Fix, "Fix them."),
                new CodebasePhase("build", "Build it", CodebasePhaseKind.Build, "Build it."),
            ],
            new() { [CodeLanguage.Python] = new BuildProject(CodeLanguage.Python, new() { ["solution.py"] = "import pkg\n", ["pkg/a.py"] = "x = 1\n" }, "solution.py") },
            [new CodebaseExplainQuestion("e1", "explain", "What does a.py hold?"), new CodebaseExplainQuestion("e2", "explain", "Who reads it?")],
            [], dossier, false);
    }

    /// A session that answered, ran once (opening build) and was 90 seconds in.
    private static async Task<CodebaseSession> Worked(ManualClock? clock = null)
    {
        clock ??= new ManualClock();
        var session = new CodebaseSession(Question(), CodebaseFormat.OnYourOwn, CodeLanguage.Python, new PassingRunner(), clock);
        session.Open("pkg/a.py");
        session.Answer("e1", "A number.");
        session.Answer("e2", "solution.py.");
        session.Edit("pkg/a.py", "x = 2\n");
        clock.Advance(60);
        await session.Run();
        clock.Advance(30);
        return session;
    }

    private static CodebaseResume Resume(CodebaseSession session) => new(
        session.Progress.OpenCount, session.Phases.Count, 90, [.. session.Progress.Passed], ["pkg/a.py", "solution.py"], "pkg/a.py",
        new() { ["e1"] = "A number, edited" }, new() { ["e1"] = "The count." }, ["README.md"], ["help-1"], true,
        DateTimeOffset.FromUnixTimeSeconds(1_800_000_000));

    private static CodebaseAssistantModels Assistant() => new(new CodebaseAssistantModels.Choice(new ScriptedChatModel("It holds a number."), "m"));

    private static void SameResume(CodebaseResume expected, CodebaseResume actual)
    {
        Assert.Equal(expected.Step, actual.Step);
        Assert.Equal(expected.Steps, actual.Steps);
        Assert.Equal(expected.Seconds, actual.Seconds);
        Assert.Equal(expected.GatePassed, actual.GatePassed);
        Assert.Equal(expected.OpenFiles, actual.OpenFiles);
        Assert.Equal(expected.ActiveFile, actual.ActiveFile);
        Assert.Equal(expected.AnswerDrafts, actual.AnswerDrafts);
        Assert.Equal(expected.RevealedKeys, actual.RevealedKeys);
        Assert.Equal(expected.Reading, actual.Reading);
        Assert.Equal(expected.HelpSessions, actual.HelpSessions);
        Assert.Equal(expected.KickoffClosed, actual.KickoffClosed);
        Assert.Equal(expected.UpdatedAt, actual.UpdatedAt);
    }

    [Fact]
    public async Task AKeptPracticeRoundTrips()
    {
        using var temp = new TemporaryDirectory();
        var store = new SessionStore(temp.Url);
        var session = await Worked();
        var resume = Resume(session);
        var started = DateTimeOffset.FromUnixTimeSeconds(1_799_990_000);
        var directory = store.KeepCodebasePractice(session.Attempt(), resume, session.Question, started, null, new OpenGrindSettings());
        Assert.False(File.Exists(directory.PracticeURL)); // nothing counts until it is finished
        var entry = Assert.Single(store.History());
        SameResume(resume, entry.Kept!);
        Assert.False(entry.IsComplete);
        Assert.Equal("Resume practice", entry.OpenLabel);
        Assert.Equal(CodebaseFormat.OnYourOwn, entry.Record.CodebaseFormat);
        Assert.Equal(started, entry.Record.StartedAt);
        var kept = store.KeptCodebasePractice("cb-resume")!;
        Assert.Equal(session.Attempt().Log, kept.Attempt.Log);
        Assert.Equal(session.Project.Files, kept.Attempt.Project.Files);
        Assert.Equal(directory.Id, kept.Entry.Id);
        // Kept again: the same folder, the newer attempt.
        session.Edit("solution.py", "import pkg\nprint(1)\n");
        var again = store.KeepCodebasePractice(session.Attempt(), resume, session.Question, started, null, new OpenGrindSettings(), directory);
        Assert.Equal(directory.Id, again.Id);
        Assert.Single(store.History());
        Assert.Equal("import pkg\nprint(1)\n", store.KeptCodebasePractice("cb-resume")?.Attempt.Project.Files["solution.py"]);
        Assert.Null(store.KeptCodebasePractice("another"));
    }

    [Fact]
    public async Task OldRecordsStillLoad()
    {
        using var temp = new TemporaryDirectory();
        var store = new SessionStore(temp.Url);
        var session = await Worked();
        // A Codebase attempt saved before practices were kept: no resume.json, read as before.
        var saved = store.SaveCodebasePractice(session.Attempt(), session.Question, DateTimeOffset.UtcNow, null, null, new OpenGrindSettings());
        var entry = Assert.Single(store.History());
        Assert.Null(entry.Kept);
        Assert.True(entry.IsComplete);
        Assert.Equal("Open attempt", entry.OpenLabel);
        Assert.NotNull(saved.ReadCodebase());
        Assert.Null(store.KeptCodebasePractice("cb-resume"));
        // A resume.json left beside a practice.json (a Finish cut short) doesn't make a finished attempt unfinished.
        saved.WriteResume(Resume(session));
        Assert.Null(store.History()[0].Kept);
    }

    [Fact]
    public async Task FinishingAKeptPracticeSavesIntoItsFolder()
    {
        using var temp = new TemporaryDirectory();
        var store = new SessionStore(temp.Url);
        var session = await Worked();
        var kept = store.KeepCodebasePractice(session.Attempt(), Resume(session), session.Question, DateTimeOffset.UtcNow, null, new OpenGrindSettings());
        await session.Finish();
        var finished = store.SaveCodebasePractice(session.Attempt(), session.Question, DateTimeOffset.UtcNow, null, null, new OpenGrindSettings(),
            helpSessions: ["help-1"], kept: kept);
        Assert.Equal(kept.Id, finished.Id);
        var entry = Assert.Single(store.History());
        Assert.True(entry.IsComplete);
        Assert.Null(entry.Kept);
        Assert.Equal(["help-1"], entry.Practice?.HelpSessions);
        Assert.False(File.Exists(kept.ResumeURL));
        Assert.Equal(session.Log.Lines, finished.ReadCodebase()?.Log); // the work log reads the whole practice
    }

    [Fact]
    public async Task ResumeRestoresTheSession()
    {
        var session = await Worked();
        var attempt = session.Attempt();
        var clock = new ManualClock(5);
        var resumed = new CodebaseSession(Question(), CodebaseFormat.OnYourOwn, CodeLanguage.Python, new PassingRunner(), clock);
        resumed.Resume(attempt, [.. session.Progress.Passed], new() { ["e1"] = "The count." });
        Assert.Equal(session.Project.Files, resumed.Project.Files);
        Assert.Equal(3, resumed.Progress.OpenCount);
        Assert.Equal(["fix"], resumed.Progress.Passed);
        Assert.Equal(new Dictionary<string, string> { ["e1"] = "A number.", ["e2"] = "solution.py." }, resumed.Progress.Answers);
        Assert.Equal(session.Log.Lines, resumed.Log.Lines);
        Assert.Equal(session.RunMarks, resumed.RunMarks);
        Assert.Equal(session.Pasted, resumed.Pasted);
        Assert.Equal(session.LastRun?.Result.Cases.Select(c => c.TestID), resumed.LastRun?.Result.Cases.Select(c => c.TestID));
        Assert.Equal(session.LastRun?.At, resumed.LastRun?.At);
        Assert.Equal(["fix-example"], resumed.LastRun?.Dossier.Tests.Select(t => t.Id)); // the run's own phases
        Assert.Equal(new Dictionary<string, string> { ["e1"] = "The count." }, resumed.RevealedKeys);
        // The clock carries on from 90 seconds: the next line is after the last one.
        clock.Advance(10);
        resumed.Open("solution.py");
        Assert.Equal(100_000, resumed.Log.Lines[^1].At);
        Assert.Equal(100, resumed.Attempt().Seconds);
    }

    /// The assistant keeps its chat; a reply still coming when the practice was kept ends there, cut short, so Continue carries it on.
    [Fact]
    public async Task TheChatComesBackAndAReplyStillComingEndsCutShort()
    {
        var asked = new CodebaseSession(Question(), CodebaseFormat.CodeReading, CodeLanguage.Python, new PassingRunner(), assistant: Assistant());
        await asked.Ask("What does a.py hold?");
        var attempt = asked.Attempt();
        Assert.Single(attempt.Chat);
        Assert.IsType<CodebaseChatTurn.StateType.Done>(attempt.Chat[0].State);
        var resumed = new CodebaseSession(Question(), CodebaseFormat.CodeReading, CodeLanguage.Python, new PassingRunner(), assistant: Assistant());
        resumed.Resume(attempt, []);
        Assert.Equal(attempt.Chat[0].Reply.Text, resumed.Chat[0].Reply.Text);
        Assert.Equal(attempt.Chat[0].Prompt, resumed.Chat[0].Prompt);
        attempt.Chat[0].State = new CodebaseChatTurn.StateType.Streaming();
        var cut = new CodebaseSession(Question(), CodebaseFormat.CodeReading, CodeLanguage.Python, new PassingRunner(), assistant: Assistant());
        cut.Resume(attempt, []);
        Assert.IsType<CodebaseChatTurn.StateType.Done>(cut.Chat[0].State);
        Assert.Equal(CodebaseChatTurn.CutType.Early, cut.Chat[0].Cut);
    }

    [Fact]
    public async Task ResumeRefusesAnotherAttempt()
    {
        var attempt = (await Worked()).Attempt();
        var other = new CodebaseSession(Question(), CodebaseFormat.CodeReading, CodeLanguage.Python, new PassingRunner(), assistant: Assistant());
        Assert.Throws<CodebaseSessionError.NotThisAttempt>(() => other.Resume(attempt, []));
        var begun = new CodebaseSession(Question(), CodebaseFormat.OnYourOwn, CodeLanguage.Python, new PassingRunner());
        begun.Open("pkg/a.py");
        Assert.Throws<CodebaseSessionError.NotThisAttempt>(() => begun.Resume(attempt, []));
    }

    /// A reply kept before its first word comes back failed: it is asked again, never sent back as an empty message, and has nothing to
    /// Continue.
    [Fact]
    public async Task AReplyKeptBeforeItsFirstWordComesBackFailedAndIsNeverSent()
    {
        var asked = new CodebaseSession(Question(), CodebaseFormat.CodeReading, CodeLanguage.Python, new PassingRunner(), assistant: Assistant());
        await asked.Ask("What does a.py hold?");
        var attempt = asked.Attempt();
        attempt.Chat[0].State = new CodebaseChatTurn.StateType.Streaming();
        attempt.Chat[0].Raw = "";
        attempt.Chat[0].ReplyLine = null;
        attempt.Log.RemoveAll(l => l.Action.Kind == "reply");
        var client = new ScriptedChatModel("It holds a number.");
        var resumed = new CodebaseSession(Question(), CodebaseFormat.CodeReading, CodeLanguage.Python, new PassingRunner(),
            assistant: new CodebaseAssistantModels(new CodebaseAssistantModels.Choice(client, "m")));
        resumed.Resume(attempt, []);
        Assert.Equal(new CodebaseSessionError.StoppedEmpty().Message, Assert.IsType<CodebaseChatTurn.StateType.Failed>(resumed.Chat[0].State).Message);
        Assert.DoesNotContain(resumed.Log.Lines, l => l.Action.Kind == "reply");
        await Assert.ThrowsAsync<CodebaseSessionError.NothingToContinue>(() => resumed.ContinueReply());
        await resumed.Ask("And who reads it?");
        Assert.DoesNotContain(client.Requests[^1].Messages, m => m.Role == ChatMessage.RoleType.Assistant); // the empty reply isn't sent back
        Assert.IsType<CodebaseChatTurn.StateType.Done>(resumed.Chat[^1].State);
    }

    /// A reply kept part way comes back cut short, with its reply line in the work log, so Continue carries it on.
    [Fact]
    public async Task AReplyKeptPartWayComesBackCutWithItsReplyLine()
    {
        var asked = new CodebaseSession(Question(), CodebaseFormat.CodeReading, CodeLanguage.Python, new PassingRunner(), assistant: Assistant());
        await asked.Ask("What does a.py hold?");
        var attempt = asked.Attempt();
        attempt.Chat[0].State = new CodebaseChatTurn.StateType.Streaming();
        attempt.Chat[0].ReplyLine = null;
        attempt.Log.RemoveAll(l => l.Action.Kind == "reply");
        var resumed = new CodebaseSession(Question(), CodebaseFormat.CodeReading, CodeLanguage.Python, new PassingRunner(), assistant: Assistant());
        resumed.Resume(attempt, []);
        var turn = resumed.Chat[0];
        Assert.IsType<CodebaseChatTurn.StateType.Done>(turn.State);
        Assert.Equal(CodebaseChatTurn.CutType.Early, turn.Cut);
        var line = turn.ReplyLine!.Value;
        Assert.Contains(resumed.Log.Lines, l => l.Id == line && l.Action.Kind == "reply");
        await resumed.ContinueReply();
        Assert.Null(resumed.Chat[0].Cut);
    }

    /// An assessment's Submit comes back: its count of hidden tests stays, and Finish doesn't hand it in again.
    [Fact]
    public async Task SubmitsVerdictComesBack()
    {
        var session = new CodebaseSession(Question(), CodebaseFormat.Assessment, CodeLanguage.Python, new PassingRunner(), assistant: Assistant());
        session.Edit("pkg/a.py", "x = 2\n");
        await session.Submit();
        var resumed = new CodebaseSession(Question(), CodebaseFormat.Assessment, CodeLanguage.Python, new PassingRunner(), assistant: Assistant());
        resumed.Resume(session.Attempt(), []);
        Assert.Equal(session.Submission!.Result.Cases.Select(c => c.TestID), resumed.Submission!.Result.Cases.Select(c => c.TestID));
        Assert.Equal(session.Submission.At, resumed.Submission.At);
        Assert.Equal(session.Attempt().Submission!.Result.Status, resumed.Attempt().Submission!.Result.Status);
        Assert.Same(resumed.Submission, await resumed.Finish()); // Finish keeps the Submit it has
    }
}
