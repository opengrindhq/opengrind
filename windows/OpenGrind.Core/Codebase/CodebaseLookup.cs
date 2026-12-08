using System.Text;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// One lookup the assistant made while it answered: the line it wrote, what it was given back, and how the chat names it.
///
/// No model route has tool calls, so the assistant looks things up in plain text: a reply that starts with lines of the form
/// `LOOKUP search <regex> [in <glob>]` or `LOOKUP read <path> [<from>-<to>]` asks for those lookups, at most `MaxPerReply` of them,
/// and anything after them is dropped (the room stops reading the reply there). The room runs them on the project as it is now,
/// never on anything else, and sends their results back together as the next message.
public sealed record CodebaseLookup
{
    [JsonConverter(typeof(RawEnum<Tool>))]
    public enum Tool { Search, Read }

    /// What a lookup line asks for.
    public abstract record RequestType
    {
        public sealed record Search(string Pattern, string? Glob) : RequestType;
        public sealed record Read(string Path, int? From, int? To) : RequestType;
        /// A line that starts as a lookup but asks for nothing the room can do.
        public sealed record Unknown : RequestType;

        public Tool? Tool => this switch
        {
            Search => CodebaseLookup.Tool.Search,
            Read => CodebaseLookup.Tool.Read,
            _ => null,
        };

        /// The line that asks for it, as the protocol writes one.
        public string Line => this switch
        {
            Search s => $"LOOKUP search {s.Pattern}" + (s.Glob is { } g ? $" in {g}" : ""),
            Read r => $"LOOKUP read {r.Path}" + (r.From is { } f ? $" {f}" + (r.To is { } t ? $"-{t}" : "") : ""),
            _ => "LOOKUP",
        };
    }

    /// The lookup line as the model wrote it, trimmed: what later requests send back as its message.
    [JsonRequired] public string Line { get; set; }
    /// What the model was given back.
    [JsonRequired] public string Result { get; set; }
    /// A search's matches, or the lines a read gave back.
    [JsonRequired] public int Results { get; set; }
    /// Why it gave nothing, in a few words for the chat; null when it worked.
    public string? Problem { get; set; }
    /// The lines a read gave back.
    public int? From { get; set; }
    public int? To { get; set; }
    /// Its work log line; null for a line that asked for nothing the room can do, which isn't logged.
    public int? LogLine { get; set; }
    /// Which reply of the answer asked for it, from 1: lookups of one round were asked in one reply and answered in one message.
    /// Null in turns saved before a reply could ask for several, where each lookup was its own round.
    public int? Round { get; set; }

    public CodebaseLookup(
        string line, string result, int results, string? problem = null, int? from = null, int? to = null, int? logLine = null,
        int? round = null)
    {
        Line = line; Result = result; Results = results; Problem = problem; From = from; To = to; LogLine = logLine; Round = round;
    }

    /// What the line asks for.
    [JsonIgnore] public RequestType Request => Parse(Line) ?? new RequestType.Unknown();

    /// Whether it spent one of the answer's lookups: a line that asks for nothing the room can do doesn't.
    [JsonIgnore] public bool Counts => Request.Tool is not null;

    /// The most lookups for one answer, and the most replies of one answer that ask for lookups.
    public const int MaxLookups = 8;
    /// The most lookups one reply may ask for; they run together and their results go back in one message.
    public const int MaxPerReply = 3;
    /// The most matches a search gives back.
    public const int MaxMatches = 50;
    /// The most characters of a matched line a search gives back.
    public const int MaxLineCharacters = 200;
    internal const string Mark = "LOOKUP ";

    private static readonly char[] Blanks = [' ', '\t'];

    // MARK: - Reading a reply

