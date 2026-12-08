using System.Globalization;
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session;

/// Putting writes in the outbox from the screens' side. The record the person sees (`my_post`, `my_tap`) is saved with `UserProgressStore`; this is the
/// request that follows it. Each write's body is compact, key-sorted JSON (`JSONValue.CompactText`), which doesn't write a slash as `\/` the way
/// Foundation's does.
public sealed record OutboxQueue(Outbox Outbox)
{
    /// The negative number a post has on this PC until the API gives it a real one.
    public static int LocalID(string clientID) => -(int)(Math.Abs(PostBody.StableHash(clientID) % 1_000_000_000) + 1);

    /// A post, as the API's `Post`. The same client id again changes nothing.
    public bool Post(Experience experience, string clientID)
    {
        if (PostBody.Body(experience, clientID) is not { } body) throw new UserProgressError.Unsavable($"a post to {experience.Company}");
        return Outbox.Enqueue(clientID, "createPost", $"post:{clientID}", body);
    }

    /// "I was asked this too": one per person, question, company and month; the API answers a repeat with 200.
    public bool Tap(string question, string company, string month, string? stage, string? family = null, string? band = null)
    {
        var body = new Dictionary<string, JSONValue> { ["question_id"] = question, ["company_id"] = company, ["month"] = month };
        if (stage is not null) body["stage"] = PostBody.Stage(stage);
        if (family is not null) body["family"] = family;
        if (band is not null) body["band"] = band;
        return Outbox.Enqueue($"tap:{question}:{company}:{month}", "tap", $"tap:{question}", new JSONValue.Object(body).CompactText);
    }

    /// A helpful vote on a post, or taking it back. A later vote on the same post waits behind an earlier one that is waiting to retry.
    public bool Vote(int post, bool up, string? nonce = null) =>
        Outbox.Enqueue($"vote:{post}:{nonce ?? Guid.NewGuid().ToString()}", up ? "vote" : "unvote", $"post-vote:{post}", $"{{\"id\":{post.ToString(CultureInfo.InvariantCulture)}}}");

    /// A report on a post.
    public bool Flag(int post, string? reason)
    {
        var body = new Dictionary<string, JSONValue> { ["id"] = post };
        if (!string.IsNullOrEmpty(reason)) body["reason"] = Prefix(reason, 300);
        return Outbox.Enqueue($"flag-post:{post}", "flagPost", $"post-flag:{post}", new JSONValue.Object(body).CompactText);
    }

    /// The first `count` characters (text elements), as Swift's `prefix` counts them.
    private static string Prefix(string text, int count)
    {
        var info = new StringInfo(text);
        return info.LengthInTextElements <= count ? text : info.SubstringByTextElements(0, count);
    }
}
