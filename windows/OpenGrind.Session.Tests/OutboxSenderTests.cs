using System.Net;
using System.Text;
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session.Tests;

/// The outbox against a stub API (formats/api.yaml): which route each write takes, what each answer does to the row, and that a write lost on its way
/// back goes again with the same client id and adds nothing. (A test's stub is its own, where the Mac's is one static `URLProtocol`.)
public class OutboxSenderTests
{
    public sealed record Seen(string Method, string Path, Dictionary<string, string> Headers, string Body);

    public sealed class Stub : HttpMessageHandler
    {
        public List<(int Status, string Body, Dictionary<string, string> Headers)> Script { get; } = [];
        public List<Seen> SeenRequests { get; } = [];
        public bool Drop { get; set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var headers = new Dictionary<string, string>();
            foreach (var header in request.Headers) headers[header.Key] = string.Join(", ", header.Value);
            var body = "";
            if (request.Content is { } content)
            {
                foreach (var header in content.Headers) headers[header.Key] = string.Join(", ", header.Value);
                body = Encoding.UTF8.GetString(await content.ReadAsByteArrayAsync(cancellationToken));
            }
            SeenRequests.Add(new Seen(request.Method.Method, request.RequestUri!.AbsolutePath, headers, body));
            if (Drop) throw new HttpRequestException("The network connection was lost.");
            var next = (Status: 200, Body: "{\"ok\":true}", Headers: new Dictionary<string, string>());
            if (Script.Count > 0)
            {
                next = Script[0];
                Script.RemoveAt(0);
            }
            var response = new HttpResponseMessage((HttpStatusCode)next.Status) { Content = new ByteArrayContent(Encoding.UTF8.GetBytes(next.Body)), RequestMessage = request };
            foreach (var header in next.Headers) response.Headers.TryAddWithoutValidation(header.Key, header.Value);
            return response;
        }
    }

    private static (OutboxSender Sender, Stub Stub) Sender(string? session = "s3ss10n")
    {
        var stub = new Stub();
        return (new OutboxSender(new Uri("https://api.example.invalid"), session, "windows/1.0.0", new HttpClient(stub)), stub);
    }

    /// An outbox in a user.db that goes away with the test.
    private sealed class OutboxFixture : IDisposable
    {
        private readonly Scratch scratch = new();
        private readonly UserStore store;
        public Outbox Box { get; }

        public OutboxFixture()
        {
            store = UserStore.Open(new UserStoreConfig(scratch.Url, UserSchema.Bundled(), FreeSpace: _ => long.MaxValue));
            Box = new Outbox(store.Database!);
        }

        public void Dispose() => scratch.Dispose();
    }

    private static OutboxFixture NewOutbox() => new();

    private static readonly Experience Experience = new(
        -1, "Acme Corp", EvidenceDate.Parse("2026-10")!.Value, "month", DateTimeOffset.UtcNow,
        [new Experience.Round(1, "coding", 45, questions: [new Experience.QuestionRef("two-sum")]), new Experience.Round(2, "online-assessment")],
        role: "Engineer", level: "L4", outcome: "offer", notes: "fine");

    private static JSONValue Json(string text) => JSONValue.Parse(text);

    [Fact]
    public async Task APostGoesToTheV1RouteWithTheSessionAndTheClientHeader()
    {
        using var fixture = NewOutbox();
        var box = fixture.Box;
        var (sender, stub) = Sender();
        stub.Script.Add((200, """{"id":77,"client_id":"c","status":"held"}""", []));
        new OutboxQueue(box).Post(Experience, "aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa");
        var replies = new List<string>();
        await box.Flush(OutboxSender.Kinds, item => sender.Send(item, (_, data) => replies.Add(Encoding.UTF8.GetString(data))));
        var sent = stub.SeenRequests.First();
        Assert.True(sent.Method == "POST" && sent.Path == "/v1/posts");
        Assert.Equal("Bearer s3ss10n", sent.Headers["Authorization"]);
        Assert.Equal("windows/1.0.0", sent.Headers["OpenGrind-Client"]);
        var body = Json(sent.Body);
        Assert.Equal("aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa", body["client_id"]?.StringValue);
        Assert.Equal("acme-corp", body["company_id"]?.StringValue);
        Assert.Equal("2026-10", body["interviewed_on"]?.StringValue);
        var rounds = body["rounds"]!.ArrayValue!;
        Assert.Equal(["loop", "oa"], rounds.Select(r => r["stage"]?.StringValue));
        Assert.Equal(["dsa", "dsa"], rounds.Select(r => r["kind"]?.StringValue));
        Assert.Equal(["""{"id":77,"client_id":"c","status":"held"}"""], replies);
        Assert.Equal(0, box.Count);
    }

