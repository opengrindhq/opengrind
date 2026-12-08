using System.Text;
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session;

/// Sends the outbox's writes to the API (formats/api.yaml): posts, taps, votes and post flags. Question flags have their own sender,
/// which reads the same outbox. The address is `apiBase` from the signed pointer, read when a write goes, so a row holds no host.
public sealed record OutboxSender
{
    public Uri ApiBase { get; set; }
    /// The signed-in session, or null: then nothing is sent and the answer is "sign in".
    public string? Session { get; set; }
    /// `windows/1.2.3`.
    public string Client { get; set; }
    public HttpClient UrlSession { get; set; }

    public OutboxSender(Uri apiBase, string? session, string client, HttpClient? urlSession = null)
    {
        ApiBase = apiBase; Session = session; Client = client; UrlSession = urlSession ?? SessionHttp.Shared;
    }

    /// The operations this sender handles.
    public static readonly HashSet<string> Kinds = ["createPost", "removePost", "vote", "unvote", "flagPost", "tap"];

    /// The path and method for a write; `id` comes from the body for the ones that act on a post.
    internal static (string Method, string Path, byte[]? Body)? Route(OutboxItem item)
    {
        var data = Encoding.UTF8.GetBytes(item.Body);
        if (CommunityClient.ParseObject(data) is not JSONValue.Object parsed) return null;
        var json = new Dictionary<string, JSONValue>(parsed.Value);
        long? id = json.Remove("id", out var removed) ? removed.IntValue : null;
        byte[]? rest = json.Count == 0 ? null : Encoding.UTF8.GetBytes(new JSONValue.Object(json).CompactText);
        return item.Kind switch
        {
            "createPost" => ("POST", "v1/posts", data),
            "tap" => ("POST", "v1/taps", data),
            "removePost" => id is { } post ? ("DELETE", $"v1/posts/{post}", null) : null,
            "vote" => id is { } post ? ("POST", $"v1/posts/{post}/vote", null) : null,
            "unvote" => id is { } post ? ("DELETE", $"v1/posts/{post}/vote", null) : null,
            "flagPost" => id is { } post ? ("POST", $"v1/posts/{post}/flag", rest) : null,
            _ => null,
        };
    }

    /// What the API's answer to a write means for the row.
    internal static OutboxResult Result(int status, byte[] body, string? retryAfter)
    {
        if (status == 200 && CommunityClient.ParseObject(body) is not null) return new OutboxResult.Sent();
        return FlagOutcome.Classify(status, body, retryAfter) switch
        {
            FlagOutcome.Sent => new OutboxResult.Sent(),
            FlagOutcome.TryLater => new OutboxResult.RetryLater(),
            FlagOutcome.Wait wait => new OutboxResult.RateLimited(wait.Seconds ?? 60),
            FlagOutcome.SignIn => new OutboxResult.SignInNeeded(),
            FlagOutcome.UpdateRequired => new OutboxResult.UpdateNeeded(),
            FlagOutcome.Refused refused => new OutboxResult.Rejected(refused.Message),
            _ => throw new InvalidOperationException("An outcome this sender doesn't know."),
        };
    }

    /// Sends one write. The reply body (a post's new state, say) goes to `received` when the API has taken it.
    public async Task<OutboxResult> Send(OutboxItem item, Action<OutboxItem, byte[]>? received = null)
    {
        if (Session is null) return new OutboxResult.SignInNeeded();
        if (Route(item) is not { } route) return new OutboxResult.Rejected("This write can't be sent by this version of OpenGrind.");
        using var request = new HttpRequestMessage(new HttpMethod(route.Method), SessionHttp.Appending(ApiBase, route.Path));
        request.Headers.TryAddWithoutValidation("Accept", "application/json");
        request.Headers.TryAddWithoutValidation("Authorization", $"Bearer {Session}");
        request.Headers.TryAddWithoutValidation("OpenGrind-Client", Client);
        if (route.Body is { } body)
        {
            request.Content = new ByteArrayContent(body);
            request.Content.Headers.TryAddWithoutValidation("Content-Type", "application/json");
        }
        try
        {
            var reply = await SessionHttp.Send(UrlSession, request, TimeSpan.FromSeconds(30)).ConfigureAwait(false);
            var result = Result(reply.Status, reply.Body, reply.Header("Retry-After"));
            if (result is OutboxResult.Sent) received?.Invoke(item, reply.Body);
            return result;
        }
        catch
        {
            return new OutboxResult.RetryLater();
        }
    }
}
