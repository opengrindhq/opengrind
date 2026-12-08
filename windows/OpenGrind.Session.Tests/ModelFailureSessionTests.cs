using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session.Tests;

/// The check before starting (against fake model lists), the words for each failure, and the
/// session's side of a failure: switching a role's model by the person's choice only, the
/// report's failure kept on the saved outcome, and History writing the report again.
public class ModelFailureSessionTests
{
    // MARK: - The check before starting

    public static ModelAvailabilityChecker Checker(ModelProvider provider, string host)
    {
        var scheme = provider.UsesConfiguredServer ? "http" : "https";
        var suffix = provider.UsesConfiguredServer || provider is ModelProvider.OpenAI or ModelProvider.Groq or ModelProvider.OpenRouter ? "/v1" : "";
        return new ModelAvailabilityChecker(new() { [provider] = new Uri($"{scheme}://{host}{suffix}") }, StubURLProtocol.Session(), new ModelListCache());
    }

    public static string Host() => $"models-{Guid.NewGuid().ToString().ToLowerInvariant()}.test";

    [Fact]
    public async Task ClaudesListNamesDatedSnapshotsAndAliasesPass()
    {
        var host = Host();
        StubURLProtocol.Register(host, 200, """
            {"data": [{"type": "model", "id": "claude-haiku-5-5-20261001", "display_name": "Claude Haiku 5.5"},
                      {"type": "model", "id": "claude-opus-5-5", "display_name": "Claude Opus 5.5"}], "has_more": false}
            """, path: "/v1/models");
        var checker = Checker(ModelProvider.Anthropic, host);
        var settings = new ProviderSettings();
        Assert.Equal(new ModelCheckResult.Available(), await checker.Check(new RoleModel("claude-haiku-5-5", Effort.Low), settings, "k"));
        Assert.Equal(new ModelCheckResult.Available(), await checker.Check(new RoleModel("claude-opus-5-5", Effort.High), settings, "k"));
        // a shorter id isn't a dated snapshot of a longer one
        Assert.Equal(new ModelCheckResult.Missing(2), await checker.Check(new RoleModel("claude-haiku-5", Effort.Low), settings, "k"));
        Assert.Equal(["/v1/models"], StubURLProtocol.RequestedPaths(host)); // one listing, cached for every later check
    }

    [Fact]
    public async Task GeminiAndOllamaNamesAreMatchedTheirWay()
    {
        var gemini = Host();
        StubURLProtocol.Register(gemini, 200, """
            {"models": [{"name": "models/gemini-3.8-flash"}, {"name": "models/gemini-3.5-flash-lite"}]}
            """, path: "/v1beta/models");
        Assert.Equal(new ModelCheckResult.Available(), await Checker(ModelProvider.Gemini, gemini).Check(
            new RoleModel("gemini-3.8-flash", Effort.Low, ModelProvider.Gemini), new ProviderSettings(), "k"));

        var ollama = Host();
        StubURLProtocol.Register(ollama, 200, """{"models": [{"name": "qwen3:latest"}, {"name": "llama3.2:3b"}]}""", path: "/api/tags");
        var checker = Checker(ModelProvider.Ollama, ollama);
        Assert.Equal(new ModelCheckResult.Available(), await checker.Check(new RoleModel("qwen3", Effort.Low, ModelProvider.Ollama), new ProviderSettings(), null));
        Assert.Equal(new ModelCheckResult.Missing(2), await checker.Check(new RoleModel("qwen3:8b", Effort.Low, ModelProvider.Ollama), new ProviderSettings(), null));
    }

    [Fact]
    public async Task ARefusedKeyBlocksAndNoAnswerDoesnt()
    {
        var host = Host();
        StubURLProtocol.Register(host, 401, """{"error": {"message": "Incorrect API key provided.", "code": "invalid_api_key"}}""", path: "/v1/models");
        var rejected = await Checker(ModelProvider.OpenAI, host).Check(
            new RoleModel("gpt-6-luna", Effort.Low, ModelProvider.OpenAI), new ProviderSettings(), "k");
        Assert.Equal(new ModelCheckResult.KeyRejected("Incorrect API key provided."), rejected);
        Assert.True(rejected.BlocksStart);

        // Nothing answers at this host: the network error is unknown, which never blocks.
        var silent = await Checker(ModelProvider.OpenAI, Host()).Check(
            new RoleModel("gpt-6-luna", Effort.Low, ModelProvider.OpenAI), new ProviderSettings(), "k");
        Assert.IsType<ModelCheckResult.Unknown>(silent);
        Assert.False(silent.BlocksStart);

        var error = Host();
        StubURLProtocol.Register(error, 503, "upstream down", path: "/v1/models");
        var busy = await Checker(ModelProvider.OpenAI, error).Check(
            new RoleModel("gpt-6-luna", Effort.Low, ModelProvider.OpenAI), new ProviderSettings(), "k");
        Assert.False(busy.BlocksStart);
    }

