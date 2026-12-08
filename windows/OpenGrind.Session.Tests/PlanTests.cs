using System.Globalization;
using System.Text;
using System.Text.Json;
using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// The paid plan's app side, against a mocked plan server. The real server doesn't exist yet: none of this has run
/// against it.
public class PlanStateTests
{
    public const string Active = """
        {"status":"active","used":37,"resets":"2026-12-17T09:30:00Z","roles":{
          "talker":{"format":"claude","model":"claude-haiku-5-5","effort":null},
          "thinker":{"format":"chat","model":"deepseek/deepseek-v4.1-flash-1017","effort":"medium"},
          "report":{"format":"claude","model":"claude-opus-5-5","effort":"high"},
          "teacher":{"format":"gemini","model":"gemini-3.8-flash","effort":"low"}}}
        """;

    internal static PlanState Decode(string json) => JsonSerializer.Deserialize(Encoding.UTF8.GetBytes(json), SessionJson.Default.PlanState)!;

    internal static readonly CultureInfo Us = CultureInfo.InvariantCulture;
    internal static TimeZoneInfo Zone(string id) => TestEnvironment.Zone(id);

    [Fact]
    public void AnActivePlanReadsWithItsRolesAndPercentage()
    {
        var plan = Decode(Active);
        Assert.Equal(PlanState.StatusType.Active, plan.Status);
        Assert.True(plan.AllowsCalls);
        Assert.Equal(37, plan.PercentUsed);
        Assert.Equal(PlanFormat.Chat, plan.Roles?.Thinker.Format);
        Assert.Null(plan.Roles?.Talker.Effort);
        Assert.Equal(DateTimeOffset.Parse("2026-12-17T09:30:00Z", CultureInfo.InvariantCulture), plan.ResetsDate);
    }

    [Fact]
    public void TheResetDateIsSaidInThePersonsOwnTimeZone()
    {
        var plan = Decode(Active);
        Assert.Equal("Dec 17, 2026", plan.ResetsText(TimeZoneInfo.Utc, Us));
        // 09:30 UTC is already the 17th in Kolkata and still the 17th in Los Angeles' early hours.
        Assert.Equal("Dec 17, 2026", plan.ResetsText(Zone("Asia/Kolkata"), Us));
        Assert.Equal("Dec 17, 2026", plan.ResetsText(Zone("Pacific/Kiritimati"), Us));
        Assert.Equal("Dec 18, 2026", new PlanState(PlanState.StatusType.Active, used: 1, resets: "2026-12-17T23:30:00Z").ResetsText(Zone("Asia/Kolkata"), Us));
    }

    [Fact]
    public void ThePercentageIsClampedAndNeverAnAmount()
    {
        Assert.Equal(100, new PlanState(PlanState.StatusType.Active, used: 140).PercentUsed);
        Assert.Equal(0, new PlanState(PlanState.StatusType.Active, used: -5).PercentUsed);
        Assert.Equal(0, new PlanState(PlanState.StatusType.Active).PercentUsed);
        // Fields the contract doesn't have are ignored: the app can't show what it is never given.
        var plan = Decode("""{"status":"active","used":5,"resets":"2026-12-17T09:30:00Z","dollars":12.5,"tokens":9000}""");
        Assert.Equal(5, plan.PercentUsed);
    }

    [Fact]
    public void EachStatusReads()
    {
        Assert.Equal(PlanState.StatusType.NoPlan, Decode("""{"status":"none"}""").Status);
        Assert.False(Decode("""{"status":"none"}""").AllowsCalls);
        var ending = Decode("""{"status":"ending","used":80,"resets":"2026-12-17T09:30:00Z"}""");
        Assert.True(ending.Status == PlanState.StatusType.Ending && ending.AllowsCalls);
        var hold = Decode("""{"status":"on_hold","used":10,"resets":"2026-12-17T09:30:00Z"}""");
        Assert.True(hold.Status == PlanState.StatusType.OnHold && !hold.AllowsCalls);
        Assert.Equal(PlanState.StatusType.NoPlan, Decode("""{"status":"paused_for_review"}""").Status); // a status this build doesn't know promises nothing
    }

