using System.Text;
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session;

/// The Send report button on the recovery screen. It sends the app version, in the header, and the step the launch
/// stopped at, and nothing else: no id, no path, no account. A person has to press the button; nothing is sent on its own.
public sealed record RecoveryReport
{
    public Uri ApiBase { get; set; }
    public string Version { get; set; }
    public HttpClient Session { get; set; }

    public RecoveryReport(Uri apiBase, string version, HttpClient? session = null)
    {
        ApiBase = apiBase; Version = version; Session = session ?? SessionHttp.Shared;
    }

    /// The step as the API's slug rule wants it.
    internal static string Slug(string step)
    {
        var cleaned = string.Concat(step.ToLowerInvariant().Select(c => char.IsAsciiLetterOrDigit(c) ? c.ToString() : "-"));
        var squeezed = string.Join("-", cleaned.Split('-', StringSplitOptions.RemoveEmptyEntries));
        var slug = squeezed.Length == 0 ? "unknown" : squeezed;
        return slug.Length > 120 ? slug[..120] : slug;
    }

    public async Task Send(string step)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, SessionHttp.Appending(ApiBase, "v1/recovery-reports"));
        request.Headers.TryAddWithoutValidation("OpenGrind-Client", $"{ClientVersion.Platform}/{ClientVersion.Clean(Version)}");
        request.Content = new ByteArrayContent(Encoding.UTF8.GetBytes(new JSONValue.Object(new() { ["step"] = Slug(step) }).CompactText));
        request.Content.Headers.TryAddWithoutValidation("Content-Type", "application/json");
        var reply = await SessionHttp.Send(Session, request, TimeSpan.FromSeconds(20)).ConfigureAwait(false);
        if (reply.Status != 200) throw new CommunityClient.CommunityError.Server(reply.Status, "The report didn't go through.");
    }
}