    [Fact]
    public async Task RolesOnOneProviderShareOneListing()
    {
        var host = Host();
        StubURLProtocol.Register(host, 200, """{"data": [{"id": "claude-haiku-5-5"}, {"id": "claude-sonnet-5-5"}]}""", path: "/v1/models");
        var checker = Checker(ModelProvider.Anthropic, host);
        var keys = new APIKeyStore(new InMemorySecretBackend(), new Dictionary<string, string>());
        keys.SetKey("sk-ant-test", APIKeyAccount.Anthropic);
        var results = await checker.Check([ModelRole.Talker, ModelRole.Thinker, ModelRole.Report], new OpenGrindSettings(), keys);
        Assert.Equal(new ModelCheckResult.Available(), results[ModelRole.Talker]);
        Assert.Equal(new ModelCheckResult.Available(), results[ModelRole.Thinker]);
        Assert.Equal(new ModelCheckResult.Missing(2), results[ModelRole.Report]); // Opus isn't in this list
        Assert.Single(StubURLProtocol.RequestedPaths(host));
    }

    private static InterviewSession CheckedSession(SessionServices.ModelCheckType check)
    {
        var (models, _) = InterviewSessionTests.ScriptedModels();
        return new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Text), new OpenGrindSettings(),
            new SessionServices(new SessionServices.ModelsSource.Provided(models), runner: new FakeCodeRunner(), modelCheck: check));
    }

    [Fact]
    public async Task AModelNotListedBlocksTheStartWithTheRole()
    {
        var session = CheckedSession((_, roles) => Task.FromResult(roles.ToDictionary(
            r => r, r => r == ModelRole.Talker ? (ModelCheckResult)new ModelCheckResult.Missing(4) : new ModelCheckResult.Available())));
        await session.Prepare();
        var state = session.State;
        var blocked = Assert.IsType<SessionStatus.Blocked>(state.Status); // blocked by the check
        var unavailable = Assert.IsType<SessionBlocker.ModelsUnavailable>(blocked.Blocker);
        var problems = unavailable.Problems;
        Assert.Equal([ModelRole.Talker], problems.Select(p => p.Role));
        Assert.Equal("Haiku 5.5 (the talker) isn't in Claude's model list for this key. Pick another model.", problems[0].Message);
        Assert.False(new SessionBlocker.ModelsUnavailable(problems).TextModeWouldHelp);
        Assert.IsType<PreparationProgress.StepState.Failed>(state.Preparation[PreparationProgress.StepKind.ModelCheck]);
    }

    [Fact]
    public async Task AnUnansweredCheckIsNotedQuietly()
    {
        var session = CheckedSession((_, roles) => Task.FromResult(roles.ToDictionary(
            r => r, _ => (ModelCheckResult)new ModelCheckResult.Unknown("The request timed out."))));
        await session.Prepare();
        Assert.IsType<SessionStatus.Ready>(session.State.Status);
        Assert.Equal(new PreparationProgress.StepState.Done("Not confirmed for talker, thinker, report"),
            session.State.Preparation[PreparationProgress.StepKind.ModelCheck]);
        Assert.Empty(session.State.Preparation.Warnings); // no warning gate before the start
    }

    // MARK: - Words

    [Fact]
    public void EachKindSaysWhatFailedWhyAndWhatToDo()
    {
        static ModelFailureText Text(ModelFailureKind kind, string provider = "anthropic-talker", string model = "claude-haiku-5-5",
            ChatRequest.PurposeType purpose = ChatRequest.PurposeType.Talker) =>
            new(new ModelFailure(purpose, kind, provider, model, "HTTP 400: x"));
        Assert.Equal("The interviewer stopped answering", Text(ModelFailureKind.OutOfCredit).Title);
        Assert.Equal("Claude says this key is out of credit or over its quota.", Text(ModelFailureKind.OutOfCredit).Reason);
        Assert.Contains("Claude Console", Text(ModelFailureKind.OutOfCredit).Advice);
        Assert.Contains("OpenAI platform", Text(ModelFailureKind.OutOfCredit, "openai-thinker", "gpt-6-luna", ChatRequest.PurposeType.Thinker).Advice);
        Assert.Contains("OpenRouter account", Text(ModelFailureKind.OutOfCredit, "openrouter-report", "x", ChatRequest.PurposeType.Report).Advice);
        Assert.StartsWith("Haiku 5.5 on Claude is busy", Text(ModelFailureKind.Temporary).Reason);
        Assert.Contains("ollama pull qwen3:8b", Text(ModelFailureKind.ModelUnavailable, "ollama-talker", "qwen3:8b").Advice);
        Assert.Equal("Ollama at 127.0.0.1:11434 isn't answering, or has no model loaded.", Text(ModelFailureKind.LocalServerDown, "ollama-talker", "qwen3").Reason);
        Assert.Contains("LM Studio", Text(ModelFailureKind.LocalServerDown, "lmStudio-talker", "qwen3").Advice);
        Assert.Contains("Settings → Keys", Text(ModelFailureKind.KeyRejected, "gemini-report", "gemini-3.8-flash", ChatRequest.PurposeType.Report).Advice);
        Assert.Contains("Settings → Advanced", Text(ModelFailureKind.KeyRejected, "custom-talker", "qwen3").Advice); // the custom server's key is with its address
        Assert.Contains("larger context", Text(ModelFailureKind.TooLarge).Advice);
        Assert.Contains("safety filter", Text(ModelFailureKind.Blocked).Reason);
        foreach (var kind in Enum.GetValues<ModelFailureKind>())
        {
            var words = Text(kind);
            Assert.True(!words.Reason.Contains("HTTP") && !words.Advice.Contains('{'), $"no codes or JSON in the words: {kind}");
        }
    }

    [Fact]
    public void AKeyCheckThatIsNeitherYesNorNoIsSaidPlainly()
    {
        Assert.StartsWith("The key works, but OpenAI says the account is out of credit",
            APIKeyVerifier.Plain(429, "You exceeded your current quota, please check your plan and billing details.", ModelProvider.OpenAI));
        Assert.StartsWith("Groq is busy or out of reach", APIKeyVerifier.Plain(503, null, ModelProvider.Groq));
    }

    // MARK: - Switching and the report

    [Fact]
    public async Task SwitchingTheTalkerResumesThePausedInterviewOnTheNewModel()
    {
        var usage = new Usage(inputTokens: 10, outputTokens: 10);
        var failing = new ScriptedChatModel(new ScriptedChatModel.Script.ByPurpose(new()
        {
            [ChatRequest.PurposeType.Talker] =
            [
                new ScriptedChatModel.Response(InterviewSessionTests.Intro, usage: usage),
                ScriptedChatModel.Response.Failure(new ChatModelError.Http(429, "insufficient_quota", "You exceeded your current quota.")),
            ],
            [ChatRequest.PurposeType.Thinker] = [new ScriptedChatModel.Response(Fixtures.NotebookJSON())],
            [ChatRequest.PurposeType.Report] = [new ScriptedChatModel.Response(Fixtures.ReportJSON, usage: usage)],
        }), exhaustion: ScriptedChatModel.Exhaustion.RepeatLast, providerName: "openai-talker");
        var replacement = new ScriptedChatModel(new ScriptedChatModel.Script.Sequence([new ScriptedChatModel.Response("Yes, it can be empty.", usage: usage)]),
            exhaustion: ScriptedChatModel.Exhaustion.RepeatLast);
        var gate = new Lock();
        var switched = new List<(ModelRole Role, string Model)>();
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Text), new OpenGrindSettings(),
            new SessionServices(
                new SessionServices.ModelsSource.Provided(new ChatModels(failing, failing, failing)),
                runner: new FakeCodeRunner(), modelSwitch: (role, settings) =>
                {
                    lock (gate) switched.Add((role, settings.Models[role].Model));
                    return replacement;
                }));
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        await session.Send("Can the list be empty?");
        await FixtureWaiting.Eventually("paused", () => session.LatestSnapshot?.TalkerFailure is not null);
        Assert.Equal(ModelFailureKind.OutOfCredit, session.LatestSnapshot?.TalkerFailure?.Kind);
        Assert.True(session.LatestSnapshot?.IsPaused);
        lock (gate) Assert.Empty(switched); // nothing switches by itself

        await session.SwitchModel(ModelRole.Talker, new RoleModel("gemini-3.8-flash", Effort.Low, ModelProvider.Gemini));
        lock (gate) Assert.Equal([(ModelRole.Talker, "gemini-3.8-flash")], switched);
        Assert.Equal("gemini-3.8-flash", session.CurrentModels.Talker.Model);
        await session.RetryTalker();
        await FixtureWaiting.Eventually("answered", () => session.LatestSnapshot?.Transcript.LastOrDefault()?.Text == "Yes, it can be empty.");
        var transcript = session.LatestSnapshot?.Transcript.Select(e => e.Text).ToList() ?? [];
        Assert.Contains(InterviewSessionTests.Intro, transcript);
        Assert.Contains("Can the list be empty?", transcript);
        await session.End(generateReport: false);
    }

    [Fact]
    public async Task ASuppliedSessionWithoutASwitcherSaysSo()
    {
        var (models, _) = InterviewSessionTests.ScriptedModels();
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Text), new OpenGrindSettings(),
            new SessionServices(new SessionServices.ModelsSource.Provided(models)));
        await Assert.ThrowsAsync<SessionError.CannotSwitchModel>(() =>
            session.SwitchModel(ModelRole.Report, new RoleModel("claude-sonnet-5-5", Effort.High)));
    }

    [Fact]
    public async Task AFailedReportIsSavedWithItsKindAndCanBeWrittenWithAnotherModel()
    {
        using var temp = new TemporaryDirectory();
        var usage = new Usage(inputTokens: 10, outputTokens: 10);
        var scripted = new ScriptedChatModel(new ScriptedChatModel.Script.ByPurpose(new()
        {
            [ChatRequest.PurposeType.Talker] = [new ScriptedChatModel.Response(InterviewSessionTests.Intro, usage: usage)],
            [ChatRequest.PurposeType.Thinker] = [new ScriptedChatModel.Response(Fixtures.NotebookJSON())],
            [ChatRequest.PurposeType.Report] = [ScriptedChatModel.Response.Failure(new ChatModelError.Http(404, "not_found_error", "model: claude-opus-5-5"))],
        }), exhaustion: ScriptedChatModel.Exhaustion.RepeatLast);
        var models = new ChatModels(scripted, scripted, scripted);
        var good = new ScriptedChatModel(new ScriptedChatModel.Script.Sequence([new ScriptedChatModel.Response(Fixtures.ReportJSON, usage: usage)]),
            exhaustion: ScriptedChatModel.Exhaustion.RepeatLast);
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Text), new OpenGrindSettings(),
            new SessionServices(new SessionServices.ModelsSource.Provided(models), store: new SessionStore(temp.Url), modelSwitch: (_, _) => good));
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        var failed = await session.End();
        Assert.Null(failed.Report);
        var failure = failed.Outcome.ReportFailure ?? throw new InvalidOperationException("no report failure");
        Assert.Equal(ModelFailureKind.ModelUnavailable, failure.Kind);
        Assert.Equal(ChatRequest.PurposeType.Report, failure.Purpose);
        Assert.Equal("claude-opus-5-5", failure.Model);
        // Saved before the report call and kept after it: the transcript and the outcome.
        var directory = failed.Directory ?? throw new InvalidOperationException("no directory");
        var saved = new SessionStore(temp.Url).Load(directory.Id);
        Assert.Equal(failure, saved.Entry.Outcome?.ReportFailure);
        Assert.NotEmpty(saved.Transcript);
        Assert.NotNull(saved.ReportInput);

        await session.SwitchModel(ModelRole.Report, new RoleModel("claude-sonnet-5-5", Effort.High));
        var report = await session.RetryReport();
        Assert.Equivalent(Fixtures.Checked(Fixtures.Report, directory), report, strict: true);
        Assert.Null(new SessionStore(temp.Url).Load(directory.Id).Entry.Outcome?.ReportFailure);
    }

    [Fact]
    public async Task HistorysWriteReportSavesWhyItFailed()
    {
        using var temp = new TemporaryDirectory();
        var (models, _) = InterviewSessionTests.ScriptedModels();
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Text), new OpenGrindSettings(),
            new SessionServices(new SessionServices.ModelsSource.Provided(models), store: new SessionStore(temp.Url)));
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        var result = await session.End(generateReport: false);
        var id = result.Directory?.Id ?? throw new InvalidOperationException("no directory");
        var store = new SessionStore(temp.Url);
        var overloaded = new ScriptedChatModel(new ScriptedChatModel.Script.Sequence(
            [ScriptedChatModel.Response.Failure(new ChatModelError.Http(529, "overloaded_error", "Overloaded"))]));
        await Assert.ThrowsAnyAsync<Exception>(() =>
            store.WriteReport(id, new OpenGrindSettings().ReportGenerator(), overloaded, new RoleModel("claude-opus-5-5", Effort.High)));
        Assert.Equal(ModelFailureKind.Temporary, store.Load(id).Entry.Outcome?.ReportFailure?.Kind);
    }

    /// Each kind at the report: sorted and saved on the outcome, the rest of the session saved.
    [Theory]
    [InlineData(ModelFailureKind.Temporary, 529, "overloaded_error", "Overloaded")]
    [InlineData(ModelFailureKind.OutOfCredit, 402, "billing_error", "Billing problem.")]
    [InlineData(ModelFailureKind.ModelUnavailable, 404, "not_found_error", "model: claude-opus-5-5")]
    [InlineData(ModelFailureKind.KeyRejected, 401, "authentication_error", "invalid x-api-key")]
    [InlineData(ModelFailureKind.TooLarge, 400, "invalid_request_error", "prompt is too long: 210000 tokens > 200000 maximum")]
    [InlineData(ModelFailureKind.Blocked, 403, null, "Your input was flagged for moderation.")]
    [InlineData(ModelFailureKind.Unknown, 400, "invalid_request_error", "Unexpected field `foo`.")]
    public async Task EveryKindAtTheReportIsSavedOnTheOutcome(ModelFailureKind kind, int status, string? type, string message)
    {
        using var temp = new TemporaryDirectory();
        var scripted = new ScriptedChatModel(new ScriptedChatModel.Script.ByPurpose(new()
        {
            [ChatRequest.PurposeType.Talker] = [new ScriptedChatModel.Response(InterviewSessionTests.Intro)],
            [ChatRequest.PurposeType.Thinker] = [new ScriptedChatModel.Response(Fixtures.NotebookJSON())],
            [ChatRequest.PurposeType.Report] = [ScriptedChatModel.Response.Failure(new ChatModelError.Http(status, type, message))],
        }), exhaustion: ScriptedChatModel.Exhaustion.RepeatLast);
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), mode: IOMode.Text), new OpenGrindSettings(),
            new SessionServices(new SessionServices.ModelsSource.Provided(new ChatModels(scripted, scripted, scripted)), store: new SessionStore(temp.Url)));
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        var result = await session.End();
        Assert.Equal(kind, result.Outcome.ReportFailure?.Kind);
        var saved = new SessionStore(temp.Url).Load(result.Directory?.Id ?? throw new InvalidOperationException("no directory"));
        Assert.Equal(kind, saved.Entry.Outcome?.ReportFailure?.Kind);
        Assert.NotNull(saved.ReportInput); // everything the report needs was saved first
    }

    /// The start check, per result: only a list without the model, or a refused key, blocks.
    [Theory]
    [InlineData("available", false)]
    [InlineData("missing", true)]
    [InlineData("keyRejected", true)]
    [InlineData("timedOut", false)]
    [InlineData("503", false)]
    public async Task EachCheckResultBlocksOrNot(string name, bool blocks)
    {
        ModelCheckResult result = name switch
        {
            "available" => new ModelCheckResult.Available(),
            "missing" => new ModelCheckResult.Missing(3),
            "keyRejected" => new ModelCheckResult.KeyRejected("no"),
            "timedOut" => new ModelCheckResult.Unknown("The request timed out."),
            _ => new ModelCheckResult.Unknown("HTTP 503"),
        };
        var session = CheckedSession((_, roles) => Task.FromResult(roles.ToDictionary(
            r => r, r => r == ModelRole.Thinker ? result : new ModelCheckResult.Available())));
        await session.Prepare();
        var blocked = session.State.Status is SessionStatus.Blocked { Blocker: SessionBlocker.ModelsUnavailable };
        Assert.Equal(blocks, blocked);
    }
}
