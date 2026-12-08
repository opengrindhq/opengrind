// The Swift tests read their question from a page with `CodebasePage.question(page:)`. That loader isn't ported to Windows yet, so
// `Question` builds the same question by hand, as the loader would read that page (see OpenGrind.Dossier.Tests' `CodebasePages`).
using OpenGrind.Core;
using OpenGrind.Data;
using OpenGrind.LLM;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Session.Tests;

/// The assistant's role in settings and on the plan, and a Codebase attempt's records. Every call goes to a
/// recording server: no key is read and nothing is billed.
public class CodebaseAssistantRoleTests
{
    [Fact]
    public void ASettingsFileFromBeforeTheAssistantGivesItTheTalkersChoice()
    {
        var old = JSONValue.Parse("""
            {"version": VERSION, "models": {
              "talker": {"provider": "gemini", "model": "gemini-3.5-flash-lite", "effort": "low"},
              "thinker": {"provider": "gemini", "model": "gemini-3.8-flash", "effort": "medium"},
              "report": {"provider": "gemini", "model": "gemini-4-argon", "effort": "high"},
              "teacher": {"provider": "gemini", "model": "gemini-3.8-flash", "effort": "low"}}}
            """.Replace("VERSION", OpenGrindSettings.CurrentVersion.ToString(System.Globalization.CultureInfo.InvariantCulture)));
        var settings = Backfill.Decode<OpenGrindSettings>(old);
        Assert.Equal(settings.Models.Talker, settings.Models.Assistant);
        Assert.Equal(ModelProvider.Gemini, settings.Models.Assistant.Provider); // no key the person hasn't given
        Assert.Equal([APIKeyAccount.Gemini], settings.RequiredKeys);

        var chosen = new OpenGrindSettings();
        chosen.Models.Assistant = new RoleModel("gpt-6.1-terra", Effort.Low, ModelProvider.OpenAI);
        var saved = Backfill.Decode<OpenGrindSettings>(JSONValue.Parse(SettingsStore.Encode(chosen)));
        Assert.Equal(ModelProvider.OpenAI, saved.Models.Assistant.Provider); // a choice made stays
        Assert.Equal(new OpenGrindSettings().Models.Talker.Model, new OpenGrindSettings().Models.Assistant.Model); // the talker's fast model by default
    }

    public const string Roles = """
        {"status":"active","used":3,"roles":{
          "talker":{"format":"claude","model":"claude-haiku-5-5","effort":null},
          "thinker":{"format":"claude","model":"claude-sonnet-5-5","effort":"medium"},
          "report":{"format":"claude","model":"claude-opus-5-5","effort":"high"},
          "teacher":{"format":"claude","model":"claude-sonnet-5-5","effort":"low"}
          ASSISTANT}}
        """;

    private const string AssistantRole = ""","assistant":{"format":"claude","model":"claude-haiku-5-5","effort":"low"}""";

    [Fact]
    public void ThePlansAssistantIsOptional()
    {
        var older = PlanStateTests.Decode(Roles.Replace("ASSISTANT", ""));
        var roles = older.Roles ?? throw new InvalidOperationException("an older server's reply still parses");
        Assert.True(!roles.HasAssistant && !older.RolesUnreadable);
        var newer = PlanStateTests.Decode(Roles.Replace("ASSISTANT", AssistantRole));
        Assert.True(newer.Roles?.HasAssistant);
        var settings = new OpenGrindSettings().Applying(newer.Roles!);
        Assert.Equal(ModelRole.Assistant, settings.Models.Assistant.Plan?.Role);
    }

    private static readonly SeenReply UsedUp = SeenReply.Json(402, """{"error":{"code":"used_up","message":"Used up."}}""");

