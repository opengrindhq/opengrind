using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// What the review of 17 Nov found in the plan's first build, one test each.
public class PlanReviewFixTests
{
    private static readonly SeenReply UsedUp = SeenReply.Json(402, """{"error":{"code":"used_up","message":"Used up."}}""");
    private static readonly SeenReply WrongModel = SeenReply.Json(409, """{"error":{"code":"wrong_model","message":"No."}}""");

    private static ChatModels Models(RecordingServer server, PlanSession? session = null, PlanRoles? roles = null)
    {
        var plan = new PlanAccess(server.BaseURL, session ?? new PlanSession("sess-1"), clientVersion: "mac/1.2.3", urlSession: server.Session());
        var keys = new APIKeyStore(new InMemorySecretBackend([]), new Dictionary<string, string>());
        return new ChatModelFactory(new OpenGrindSettings().Applying(roles ?? PlanRoutingTests.Roles), keys, server.Transport(), plan).MakeModels();
    }

    private static async Task<Exception?> Drain(IChatModel model, ChatRequest request)
    {
        try
        {
            await foreach (var _ in model.Stream(request)) { }
            return null;
        }
        catch (Exception error)
        {
            return error;
        }
    }

    private static string PlanJSON(string talker, string? effort)
    {
        var e = effort is null ? "null" : $"\"{effort}\"";
        return """{"status":"active","used":5,"resets":"2026-12-17T09:30:00Z","roles":{"talker":{"format":"claude","model":""" + "\"" + talker + "\",\"effort\":" + e
            + """},"thinker":{"format":"chat","model":"b","effort":null},"report":{"format":"claude","model":"c","effort":null},"teacher":{"format":"claude","model":"d","effort":null}}}""";
    }

    // MARK: 1. A Google email is never the suggested name

    [Fact]
    public async Task ALinkedAccountSignedInThroughGoogleKeepsNoGitHubNameAcrossARelaunch()
    {
        var api = new RecordingServer(SeenReply.Json(200, """{"session":"s","login":"ada@example.com","account":{"since":"2026-01-01","canPost":true,"reason":null,"logins":["github","google"]}}"""));
        var client = new CommunityClient("gh", api.BaseURL, api.Session());
        var account = await client.ExchangeGoogleIDToken("t"); // no earlier local account
        Assert.Equal([CommunityClient.Login.Github, CommunityClient.Login.Google], account.Logins);
        Assert.Null(account.GithubName);

        // Saved, then read back as a relaunch does.
        var relaunched = CommunityClient.Account.FromJson(account.ToJson());
        Assert.Equal(account, relaunched);
        Assert.Null(relaunched!.GithubName); // the email must not come back as a name
        Assert.Equal("ada@example.com", relaunched.GoogleEmail);
        Assert.Equal("ada@example.com", relaunched.Login);

        // Through the credential store's own store, which is what a relaunch reads.
        var store = new InMemoryAccountStore();
        store.Save(account);
        Assert.Null(store.Load()?.GithubName);
    }

    [Fact]
    public void OnlyARecordWithNoLoginsAtAllMayTakeItsLoginAsTheGitHubName()
    {
        const string legacy = """{"session":"s","login":"ada-gh","since":"2016-09-13","canPost":true}""";
        Assert.Equal("ada-gh", CommunityClient.Account.FromJson(legacy)?.GithubName);
        const string modern = """{"session":"s","login":"ada@example.com","since":"2026-01-01","canPost":true,"logins":["github","google"],"googleEmail":"ada@example.com"}""";
        Assert.Null(CommunityClient.Account.FromJson(modern)?.GithubName);
    }

    // MARK: 2. Signing in again reaches a client that already exists

    [Fact]
    public async Task AClientBuiltBeforeASignInAgainSendsTheNewToken()
    {
        var server = new RecordingServer(UsedUp);
        var session = new PlanSession("old-token");
        var built = Models(server, session);
        var request = PlanTestRequests.Talker("claude-haiku-5-5", [ChatMessage.User("Hi.")]);
        await Drain(built.Talker, request);
        session.Set("new-token");
        await Drain(built.Talker, request);
        Assert.Equal(["old-token", "new-token"], server.Requests.Select(r => r.Header("x-api-key")));
    }