    [Fact]
    public void RolesInAFormatThisBuildCannotCallDontCostTheAnswer()
    {
        var plan = Decode("""{"status":"active","used":5,"resets":"2026-12-17T09:30:00Z","roles":{"talker":{"format":"smoke-signals","model":"x"}}}""");
        Assert.Equal(5, plan.PercentUsed);
        Assert.Null(plan.Roles);
    }

    [Fact]
    public void TheRolesFillASessionsSettingsAndLeaveTheOwnChoicesAlone()
    {
        var plan = Decode(Active);
        var own = new OpenGrindSettings();
        var session = own.Applying(plan.Roles!);
        // a null effort runs at the role's default
        Assert.Equal(new RoleModel("claude-haiku-5-5", Effort.Low, ModelProvider.Anthropic, new PlanRoute(PlanFormat.Claude, ModelRole.Talker)), session.Models.Talker);
        Assert.Equal(ModelProvider.OpenRouter, session.Models.Thinker.Provider); // the catalogue that describes a chat route's model
        Assert.Equal(Effort.Medium, session.Models.Thinker.Effort);
        Assert.Equal(ModelProvider.Gemini, session.Models.Teacher.Provider);
        Assert.Equal(new PlanRoute(PlanFormat.Gemini, ModelRole.Teacher), session.Models.Teacher.Plan);
        Assert.True(session.RunsOnPlan);
        Assert.Empty(session.RequiredKeys); // no key is needed on the plan
        Assert.False(own.RunsOnPlan);
        Assert.Null(own.Models.Talker.Plan);
    }
}

public class PlanStartCheckTests
{
    [Fact]
    public void APlanLastSeenActiveOrEndingStartsWithoutAKey()
    {
        Assert.Equal(PlanStartCheck.Ready, PlanStartCheck.Evaluate(true, new PlanState(PlanState.StatusType.Active, used: 3)));
        Assert.Equal(PlanStartCheck.Ready, PlanStartCheck.Evaluate(true, new PlanState(PlanState.StatusType.Ending, used: 3)));
    }

    [Fact]
    public void AMissingPlanOffersSignInOrBuyOrFixingThePayment()
    {
        Assert.Equal(PlanStartCheck.SignIn, PlanStartCheck.Evaluate(false, new PlanState(PlanState.StatusType.Active))); // signed out first, whatever was cached
        Assert.Equal(PlanStartCheck.Unknown, PlanStartCheck.Evaluate(true, null)); // never fetched: nothing is sold on a guess
        Assert.Equal(PlanStartCheck.Buy, PlanStartCheck.Evaluate(true, PlanState.Empty));
        Assert.Equal(PlanStartCheck.FixPayment, PlanStartCheck.Evaluate(true, new PlanState(PlanState.StatusType.OnHold)));
    }

    [Fact]
    public void TheCacheKeepsWhatWasLastSeenBetweenLaunches()
    {
        var folder = Path.Combine(Path.GetTempPath(), $"plan-{Guid.NewGuid()}");
        var cache = new PlanCache(Path.Combine(folder, "plan.json"));
        Assert.Null(cache.Load());
        var seen = new PlanState(PlanState.StatusType.Ending, used: 62, resets: "2026-12-17T09:30:00Z");
        cache.Save(seen);
        Assert.Equal(seen, new PlanCache(cache.FileURL).Load());
        cache.Delete();
        Assert.Null(cache.Load());
        try { Directory.Delete(folder, recursive: true); } catch { }
    }
}

public class PlanClientTests
{
    private static PlanClient Client(RecordingServer server) => new(server.BaseURL, "sess-1", "mac/1.2.3", server.Session());