    private static CodebaseAssistantModels? Assistant(CodebaseFormat format, RecordingServer server)
    {
        var state = PlanStateTests.Decode(Roles.Replace("ASSISTANT", AssistantRole));
        var settings = new OpenGrindSettings().Applying(state.Roles!);
        var plan = new PlanAccess(server.BaseURL, "sess-1", clientVersion: "mac/1.2.3", urlSession: server.Session());
        var keys = new APIKeyStore(new InMemorySecretBackend([]), new Dictionary<string, string>());
        return new ChatModelFactory(settings, keys, server.Transport(), plan).MakeCodebaseAssistant(format);
    }

    private static async Task Send(CodebaseAssistantModels.Choice choice)
    {
        var request = new ChatRequest(choice.Model, [new SystemBlock("s")], [ChatMessage.User("Hi")], 50, ChatRequest.PurposeType.Assistant);
        try { await foreach (var _ in choice.Client.Stream(request)) { } } catch { }
    }

    [Fact]
    public async Task TheAssistantsCallsSayRoleAssistantAndStrongIsTheThinkers()
    {
        var server = new RecordingServer(UsedUp);
        var models = Assistant(CodebaseFormat.InheritedProject, server) ?? throw new InvalidOperationException("no assistant");
        await Send(models.Fast);
        Assert.Equal("assistant", server.Requests[^1].Header("OpenGrind-Role"));
        Assert.Equal("claude-haiku-5-5", server.Requests[^1].Json["model"]?.StringValue);
        await Send(models.Strong ?? throw new InvalidOperationException("no strong model"));
        Assert.Equal("thinker", server.Requests[^1].Header("OpenGrind-Role"));
        Assert.Equal("claude-sonnet-5-5", server.Requests[^1].Json["model"]?.StringValue);

        Assert.Null(Assistant(CodebaseFormat.Assessment, server)?.Strong); // Assessment has one fast model
        Assert.Null(Assistant(CodebaseFormat.CodeReading, server)?.Strong); // Code reading has one fast model
        Assert.Null(Assistant(CodebaseFormat.OnYourOwn, server)); // On your own has no assistant
    }

    [Fact]
    public void ASessionsModelsNeverIncludeTheAssistant()
    {
        var settings = new OpenGrindSettings();
        // An assistant on a provider with no key must not stop an interview from starting.
        settings.Models.Assistant = new RoleModel("gpt-6.1-terra", Effort.Low, ModelProvider.OpenAI);
        var keys = new APIKeyStore(new InMemorySecretBackend(new() { [APIKeyAccount.Anthropic] = "k" }), new Dictionary<string, string>());
        new ChatModelFactory(settings, keys).MakeModels();
    }

    private static TestCase Call(string id, string phase, bool visible) =>
        new(id, [JSONValue.Parse("""["Counter","total"]"""), JSONValue.Parse("[[],[]]")], JSONValue.Parse("[null,0]"),
            TestCase.CategoryType.Basic, visible, stage: phase);

    /// The page of the Swift tests, as `CodebasePage.question(page:)` reads it: a Counter with a fix and a build phase, Python only.
    /// `buildTests` adds a build example and a hidden build test.
    internal static CodebaseQuestion Question(bool buildTests = false)
    {
        List<TestCase> examples = [Call("e", "fix", true)];
        List<TestCase> hidden = [];
        if (buildTests)
        {
            examples.Add(Call("b", "build", true));
            hidden.Add(Call("h", "build", false));
        }
        const string statement = "Own the counter.";
        var dossier = new ProblemDossier(
            id: "tally", title: "Tally", difficulty: Difficulty.Easy, topics: [], statement: statement,
            examples: examples.Select(t => new Example(string.Join(", ", t.Args.Select(a => a.CompactText)), t.Expected.CompactText, stage: t.Stage)).ToList(),
            constraints: [], signature: new Signature.Design(new DesignSignature("Counter", [], [new DesignSignature.Method("total", [], new ValueType.Int())])),
            clarifications: [], solutionLadder: [], wrongApproaches: [], hints: [], tests: [.. examples, .. hidden], followUps: [],
            timePlan: TimePlan.Standard45, rubric: [], neverReveal: [], vocabulary: [], interviewerNotes: "", provenance: "catalog", schemaVersion: 2);
        return new CodebaseQuestion(
            "tally", "Tally", "A word counter.", Difficulty.Easy, "projects", "tools", statement,
            [CodebaseFormat.InheritedProject, CodebaseFormat.Assessment, CodebaseFormat.OnYourOwn],
            [new CodebasePhase("fix", "Fix", CodebasePhaseKind.Fix, "Fix it."), new CodebasePhase("build", "Build", CodebasePhaseKind.Build, "Build it.")],
            new Dictionary<CodeLanguage, BuildProject>
            {
                [CodeLanguage.Python] = new(CodeLanguage.Python, new Dictionary<string, string> { ["solution.py"] = "class Counter:\n    pass\n" }, "solution.py"),
            },
            [], new Dictionary<string, string> { ["total"] = "fix" }, dossier, testsMissing: false);
    }