    // MARK: 6 and 7. Recovering from a wrong model

    [Fact]
    public async Task AWrongModelRecoveryRecomputesTheRolesRequestSettings()
    {
        var server = new RecordingServer((request, _) =>
        {
            if (request.Path == "/v1/plan") return SeenReply.Json(200, PlanJSON("claude-opus-5-5", "high"));
            return request.Json["model"]?.StringValue == "claude-haiku-5-5" ? WrongModel : UsedUp;
        });
        var built = Models(server);
        var request = PlanTestRequests.Talker("claude-haiku-5-5", [ChatMessage.User("Hi.")]);
        Assert.True(request.MaxTokens == 250 && request.Effort == Effort.Low);
        await Drain(built.Talker, request);

        var calls = server.Requests.Where(r => r.Path != "/v1/plan").ToList();
        Assert.Equal(2, calls.Count);
        Assert.Equal(250, calls[0].Json["max_tokens"]?.IntValue);
        Assert.Equal("claude-opus-5-5", calls[1].Json["model"]?.StringValue);
        // Opus can't turn thinking off: the budget a thinking talker gets, and the plan's effort.
        Assert.Equal(4_000, calls[1].Json["max_tokens"]?.IntValue); // a 250-token budget could be spent thinking; the plan's cap is the most it takes
        Assert.Equal("high", calls[1].Json["output_config"]?["effort"]?.StringValue);
    }

    [Fact]
    public void AdjustingFollowsTheRoleAndNeverShrinksARequest()
    {
        var request = PlanTestRequests.Talker("claude-haiku-5-5", [ChatMessage.User("Hi.")]);
        var opus = PlanRoutedModel.Adjusting(request, ModelRole.Talker, new PlanRoleModel(PlanFormat.Claude, "claude-opus-5-5", "high"));
        Assert.True(opus.Model == "claude-opus-5-5" && opus.Effort == Effort.High && opus.MaxTokens == 4_000, "a thinking talker's budget, but never over the plan's cap");
        var haiku = PlanRoutedModel.Adjusting(request, ModelRole.Teacher, new PlanRoleModel(PlanFormat.Claude, "claude-haiku-5-5", null));
        Assert.Equal(250, haiku.MaxTokens); // a model that can turn thinking off keeps the line-sized budget
        var thinker = PlanRoutedModel.Adjusting(request, ModelRole.Thinker, new PlanRoleModel(PlanFormat.Chat, "deepseek/deepseek-v4.1-flash-1017", "medium"));
        Assert.True(thinker.Effort == Effort.Medium && thinker.MaxTokens == 250, "the thinker's budget is its prompt's, not the plan's");
    }

    [Fact]
    public async Task AnAuthFailureWhileRecoveringIsSaidAsItself()
    {
        var server = new RecordingServer((request, _) =>
            request.Path == "/v1/plan" ? SeenReply.Json(401, """{"error":{"code":"unauthorized","message":"Sign in."}}""") : WrongModel);
        var error = await Drain(Models(server).Talker, PlanTestRequests.Talker("claude-haiku-5-5", [ChatMessage.User("Hi.")]));
        Assert.Equal(new ChatModelError.Http(401, "unauthorized", "Your sign-in has expired."), error);
        // The room reads it as a plan failure that asks to sign in again.
        var failure = ModelFailure.Of(error!, ChatRequest.PurposeType.Talker, "plan-talker", "m");
        Assert.Equal("Your sign-in has expired", new ModelFailureText(failure).Title);
    }

    [Fact]
    public async Task APlanThatEndedWhileRecoveringIsSaidAsNoPlan()
    {
        var server = new RecordingServer((request, _) =>
            request.Path == "/v1/plan" ? SeenReply.Json(200, """{"status":"none"}""") : WrongModel);
        var error = await Drain(Models(server).Thinker, PlanTestRequests.Talker("x", [ChatMessage.User("Hi.")]));
        Assert.Equal(new PlanFailure.NoPlan().ChatError, error);
    }

    // MARK: 8. No key is read for the plan