    [Fact]
    public async Task TheStateIsAskedForWithTheSessionAndTheClient()
    {
        var server = new RecordingServer(SeenReply.Json(200, PlanStateTests.Active));
        var plan = await Client(server).Plan();
        Assert.Equal(37, plan.PercentUsed);
        var request = server.Requests.First();
        Assert.Equal("GET", request.Method);
        Assert.Equal("/v1/plan", request.Path);
        Assert.Equal("Bearer sess-1", request.Header("authorization"));
        Assert.Equal("mac/1.2.3", request.Header("OpenGrind-Client"));
    }

    [Fact]
    public async Task CheckoutAndManageGiveABrowserPageAndNothingInsecure()
    {
        var server = new RecordingServer((request, _) =>
            request.Path == "/v1/plan/checkout" ? SeenReply.Json(200, """{"page":"https://pay.example/c/1"}""")
            : request.Path == "/v1/plan/manage" ? SeenReply.Json(200, """{"page":"http://pay.example/m/1"}""") : SeenReply.Json(404, "{}"));
        var plan = Client(server);
        Assert.Equal("https://pay.example/c/1", (await plan.Checkout()).AbsoluteUri);
        Assert.Equal("POST", server.Requests.Last().Method);
        await Assert.ThrowsAnyAsync<PlanFailure>(plan.Manage);
    }

    public static TheoryData<int, string, PlanFailure> ErrorCodes => new()
    {
        { 402, "no_plan", new PlanFailure.NoPlan() },
        { 402, "used_up", new PlanFailure.UsedUp() },
        { 429, "daily_limit", new PlanFailure.DailyLimit() },
        { 409, "wrong_model", new PlanFailure.WrongModel() },
        { 401, "unauthorized", new PlanFailure.Unauthorized() },
        { 426, "update_required", new PlanFailure.UpdateRequired() },
    };

    [Theory]
    [MemberData(nameof(ErrorCodes))]
    public async Task EachErrorCodeIsRead(int status, string code, PlanFailure expected)
    {
        var server = new RecordingServer(SeenReply.Json(status, $$$"""{"error":{"code":"{{{code}}}","message":"msg"}}"""));
        var failure = await Assert.ThrowsAnyAsync<PlanFailure>(() => Client(server).Plan());
        Assert.Equal(expected, failure);
    }

    [Fact]
    public async Task AConflictOnCheckoutCarriesTheServersWords()
    {
        var server = new RecordingServer(SeenReply.Json(409, """{"error":{"code":"conflict","message":"You already have a plan."}}"""));
        var failure = await Assert.ThrowsAnyAsync<PlanFailure>(() => Client(server).Checkout());
        Assert.Equal(new PlanFailure.Conflict("You already have a plan."), failure);
    }

    [Fact]
    public async Task AnUnreachableServerIsOfflineNotABrokenPlan()
    {
        var server = new RecordingServer(SeenReply.Json(200, "{}"));
        var plan = new PlanClient(new Uri($"https://nobody-{Guid.NewGuid().ToString().ToLowerInvariant()}.test"), "s", urlSession: server.Session());
        var failure = await Assert.ThrowsAnyAsync<PlanFailure>(plan.Plan);
        Assert.IsType<PlanFailure.Offline>(failure);
    }
}

