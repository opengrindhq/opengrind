using System.Text;

namespace OpenGrind.Core;

/// The address of a page, the same on the web and in the app: `https://opengrind.dev/q/two-sum` and `opengrind://q/two-sum`
/// (`formats/links.json`). This reads an address and writes one; what a page means in the app is `AppModel+Links`.
///
/// Reading is done by hand, not by the system's address parser, so the Mac and Windows read every address the same way
/// (`shared/fixtures/core/links.json` holds the cases both apps' tests run).
public sealed record AppLink(AppLink.PageType Page, bool IsExact = true)
{
    /// A page a link can name. Ids are the catalog's, as they are.
    public abstract record PageType
    {
        /// The app as it is: `opengrind://` alone.
        public sealed record Home : PageType;
        public sealed record Question(string Id) : PageType;
        /// Explore, on a category or on all of them.
        public sealed record Questions(string? Category) : PageType;
        /// Explore on a track.
        public sealed record Track(string Id) : PageType;
        /// Explore on one topic of a track.
        public sealed record Topic(string TrackID, string TopicID) : PageType;
        public sealed record Companies : PageType;
        /// A company's page, with a role family and a level band chosen. A band comes only with a family.
        public sealed record Company(string Id, string? Family, string? Band) : PageType;
        public sealed record Lists : PageType;
        public sealed record List(string Id) : PageType;
        /// The interview feed.
        public sealed record Experiences : PageType;
        public sealed record Experience(int Id) : PageType;
        /// Share your interview.
        public sealed record Share : PageType;

        /// The page's path, with no slash at either end: `q/two-sum`, `companies/google/swe/senior`. Empty for `Home`.
        public string Path => this switch
        {
            Home => "",
            Question q => $"q/{q.Id}",
            Questions q => q.Category is { } category ? $"questions/{category}" : "questions",
            Track t => $"topics/{t.Id}",
            Topic t => $"topics/{t.TrackID}/{t.TopicID}",
            Companies => "companies",
            Company c => c.Family is not { } family ? $"companies/{c.Id}" : c.Band is not { } band ? $"companies/{c.Id}/{family}" : $"companies/{c.Id}/{family}/{band}",
            Lists => "lists",
            List l => $"lists/{AppLink.ListNames.FirstOrDefault(n => n.Value == l.Id).Key ?? l.Id}",
            Experiences => "experiences",
            Experience e => $"experiences/{e.Id}",
            Share => "experiences/share",
            _ => "",
        };

        /// The address that opens the page in the app.
        public string AppAddress => $"{AppLink.Scheme}://{Path}";
        /// The page's address on the web: what Copy link copies, and what opens the app where the system hands it over.
        public string WebAddress => $"https://{AppLink.WebHost}/{Path}";
    }

    public const string Scheme = "opengrind";
    public const string WebHost = "opengrind.dev";
    /// The hosts whose addresses the app takes. Others are not the app's.
    public static readonly HashSet<string> WebHosts = ["opengrind.dev", "www.opengrind.dev"];
    /// The first parts of a path on the web that the app claims. The landing page, pricing and the legal pages stay on the web.
    public static readonly HashSet<string> Claimed = ["q", "questions", "topics", "companies", "lists", "experiences"];
    /// Lists the site shows under a name of its own (formats/links.json `listNames`): the site's id to the catalog's. A list's
    /// address uses the site's id, and either id opens it.
    public static readonly Dictionary<string, string> ListNames = new() { ["core-75"] = "blind-75" };

    /// Reads an address. Null when it isn't the app's: another scheme or host, or a web page the app doesn't claim. A query string and
    /// a fragment are ignored; case, a trailing slash, `.html` and percent escapes don't matter.
    public static AppLink? Parse(string address)
    {
        var text = address.Trim();
        string rest;
        bool web;
        if (DropPrefix($"{Scheme}:", text) is { } after)
        {
            rest = after;
            web = false;
        }
        else if ((DropPrefix("https://", text) ?? DropPrefix("http://", text)) is { } hostAndPath)
        {
            var end = hostAndPath.IndexOfAny(['/', '?', '#']);
            if (end < 0) end = hostAndPath.Length;
            var host = AsciiLower(hostAndPath[..end]);
            if (host.IndexOf(':') is var colon and >= 0) host = host[..colon];
            if (!WebHosts.Contains(host)) return null;
            rest = hostAndPath[end..];
            web = true;
        }
        else
        {
            return null;
        }
        if (rest.IndexOfAny(['?', '#']) is var cut and >= 0) rest = rest[..cut];
        var parts = rest.Split('/', StringSplitOptions.RemoveEmptyEntries).Select(piece => AsciiLower(PercentDecoded(piece) ?? piece)).ToList();
        if (parts.Count > 0 && parts[^1].EndsWith(".html", StringComparison.Ordinal))
        {
            var bare = parts[^1][..^5];
            if (bare.Length == 0) parts.RemoveAt(parts.Count - 1); else parts[^1] = bare;
        }
        if (parts.Count == 0) return web ? null : new AppLink(new PageType.Home());
        if (web && !Claimed.Contains(parts[0])) return null;
        return Route(parts[0], parts.Skip(1).ToList());
    }