    /// The first lookup a reply asks for; null when the reply is an answer.
    public static RequestType? Parse(string reply)
    {
        if (LookupLines(reply).FirstOrDefault() is not { } line) return null;
        var rest = line[Mark.Length..].Trim(Blanks);
        var space = rest.IndexOf(' ');
        var tool = space < 0 ? rest : rest[..space];
        var argument = rest[tool.Length..].Trim(Blanks);
        switch (tool)
        {
            case "search":
            {
                var pattern = argument;
                string? glob = null;
                var at = argument.LastIndexOf(" in ", StringComparison.Ordinal);
                if (at >= 0)
                {
                    var after = argument[(at + 4)..].Trim(Blanks);
                    if (after.Length > 0 && !after.Contains(' '))
                    {
                        glob = Unquoted(after);
                        pattern = argument[..at];
                    }
                }
                pattern = Unquoted(pattern.Trim(Blanks));
                return pattern.Length == 0 ? new RequestType.Unknown() : new RequestType.Search(pattern, string.IsNullOrEmpty(glob) ? null : glob);
            }
            case "read":
            {
                var words = argument.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
                int? from = null, to = null;
                if (words.Count > 1 && LineRange(words[^1]) is { } range)
                {
                    (from, to) = range;
                    words.RemoveAt(words.Count - 1);
                }
                var path = Unquoted(string.Join(" ", words));
                return path.Length == 0 ? new RequestType.Unknown() : new RequestType.Read(path, from, to);
            }
            default:
                return new RequestType.Unknown();
        }
    }

    /// The lookup lines a reply asks for, trimmed, in order; empty when the reply is an answer. A reply that starts with lookup
    /// lines asks for them, up to the first line that isn't one, and the rest is dropped. Models also write a short sentence first
    /// ("I'll read the service.") and the lookups last, against the prompt: a reply that ends with lookup lines after at most
    /// `PrefaceLines` lines of prose and no code asks for them too, its sentence dropped. The room runs at most `MaxPerReply`.
    public static List<string> LookupLines(string reply)
    {
        var lines = CodebaseReply.Normalized(reply).Split('\n').Select(l => l.Trim(Blanks)).Where(l => l.Length > 0).ToList();
        var start = lines.FindIndex(IsLookupLine);
        if (start < 0) return [];
        var block = lines.Skip(start).TakeWhile(IsLookupLine).ToList();
        if (start == 0) return block;
        if (start > PrefaceLines || start + block.Count != lines.Count
            || lines.Take(start).Any(l => l.StartsWith("```", StringComparison.Ordinal) || l.StartsWith("~~~", StringComparison.Ordinal)))
            return [];
        return block;
    }

    private static bool IsLookupLine(string line) => line.StartsWith(Mark, StringComparison.Ordinal);

    /// Whether a reply still streaming has asked for all it will: it starts with whole lookup lines, and then a line has begun
    /// that is no lookup, or one has begun after `MaxPerReply` of them (so the room can say the rest weren't run). The room stops
    /// reading it there, so nothing after the lookups is waited for.
    public static bool LookupsComplete(string partial)
    {
        var text = CodebaseReply.Normalized(partial).TrimStart();
        if (!text.StartsWith(Mark, StringComparison.Ordinal)) return false;
        var lines = text.Split('\n').Select(l => l.Trim(Blanks)).ToList();
        // The last piece is the line still being written; it is empty when the text ends with a line break.
        var open = lines[^1];
        var whole = lines.Take(lines.Count - 1).Where(l => l.Length > 0).ToList();
        if (whole.Any(l => !IsLookupLine(l)) || whole.Count > MaxPerReply) return true;
        // Enough of the open line to tell whether it is a lookup.
        var told = open.Length >= Mark.Length || (open.Length > 0 && !Mark.StartsWith(open, StringComparison.Ordinal));
        if (whole.Count == 0 || !told) return false;
        return whole.Count >= MaxPerReply || !open.StartsWith(Mark, StringComparison.Ordinal);
    }

    /// The most lines of prose before a lookup line that still make the reply a lookup.
    internal const int PrefaceLines = 2;

    /// Whether a reply still streaming may turn out to be a lookup: the room shows nothing of it until it knows.
    public static bool MayBeLookup(string partial)
    {
        var text = CodebaseReply.Normalized(partial).TrimStart();
        return text.Length < Mark.Length ? Mark.StartsWith(text, StringComparison.Ordinal) : text.StartsWith(Mark, StringComparison.Ordinal);
    }

    /// `12-40`, `12–40` or `12`.
    internal static (int, int?)? LineRange(string word)
    {
        var parts = word.Replace("–", "-").Split('-');
        if (parts.Length is < 1 or > 2 || !IsNumber(parts[0], out var from)) return null;
        if (parts.Length == 1) return (from, null);
        if (!IsNumber(parts[1], out var to)) return null;
        return (from, to);
    }