    public sealed class CountingBackend : ISecretBackend
    {
        private readonly InMemorySecretBackend inner = new(new() { [APIKeyAccount.Anthropic] = "a", [APIKeyAccount.Gemini] = "g", [APIKeyAccount.OpenRouter] = "o" });
        private int count;
        public int Touches => Volatile.Read(ref count);
        public string? Read(string service, string account) { Interlocked.Increment(ref count); return inner.Read(service, account); }
        public void Write(string secret, string service, string account) => inner.Write(secret, service, account);
        public void Delete(string service, string account) => inner.Delete(service, account);
        public SecretPresence? Presence(string service, string account) { Interlocked.Increment(ref count); return ((ISecretBackend)inner).Presence(service, account); }
        public string? AlreadyRead(string service, string account) => ((ISecretBackend)inner).AlreadyRead(service, account);
    }

    [Fact]
    public async Task TheAvailabilityCheckOfPlanRolesReadsNoKey()
    {
        var backend = new CountingBackend();
        var keys = new APIKeyStore(backend, new Dictionary<string, string>());
        var settings = new OpenGrindSettings().Applying(PlanRoutingTests.Roles);
        var results = await new ModelAvailabilityChecker().Check([ModelRole.Talker, ModelRole.Thinker, ModelRole.Report], settings, keys);
        Assert.Equal(0, backend.Touches); // a credential store read can show a prompt
        Assert.All(results.Values, result => Assert.IsType<ModelCheckResult.Unknown>(result)); // the plan's server refuses a wrong model itself
        // The same check for the person's own roles still reads the key it needs.
        await new ModelAvailabilityChecker(new() { [ModelProvider.Anthropic] = new Uri("https://nobody.invalid") }).Check([ModelRole.Talker], new OpenGrindSettings(), keys);
        Assert.True(backend.Touches > 0);
    }

    // MARK: 9. A plan Claude talker's prompt cache is primed

    [Fact]
    public async Task PreparingAPlanSessionPrimesTheClaudeCacheWithoutWarmingAConnectionOrReadingAKey()
    {
        var server = new RecordingServer(UsedUp);
        var backend = new CountingBackend();
        var plan = new PlanAccess(server.BaseURL, "sess-1", clientVersion: "mac/1.2.3", urlSession: server.Session());
        using var temp = new TemporaryDirectory();
        var services = new SessionServices(
            new SessionServices.ModelsSource.Factory(new APIKeyStore(backend, new Dictionary<string, string>()), server.Transport()),
            runner: new FakeCodeRunner(), store: new SessionStore(temp.Url), plan: plan);
        var session = new InterviewSession(
            new InterviewSetup(Fixtures.Dossier(), CodeLanguage.Python, 45, mode: IOMode.Text),
            new OpenGrindSettings().Applying(PlanRoutingTests.Roles), services);
        await session.Prepare();

        var preparation = session.State.Preparation;
        Assert.Equal(new PreparationProgress.StepState.Skipped("The talker has no connection to warm up."), preparation[PreparationProgress.StepKind.Connection]);
        Assert.NotEqual(new PreparationProgress.StepState.Skipped("The talker has no prompt cache to prime."),
            preparation[PreparationProgress.StepKind.PromptCache]); // priming isn't gated on warming
        var primes = server.Requests.Where(r => r.Method == "POST" && r.Path == "/v1/ai/claude/v1/messages").ToList();
        Assert.Single(primes); // one priming request went out
        Assert.Equal("talker", primes[0].Header("OpenGrind-Role"));
        Assert.Equal("sess-1", primes[0].Header("x-api-key"));
        Assert.Equal("claude-haiku-5-5", primes[0].Json["model"]?.StringValue);
        Assert.DoesNotContain(server.Requests, r => r.Method == "GET"); // no model-list warm-up on the plan
        Assert.Equal(0, backend.Touches);
    }
}

/// Swift's `ChatRequest.talker(model:messages:)` from PlanTests.swift: a short talker-sized request for the wire tests.
internal static class PlanTestRequests
{
    public static ChatRequest Talker(string model, List<ChatMessage> messages) =>
        new(model, [new SystemBlock("You are Sam.", cache: true)], messages, 250, ChatRequest.PurposeType.Talker, ThinkingMode.Disabled, Effort.Low);
}