public class PlanFailureWordsTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-11-17T10:00:00Z", CultureInfo.InvariantCulture);
    private static readonly DateTimeOffset Resets = DateTimeOffset.Parse("2026-12-17T09:30:00Z", CultureInfo.InvariantCulture);

    /// Narrow no-break spaces before AM and PM, as macOS and ICU write them.
    private static string Plain(string text) => text.Replace(' ', ' ').Replace(' ', ' ');

    private static string Words(PlanFailure failure, DateTimeOffset? resets = null, TimeZoneInfo? zone = null)
    {
        var s = failure.Sentences(resets, now: Now, timeZone: zone ?? TimeZoneInfo.Utc, locale: PlanStateTests.Us);
        return Plain(s.Reason + (s.Advice is { } advice ? " " + advice : ""));
    }

    [Fact]
    public void UsedUpSaysWhenItResetsAndPointsToTheOwnKey()
    {
        Assert.Equal("This month's plan is used up. It resets on Dec 17, 2026. You can buy a pack, or use your own key.", Words(new PlanFailure.UsedUp(), Resets));
        Assert.Equal("This month's plan is used up. You can buy a pack, or use your own key.", Words(new PlanFailure.UsedUp())); // no date is better than a made-up one
    }

    [Fact]
    public void NoPlanIsAShortLine() => Assert.StartsWith("You have no plan yet.", Words(new PlanFailure.NoPlan()));

    [Fact]
    public void TheDailyLimitIsBackAtMidnightUTCInLocalTime()
    {
        Assert.StartsWith("Today's limit on the plan is reached. It's back tomorrow at 12:00 AM.", Words(new PlanFailure.DailyLimit()));
        Assert.StartsWith("Today's limit on the plan is reached. It's back tomorrow at 5:30 AM.", Words(new PlanFailure.DailyLimit(), zone: PlanStateTests.Zone("Asia/Kolkata")));
        Assert.StartsWith("Today's limit on the plan is reached. It's back today at 7:00 PM.", Words(new PlanFailure.DailyLimit(), zone: PlanStateTests.Zone("America/New_York")));
    }

    [Fact]
    public void ARejectedSessionAsksToSignInAgain()
    {
        Assert.StartsWith("Your sign-in has expired.", Words(new PlanFailure.Unauthorized()));
        Assert.Contains("Sign in again", Words(new PlanFailure.Unauthorized()));
    }

    [Fact]
    public void AFailureInARoomIsReadFromItsDetailAndShownWithThePlansDate()
    {
        var failure = new ModelFailure(
            ChatRequest.PurposeType.Talker, ModelFailureKind.OutOfCredit, "plan-talker", "claude-haiku-5-5", "HTTP 402 used_up: This month is done.");
        Assert.True(ModelFailureText.IsPlan(failure));
        var text = new ModelFailureText(failure, plan: new PlanState(PlanState.StatusType.Active, used: 100, resets: "2026-12-17T09:30:00Z"),
            now: Now, timeZone: TimeZoneInfo.Utc, locale: PlanStateTests.Us);
        Assert.Equal("This month's plan is used up", text.Title); // the headline is the cause
        Assert.Equal("It resets on Dec 17, 2026.", Plain(text.Reason));
        Assert.Equal("You can buy a pack, or use your own key.", text.Advice);

        var daily = new ModelFailure(ChatRequest.PurposeType.Talker, ModelFailureKind.Temporary, "plan-teacher", "m", "HTTP 429 daily_limit: Come back tomorrow.");
        Assert.Equal("The plan is back tomorrow at 12:00 AM.", Plain(new ModelFailureText(daily, now: Now, timeZone: TimeZoneInfo.Utc, locale: PlanStateTests.Us).Reason));

        var expired = new ModelFailure(ChatRequest.PurposeType.Thinker, ModelFailureKind.KeyRejected, "plan-thinker", "m", "HTTP 401 unauthorized: Sign in.");
        Assert.Equal("Your sign-in has expired", new ModelFailureText(expired, now: Now, timeZone: TimeZoneInfo.Utc, locale: PlanStateTests.Us).Title);
    }
}

// MARK: - Routing

public class PlanRoutingTests
{
    public static readonly PlanRoles Roles = new(
        talker: new PlanRoleModel(PlanFormat.Claude, "claude-haiku-5-5", null),
        thinker: new PlanRoleModel(PlanFormat.Chat, "deepseek/deepseek-v4.1-flash-1017", "medium"),
        report: new PlanRoleModel(PlanFormat.Gemini, "gemini-3.8-flash", "high"),
        teacher: new PlanRoleModel(PlanFormat.Claude, "claude-sonnet-5-5", "low"));

    private static ChatRequest Talker(string model, List<ChatMessage> messages) => PlanTestRequests.Talker(model, messages);