    /// Swift's `Int(_:)`: digits only, an optional sign.
    private static bool IsNumber(string s, out int value) =>
        int.TryParse(s, System.Globalization.NumberStyles.AllowLeadingSign, System.Globalization.CultureInfo.InvariantCulture, out value) && value >= 0;

    /// A word without the quotes or backticks a model may put around it.
    internal static string Unquoted(string word)
    {
        foreach (var mark in new[] { "`", "\"", "'" })
        {
            if (word.Length >= 2 && word.StartsWith(mark, StringComparison.Ordinal) && word.EndsWith(mark, StringComparison.Ordinal)) return word[1..^1];
        }
        return word;
    }

    // MARK: - Running a round

    /// How many replies asked for `lookups`: a lookup with no round was a reply of its own.
    public static int Rounds(IEnumerable<CodebaseLookup> lookups)
    {
        var count = 0;
        int? last = null;
        foreach (var lookup in lookups)
        {
            if (lookup.Round is null || lookup.Round != last) count += 1;
            last = lookup.Round;
        }
        return count;
    }

    /// Whether an answer's lookups are spent: `MaxLookups` lookups made, or `MaxLookups` replies that asked for some. A line that
    /// asks for nothing the room can do spends no lookup, but its reply is one of the rounds, so such lines can't go on forever.
    public static bool Spent(IReadOnlyList<CodebaseLookup> lookups) =>
        lookups.Count(l => l.Counts) >= MaxLookups || Rounds(lookups) >= MaxLookups;

    /// Runs one reply's lookup lines after an answer's `earlier` lookups, as its next round: at most `MaxPerReply`, and no more
    /// than the lookups left. The last result says when the others weren't run, and, with `spentNote`, when this round spent the
    /// answer's lookups.
    public static List<CodebaseLookup> RunRound(
        IReadOnlyList<string> lines, IReadOnlyList<CodebaseLookup> earlier, BuildProject project, int readLines, string? spentNote)
    {
        var number = Rounds(earlier) + 1;
        var left = MaxLookups - earlier.Count(l => l.Counts);
        var output = new List<CodebaseLookup>();
        foreach (var line in lines.Take(MaxPerReply))
        {
            var request = Parse(line) ?? new RequestType.Unknown();
            if (request.Tool is not null)
            {
                if (left <= 0) break;
                left -= 1;
            }
            var lookup = Run(request, project, readLines, line);
            lookup.Round = number;
            output.Add(lookup);
        }
        if (output.Count == 0) return output;
        if (Spent([.. earlier, .. output]))
        {
            if (spentNote is not null) output[^1].Result += "\n\n" + spentNote;
        }
        else if (lines.Count > output.Count)
        {
            output[^1].Result += $"\n\n(Only the first {MaxPerReply} lookups of a reply are run. Ask again for the rest if you still need them.)";
        }
        return output;
    }

    // MARK: - Running one

    /// Runs `request` on `project` as it is now: only the project's files, nothing else, ever. A read gives at most `readLines`
    /// lines. A bad pattern or path gives a short error as the result.
    public static CodebaseLookup Run(RequestType request, BuildProject project, int readLines, string? line = null)
    {
        var written = line ?? request.Line;
        return request switch
        {
            RequestType.Search s => Search(s.Pattern, s.Glob, written, project),
            RequestType.Read r => Read(r.Path, r.From, r.To, written, project, readLines),
            _ => new CodebaseLookup(
                written, $"Error: `{written}` is not a lookup, so it didn't count. Write `LOOKUP search <regex> [in <glob>]` or `LOOKUP read <path> [<from>-<to>]`, each on a line of its own, as the whole reply.",
                0, problem: "not a lookup it can make"),
        };
    }

