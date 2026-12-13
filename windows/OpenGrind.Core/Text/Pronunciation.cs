using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// How the voice says the words voices get wrong: `formats/pronunciation.json`, embedded as a resource.
/// Acronyms in capitals ("id" → "ID"), respellings ("ID" → "eye dee", "NoSQL" → "no sequel"), numbers with
/// units ("10k" → "10 thousand", "300ms" → "300 milliseconds") and homographs by their neighbours ("a read
/// replica" → "a reed replica", "the row was read" stays). Only the text sent to TTS is rewritten.
public sealed class Pronunciation
{
    internal sealed record Unit(List<string> Written, string One, string Many, bool Spaced, List<string>? NotBefore, int? Digits);

    internal sealed record Homograph(
        string Word, string Say, bool? Always, bool? Otherwise, bool? AtStart, bool? BeforeHyphen, List<string>? SkipBack,
        List<string>? LeaveAfter, List<string>? LeaveBefore, List<string>? SayAfter, List<string>? SayBefore);

    internal sealed record FileData(
        int Version, List<string> Capitals, Dictionary<string, string> Words, Dictionary<string, string> Magnitudes,
        string Times, List<Unit> Units, Dictionary<string, string> Per, Dictionary<string, string> Rates,
        List<Homograph> Homographs);

    internal FileData File { get; }
    private readonly Dictionary<string, Homograph> homographs;
    private readonly Regex capitalRx;
    private readonly Regex? wordRx;
    private readonly Regex? rateRx;
    private readonly Dictionary<string, string> ratesLowercased;
    private readonly Regex magnitudeRx;
    private readonly Regex timesRx;
    private readonly Regex unitRx;
    private readonly Dictionary<string, Unit> units;
    private readonly Regex perRx;
    private readonly Regex homographRx;

    /// The copy bundled with the app: the one `formats/pronunciation.json`. jobs/verify/formats.py keeps the Mac's copy equal to it.
    public static Pronunciation Shared { get; } = Load();

    private static Pronunciation Load()
    {
        byte[] data;
        try
        {
            data = BoardFormats.Data("pronunciation");
        }
        catch (Exception)
        {
            throw new InvalidOperationException("the bundled Formats/pronunciation.json is missing");
        }
        try
        {
            return new Pronunciation(data);
        }
        catch (Exception e)
        {
            throw new InvalidOperationException($"the bundled Formats/pronunciation.json can't be read: {e.Message}");
        }
    }

    internal Pronunciation(byte[] data)
    {
        File = Parse(data);
        homographs = new Dictionary<string, Homograph>();
        foreach (var h in File.Homographs) homographs.TryAdd(h.Word, h);
        capitalRx = Rx.Make($"(?<![A-Za-z0-9_'’])({Alternation(File.Capitals)})(s?)(?![A-Za-z0-9_'’])", RegexOptions.IgnoreCase);
        wordRx = File.Words.Count == 0 ? null : Rx.Make($"(?<![A-Za-z0-9_])({Alternation(File.Words.Keys)})(?![A-Za-z0-9_])");
        ratesLowercased = new Dictionary<string, string>();
        foreach (var (k, v) in File.Rates) ratesLowercased.TryAdd(k.ToLowerInvariant(), v);
        rateRx = File.Rates.Count == 0 ? null
            : Rx.Make($"(?<![A-Za-z0-9_])({Alternation(File.Rates.Keys)})(?![A-Za-z0-9_])", RegexOptions.IgnoreCase);
        const string number = @"(?<![\w.])(\d+(?:\.\d+)?)";
        magnitudeRx = Rx.Make(number + $"({Alternation(File.Magnitudes.Keys)})(?![A-Za-z0-9_])");
        timesRx = Rx.Make(number + @"[xX](?![A-Za-z0-9_])");
        units = new Dictionary<string, Unit>();
        foreach (var unit in File.Units) foreach (var w in unit.Written) units[w] = unit;
        unitRx = Rx.Make(number + @"(\s?)(" + Alternation(units.Keys) + @")(?![A-Za-z0-9_])(?=(?:\s+([A-Za-z]+))?)");
        perRx = Rx.Make(@"(?<=[A-Za-z]{2}|\d)\s?/\s?(" + Alternation(File.Per.Keys) + @")(?![A-Za-z0-9_])");
        homographRx = Rx.Make($"(?<![A-Za-z'’])({Alternation(File.Homographs.Select(h => h.Word))})(?![A-Za-z'’])", RegexOptions.IgnoreCase);
    }