    private static UserStore User(TemporaryDirectory temp) =>
        UserStore.Open(new UserStoreConfig(temp.File("user"), UserSchema.Bundled(), null, _ => long.MaxValue));

    [Fact]
    public async Task ACodebaseAttemptIsSavedWithItsFormatAndWorkLog()
    {
        var question = Question();
        var session = new CodebaseSession(question, CodebaseFormat.OnYourOwn, CodeLanguage.Python, new PassingRunner(), new ManualClock());
        session.Open("solution.py");
        session.Edit("solution.py", "class Counter:\n    def total(self):\n        return 0\n");
        await session.Run();
        Assert.Empty(session.Attempt().PhasesPassed); // a run of the round passes no phase on the record
        await session.Finish();
        using var temp = new TemporaryDirectory("opengrind-codebase");
        var store = new SessionStore(new OpenGrindPaths(temp.Url));
        var directory = store.SaveCodebasePractice(session.Attempt(), question, DateTimeOffset.FromUnixTimeSeconds(1_800_000_000), null, null,
            new OpenGrindSettings());
        var lines = File.ReadAllText(directory.WorkLogURL).Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.True(lines.Length == session.Log.Lines.Count && lines.Length == 4);
        Assert.Equal(CodebaseFormat.OnYourOwn, directory.ReadCodebase()?.Format);
        var entry = store.History().First();
        Assert.True(entry.Record.CodebaseFormat == CodebaseFormat.OnYourOwn && entry.Record.BuildFormat is null);
        Assert.True(entry.Practice?.PhasesPassed?.SequenceEqual(["fix"]) == true && entry.Practice?.Runs == 1);
        Assert.Null(entry.Practice?.FinalTally); // a verdict on the first phase only isn't the whole attempt

        var user = User(temp);
        new UserProgressStore(user).IndexAttempts(store.History());
        Assert.Equal("on-your-own", user.Database?.ScalarText("SELECT format FROM attempt")); // attempt.format is the Codebase format
        user.Close();
    }