    /// The page a path names, or the nearest one it reaches. `rest` is the path after its first part.
    private static AppLink Route(string first, List<string> rest)
    {
        // Read up to the first part that can't be an id: what comes before it is kept, and the link isn't exact.
        var ids = rest.TakeWhile(IsID).ToList();
        AppLink Link(PageType page, int count) => new(page, rest.Count == count && ids.Count == count);
        switch (first)
        {
            case "q":
                if (ids.Count == 0) return new AppLink(new PageType.Questions(null), false);
                return Link(new PageType.Question(ids[0]), 1);
            case "questions":
                if (ids.Count == 0) return Link(new PageType.Questions(null), 0);
                return Link(new PageType.Questions(ids[0]), 1);
            case "topics":
                return ids.Count switch
                {
                    0 => Link(new PageType.Questions(null), 0),
                    1 => Link(new PageType.Track(ids[0]), 1),
                    _ => Link(new PageType.Topic(ids[0], ids[1]), 2),
                };
            case "companies":
                return ids.Count switch
                {
                    0 => Link(new PageType.Companies(), 0),
                    1 => Link(new PageType.Company(ids[0], null, null), 1),
                    2 => Link(new PageType.Company(ids[0], ids[1], null), 2),
                    _ => Link(new PageType.Company(ids[0], ids[1], ids[2]), 3),
                };
            case "lists":
                if (ids.Count == 0) return Link(new PageType.Lists(), 0);
                return Link(new PageType.List(ListNames.GetValueOrDefault(ids[0], ids[0])), 1);
            case "experiences":
                if (ids.Count == 0) return Link(new PageType.Experiences(), 0);
                if (ids[0] == "share") return Link(new PageType.Share(), 1);
                if (PostNumber(ids[0]) is not { } number) return new AppLink(new PageType.Experiences(), false);
                return Link(new PageType.Experience(number), 1);
            default:
                return new AppLink(new PageType.Questions(null), false);
        }
    }

    /// A post's number: digits only, more than 0, small enough for both apps' whole numbers.
    public static int? PostNumber(string text)
    {
        if (text.Length == 0 || text.Length > 10 || !text.All(c => c is >= '0' and <= '9')) return null;
        return long.TryParse(text, out var number) && number > 0 && number <= int.MaxValue ? (int)number : null;
    }

    /// A catalog id: lower-case letters, digits, `-`, `_` and `.`, starting with a letter or a digit, at most 120 characters.
    public static bool IsID(string text)
    {
        if (text.Length == 0 || text.Length > 120 || !IsLetterOrDigit(text[0])) return false;
        return text.All(c => IsLetterOrDigit(c) || c is '-' or '_' or '.');
    }

    private static bool IsLetterOrDigit(char c) => c is >= 'a' and <= 'z' or >= '0' and <= '9';

    /// `%XX` escapes as UTF-8 bytes. Null for a broken escape or bytes that aren't UTF-8; the part is then read as it is.
    public static string? PercentDecoded(string text)
    {
        if (!text.Contains('%')) return text;
        var utf8 = Encoding.UTF8.GetBytes(text);
        var bytes = new List<byte>(utf8.Length);
        for (var i = 0; i < utf8.Length; i++)
        {
            if (utf8[i] != (byte)'%') { bytes.Add(utf8[i]); continue; }
            if (utf8.Length - i < 3) return null;
            if (HexValue(utf8[i + 1]) is not { } high || HexValue(utf8[i + 2]) is not { } low) return null;
            bytes.Add((byte)(high << 4 | low));
            i += 2;
        }
        try { return new UTF8Encoding(false, true).GetString(bytes.ToArray()); }
        catch (DecoderFallbackException) { return null; }
    }

    private static byte? HexValue(byte b) => b switch
    {
        >= (byte)'0' and <= (byte)'9' => (byte)(b - '0'),
        >= (byte)'a' and <= (byte)'f' => (byte)(b - 'a' + 10),
        >= (byte)'A' and <= (byte)'F' => (byte)(b - 'A' + 10),
        _ => null,
    };

    /// A–Z to a–z, nothing else: the same on both apps whatever the system's language.
    public static string AsciiLower(string text) => string.Create(text.Length, text, (span, source) =>
    {
        for (var i = 0; i < source.Length; i++) span[i] = source[i] is >= 'A' and <= 'Z' ? (char)(source[i] + 32) : source[i];
    });

    private static string? DropPrefix(string prefix, string text) =>
        text.Length >= prefix.Length && AsciiLower(text[..prefix.Length]) == prefix ? text[prefix.Length..] : null;
}