    private static ChatModels Models(RecordingServer server, OpenGrindSettings? settings = null)
    {
        var session = settings ?? new OpenGrindSettings().Applying(Roles);
        var plan = new PlanAccess(server.BaseURL, "sess-1", clientVersion: "mac/1.2.3", urlSession: server.Session());
        // No keys at all: nothing may be read from the key store or the environment.
        var keys = new APIKeyStore(new InMemorySecretBackend([]), new Dictionary<string, string>());
        return new ChatModelFactory(session, keys, server.Transport(), plan).MakeModels();
    }

    private static async Task<Exception?> Call(IChatModel model, string name)
    {
        var request = Talker(name, [ChatMessage.User("Hi.")]);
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

    private static readonly SeenReply UsedUp = SeenReply.Json(402, """{"error":{"code":"used_up","message":"Used up."}}""");

    internal static string? ModelOf(SeenRequest request) => request.Json["model"]?.StringValue;

    [Fact]
    public async Task AClaudeRoleGoesToTheClaudeRouteWithTheSessionInTheKeyHeader()
    {
        var server = new RecordingServer(UsedUp);
        var error = await Call(Models(server).Talker, "claude-haiku-5-5");
        Assert.Equal(new ChatModelError.Http(402, "used_up", "Used up."), error);
        var request = server.Requests.First();
        Assert.Equal("/v1/ai/claude/v1/messages", request.Path);
        Assert.Equal("sess-1", request.Header("x-api-key"));
        Assert.Equal("talker", request.Header("OpenGrind-Role"));
        Assert.Equal("mac/1.2.3", request.Header("OpenGrind-Client"));
        Assert.Equal("claude-haiku-5-5", ModelOf(request));
    }

    [Fact]
    public async Task AChatRoleGoesToTheChatRouteWithTheSessionAsTheBearerKey()
    {
        var server = new RecordingServer(UsedUp);
        await Call(Models(server).Thinker, "ignored");
        var request = server.Requests.First();
        Assert.Equal("/v1/ai/chat/chat/completions", request.Path);
        Assert.Equal("Bearer sess-1", request.Header("authorization"));
        Assert.Equal("thinker", request.Header("OpenGrind-Role"));
        Assert.Equal("mac/1.2.3", request.Header("OpenGrind-Client"));
        Assert.Equal("deepseek/deepseek-v4.1-flash-1017", ModelOf(request));
    }

    [Fact]
    public async Task AGeminiRoleGoesToTheGeminiRouteWithTheSessionInTheGoogleKeyHeader()
    {
        var server = new RecordingServer(UsedUp);
        await Call(Models(server).Report, "gemini-3.8-flash");
        var request = server.Requests.First();
        Assert.Equal("/v1/ai/gemini/v1beta/models/gemini-3.8-flash:streamGenerateContent", request.Path);
        Assert.Equal("sess-1", request.Header("x-goog-api-key"));
        Assert.Equal("report", request.Header("OpenGrind-Role"));
        Assert.Equal("mac/1.2.3", request.Header("OpenGrind-Client"));
    }

    [Fact]
    public async Task LearnsTeacherSpeaksInTheTalkersPlaceButCallsItselfTheTeacher()
    {
        var settings = new OpenGrindSettings().Applying(Roles);
        settings.Models.Talker = settings.Models.Teacher; // what InterviewSession does for a Learn session
        var server = new RecordingServer(UsedUp);
        var built = Models(server, settings);
        await Call(built.Talker, "claude-sonnet-5-5");
        Assert.Equal("teacher", server.Requests.First().Header("OpenGrind-Role"));
        Assert.Equal("claude-sonnet-5-5", ModelOf(server.Requests.First()));
    }

    [Fact]
    public void APlanTalkerOnClaudeStillKeepsItsPromptCacheButHasNoConnectionToWarm()
    {
        var built = Models(new RecordingServer(UsedUp));
        Assert.True(built.TalkerIsClaude); // priming still goes through the plan's Claude route
        Assert.False(built.TalkerWarmsUp); // the plan has no model-list route to warm a connection with
    }

    [Fact]
    public void APlanRoleWithNoSessionCannotBeBuiltAndSaysToSignIn()
    {
        var keys = new APIKeyStore(new InMemorySecretBackend([]), new Dictionary<string, string>());
        Assert.Throws<ChatModelFactoryError.PlanUnavailable>(() => new ChatModelFactory(new OpenGrindSettings().Applying(Roles), keys).MakeModels());
    }

    [Fact]
    public async Task AWrongModelAsksThePlanAgainOnceAndRepeatsTheCallWithTheNewModel()
    {
        var reply = """data: {"choices":[{"delta":{"content":"Hello."},"finish_reason":null}]}""" + "\n\n"
            + """data: {"choices":[{"delta":{},"finish_reason":"stop"}],"usage":{"prompt_tokens":3,"completion_tokens":1}}""" + "\n\n"
            + "data: [DONE]\n\n";
        var newPlan = """{"status":"active","used":5,"resets":"2026-12-17T09:30:00Z","roles":{"talker":{"format":"claude","model":"claude-haiku-5-5","effort":null},"thinker":{"format":"chat","model":"deepseek/deepseek-v4.1-flash-1018","effort":"medium"},"report":{"format":"claude","model":"claude-opus-5-5","effort":"high"},"teacher":{"format":"claude","model":"claude-sonnet-5-5","effort":"low"}}}""";
        var server = new RecordingServer((request, _) =>
        {
            if (request.Path == "/v1/plan") return SeenReply.Json(200, newPlan);
            return ModelOf(request) == "deepseek/deepseek-v4.1-flash-1017"
                ? SeenReply.Json(409, """{"error":{"code":"wrong_model","message":"Not this role's model."}}""") : SeenReply.Sse(reply);
        });
        var built = Models(server);
        var request = Talker("deepseek/deepseek-v4.1-flash-1017", [ChatMessage.User("Hi.")]);
        var text = "";
        await foreach (var @event in built.Thinker.Stream(request))
        {
            if (@event is ChatEvent.TextDelta piece) text += piece.Value;
        }
        Assert.Equal("Hello.", text);
        Assert.Equal(["/v1/ai/chat/chat/completions", "/v1/plan", "/v1/ai/chat/chat/completions"], server.Requests.Select(r => r.Path).ToList());
        Assert.Equal("deepseek/deepseek-v4.1-flash-1018", ModelOf(server.Requests[2]));
        Assert.Equal("thinker", server.Requests[2].Header("OpenGrind-Role"));
    }

    [Fact]
    public async Task AWrongModelThatStaysWrongIsTriedOnceNotForever()
    {
        var server = new RecordingServer((request, _) =>
            request.Path == "/v1/plan"
                ? SeenReply.Json(200, """{"status":"active","used":1,"resets":"2026-12-17T09:30:00Z","roles":{"talker":{"format":"claude","model":"a","effort":null},"thinker":{"format":"chat","model":"b","effort":null},"report":{"format":"claude","model":"c","effort":null},"teacher":{"format":"claude","model":"d","effort":null}}}""")
                : SeenReply.Json(409, """{"error":{"code":"wrong_model","message":"No."}}"""));
        var error = await Call(Models(server).Thinker, "x");
        Assert.Equal(new ChatModelError.Http(409, "wrong_model", "No."), error);
        Assert.Equal(2, server.Requests.Count(r => r.Path != "/v1/plan")); // the first call and one repeat
    }

    [Fact]
    public async Task AUsedUpMonthIsNotRepeated()
    {
        var server = new RecordingServer(UsedUp);
        await Call(Models(server).Thinker, "x");
        Assert.Single(server.Requests);
    }

    [Fact]
    public async Task AProviderErrorPassesThroughInItsOwnShape()
    {
        var server = new RecordingServer(SeenReply.Json(400, """{"type":"error","error":{"type":"invalid_request_error","message":"max_tokens too big"}}"""));
        var error = await Call(Models(server).Talker, "claude-haiku-5-5");
        Assert.Equal(new ChatModelError.Http(400, "invalid_request_error", "max_tokens too big"), error);
    }
}