    /// Longest first, so "HTTPS" is tried before "HTTP".
    private static string Alternation(IEnumerable<string> keys) =>
        string.Join("|", keys.OrderByDescending(k => k.Length).ThenBy(k => k, StringComparer.Ordinal).Select(Regex.Escape));

    private static FileData Parse(byte[] data)
    {
        using var doc = JsonDocument.Parse(data);
        var root = doc.RootElement;
        static List<string> Strings(JsonElement e) => e.EnumerateArray().Select(x => x.GetString()!).ToList();
        static List<string>? OptionalStrings(JsonElement e, string name) => e.TryGetProperty(name, out var v) ? Strings(v) : null;
        static bool? OptionalBool(JsonElement e, string name) => e.TryGetProperty(name, out var v) ? v.GetBoolean() : null;
        static Dictionary<string, string> Map(JsonElement e)
        {
            var map = new Dictionary<string, string>();
            foreach (var p in e.EnumerateObject()) map[p.Name] = p.Value.GetString()!;
            return map;
        }
        var numbers = root.GetProperty("numbers");
        var unitsList = numbers.GetProperty("units").EnumerateArray().Select(u => new Unit(
            Strings(u.GetProperty("written")), u.GetProperty("one").GetString()!, u.GetProperty("many").GetString()!,
            u.GetProperty("spaced").GetBoolean(), OptionalStrings(u, "notBefore"),
            u.TryGetProperty("digits", out var d) ? d.GetInt32() : null)).ToList();
        var homographList = root.GetProperty("homographs").GetProperty("list").EnumerateArray().Select(h => new Homograph(
            h.GetProperty("word").GetString()!, h.GetProperty("say").GetString()!, OptionalBool(h, "always"),
            OptionalBool(h, "otherwise"), OptionalBool(h, "atStart"), OptionalBool(h, "beforeHyphen"), OptionalStrings(h, "skipBack"),
            OptionalStrings(h, "leaveAfter"), OptionalStrings(h, "leaveBefore"), OptionalStrings(h, "sayAfter"),
            OptionalStrings(h, "sayBefore"))).ToList();
        return new FileData(
            root.GetProperty("pronunciation").GetInt32(),
            Strings(root.GetProperty("capitals").GetProperty("list")),
            Map(root.GetProperty("words").GetProperty("say")),
            Map(numbers.GetProperty("magnitudes")),
            numbers.GetProperty("times").GetString()!,
            unitsList,
            Map(numbers.GetProperty("per")),
            Map(numbers.GetProperty("rates")),
            homographList);
    }

    // MARK: - Numbers

    /// "10k" → "10 thousand", "2x" → "2 times", "300ms" → "300 milliseconds",
    /// "2 TB/day" → "2 terabytes per day". Runs before the code rules, so "/" here is never "over".
    public string Numbers(string text)
    {
        var s = text;
        if (rateRx is not null) s = Rx.Replace(rateRx, s, g => ratesLowercased.GetValueOrDefault(g[1].ToLowerInvariant()) ?? g[0]);
        s = Rx.Replace(magnitudeRx, s, g => $"{g[1]} {File.Magnitudes.GetValueOrDefault(g[2]) ?? g[2]}");
        s = Rx.Replace(timesRx, s, g => $"{g[1]} {File.Times}");
        s = Rx.Replace(unitRx, s, UnitMatch);
        s = Rx.Replace(perRx, s, g => $" per {File.Per.GetValueOrDefault(g[1]) ?? g[1]}");
        return s;
    }

    private string UnitMatch(string[] g)
    {
        if (!units.TryGetValue(g[3], out var unit)) return g[0];
        if (!unit.Spaced && g[2].Length > 0) return g[0];
        if (unit.Digits is { } digits && g[1].Split('.')[0].Length > digits) return g[0];
        if ((unit.NotBefore ?? []).Contains(g[4].ToLowerInvariant())) return g[0];
        return $"{g[1]} {(g[1] == "1" ? unit.One : unit.Many)}";
    }