    internal static CodebaseLookup Search(string pattern, string? glob, string line, BuildProject project)
    {
        Regex regex;
        try
        {
            regex = new Regex(pattern, RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2));
        }
        catch (ArgumentException)
        {
            return new CodebaseLookup(line, $"Error: `{pattern}` is not a valid regular expression.", 0, problem: "not a valid pattern");
        }
        var matcher = glob is null ? null : new GlobMatcher(glob);
        var matches = new List<string>();
        var total = 0;
        try
        {
            // The Search view's scan: a line is one match however many hits it has.
            ProjectSearch.Scan(regex, project.Files, path => matcher?.Matches(path) ?? true, (path, n, text, _) =>
            {
                total += 1;
                if (matches.Count < MaxMatches) matches.Add($"{path}:{n + 1}: {Shortened(text)}");
            });
        }
        catch (RegexMatchTimeoutException)
        {
            // Windows only: .NET's matcher can be told to stop; a pattern that runs this long is no use to the model.
            return new CodebaseLookup(line, $"Error: `{pattern}` took too long to match.", 0, problem: "not a valid pattern");
        }
        var scope = glob is null ? "" : $" in files matching `{glob}`";
        string result;
        if (total == 0)
        {
            result = $"No matches for `{pattern}`{scope}.";
        }
        else
        {
            var head = total > MaxMatches
                ? $"{total} matches for `{pattern}`{scope}; the first {MaxMatches}:"
                : $"{total} {(total == 1 ? "match" : "matches")} for `{pattern}`{scope}:";
            result = string.Join("\n", new[] { head }.Concat(matches));
        }
        return new CodebaseLookup(line, result, total);
    }

    internal static CodebaseLookup Read(string asked, int? from, int? to, string line, BuildProject project, int limit)
    {
        if (Resolve(asked, project) is not { } path || !project.Files.TryGetValue(path, out var text))
        {
            var name = asked.Split('/', StringSplitOptions.RemoveEmptyEntries).LastOrDefault() ?? asked;
            var alike = project.Files.Keys.OrderBy(k => k, StringComparer.Ordinal)
                .Where(k => (k.Split('/', StringSplitOptions.RemoveEmptyEntries).LastOrDefault() ?? k) == name).Take(3).ToList();
            var hint = alike.Count == 0 ? " Paths are as the file list gives them." : $" Did you mean {string.Join(", ", alike)}?";
            return new CodebaseLookup(line, $"Error: there is no file `{asked}`.{hint}", 0, problem: "no such file");
        }
        var all = Lines(text);
        if (all.Count == 0) return new CodebaseLookup(line, $"{path} is empty.", 0);
        var first = Math.Max(from ?? 1, 1);
        if (first > all.Count)
        {
            return new CodebaseLookup(line, $"Error: {path} has {all.Count} lines, so there is no line {first}.", 0, problem: "past the end of the file");
        }
        var wanted = Math.Min(Math.Max(to ?? all.Count, first), all.Count);
        var last = Math.Min(wanted, first + limit - 1);
        var body = Enumerable.Range(first, last - first + 1).Select(n => $"{n}: {all[n - 1]}").ToList();
        var result = new List<string> { $"{path}, lines {first}-{last} of {all.Count}:" };
        result.AddRange(body);
        if (last < wanted) result.Add($"(Cut at {limit} lines. Read from line {last + 1} for more.)");
        return new CodebaseLookup(line, string.Join("\n", result), body.Count, from: first, to: last);
    }

    /// The project's path for `asked`: itself, or the one file whose path ends with it.
    internal static string? Resolve(string asked, BuildProject project)
    {
        var path = asked;
        while (path.StartsWith("./", StringComparison.Ordinal)) path = path[2..];
        while (path.StartsWith('/')) path = path[1..];
        if (project.Files.ContainsKey(path)) return path;
        var ending = project.Files.Keys.Where(k => k.EndsWith("/" + path, StringComparison.Ordinal)).ToList();
        return ending.Count == 1 ? ending[0] : null;
    }

    /// A file's lines, a last line break making no empty line after it.
    public static List<string> Lines(string raw)
    {
        var text = CodebaseReply.Normalized(raw);
        if (text.Length == 0) return [];
        var lines = text.Split('\n').ToList();
        if (text.EndsWith('\n')) lines.RemoveAt(lines.Count - 1);
        return lines;
    }

    internal static string Shortened(string text)
    {
        var trimmed = text.Trim(Blanks);
        return Characters.Count(trimmed) > MaxLineCharacters ? Characters.Prefix(trimmed, MaxLineCharacters) + "…" : trimmed;
    }

    // MARK: - What the room shows and logs

    /// The quiet line the chat shows for it: "Searched for `total` · 15 results", "Read Counter.java, lines 215–260".
    [JsonIgnore]
    public string Summary
    {
        get
        {
            switch (Request)
            {
                case RequestType.Search s:
                {
                    var scope = s.Glob is { } g ? $" in `{g}`" : "";
                    var tail = Problem ?? $"{Results} {(Results == 1 ? "result" : "results")}";
                    return $"Searched for `{s.Pattern}`{scope} · {tail}";
                }
                case RequestType.Read r:
                {
                    var name = r.Path.Split('/', StringSplitOptions.RemoveEmptyEntries).LastOrDefault() ?? r.Path;
                    if (Problem is { } problem) return $"Tried to read {name} · {problem}";
                    if (From is not { } from || To is not { } to) return $"Read {name}, which is empty";
                    return from == to ? $"Read {name}, line {from}" : $"Read {name}, lines {from}–{to}";
                }
                default:
                    return "Tried a lookup it can't make";
            }
        }
    }

    /// A logged lookup in a few words, as the review, the report and the interviewer read it: "the assistant searched for
    /// `total`: 15 matches", "the assistant read tally/counter.py: 40 lines".
    public static string Compact(Tool tool, string target, int results) => tool switch
    {
        Tool.Search => $"the assistant searched for `{target}`: {results} {(results == 1 ? "match" : "matches")}",
        _ => $"the assistant read {target}: {results} {(results == 1 ? "line" : "lines")}",
    };

    /// Its work log line, or null for a line that asked for nothing the room can do.
    public CodebaseAction? Action(int prompt) => Request switch
    {
        RequestType.Search s => new CodebaseAction.Lookup(prompt, Tool.Search, Characters.Prefix(s.Pattern, 200), Results),
        RequestType.Read r => new CodebaseAction.Lookup(prompt, Tool.Read, Characters.Prefix(r.Path, 200), Results),
        _ => null,
    };
}

