using System.Diagnostics;
using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// How the plan's 429s, 503 and 403 meet a real plan client (`ChatModelFactory`'s plan path, the talker's retry policy), against a
/// recording stand-in for the plan's server: an ordinary 429 asks for about a second, which the talker's 3-second budget covers;
/// `rate_limited` asks for 30, which a live talker never waits for; a refused account is never retried.
public class PlanRetryTests
{
    private static ChatModels Models(RecordingServer server)
    {
        var settings = new OpenGrindSettings().Applying(PlanRoutingTests.Roles);
        var plan = new PlanAccess(server.BaseURL, "sess-1", clientVersion: "mac/1.2.3", urlSession: server.Session());
        var keys = new APIKeyStore(new InMemorySecretBackend([]), new Dictionary<string, string>());
        return new ChatModelFactory(settings, keys, server.Transport(), plan).MakeModels();
    }

    private static IChatModel Talker(RecordingServer server) => Models(server).Talker;

    private static SeenReply Reply(int status, string code, string? retryAfter)
    {
        var headers = new Dictionary<string, string> { ["content-type"] = "application/json" };
        if (retryAfter is not null) headers["retry-after"] = retryAfter;
        return new SeenReply(status, headers, """{"error":{"code":""" + "\"" + code + "\"" + ""","message":"x"}}""");
    }

    /// Calls the talker once; how many requests reached the server, and how long it took.
    private static async Task<(int Requests, double Seconds)> Call(RecordingServer server)
    {
        var model = Talker(server);
        var start = Stopwatch.GetTimestamp();
        try
        {
            await foreach (var _ in model.Stream(PlanTestRequests.Talker("claude-haiku-5-5", [ChatMessage.User("Hi.")]))) { }
        }
        catch { }
        return (server.Requests.Count(r => r.Path != "/v1/plan"), Stopwatch.GetElapsedTime(start).TotalSeconds);
    }

    [Fact]
    public async Task AnOrdinaryLimitIsWaitedOutWithinTheTalkersBudget()
    {
        var server = new RecordingServer(Reply(429, "rate_limit_error", "1"));
        var (requests, seconds) = await Call(server);
        Assert.True(requests > 1, "retried after its second");
        Budgets.WithinBudget(seconds < 3.5, $"{seconds} s: the second's wait within the talker's 3 s");
    }

    [Fact]
    public async Task AReportNearTheLimitNeverStallsALiveTalker()
    {
        // A wait far past the talker's budget (the plan's real reply says 30 s), so the ceiling below is far above this machine's speed.
        var server = new RecordingServer(Reply(429, "rate_limited", "600"));
        var (requests, seconds) = await Call(server);
        Assert.Equal(1, requests);
        Assert.True(seconds < 60, "a wait past the talker's budget: it says so at once, not after the 600 s");
    }

    [Fact]
    public async Task AReportWaitsOnceOutTheSameLimitThatStopsALiveTalker()
    {
        var limited = Reply(429, "rate_limited", "30");
        var server = new RecordingServer((request, index) => index == 0 || request.Path == "/v1/plan" ? limited : SeenReply.Json(200, "{}"));
        // The report is read only when finished: it waits out the 30 seconds (the background budget) rather than fail.
        var report = Models(server).Report;
        var finished = false;
        using var cancel = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var writing = Task.Run(async () =>
        {
            try
            {
                await foreach (var _ in report.Stream(PlanTestRequests.Talker("claude-opus-5-5", [ChatMessage.User("Report.")])).WithCancellation(cancel.Token)) { }
            }
            catch { }
            Volatile.Write(ref finished, true);
        }, CancellationToken.None);
        await FixtureWaiting.Eventually("one request has gone out", () => server.Requests.Any(r => r.Path != "/v1/plan"));
        await FixtureWaiting.Settle(200); // quiet: no second request while the report waits out the limit
        Assert.Equal(1, server.Requests.Count(r => r.Path != "/v1/plan")); // one request has gone out
        Assert.False(Volatile.Read(ref finished), "and the report is waiting to send the next, not failed");
        // Cancelled, so the test doesn't sit out the wait.
        cancel.Cancel();
        await writing;
        // A live talker meets the same reply and fails at once, with one request.
        // The live talker's limit far past its budget, so the ceiling below is far above this machine's speed.
        var live = new RecordingServer(Reply(429, "rate_limited", "600"));
        var (requests, seconds) = await Call(live);
        Assert.True(requests == 1 && seconds < 60, "at once, not after the 600 s");
    }

    [Fact]
    public async Task AnAccountCheckNotDoneIsRetriedBriefly()
    {
        var server = new RecordingServer(Reply(503, "unavailable", "1"));
        var (requests, _) = await Call(server);
        Assert.True(requests > 1);
    }

    [Fact]
    public async Task ARefusedAccountAndTheDailyLimitAreNeverRetried()
    {
        var refused = new RecordingServer(Reply(403, "forbidden", null));
        Assert.Equal(1, (await Call(refused)).Requests);
        var daily = new RecordingServer(Reply(429, "daily_limit", "1"));
        Assert.Equal(1, (await Call(daily)).Requests);
    }
}