    [Fact]
    public async Task ALostReplyResendsTheSameClientIDAndAddsNothing()
    {
        using var fixture = NewOutbox();
        var box = fixture.Box;
        var (sender, stub) = Sender();
        new OutboxQueue(box).Post(Experience, "bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb");
        stub.Drop = true;  // the request reaches the server, the reply never comes back
        await box.Flush(OutboxSender.Kinds, item => sender.Send(item));
        Assert.Equal(1, box.Count);
        stub.Drop = false;
        box.ReleaseAll();
        await box.Flush(OutboxSender.Kinds, item => sender.Send(item));
        Assert.Equal(0, box.Count);
        var ids = stub.SeenRequests.Select(r => Json(r.Body)["client_id"]?.StringValue);
        Assert.Equal(["bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb", "bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb"], ids);
    }

    [Fact]
    public async Task ATapIsSentOncePerQuestionCompanyAndMonth()
    {
        using var fixture = NewOutbox();
        var box = fixture.Box;
        var (sender, stub) = Sender();
        var queue = new OutboxQueue(box);
        Assert.True(queue.Tap("two-sum", "acme", "2026-10", "coding"));
        Assert.False(queue.Tap("two-sum", "acme", "2026-10", "coding"));  // a repeat adds nothing
        stub.Script.Add((200, """{"ok":true,"added":false}""", []));  // the server already had it: 200, not 409
        await box.Flush(OutboxSender.Kinds, item => sender.Send(item));
        Assert.Equal(0, box.Count);
        var first = stub.SeenRequests.First();
        Assert.Equal("loop", Json(first.Body)["stage"]?.StringValue);
        Assert.Equal("/v1/taps", first.Path);
    }

    [Fact]
    public async Task VotesAndFlagsOnAPostUseThePostsRoutes()
    {
        using var fixture = NewOutbox();
        var box = fixture.Box;
        var (sender, stub) = Sender();
        var queue = new OutboxQueue(box);
        queue.Vote(12, true, "1"); queue.Vote(12, false, "2"); queue.Flag(12, "spam");
        await box.Flush(OutboxSender.Kinds, item => sender.Send(item));
        Assert.Equal(["POST /v1/posts/12/vote", "DELETE /v1/posts/12/vote", "POST /v1/posts/12/flag"], stub.SeenRequests.Select(r => $"{r.Method} {r.Path}"));
        Assert.Equal("""{"reason":"spam"}""", stub.SeenRequests[2].Body);
    }

    public static TheoryData<int, string, OutboxResult> Answers => new()
    {
        { 401, """{"error":{"code":"unauthorized","message":"Sign in again."}}""", new OutboxResult.SignInNeeded() },
        { 426, """{"error":{"code":"update_required","message":"Update."}}""", new OutboxResult.UpdateNeeded() },
        { 400, """{"error":{"code":"bad_request","message":"Too long."}}""", new OutboxResult.Rejected("Too long.") },
        { 503, "gateway down", new OutboxResult.RetryLater() },
        { 200, "<html>captive portal</html>", new OutboxResult.RetryLater() },
        { 404, "not found", new OutboxResult.RetryLater() },
    };

    [Theory]
    [MemberData(nameof(Answers))]
    public async Task EachAnswerMeansWhatTheAPISays(int status, string body, OutboxResult expected)
    {
        using var fixture = NewOutbox();
        var box = fixture.Box;
        var (sender, stub) = Sender();
        new OutboxQueue(box).Post(Experience, "cccccccc-cccc-4ccc-8ccc-cccccccccccc");
        stub.Script.Add((status, body, []));
        var item = box.Items().First();
        Assert.Equal(expected, await sender.Send(item));
    }

    [Fact]
    public async Task A429WaitsForRetryAfter()
    {
        using var fixture = NewOutbox();
        var box = fixture.Box;
        var (sender, stub) = Sender();
        new OutboxQueue(box).Post(Experience, "dddddddd-dddd-4ddd-8ddd-dddddddddddd");
        stub.Script.Add((429, """{"error":{"code":"rate_limited","message":"Slow down."}}""", new() { ["Retry-After"] = "120" }));
        Assert.Equal(new OutboxResult.RateLimited(120), await sender.Send(box.Items().First()));
    }

    [Fact]
    public async Task SignedOutNothingIsSentAndNothingIsLost()
    {
        using var fixture = NewOutbox();
        var box = fixture.Box;
        var (sender, stub) = Sender(session: null);
        new OutboxQueue(box).Post(Experience, "eeeeeeee-eeee-4eee-8eee-eeeeeeeeeeee");
        var attention = await box.Flush(OutboxSender.Kinds, item => sender.Send(item));
        Assert.Equal(new OutboxResult.SignInNeeded(), attention);
        Assert.Empty(stub.SeenRequests);
        Assert.Equal(1, box.Count);
    }
}