    // MARK: - Words

    /// The respellings alone. Runs before the code rules too, so a mixed-case name ("NoSQL", "OAuth") is
    /// respelled before identifier splitting takes it apart.
    public string Respelled(string text) =>
        wordRx is null ? text : Rx.Replace(wordRx, text, g => File.Words.GetValueOrDefault(g[1]) ?? g[0]);

    /// Acronyms in capitals, then respellings, then homographs. Runs after the code rules, so a name split from
    /// "user_id" or "requestId" is said as "user ID" is.
    public string Words(string text)
    {
        // "id", "Id", "ids" → "ID", "IDs": a voice says a lower-case acronym as a word.
        var s = Rx.Replace(capitalRx, text, g => g[1].ToUpperInvariant() + g[2]);
        return HomographsSaid(Respelled(s));
    }

    // MARK: - Homographs

    private static readonly HashSet<char> SentenceBreak = ['.', '!', '?', ';', ':', '\n', '—', '–', '(', ')', '"'];
    private static readonly Regex Word = Rx.Make(@"[A-Za-z]+(?:['’][A-Za-z]+)*");

    private string HomographsSaid(string text) =>
        homographRx.Replace(text, match =>
        {
            var written = match.Value;
            if (!homographs.TryGetValue(written.ToLowerInvariant(), out var h)) return written;
            var before = text[..match.Index];
            var after = text[(match.Index + match.Length)..];
            if (!Decide(h, before, after)) return written;
            return written.Length > 0 && char.IsUpper(written[0]) ? char.ToUpperInvariant(h.Say[0]) + h.Say[1..] : h.Say;
        });

    /// Whether a homograph is said the table's way here. When nothing decides, `otherwise` does.
    internal static bool Decide(Homograph h, string before, string after)
    {
        if (h.Always == true) return true;
        if (h.BeforeHyphen == true && after.StartsWith('-')) return true;
        var previous = PreviousWords(before);
        var skip = new HashSet<string>(h.SkipBack ?? []);
        var prev = previous.FirstOrDefault(w => !skip.Contains(w));
        var next = NextWord(after);
        if (prev is not null && (h.LeaveAfter ?? []).Contains(prev)) return false;
        if (next is not null && (h.LeaveBefore ?? []).Contains(next)) return false;
        if (prev is not null && (h.SayAfter ?? []).Contains(prev)) return true;
        if (next is not null && (h.SayBefore ?? []).Contains(next)) return true;
        if (prev is null && h.AtStart == true) return true;
        return h.Otherwise == true;
    }

    /// The words before, nearest first, back to the start of the sentence. Lowercased; a contraction is
    /// read as its verb ("it's" → "is", "we've" → "have", "they'd" → "had", "they're" → "are").
    internal static List<string> PreviousWords(string before)
    {
        var start = 0;
        for (var i = before.Length - 1; i >= 0; i--)
        {
            if (SentenceBreak.Contains(before[i])) { start = i + 1; break; }
        }
        var clause = before[start..];
        var words = Word.Matches(clause).Select(m => ContractionVerb(m.Value.ToLowerInvariant().Replace("’", "'"))).ToList();
        words.Reverse();
        return words;
    }

    private static string ContractionVerb(string w)
    {
        if (w.EndsWith("n't", StringComparison.Ordinal)) return w;
        if (w.EndsWith("'s", StringComparison.Ordinal)) return "is";
        if (w.EndsWith("'ve", StringComparison.Ordinal)) return "have";
        if (w.EndsWith("'d", StringComparison.Ordinal)) return "had";
        if (w.EndsWith("'re", StringComparison.Ordinal)) return "are";
        if (w.EndsWith("'ll", StringComparison.Ordinal)) return "will";
        return w;
    }

    /// The next word, when only spaces stand between; nil at a punctuation mark or the end.
    internal static string? NextWord(string after)
    {
        var trimmed = after.TrimStart(' ', '\t');
        if (trimmed.Length == 0 || !char.IsLetter(trimmed[0])) return null;
        var end = 0;
        while (end < trimmed.Length && char.IsLetter(trimmed[end])) end++;
        return trimmed[..end].ToLowerInvariant();
    }
}