    /// What you changed needs the project as the room opened it, and History files an Interview under Interview.
    [Fact]
    public void ACodebaseAttemptKeepsItsStartAndAnInterviewCountsAsOne()
    {
        var question = Question();
        var session = new CodebaseSession(question, CodebaseFormat.OnYourOwn, CodeLanguage.Python, new PassingRunner(), new ManualClock());
        session.Edit("solution.py", "class Counter:\n    def total(self):\n        return 0\n");
        using var temp = new TemporaryDirectory("opengrind-codebase-start");
        var store = new SessionStore(new OpenGrindPaths(temp.Url));
        var directory = store.SaveCodebasePractice(session.Attempt(), question, DateTimeOffset.FromUnixTimeSeconds(1_800_000_000), null, null,
            new OpenGrindSettings(), interview: true);
        Assert.Equivalent(new Dictionary<string, string> { ["solution.py"] = "class Counter:\n    pass\n" }, directory.ReadStartFiles(), strict: true);
        Assert.Contains("def total", directory.ReadProjectFiles()?["solution.py"]);
        var entry = store.History().First();
        Assert.True(entry.Record.Kind == SessionKind.Practice && entry.Kind == SessionKind.Interview);

        var user = User(temp);
        new UserProgressStore(user).IndexAttempts(store.History());
        Assert.Equal("interview", user.Database?.ScalarText("SELECT kind FROM attempt"));
        // A row indexed before this build said "practice": indexing again corrects it.
        user.Database?.Execute("UPDATE attempt SET kind = 'practice'");
        new UserProgressStore(user).IndexAttempts(store.History());
        Assert.Equal("interview", user.Database?.ScalarText("SELECT kind FROM attempt"));
        user.Close();
        Assert.Null(new SessionDirectory(temp.File("none")).ReadStartFiles()); // an older attempt has no start
    }

    /// Every phase open and every run green isn't solved: a run of the round judged no hidden test. Finish's verdict is.
    [Fact]
    public async Task OnlyFinishsVerdictCountsTowardSolved()
    {
        var question = Question(buildTests: true);
        var session = new CodebaseSession(question, CodebaseFormat.OnYourOwn, CodeLanguage.Python, new PassingRunner(), new ManualClock());
        await session.Run();
        await session.Run();
        Assert.True(session.Progress.IsComplete);
        var ran = SessionStore.Outcome(session.Attempt(), question, DateTimeOffset.UtcNow);
        Assert.True(ran.FinalTally is null && ran.PhasesPassed is { Count: 0 }, "runs alone never finish a Codebase attempt");
        await session.Finish();
        var judged = SessionStore.Outcome(session.Attempt(), question, DateTimeOffset.UtcNow);
        Assert.True(judged.FinalTally?.PassedEveryTest == true && judged.FinalTally?.HiddenTotal == 1);
        Assert.True(judged.PhasesPassed?.SequenceEqual(["fix", "build"]) == true && judged.Runs == 2, "Finish's judge is no run");
    }

    [Fact]
    public async Task AnAssessmentsVerdictIsItsSubmitAlone()
    {
        var question = Question();
        var session = new CodebaseSession(question, CodebaseFormat.Assessment, CodeLanguage.Python, new PassingRunner(), new ManualClock(),
            new CodebaseAssistantModels(new CodebaseAssistantModels.Choice(new ScriptedChatModel(new ScriptedChatModel.Script.Sequence([])), "m")));
        await session.Run();
        await session.Run();
        Assert.True(session.Progress.IsComplete);
        var unsubmitted = SessionStore.Outcome(session.Attempt(), question, DateTimeOffset.UtcNow);
        Assert.True(unsubmitted.LastRun is null && unsubmitted.FinalTally is null, "runs alone never finish an assessment");
        await session.Submit();
        var submitted = SessionStore.Outcome(session.Attempt(), question, DateTimeOffset.UtcNow);
        Assert.True(submitted.LastSubmit?.PassedEveryTest == true && submitted.FinalTally is not null);
        var missing = question with { TestsMissing = true };
        Assert.Null(SessionStore.Outcome(session.Attempt(), missing, DateTimeOffset.UtcNow).FinalTally); // nothing counts without the hidden tests
    }
}

/// Passes every test it is given.
internal sealed class PassingRunner : ICodeRunner
{
    public Task<List<CodeLanguage>> AvailableLanguages() => Task.FromResult<List<CodeLanguage>>([CodeLanguage.Python]);

    public Task<RunResult> Run(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests) =>
        Task.FromResult(new RunResult(RunResult.StatusType.Passed, language, tests.Select(t =>
            new CaseResult(t.Id, true, t.Visible, t.Args, t.Expected, t.Expected, outcome: CaseResult.OutcomeType.Passed)).ToList(), wallTimeMs: 1));
}