/// A path glob as ripgrep reads one: `*` within a folder, `**` across folders, `?` one character, `{a,b}` either. A glob without
/// a `/` matches a file's name in any folder; a glob ending in `/` matches everything under that folder.
public sealed class GlobMatcher
{
    private readonly Regex? regex;
    private readonly bool byName;

    public GlobMatcher(string raw)
    {
        var glob = raw;
        while (glob.StartsWith("./", StringComparison.Ordinal)) glob = glob[2..];
        while (glob.StartsWith('/')) glob = glob[1..];
        if (glob.EndsWith('/')) glob += "**";
        byName = !glob.Contains('/');
        try { regex = new Regex(Pattern(glob), RegexOptions.CultureInvariant); } catch (ArgumentException) { regex = null; }
    }

    public bool Matches(string path)
    {
        if (regex is null) return false;
        var name = path.Split('/', StringSplitOptions.RemoveEmptyEntries).LastOrDefault() ?? path;
        return regex.IsMatch(path) || (byName && regex.IsMatch(name));
    }

    internal static string Pattern(string glob)
    {
        var out_ = new StringBuilder("^");
        var i = 0;
        var braces = 0;
        while (i < glob.Length)
        {
            var c = glob[i];
            switch (c)
            {
                case '*':
                    if (i + 1 < glob.Length && glob[i + 1] == '*')
                    {
                        i += 1;
                        if (i + 1 < glob.Length && glob[i + 1] == '/')
                        {
                            i += 1;
                            out_.Append("(?:.*/)?");
                        }
                        else
                        {
                            out_.Append(".*");
                        }
                    }
                    else
                    {
                        out_.Append("[^/]*");
                    }
                    break;
                case '?': out_.Append("[^/]"); break;
                case '{': braces += 1; out_.Append("(?:"); break;
                case '}' when braces > 0: braces -= 1; out_.Append(')'); break;
                case ',' when braces > 0: out_.Append('|'); break;
                case '[':
                {
                    var close = glob.IndexOf(']', i + 1);
                    if (close >= 0)
                    {
                        var set = glob[(i + 1)..close].Replace("\\", "\\\\");
                        if (set.StartsWith('!')) set = "^" + set[1..];
                        out_.Append('[').Append(set).Append(']');
                        i = close;
                    }
                    else
                    {
                        out_.Append("\\[");
                    }
                    break;
                }
                default:
                    out_.Append(Regex.Escape(c.ToString()));
                    break;
            }
            i += 1;
        }
        out_.Append(new string(')', braces));
        return out_.Append('$').ToString();
    }
}
