using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// The cue reader: reads the text between a tag's square brackets as `formats/cues.json` tag.checks says, with
/// the patterns taken from the bundled format files. The reference reading is `jobs/verify/figure_format.py` cue_verdicts; the
/// conformance set under jobs/verify/conformance/cues holds the two to the same answers.
public static partial class CueReader
{
    /// What a Swift `.` matches: any character but a line end.
    private const string Dot = "[^\\n\\r\\v\\f\\u0085\\u2028\\u2029]";

    private static readonly Regex CarriedNamed = Rx.Make($"\\A({Dot}*\") (named \\S+)\\z");
    private static readonly Regex Texts = Rx.Make("\\A\"[^\"]*\"(?: \"[^\"]*\")*\\z");
    private static readonly Regex QuotedText = Rx.Make("\"[^\"]*\"");
    private static readonly Regex NamedInTry = Rx.Make("(?:^|, )[A-Za-z_][A-Za-z0-9_]* = ");
    private static readonly Regex Identifier = Rx.Make("\\A[A-Za-z][A-Za-z0-9_]*\\z");
    private static readonly Regex Slug = Rx.Make("\\A[A-Za-z][A-Za-z0-9_-]*\\z");
    private static readonly Regex Plain = Rx.Make("\\A-?[0-9]+(?:\\.[0-9]+)?\\z");
    private static readonly Regex Digits = Rx.Make("\\A[0-9]+(?:\\.[0-9]+)?\\z");

    /// One tag. `inner` is the text between the square brackets as `TalkerReplyParser` cuts it, the word BOARD included.
    /// Counts run across every tag of one reply: pass the last read's `counts` in `now` for the next tag.
    /// `withhold` is the host's own check on a cue that passed the format's checks but the count: the hint it returns drops the
    /// cue with no-right before it is counted, so a withheld cue counts toward nothing (R1 d).
    public static CueRead Read(string inner, CueNow now, Func<string, string?>? withhold = null)
    {
        withhold ??= _ => null;
        var g = CueGrammar.Shared;
        var tagText = "[" + inner + "]";
        var group = g.Wrapper.WholeMatch(tagText)?.Group(1);
        var cues = group is null ? new List<string>() : Split(group);
        if (group is null || CueScalars.Count(tagText) > g.Longest || (group ?? "").Count(c => c == '"') % 2 == 1
            || cues.Any(cue => cue.Length == 0))
        {
            var hint = "a tag is [BOARD cue; cue] with no other square bracket inside, its quotes paired, no empty cue, "
                + $"and at most {g.Longest} characters";
            return new CueRead(null, [new Drop("", Drop.CodeType.BadFormat, hint)], now.Counts with { });
        }
        var counts = now.Counts with { };
        var size = now.Room.LimitsKey;
        var allowed = Rights(now.Room, now.Has);
        var kept = new List<Cue>();
        var drops = new List<Drop>();
        Given? given = null;
        var read = Carried(cues, (g.LinesVerbs, g.LinesMost));
        for (var index = 0; index < read.Count; index++)
        {
            var cue = read[index];
            var verb = FirstWord(cue);
            if (g.Loose.TryGetValue(verb, out var pattern) && pattern.WholeMatch(cue) is null)
            {
                var folded = FoldedIDs(cue);
                if (pattern.WholeMatch(folded) is not null) cue = folded;
            }
            if (now.Room != BoardRoom.Interview && g.Verbs.ContainsKey(verb) && !Fits(cue) && Fits(Mended(cue)))
            {
                cue = Mended(cue);
                verb = FirstWord(cue);
            }
            (Drop.CodeType Code, string Hint)? problem = null;
            if (index > 0 && LinesOver(read[index - 1], cue, (g.LinesVerbs, g.LinesMost)) is { } over)
            {
                problem = (Drop.CodeType.BadFormat, over);
            }
            else if (!(g.Loose.TryGetValue(verb, out var loosePattern) && loosePattern.WholeMatch(cue) is not null))
            {
                problem = (Drop.CodeType.BadFormat, BadFormatHint(verb, cue));
            }
            else if (verb == "note" && (Args(verb, cue).GetValueOrDefault("words")?.StringValue ?? "").Replace("\n", "").Length == 0)
            {
                problem = (Drop.CodeType.BadFormat, "a note's words are empty once their escapes are filled: write the words");
            }
            else if (!now.Can.Contains(verb))
            {
                problem = (Drop.CodeType.NewerFormat, $"{verb} is not a verb this board performs yet");
            }
            else if (!allowed.Contains(verb))
            {
                problem = (Drop.CodeType.NoRight, $"{verb} is not for a {RawEnum.Of(now.Room)} on this question"
                    + (now.Room == BoardRoom.Interview && new[] { "show", "add", "draw", "picture" }.Contains(verb)
                        ? "; an interview shows no drawn figure, and of a stored one only its example groups: put up an input or a one-line note with a verb the session sheet lists" : ""));
            }
            else if (now.Held.Contains(verb))
            {
                problem = (Drop.CodeType.NoRight, $"{verb} is held by the session's policy now");
            }
            else if (now.Room == BoardRoom.Interview && g.NoView.TryGetValue(verb, out var plain) && plain.WholeMatch(cue) is null)
            {
                problem = (Drop.CodeType.NoRight, "an interview shows an input only in the form the statement uses");
            }
            else if (now.Room == BoardRoom.Interview && verb == "see" && Spaced(cue).Skip(1).FirstOrDefault() == "out")
            {
                problem = (Drop.CodeType.NoRight, "an interview shows an input and nothing else, never the expected answer");
            }
            else if (verb == "put" && now.Inputs is { } inputs && PutBodyHint(cue, inputs) is { } bodyHint)
            {
                problem = (Drop.CodeType.BadBody, bodyHint);
            }
            else if (verb == "try" && cue.Contains(" = ", StringComparison.Ordinal) && TryNumbersHint(cue, now.Turn) is { } numbersHint)
            {
                problem = (Drop.CodeType.TypedNumber, numbersHint);
            }
            else if (WordsGroup(g, verb, cue) is { } words)
            {
                if (given is null)
                {
                    var texts = new List<string>(now.Said);
                    if (now.Sentence is { } sentence) texts.Add(sentence);
                    given = GivenValues(texts);
                }
                if (WorkedRefusals(Filled(words), given, g.WorkedRooms.Contains(RawEnum.Of(now.Room))).FirstOrDefault() is { Hint: not null } typed)
                {
                    problem = (Drop.CodeType.TypedNumber, typed.Hint);
                }
            }
            // Quoted words longer than their token allows: the cue matched only with the bound taken off (tag.checks too-long).
            if (problem is null && !(g.Verbs.TryGetValue(verb, out var verbPattern) && verbPattern.WholeMatch(cue) is not null))
            {
                var most = verb == "draw" ? g.RequestMost : g.WordsMost;
                if (QuotedTexts(cue).FirstOrDefault(text => CueScalars.Count(text) > most) is { } overlong)
                {
                    problem = (Drop.CodeType.TooLong, $"words in double quotes are at most {most} characters as written, and these have {CueScalars.Count(overlong)}");
                }
            }
            if (problem is null && WordsGroup(g, verb, cue) is { } markWords && g.MarkText.TryGetValue(verb, out var longest))
            {
                var length = CueScalars.Count(Filled(markWords));
                if (length > longest) problem = (Drop.CodeType.TooLong, $"a {verb}'s words hold at most {longest} characters, and these have {length}");
            }
            // A line of a lesson's notes column (a note with no named where the room takes column) may restate its sentence.
            var column = g.ColumnRooms.Contains(RawEnum.Of(now.Room)) && !cue.Split('"')[^1].Split(' ').Contains("named");
            if (problem is null && verb == "note" && now.Room != BoardRoom.Interview && !column && now.Sentence is { } heardSentence
                && WordsGroup(g, verb, cue) is { } noteWords)
            {
                var heard = PlainWords(heardSentence).ToHashSet();
                var mine = PlainWords(Filled(noteWords));
                if (mine.Count > 0 && mine.All(heard.Contains))
                {
                    problem = (Drop.CodeType.Echo, "every word of this note is in the sentence it goes with; a note says what the sentence doesn't "
                        + "(a name, a number, the rule in a few words), or leave it out");
                }
            }
            if (problem is null && withhold(cue) is { } withheld)
            {
                problem = (Drop.CodeType.NoRight, withheld);
            }
            if (problem is null)
            {
                var points = verb == "point" ? Spaced(cue).Count - 1 : 0;
                if (verb == "point" && counts.Points + points > g.Points.GetValueOrDefault(size, 0))
                {
                    problem = (Drop.CodeType.TooMany, $"more than {g.Points.GetValueOrDefault(size, 0)} points in one reply");
                }
                else if (verb != "point" && counts.Cues + 1 > g.Most.GetValueOrDefault(size, 0))
                {
                    problem = (Drop.CodeType.TooMany, $"more than {g.Most.GetValueOrDefault(size, 0)} cues in one reply");
                }
                else if (verb == "step" && PlainStep(cue) && counts.Steps > 0)
                {
                    problem = (Drop.CodeType.TooMany, "one step a reply: the board's run line gives the next step's values only after a step, "
                        + "so a second step would be spoken without them; step again in your next reply");
                }
                else if (verb == "point")
                {
                    counts.Points += points;
                }
                else
                {
                    counts.Cues += 1;
                    if (verb == "step" && PlainStep(cue)) counts.Steps += 1;
                }
            }
            if (problem is { } found)
            {
                drops.Add(new Drop(cue, found.Code, found.Hint));
            }
            else
            {
                kept.Add(new Cue(verb, cue, Args(verb, cue)));
            }
        }
        return new CueRead(kept.Count == 0 ? null : new CueTag(tagText, kept), drops, counts);
    }

    /// The verb's pattern with its `WORDS` group matched, when the verb is typed and the cue matches: the words' text.
    private static string? WordsGroup(CueGrammar g, string verb, string cue) =>
        g.WordsOf.TryGetValue(verb, out var pattern) ? pattern.WholeMatch(cue)?.Group("WORDS") : null;

    /// The cues of a tag with put carried over (`formats/cues.json` reading.carry): a cue whose second word is = right after a
    /// put, as written or itself carried, is read as put and that cue. Then a cue of texts alone right after a cue whose verb
    /// takes lines continues its lines while they stay within the most (reading.lines). `lines` is the verbs that take lines
    /// and that most; the grammar passes none while it reads its own good cues.
    internal static List<string> Carried(List<string> cues, (HashSet<string> Verbs, int Most)? lines = null)
    {
        var lineVerbs = lines?.Verbs ?? [];
        var lineMost = lines?.Most ?? 0;
        var output = new List<string>();
        foreach (var cue in cues)
        {
            if (output.Count > 0 && FirstWord(output[^1]) == "put" && Spaced(cue).Skip(1).FirstOrDefault() == "=")
            {
                output.Add("put " + cue);
            }
            else if (output.Count > 0 && lineVerbs.Contains(FirstWord(output[^1])) && TextsOnly(cue)
                     && QuoteCount(output[^1]) / 2 + QuoteCount(cue) / 2 <= lineMost)
            {
                var last = output[^1];
                if (CarriedNamed.WholeMatch(last) is { } m) output[^1] = m.Group(1) + " " + cue + " " + m.Group(2);
                else output[^1] = last + " " + cue;
            }
            else
            {
                output.Add(cue);
            }
        }
        return output;
    }

    /// The hint for a cue of texts alone that would carry the lines of the cue before it past the most (reading.lines), or nil.
    internal static string? LinesOver(string before, string cue, (HashSet<string> Verbs, int Most) lines)
    {
        var verb = FirstWord(before);
        if (!lines.Verbs.Contains(verb) || !TextsOnly(cue)) return null;
        return $"a {verb} holds at most {lines.Most} lines, and a text after ; continues the {verb} before it only up to that: "
            + $"put the rest in a second {verb}";
    }

    private static string FirstWord(string cue)
    {
        var space = cue.IndexOf(' ');
        return space < 0 ? cue : cue[..space];
    }

    private static int QuoteCount(string text) => text.Count(c => c == '"');

    /// A cue made only of texts in double quotes, a space between each (reading.lines).
    private static bool TextsOnly(string cue) => Texts.IsMatch(cue);

    /// Why the page would refuse a put's body, as far as how its names are drawn tells (`formats/cues.json` tag.checks bad-body),
    /// or nil: a name drawn as a card given more than one value or a /, or, in a put of several names, a name drawn otherwise than
    /// as a row or a card (a card's one value is a one-item row). The hint writes the cue's inputs each alone, the verb carried over.
    internal static string? PutBodyHint(string cue, Dictionary<string, string> inputs)
    {
        var sets = new List<(string Name, List<List<string>> Rows)>();
        foreach (var set in PutArgs(Spaced(cue).Skip(1).ToList()).GetValueOrDefault("sets")?.ArrayValue ?? [])
        {
            if (set["name"]?.StringValue is not { } setName || set["rows"]?.ArrayValue is not { } setRows) continue;
            sets.Add((setName, setRows.Select(row => (row.ArrayValue ?? []).Select(v => v["t"]?.StringValue).OfType<string>().ToList()).ToList()));
        }
        var words = PutTail(Spaced(cue).Skip(1).ToList()).Words;
        foreach (var (name, rows) in sets)
        {
            if (inputs.GetValueOrDefault(name) == "card" && (rows.Count > 1 || rows.Sum(r => r.Count) > 1))
                return $"{name} holds one value, as a card; write it alone, as put {name} = {WrittenValues(words, name).FirstOrDefault() ?? "VALUE"}";
        }
        if (sets.Count <= 1) return null;
        var wide = sets.FirstOrDefault(s => inputs.ContainsKey(s.Name) && inputs[s.Name] != "row" && inputs[s.Name] != "card");
        if (wide.Name is null) return null;
        var alone = "put " + string.Join("; ", sets.Select(s => $"{s.Name} = " + string.Join(" ", WrittenValues(words, s.Name))));
        return $"several names in one put are one figure, their lists in line, and {wide.Name} is no list; put each input alone: {alone}";
    }

    /// The values of one set of a put as written, / between rows included, without the comma that ends the set.
    private static List<string> WrittenValues(List<string> words, string name)
    {
        var start = words.IndexOf(name);
        if (start < 0 || start + 1 >= words.Count || words[start + 1] != "=") return [];
        var output = new List<string>();
        foreach (var word in words.Skip(start + 2))
        {
            if (word == "as") break;
            var ends = word.EndsWith(',') && !IsQuoted(word);
            output.Add(ends ? word[..^1] : word);
            if (ends) break;
        }
        return output;
    }

    /// Why a try's values are not the learner's, or nil (`formats/cues.json` reading.values): each number of them must be in the
    /// learner's last turn, in any form reading.forms reads, and with no turn given the try is dropped. Its names and its quoted
    /// texts are not read.
    internal static string? TryNumbersHint(string cue, string? turn)
    {
        if (turn is null) return "a try's values are the learner's, and no last turn of theirs was given";
        if (UngivenNumbers(TryValues(cue), GivenValues([turn])).FirstOrDefault() is not { } typed) return null;
        return $"{typed} is not in the learner's last turn: try runs on values they just said; an input of your own goes up with put";
    }

    /// The values of a try with values, its names and quoted texts taken out: what is read for numbers against the last turn.
    internal static string TryValues(string cue)
    {
        var body = cue["try ".Length..];
        var bare = QuotedText.Replace(body, "\"\"");
        return NamedInTry.Replace(bare, " ");
    }

    /// A step with no number, back or end: the next step, which the run line reports on after it is taken
    /// (`formats/cues.json` tag.checks too-many). The cue has matched step's pattern, so a bare `step` is the whole cue.
    internal static bool PlainStep(string cue) => Spaced(cue).Count == 1;

    /// Whether a cue matches its verb whole, its quoted words within the words token, and a mark's words within its mark
    /// (`formats/cues.json` reading.mends).
    internal static bool Fits(string cue)
    {
        var g = CueGrammar.Shared;
        var verb = FirstWord(cue);
        if (!g.Verbs.TryGetValue(verb, out var strict) || !g.Loose.TryGetValue(verb, out var loose) || loose.WholeMatch(cue) is null
            || strict.WholeMatch(cue) is null) return false;
        return !(g.MarkText.TryGetValue(verb, out var longest) && WordsGroup(g, verb, cue) is { } words && CueScalars.Count(Filled(words)) > longest);
    }

    private static readonly string[] Marking = ["point", "pointer", "highlight", "bracket", "cross", "arrow", "callout"];
    private static readonly Regex CommaValue = new(@",\s*(?=-?[0-9])");
    private static readonly Regex CapitalPart = new(@"(?<![^\s])([a-z][a-z0-9]*(?:-[a-z0-9]+)*):((?=[A-Za-z0-9_.-]*[A-Z])(?=[A-Za-z0-9_.-]*[a-z0-9])[A-Za-z0-9][A-Za-z0-9_.-]*)(?![^\s])");

    /// A cue read one obvious way outside an interview (`formats/cues.json` reading.mends): \" in quotes as \x22; commas between a
    /// put's or a try's values left out; a figure's part written with a capital, as F:M-2, read as its words, F:"M-2"; a note's line
    /// longer than the words token split at its last space before the bound; a pointer whose words its mark can't hold drawn as a
    /// callout.
    internal static string Mended(string cue)
    {
        var g = CueGrammar.Shared;
        var output = cue.Replace("\\\"", "\\x22", StringComparison.Ordinal);
        var verb = FirstWord(output);
        var parts = output.Split('"');
        for (var i = 0; i < parts.Length; i += 2)
        {
            if (verb is "put" or "try") parts[i] = CommaValue.Replace(parts[i], " ");
            if (Marking.Contains(verb)) parts[i] = CapitalPart.Replace(parts[i], "$1:\"$2\"");
        }
        if (g.LinesVerbs.Contains(verb))
        {
            for (var i = 1; i < parts.Length; i += 2)
            {
                var text = CueScalars.Of(parts[i]);
                if (text.Length <= g.WordsMost) continue;
                var cut = Array.LastIndexOf(text, ' ', Math.Min(g.WordsMost, text.Length - 1));
                if (cut <= 0 || text.Length - cut - 1 > g.WordsMost) continue;
                parts[i] = CueScalars.String(text, 0, cut) + "\" \"" + CueScalars.String(text, cut + 1, text.Length);
            }
        }
        output = string.Join('"', parts);
        if (verb == "pointer" && WordsGroup(g, "pointer", output) is { } words && g.MarkText.TryGetValue("pointer", out var most)
            && CueScalars.Count(Filled(words)) > most)
        {
            output = "callout" + output["pointer".Length..];
        }
        return output;
    }

    /// A cue with each figure it names folded (`formats/cues.json` reading.spelling): the figure after show, add, unmark or clear,
    /// and the figure before an address's colon, written with _ or in mixed case, read lowered with _ as -. A word in capitals
    /// alone is a placeholder of the grammar and stays.
    internal static string FoldedIDs(string cue)
    {
        var words = Spaced(cue);
        if (words.Count == 0) return cue;
        var verb = words[0];
        bool MixedCase(string w)
        {
            var characters = Characters.Of(w);
            return w.Contains('_') || (characters.Any(Characters.IsUppercase) && characters.Any(Characters.IsLowercase));
        }
        // A part of point or a mark written in mixed case or with _ is read as its words in quotes: rel:Owner is rel:"Owner".
        var marking = new[] { "point", "pointer", "highlight", "bracket", "cross", "arrow", "callout" }.Contains(verb);
        string AsWords(string t) => marking && Identifier.IsMatch(t) && MixedCase(t) ? $"\"{t}\"" : t;
        var output = new List<string> { verb };
        var rest = words.Skip(1).ToList();
        for (var i = 0; i < rest.Count; i++)
        {
            var w = rest[i];
            if (w.StartsWith('"')) { output.Add(w); continue; }
            if (marking && (new[] { "to", "as", "named" }.Contains(w) || (i > 0 && new[] { "as", "named" }.Contains(words[i])))) { output.Add(w); continue; }
            var colon = w.IndexOf(':');
            var head = colon >= 0 ? w[..colon] : w;
            var named = colon >= 0 || (i == 0 && new[] { "show", "add", "unmark", "clear" }.Contains(verb));
            if (!(named && Slug.IsMatch(head))) { output.Add(colon < 0 ? AsWords(w) : w); continue; }
            var tail = colon >= 0 ? AsWords(w[(colon + 1)..]) : null;
            output.Add((MixedCase(head) ? head.ToLowerInvariant().Replace('_', '-') : head) + (tail is null ? "" : ":" + tail));
        }
        return string.Join(" ", output);
    }

    /// Why a cue is no cue, in words a model can act on (`formats/cues.json` tag.checks bad-format): its first word is no verb, or
    /// the place where its words stop fitting the verb's form and what fits there, with a good cue of that verb to compare and a
    /// placeholder of the grammar named.
    internal static string BadFormatHint(string verb, string cue)
    {
        var g = CueGrammar.Shared;
        if (!g.Verbs.ContainsKey(verb))
        {
            var first = CueScalars.Prefix(verb, 24);
            return $"{(first.Length == 0 ? "nothing" : first)} is no verb: a cue starts with one of the verbs the session sheet lists";
        }
        var words = Spaced(cue);
        var (place, fits) = BadFormatPlace(verb, cue);
        var fit = string.Join(" or ", fits);
        string output;
        if (place is { } at)
        {
            var raw = words[at];
            var word = CueScalars.Prefix(raw, HintWord);
            if (fits.Count == 0)
            {
                output = $"{verb} is whole before {word}, and nothing more fits";
            }
            else
            {
                output = $"{verb} stops fitting its form at {word}: there it takes {fit}";
                // An address is never quoted whole; the words after its colon are.
                var colon = raw.IndexOf(':');
                if (colon >= 0 && !raw.StartsWith('"'))
                {
                    string figure = raw[..colon], rest = raw[(colon + 1)..];
                    if (!rest.StartsWith('"') && !rest.StartsWith('#'))
                        output += $"; {word} is no address as written: name a part's id, or quote the words it shows after the colon, {figure}:\"{rest}\"";
                }
                else if (!raw.StartsWith('"') && Completions(verb, [.. words.Take(at), $"\"{raw}\""]).Count > 0)
                    output += $"; {word} is no {fits[0]} as written: write it in double quotes, \"{word}\"";
            }
        }
        else
        {
            output = $"{verb} stops before its form is whole" + (fit.Length == 0 ? "" : $": next it takes {fit}");
        }
        var stand = words.Skip(1).Select(w =>
        {
            var colon = w.IndexOf(':');
            return colon < 0 ? w : w[..colon];
        }).FirstOrDefault(w => w.Length > 0 && w.All(c => c is >= 'A' and <= 'Z'));
        return output + (g.FormOf.TryGetValue(verb, out var form) ? $"; a {verb} is written like {form}" : "")
            + (stand is null ? "" : $"; {stand} is a placeholder of the grammar: write a name the session sheet lists");
    }

    /// The code points of a word a bad-format hint names.
    internal const int HintWord = 40;

    /// Where a cue stops fitting its verb's form (tag.checks bad-format): the index of the word, or nil for the end, and what may
    /// come there, at most three; none when the cue is whole before the word.
    internal static (int? Place, List<string> Fits) BadFormatPlace(string verb, string cue)
    {
        var words = Spaced(cue);
        int? place = null;
        for (var i = 1; i < words.Count; i++)
        {
            if (Completions(verb, words.Take(i + 1).ToList()).Count == 0) { place = i; break; }
        }
        var fits = new List<string>();
        foreach (var name in Completions(verb, place is { } p ? words.Take(p).ToList() : words))
        {
            if (name is not null && !fits.Contains(name)) fits.Add(name);
        }
        return (place, fits.Take(3).ToList());
    }

    /// What comes next after a run of a cue's words in each good cue that completes it, in good's order: nil where the good cue
    /// ends there, else what that word stands for.
    internal static List<string?> Completions(string verb, List<string> run)
    {
        var g = CueGrammar.Shared;
        if (!g.Loose.TryGetValue(verb, out var loose)) return [];
        var output = new List<string?>();
        foreach (var good in g.GoodWords.GetValueOrDefault(verb) ?? [])
        {
            for (var j = 1; j <= good.Count; j++)
            {
                var whole = string.Join(" ", run.Concat(good.Skip(j)));
                if (loose.WholeMatch(whole) is null) continue;
                output.Add(j < good.Count ? FitName(verb, whole, string.Join(" ", run).Length + 1, good[j]) : null);
            }
        }
        return output;
    }

    /// What the word at `at` (UTF-16) of a whole cue stands for: the meta-name and meaning of the token whose group holds it, else
    /// the word itself.
    internal static string FitName(string verb, string whole, int at, string word)
    {
        var g = CueGrammar.Shared;
        if (!g.Grouped.TryGetValue(verb, out var grouped)) return word;
        var m = grouped.Pattern.Match(whole);
        if (!m.Success) return word;
        for (var i = 0; i < grouped.Names.Count; i++)
        {
            var r = m.Groups[$"g{i + 1}"];
            if (!r.Success || r.Index > at || at >= r.Index + r.Length || !g.MetaNames.TryGetValue(grouped.Names[i], out var meta)) continue;
            return g.Means.TryGetValue(meta, out var means) ? $"{meta} ({means})" : meta;
        }
        return word;
    }

    /// Each text between double quotes in a cue, without its quotes, as written.
    internal static List<string> QuotedTexts(string cue)
    {
        var output = new List<string>();
        var current = new StringBuilder();
        var quoted = false;
        foreach (var c in cue)
        {
            if (c == '"')
            {
                if (quoted) output.Add(current.ToString());
                current.Clear();
                quoted = !quoted;
            }
            else if (quoted)
            {
                current.Append(c);
            }
        }
        return output;
    }

    /// A text's words as the echo check compares them (`formats/cues.json` tag.checks echo): lowercased, cut at every character
    /// that is not a letter or a digit.
    internal static List<string> PlainWords(string text)
    {
        var words = new List<string>();
        var current = new StringBuilder();
        foreach (var c in Characters.Of(text.ToLowerInvariant()))
        {
            if (Characters.IsLetter(c) || Characters.IsNumber(c))
            {
                current.Append(c);
            }
            else
            {
                if (current.Length > 0) words.Add(current.ToString());
                current.Clear();
            }
        }
        if (current.Length > 0) words.Add(current.ToString());
        return words;
    }

    // MARK: - Rights

    /// The verbs of the grammar a room allows on a question that has `has`: `formats/cues.json` rights.verbs, a function of the
    /// two and of nothing else.
    public static HashSet<string> Rights(BoardRoom room, BoardHas has)
    {
        var held = new Dictionary<string, bool> { ["tests"] = has.Tests, ["estimates"] = has.Estimates, ["figures"] = has.Figures, ["stages"] = has.Stages };
        var output = new HashSet<string>();
        foreach (var (verb, rooms) in CueGrammar.Shared.Rights)
        {
            if (!rooms.TryGetValue(RawEnum.Of(room), out var needs)) continue;
            if (needs.Count == 0 || needs.Any(need => held.GetValueOrDefault(need) == true)) output.Add(verb);
        }
        return output;
    }

    // MARK: - Reading a cue's text

    /// A tag's group cut into cues: a ; outside double quotes ends one, and each is trimmed of spaces (`formats/cues.json`
    /// tag.split). A scan over code points, not a pattern, so every client cuts alike.
    internal static List<string> Split(string group)
    {
        var cues = new List<string>();
        var current = new StringBuilder();
        var quoted = false;
        foreach (var c in group)
        {
            if (c == '"') quoted = !quoted;
            if (c == ';' && !quoted)
            {
                cues.Add(current.ToString().Trim(' '));
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }
        cues.Add(current.ToString().Trim(' '));
        return cues;
    }

    /// A cue's words, split at spaces outside double quotes; empty pieces left out.
    internal static List<string> Spaced(string text)
    {
        var output = new List<string>();
        var current = new StringBuilder();
        var quoted = false;
        foreach (var c in text)
        {
            if (c == '"') quoted = !quoted;
            if (c == ' ' && !quoted)
            {
                if (current.Length > 0) output.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }
        if (current.Length > 0) output.Add(current.ToString());
        return output;
    }

    /// Words or a quoted value with the quotes removed and every \x and two hex digits filled (`formats/cues.json` reading.escapes).
    internal static string Filled(string words)
    {
        var scalars = CueScalars.Of(words);
        var inner = scalars.Length >= 2 && scalars[0] == '"' && scalars[^1] == '"' ? CueScalars.String(scalars, 1, scalars.Length - 1) : words;
        var rest = CueScalars.Of(inner);
        var output = new StringBuilder();
        var i = 0;
        while (i < rest.Length)
        {
            if (rest[i] == '\\' && rest.Length - i >= 4 && rest[i + 1] == 'x' && IsHex(rest[i + 2]) && IsHex(rest[i + 3]))
            {
                output.Append(CueScalars.String(Convert.ToInt32(CueScalars.String(rest, i + 2, i + 4), 16)));
                i += 4;
            }
            else
            {
                output.Append(CueScalars.String(rest[i]));
                i += 1;
            }
        }
        return output.ToString();
    }

    private static bool IsHex(int c) => c is >= '0' and <= '9' or >= 'a' and <= 'f' or >= 'A' and <= 'F';

    /// The numbers typed in a text, by `formats/figure.json` numbers.token, outside every placeholder.
    public static List<string> TypedNumbers(string text)
    {
        var g = CueGrammar.Shared;
        var plain = g.Braces.Replace(text, " ");
        return g.Number.Matches(plain).Select(m => m.Value).ToList();
    }

    // MARK: - Values (`formats/cues.json` reading.forms)

    /// What given texts give: every value, and every number in digits as written with its commas out.
    public sealed record Given(List<double> Values, HashSet<string> Literals);

    /// One number in digits of a text: as written, the values it may have, the seconds of a unit of time right after it, and
    /// its own value.
    internal sealed record NumberInText(string Literal, List<double> Values, List<double>? Time, double? Base);

    /// A word of a table of reading.forms (scale or time): as written, in any case for an entry of small letters, and a word
    /// ending in s that is not listed without its s.
    internal static List<double>? Listed(Dictionary<string, List<double>> table, string word)
    {
        var tries = new List<string> { word };
        if (CueScalars.Count(word) > 1 && word.EndsWith('s')) tries.Add(word[..^1]);
        foreach (var w in tries)
        {
            if (table.TryGetValue(w, out var hit)) return hit;
            var low = w.ToLowerInvariant();
            if (table.TryGetValue(low, out var lowHit) && low.All(c => c is >= 'a' and <= 'z')) return lowHit;
        }
        return null;
    }

    /// The word right after a number ending at `end`: at once or after one space, the longest run of the letters a to z.
    internal static string? WordAfter(int[] text, int end)
    {
        var i = end;
        if (i < text.Length && text[i] == ' ') i += 1;
        var output = new StringBuilder();
        while (i < text.Length && (text[i] is >= 'a' and <= 'z' || text[i] is >= 'A' and <= 'Z'))
        {
            output.Append((char)text[i]);
            i += 1;
        }
        return output.Length == 0 ? null : output.ToString();
    }

    /// A number in digits as reading.forms digits reads it: each digit by its value, commas out; nil when that is no number.
    internal static double? DigitsValue(string literal)
    {
        var plain = new StringBuilder();
        foreach (var scalar in CueScalars.Of(literal))
        {
            if (CueScalars.IsDecimal(scalar)) plain.Append(CueScalars.DigitValue(scalar).ToString(CultureInfo.InvariantCulture));
            else if (scalar != ',') plain.Append(CueScalars.String(scalar));
        }
        var text = plain.ToString();
        if (!Digits.IsMatch(text)) return null;
        return double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
    }

    /// The numbers in digits of a text, outside every placeholder (reading.forms digits and after).
    internal static List<NumberInText> NumberValues(string text)
    {
        var g = CueGrammar.Shared;
        var plain = g.Braces.Replace(text, " ");
        var scalars = CueScalars.Of(plain);
        var offsets = CueScalars.Offsets(plain);
        var output = new List<NumberInText>();
        foreach (Match m in g.Number.Matches(plain))
        {
            var literal = m.Value;
            var end = offsets[m.Index + m.Length];
            var @base = DigitsValue(literal);
            var word = WordAfter(scalars, end);
            var factors = word is null ? null : Listed(g.Scale, word);
            List<double> values = @base is { } b ? (factors is null ? new List<double> { b } : factors.Select(f => b * f).ToList()) : new List<double>();
            var time = @base is null || word is null ? null : Listed(g.Time, word);
            output.Add(new NumberInText(literal, values, time, @base));
        }
        return output;
    }

    /// The numbers spelt in English in a text (reading.forms spelt).
    internal static List<double> SpeltValues(string text)
    {
        var g = CueGrammar.Shared;
        var lower = CueScalars.Of(text.ToLowerInvariant());
        var runs = new List<(string Word, int Start, int End)>();
        var i = 0;
        while (i < lower.Length)
        {
            if (!(lower[i] is >= 'a' and <= 'z')) { i += 1; continue; }
            var start = i;
            var word = new StringBuilder();
            while (i < lower.Length && lower[i] is >= 'a' and <= 'z') { word.Append((char)lower[i]); i += 1; }
            runs.Add((word.ToString(), start, i));
        }
        bool Joined(int a, int b)
        {
            var from = runs[a].End;
            var to = runs[b].Start;
            return to - from == 1 && (lower[from] == ' ' || lower[from] == '-');
        }
        bool NumberWord(string w) => g.Words.ContainsKey(w) || w == "hundred" || g.Large.ContainsKey(w);
        var output = new List<double>();
        var k = 0;
        while (k < runs.Count)
        {
            var w = runs[k].Word;
            var starts = g.Words.ContainsKey(w) || w == "hundred" || g.Large.ContainsKey(w)
                || (w == "a" && k + 1 < runs.Count && Joined(k, k + 1) && (runs[k + 1].Word == "hundred" || g.Large.ContainsKey(runs[k + 1].Word)));
            if (!starts) { k += 1; continue; }
            double total = 0, part = 0;
            var j = k;
            // point and its figures, or and a half, right after a word of words: (the run after it, the part with it).
            (int After, double With)? Fraction(int at)
            {
                if (at <= k || !g.Words.ContainsKey(runs[at - 1].Word)) return null;
                if (runs[at].Word == "point")
                {
                    var figures = new StringBuilder();
                    var n = at + 1;
                    while (n < runs.Count && Joined(n - 1, n) && g.Words.TryGetValue(runs[n].Word, out var figure) && figure < 10)
                    {
                        figures.Append(((int)figure).ToString(CultureInfo.InvariantCulture));
                        n += 1;
                    }
                    return figures.Length == 0 ? null : (n, part + double.Parse("0." + figures, CultureInfo.InvariantCulture));
                }
                if (runs[at].Word == "and" && at + 2 < runs.Count && Joined(at, at + 1) && Joined(at + 1, at + 2)
                    && runs[at + 1].Word == "a" && runs[at + 2].Word == "half")
                {
                    return (at + 3, part + 0.5);
                }
                return null;
            }
            while (j < runs.Count)
            {
                var wj = runs[j].Word;
                if (j > k && !Joined(j - 1, j)) break;
                if (g.Words.TryGetValue(wj, out var v))
                {
                    var r = part % 100;
                    if (!(r == 0 || (r % 10 == 0 && r >= 20 && v < 10))) break;
                    part += v;
                }
                else if (wj == "hundred")
                {
                    part = part == 0 ? g.Hundred : part * g.Hundred;
                }
                else if (g.Large.TryGetValue(wj, out var large))
                {
                    total += part == 0 ? large : part * large;
                    part = 0;
                }
                else if (wj == "a" && j == k)
                {
                }
                else if (wj == "and" && j + 1 < runs.Count && Joined(j, j + 1) && NumberWord(runs[j + 1].Word))
                {
                }
                else if (Fraction(j) is { } fraction)
                {
                    // After a fraction only a large word goes on.
                    j = fraction.After;
                    part = fraction.With;
                    if (j < runs.Count && Joined(j - 1, j) && g.Large.TryGetValue(runs[j].Word, out var after))
                    {
                        total += part * after;
                        part = 0;
                        j += 1;
                    }
                    break;
                }
                else
                {
                    break;
                }
                j += 1;
            }
            output.Add(total + part);
            k = Math.Max(j, k + 1);
        }
        return output;
    }

    /// What the given texts give (reading.forms given).
    public static Given GivenValues(List<string> texts)
    {
        var g = CueGrammar.Shared;
        var values = new List<double>();
        var literals = new HashSet<string>();
        foreach (var text in texts)
        {
            foreach (var n in NumberValues(text))
            {
                literals.Add(n.Literal.Replace(",", ""));
                if (n.Base is { } b) values.Add(b);
                values.AddRange(n.Values);
            }
            values.AddRange(SpeltValues(g.Braces.Replace(text, " ")));
        }
        return new Given(values, literals);
    }

    internal static bool Same(double a, double b) => Math.Abs(a - b) <= 1e-9 * Math.Max(Math.Abs(a), Math.Abs(b));

    /// The numbers in digits of a cue's words that are not given (reading.forms match and constant), as written.
    public static List<string> UngivenNumbers(string words, Given given)
    {
        var sizes = CueGrammar.Shared.Time.Values.SelectMany(list => list).ToList();
        return NumberValues(words).Select(n =>
        {
            if (given.Literals.Contains(n.Literal.Replace(",", ""))) return null;
            if (n.Values.Any(v => given.Values.Any(other => Same(v, other)))) return null;
            if (n.Time is { } time && n.Values.Any(v => time.Any(t => sizes.Any(size => size > t && Same(v * t, size))))) return null;
            return n.Literal;
        }).OfType<string>().ToList();
    }

    // MARK: - Args

    private static JSONValue S(string text) => new JSONValue.String(text);

    /// A kept cue's args, by verb (`formats/board.schema.json` cue). The cue has matched its verb's pattern whole, so its words
    /// are read by place and by the grammar's own words (as, to, named, =, / and ,), which no id, address or bare value can be.
    /// Addresses stay raw strings; only the page reads them.
    internal static Dictionary<string, JSONValue> Args(string verb, string cue)
    {
        var words = Spaced(cue).Skip(1).ToList();
        string? At(int i) => i < words.Count ? words[i] : null;
        // The words from `i` on: `as x` and `named x` pairs read off the end, the rest left in order.
        (List<string> Items, string? View, string? Named) Tail(int i)
        {
            var rest = words.Skip(i).ToList();
            string? view = null, named = null;
            if (rest.Count >= 2 && rest[^2] == "named") { named = rest[^1]; rest.RemoveRange(rest.Count - 2, 2); }
            if (rest.Count >= 2 && rest[^2] == "as") { view = rest[^1]; rest.RemoveRange(rest.Count - 2, 2); }
            return (rest, view, named);
        }
        var output = new Dictionary<string, JSONValue>();
        switch (verb)
        {
            case "show":
                {
                    var (figure, after) = Colon(At(0) ?? "");
                    output["figure"] = S(figure);
                    if (after is not null) output["upto"] = S(after);
                    break;
                }
            case "add":
                if (At(0) is { } first)
                {
                    var (figure, after) = Colon(first);
                    output["figure"] = S(figure);
                    if (after is not null)
                    {
                        var isPart = after.StartsWith('#') || after.All(c => c is >= '0' and <= '9');
                        output[isPart ? "part" : "group"] = S(after);
                    }
                }
                break;
            case "point":
                output["where"] = new JSONValue.Array(words.Select(S).ToList());
                break;
            case "see":
                {
                    var data = At(0) ?? "";
                    var rest = Tail(1);
                    var dot = data.IndexOf('.');
                    if (data == "out")
                    {
                        output["scope"] = S("out");
                    }
                    else if (dot >= 0 && new[] { "in", "run", "given" }.Contains(data[..dot]))
                    {
                        output["scope"] = S(data[..dot]);
                        output["name"] = S(data[(dot + 1)..]);
                    }
                    else
                    {
                        output["scope"] = JSONValue.NullValue;
                        output["name"] = S(data);
                    }
                    if (rest.View is { } view) output["view"] = S(view);
                    if (rest.Named is { } named) output["named"] = S(named);
                    break;
                }
            case "put":
                output = PutArgs(words);
                break;
            case "pointer":
            case "callout":
                {
                    output["where"] = S(At(0) ?? "");
                    output["words"] = S(Filled(At(1) ?? ""));
                    if (Tail(2).Named is { } named) output["named"] = S(named);
                    break;
                }
            case "highlight":
            case "cross":
                {
                    var rest = Tail(0);
                    output["where"] = new JSONValue.Array(rest.Items.Select(S).ToList());
                    if (rest.View is { } tone) output["tone"] = S(tone);
                    if (rest.Named is { } named) output["named"] = S(named);
                    break;
                }
            case "bracket":
            case "arrow":
                {
                    output["from"] = S(At(0) ?? "");
                    output["to"] = S(At(2) ?? "");
                    var rest = Tail(3);
                    if (rest.Items.FirstOrDefault() is { } text && IsQuoted(text)) output["words"] = S(Filled(text));
                    if (rest.Named is { } named) output["named"] = S(named);
                    break;
                }
            case "unmark":
                if (At(0) is { } mark)
                {
                    var (figure, after) = Colon(mark);
                    output["figure"] = S(figure);
                    if (after is not null) output["mark"] = S(after);
                }
                break;
            case "clear":
                if (At(0) is { } cleared) output["figure"] = S(cleared);
                break;
            case "note":
                {
                    // A note's lines, each a text in double quotes, joined by a line break (`formats/cues.json` verbs.note).
                    var rest = Tail(0);
                    output["words"] = S(string.Join("\n", rest.Items.Select(Filled)));
                    if (rest.Named is { } named) output["named"] = S(named);
                    break;
                }
            case "picture":
                {
                    var rest = Tail(0);
                    var items = new List<Dictionary<string, JSONValue>>();
                    foreach (var word in rest.Items)
                    {
                        if (IsQuoted(word) && items.Count > 0 && !items[^1].ContainsKey("words")) items[^1]["words"] = S(Filled(word));
                        else items.Add(new Dictionary<string, JSONValue> { ["name"] = S(word) });
                    }
                    output["items"] = new JSONValue.Array(items.Select(item => (JSONValue)new JSONValue.Object(item)).ToList());
                    if (rest.Named is { } named) output["named"] = S(named);
                    break;
                }
        }
        return output;
    }

    /// The addresses a cue's text names, as written: a point's or a mark's targets and an arrow's or bracket's far end
    /// (`formats/figure.json` marks.ageing; the reference's `cue_addresses`).
    public static List<string> Addresses(string ofCue)
    {
        var verb = FirstWord(ofCue);
        var args = Args(verb, ofCue);
        var output = new List<string>();
        switch (args.GetValueOrDefault("where"))
        {
            case JSONValue.String one:
                output.Add(one.Value);
                break;
            case JSONValue.Array many:
                output.AddRange(many.Value.Select(v => v.StringValue).OfType<string>());
                break;
        }
        foreach (var key in new[] { "from", "to" })
        {
            if (args.GetValueOrDefault(key) is JSONValue.String end) output.Add(end.Value);
        }
        return output.Where(a => a.Length > 0).ToList();
    }

    /// A word cut at its first colon: what comes before, and what comes after if there is a colon.
    private static (string, string?) Colon(string word)
    {
        var i = word.IndexOf(':');
        return i < 0 ? (word, null) : (word[..i], word[(i + 1)..]);
    }

    /// A word that is a whole quoted text: a double quote at each end.
    private static bool IsQuoted(string word) => CueScalars.Count(word) >= 2 && word[0] == '"' && word[^1] == '"';

    /// put's sets: `name = values, name = values` with `/` between rows, then perhaps `as view`. A word ending in a comma outside
    /// quotes ends a set's values.
    private static Dictionary<string, JSONValue> PutArgs(List<string> written)
    {
        var (words, parts, named) = PutTail(written);
        var sets = new List<JSONValue>();
        string? view = null;
        string? name = null;
        var rows = new List<List<JSONValue>> { new() };
        void Finish()
        {
            if (name is { } setName)
                sets.Add(new JSONValue.Object(new Dictionary<string, JSONValue>
                {
                    ["name"] = S(setName),
                    ["rows"] = new JSONValue.Array(rows.Select(row => (JSONValue)new JSONValue.Array(row)).ToList()),
                }));
            name = null;
            rows = [[]];
        }
        var i = 0;
        while (i < words.Count)
        {
            var word = words[i];
            if (name is null)
            {
                name = word;
                i += 2;   // the name and its =
                continue;
            }
            if (word == "as" && i + 1 < words.Count)
            {
                view = words[i + 1];
                break;
            }
            if (word == "/")
            {
                rows.Add([]);
            }
            else
            {
                var ends = word.EndsWith(',') && !IsQuoted(word);
                var text = ends ? word[..^1] : word;
                rows[^1].Add(Value(text).Json);
                if (ends) Finish();
            }
            i += 1;
        }
        Finish();
        var output = new Dictionary<string, JSONValue> { ["sets"] = new JSONValue.Array(sets) };
        if (view is not null) output["view"] = S(view);
        if (parts) output["parts"] = new JSONValue.Bool(true);
        if (named is not null) output["named"] = S(named);
        return output;
    }

    /// A put's words after the verb with its ending read off (`formats/cues.json` verbs.put): named and an id come last, part by
    /// part before them; a put whose values end in those words is read with the ending.
    internal static (List<string> Words, bool Parts, string? Named) PutTail(List<string> written)
    {
        var words = new List<string>(written);
        string? named = null;
        if (words.Count >= 2 && words[^2] == "named") { named = words[^1]; words.RemoveRange(words.Count - 2, 2); }
        var parts = words.Count > 5 && words[^3] == "part" && words[^2] == "by" && words[^1] == "part";
        if (parts) words.RemoveRange(words.Count - 3, 3);
        return (words, parts, named);
    }

    /// One value of a put: the grammar's value token is a number whole, a quoted text or a bare word (`formats/cues.json`
    /// reading.values), and a bare word may start with a digit or a minus, as 1+4 and -x do.
    internal static CueValue Value(string word)
    {
        if (word.Length == 0) return new CueValue(CueValue.Kind.Word, word);
        if (word[0] == '"') return new CueValue(CueValue.Kind.Text, Filled(word));
        if (Plain.IsMatch(word)) return new CueValue(CueValue.Kind.Number, word);
        return new CueValue(CueValue.Kind.Word, word);
    }
}

/// The grammar as the bundled format files give it: every pattern is built from `formats/cues.json` and `formats/figure.json` the
/// way the reference's expand() builds it, so none is typed here.
internal sealed class CueGrammar
{
    public Regex Wrapper { get; }
    public int Longest { get; }
    public Dictionary<string, int> Most { get; }
    public Dictionary<string, int> Points { get; }
    public Dictionary<string, Regex> Verbs { get; }
    /// Each verb's pattern with the words and request tokens' upper bounds taken off: a cue that matches this and not its verb's
    /// pattern holds quoted words that are too long (tag.checks too-long).
    public Dictionary<string, Regex> Loose { get; }
    /// The upper bounds of the words and request tokens.
    public int WordsMost { get; }
    public int RequestMost { get; }
    /// reading.lines: the verbs whose pattern takes <lines>, and the most lines that token allows.
    public HashSet<string> LinesVerbs { get; }
    public int LinesMost { get; }
    /// A good cue of each verb, the first `formats/cues.json` good writes: the form a bad-format hint shows.
    public Dictionary<string, string> FormOf { get; }
    /// The verbs under tag.typed, with their own words caught as the group WORDS (from the loose patterns).
    public Dictionary<string, Regex> WordsOf { get; }
    /// The verbs that take a view, with the view left out: a cue that does not match it names a view.
    public Dictionary<string, Regex> NoView { get; }
    public Regex Number { get; }
    public Regex Braces { get; }
    /// The longest words of each mark that has a limit: formats/figure.json marks, its text.
    public Dictionary<string, int> MarkText { get; }
    /// verb → room → what the question must have (any one), from rights.verbs.
    public Dictionary<string, Dictionary<string, List<string>>> Rights { get; }
    /// reading.forms: words of scale and of time with their factors, and the words of a spelt number.
    public Dictionary<string, List<double>> Scale { get; }
    public Dictionary<string, List<double>> Time { get; }
    public Dictionary<string, double> Words { get; }
    public Dictionary<string, double> Large { get; }
    public double Hundred { get; }
    /// reading.worked: the joins and brackets of structure, the operators and relations of a statement, and the rooms that read
    /// statements (rights.takes worked).
    public HashSet<int> Joins { get; }
    public HashSet<int> Brackets { get; }
    public Dictionary<string, string> Operators { get; }
    public Dictionary<string, string> Relations { get; }
    public HashSet<string> WorkedRooms { get; }
    /// cues.json rights.takes column: the rooms whose notes with no named go to the notes column.
    public HashSet<string> ColumnRooms { get; }
    /// tag.checks bad-format: each verb's good cues as words (good, read as split and carry read them), its loose pattern with each
    /// token of `formats/sheet.json` session.forms.tokens caught as a group g1, g2, ..., the token of each group, and the
    /// meta-names and their meanings.
    public Dictionary<string, List<List<string>>> GoodWords { get; }
    public Dictionary<string, (Regex Pattern, List<string> Names)> Grouped { get; }
    public Dictionary<string, string> MetaNames { get; }
    public Dictionary<string, string> Means { get; }

    public static readonly CueGrammar Shared = Load();

    private static CueGrammar Load()
    {
        try
        {
            return new CueGrammar(BoardFormats.Data("cues"), BoardFormats.Data("figure"), BoardFormats.Data("sheet"));
        }
        catch (Exception e)
        {
            throw new InvalidOperationException($"the bundled cue grammar can't be read: {e.Message}", e);
        }
    }

    /// How a verb's pattern takes a view; the same pattern with it left out names no view (as the reference reads it).
    internal const string ViewPart = "(?: as <view>)?";
    /// A placeholder, which typed numbers are read outside of.
    internal const string Placeholder = "\\{\\{([^{}]*)\\}\\}";

    private static InvalidDataException Corrupt(string what = "") => new(what.Length == 0 ? "the format file is corrupt" : $"the format file is corrupt: {what}");

    private static Dictionary<string, string>? Strings(JSONValue? value)
    {
        if (value?.ObjectValue is not { } map) return null;
        var output = new Dictionary<string, string>();
        foreach (var (key, item) in map)
        {
            if (item.StringValue is not { } text) return null;
            output[key] = text;
        }
        return output;
    }

    private static Dictionary<string, int>? Ints(JSONValue? value)
    {
        if (value?.ObjectValue is not { } map) return null;
        var output = new Dictionary<string, int>();
        foreach (var (key, item) in map)
        {
            if (item.IntValue is not { } number) return null;
            output[key] = (int)number;
        }
        return output;
    }

    private static List<string>? StringList(JSONValue? value)
    {
        if (value?.ArrayValue is not { } list) return null;
        var output = new List<string>();
        foreach (var item in list)
        {
            if (item.StringValue is not { } text) return null;
            output.Add(text);
        }
        return output;
    }

    private static Dictionary<string, List<double>> ValueLists(JSONValue? value)
    {
        var output = new Dictionary<string, List<double>>();
        if (value?.ObjectValue is not { } map) return output;
        foreach (var (key, item) in map)
        {
            if (item.ArrayValue is not { } list) return [];
            var numbers = new List<double>();
            foreach (var n in list)
            {
                if (n.DoubleValue is not { } number) return [];
                numbers.Add(number);
            }
            output[key] = numbers;
        }
        return output;
    }

    private static Dictionary<string, double> ValueTable(JSONValue? value)
    {
        var output = new Dictionary<string, double>();
        if (value?.ObjectValue is not { } map) return output;
        foreach (var (key, item) in map)
        {
            if (item.DoubleValue is not { } number) return [];
            output[key] = number;
        }
        return output;
    }

    public CueGrammar(byte[] cuesData, byte[] figureData, byte[] sheetData)
    {
        var cues = JSONValue.Parse(cuesData);
        var figure = JSONValue.Parse(figureData);
        var tag = cues["tag"];
        var verbSpecs = cues["verbs"]?.ObjectValue;
        var cueTokens = cues["tokens"]?.ObjectValue;
        var address = figure["address"];
        var addressTokens = address?["tokens"]?.ObjectValue;
        var sketch = figure["sketch"];
        var numbers = figure["numbers"];
        if (tag is null || verbSpecs is null || cueTokens is null || addressTokens is null || sketch is null || numbers is null
            || numbers["token"]?.StringValue is not { } numberToken
            || tag["wrapper"]?.StringValue is not { } wrapper || tag["longest"]?.IntValue is not { } longest
            || Ints(tag["most"]) is not { } most || Ints(tag["points"]) is not { } points
            || StringList(tag["typed"]) is not { } typed || cues["rights"]?["verbs"]?.ObjectValue is not { } rights)
            throw Corrupt();
        var tokens = new Dictionary<string, string>();
        foreach (var (key, value) in addressTokens) if (value.StringValue is { } text) tokens[key] = text;
        foreach (var (key, value) in cueTokens) if (value.StringValue is { } text) tokens[key] = text;
        if (sketch["num"]?.StringValue is { } num) tokens["num"] = num;
        // The words and request tokens with their upper bounds taken off: {least,most} becomes {least,}.
        var looseTokens = new Dictionary<string, string>(tokens);
        var upperBounds = new Dictionary<string, int>();
        var bounds = new Regex("\\{([0-9]+),([0-9]+)\\}");
        foreach (var name in new[] { "words", "request" })
        {
            if (!tokens.TryGetValue(name, out var token) || bounds.Match(token) is not { Success: true } m) throw Corrupt();
            var least = m.Groups[1].Value;
            var upper = m.Groups[2].Value;
            upperBounds[name] = int.Parse(upper, CultureInfo.InvariantCulture);
            looseTokens[name] = token.Replace("{" + least + "," + upper + "}", "{" + least + ",}", StringComparison.Ordinal);
        }
        WordsMost = upperBounds.GetValueOrDefault("words");
        RequestMost = upperBounds.GetValueOrDefault("request");
        LinesVerbs = verbSpecs.Where(pair => (pair.Value["pattern"]?.StringValue ?? "").Contains("<lines>", StringComparison.Ordinal)).Select(pair => pair.Key).ToHashSet();
        if (!tokens.TryGetValue("lines", out var linesToken) || new Regex("\\{0,([0-9]+)\\}").Match(linesToken) is not { Success: true } repeat) throw Corrupt();
        LinesMost = int.Parse(repeat.Groups[1].Value, CultureInfo.InvariantCulture) + 1;
        Regex Whole(string pattern, Dictionary<string, string>? with = null) =>
            Rx.Make("\\A(?:" + Expand(pattern, with ?? tokens) + ")\\z");
        Wrapper = Whole(wrapper);
        Longest = (int)longest;
        Most = most;
        Points = points;
        var verbs = new Dictionary<string, Regex>();
        var loose = new Dictionary<string, Regex>();
        var wordsOf = new Dictionary<string, Regex>();
        var noView = new Dictionary<string, Regex>();
        foreach (var (verb, spec) in verbSpecs)
        {
            if (spec["pattern"]?.StringValue is not { } pattern) continue;
            verbs[verb] = Whole(pattern);
            loose[verb] = Whole(pattern, looseTokens);
            // A typed verb's words are its first <lines> or <words> (`formats/cues.json` tag.words).
            if (typed.Contains(verb))
            {
                var inLines = pattern.IndexOf("<lines>", StringComparison.Ordinal);
                var inWords = pattern.IndexOf("<words>", StringComparison.Ordinal);
                var at = inLines >= 0 && (inWords < 0 || inLines < inWords) ? inLines : inWords;
                if (at >= 0)
                {
                    var token = pattern.Substring(at, "<lines>".Length);
                    wordsOf[verb] = Whole(pattern[..at] + "(?<WORDS>" + token + ")" + pattern[(at + token.Length)..], looseTokens);
                }
            }
            if (pattern.Contains(ViewPart, StringComparison.Ordinal))
                noView[verb] = Whole(pattern.Replace(ViewPart, "", StringComparison.Ordinal), looseTokens);
        }
        Verbs = verbs;
        Loose = loose;
        var formOf = new Dictionary<string, string>();
        var good = StringList(cues["good"]) ?? [];
        foreach (var example in good)
        {
            if (Wrapper.WholeMatch(example)?.Group(1) is not { } group) continue;
            foreach (var cue in CueReader.Split(group))
            {
                var verb = cue.Split(' ')[0];
                if (!formOf.ContainsKey(verb)) formOf[verb] = cue;
            }
        }
        FormOf = formOf;
        WordsOf = wordsOf;
        NoView = noView;
        var markText = new Dictionary<string, int>();
        foreach (var (verb, spec) in figure["marks"]?.ObjectValue ?? [])
        {
            if (spec["text"]?.IntValue is { } text) markText[verb] = (int)text;
        }
        MarkText = markText;
        Number = Rx.Make(numberToken);
        Braces = Rx.Make(Placeholder);
        var table = new Dictionary<string, Dictionary<string, List<string>>>();
        foreach (var (verb, rooms) in rights)
        {
            if (rooms.ObjectValue is not { } roomMap) continue;
            var byRoom = new Dictionary<string, List<string>>();
            var ok = true;
            foreach (var (room, needs) in roomMap)
            {
                if (StringList(needs) is not { } list) { ok = false; break; }
                byRoom[room] = list;
            }
            if (ok) table[verb] = byRoom;
        }
        Rights = table;
        var reading = cues["reading"];
        var values = reading?["forms"];
        if (values?["hundred"]?.DoubleValue is not { } hundred) throw Corrupt();
        Scale = ValueLists(values["scale"]);
        Time = ValueLists(values["time"]);
        Words = ValueTable(values["words"]);
        Large = ValueTable(values["large"]);
        Hundred = hundred;
        var worked = reading?["worked"];
        var sheet = JSONValue.Parse(sheetData);
        var session = sheet["session"];
        if (StringList(worked?["joins"]) is not { } joins || StringList(worked?["brackets"]) is not { } brackets
            || Strings(worked?["operators"]) is not { } operators || Strings(worked?["relations"]) is not { } relations
            || StringList(cues["rights"]?["takes"]?["worked"]) is not { } workedRooms
            || Strings(session?["forms"]?["tokens"]) is not { } metaNames || Strings(session?["means"]) is not { } means)
            throw Corrupt();
        Joins = joins.SelectMany(CueScalars.Of).ToHashSet();
        Brackets = brackets.SelectMany(CueScalars.Of).ToHashSet();
        Operators = operators;
        Relations = relations;
        WorkedRooms = workedRooms.ToHashSet();
        ColumnRooms = (StringList(cues["rights"]?["takes"]?["column"]) ?? []).ToHashSet();
        MetaNames = metaNames;
        Means = means;
        var goodWords = new Dictionary<string, List<List<string>>>();
        foreach (var example in good)
        {
            if (Wrapper.WholeMatch(example)?.Group(1) is not { } group) continue;
            foreach (var cue in CueReader.Carried(CueReader.Split(group)))
            {
                var words = CueReader.Spaced(cue);
                if (words.Count == 0) continue;
                if (!goodWords.TryGetValue(words[0], out var list)) goodWords[words[0]] = list = [];
                list.Add(words);
            }
        }
        GoodWords = goodWords;
        var tokenName = new Regex("<([a-z]+)>");
        var grouped = new Dictionary<string, (Regex Pattern, List<string> Names)>();
        foreach (var (verb, spec) in verbSpecs)
        {
            if (spec["pattern"]?.StringValue is not { } pattern) continue;
            var names = new List<string>();
            var marked = new StringBuilder();
            var last = 0;
            foreach (Match m in tokenName.Matches(pattern))
            {
                var name = m.Groups[1].Value;
                marked.Append(pattern, last, m.Index - last);
                if (metaNames.ContainsKey(name))
                {
                    names.Add(name);
                    marked.Append($"(?<g{names.Count}><{name}>)");
                }
                else
                {
                    marked.Append(m.Value);
                }
                last = m.Index + m.Length;
            }
            marked.Append(pattern, last, pattern.Length - last);
            grouped[verb] = (Whole(marked.ToString(), looseTokens), names);
        }
        Grouped = grouped;
    }

    /// A pattern with every <token> filled in, however deep they nest (the reference's expand()).
    internal static string Expand(string pattern, Dictionary<string, string> tokens)
    {
        var name = new Regex("<([a-z]+)>");
        var output = pattern;
        for (var pass = 0; pass < 8; pass++)
        {
            if (!name.IsMatch(output)) return output;
            output = name.Replace(output, m =>
                tokens.TryGetValue(m.Groups[1].Value, out var value) ? value : throw Corrupt($"no token {m.Groups[1].Value}"));
        }
        throw Corrupt($"tokens nest too deep in {pattern}");
    }
}

/// `NSRegularExpression`'s and `NSTextCheckingResult`'s small helpers.
internal static class CueReaderExtensions
{
    extension(Regex regex)
    {
        /// The match of the whole text, for a pattern anchored at both ends.
        internal Match? WholeMatch(string text)
        {
            var m = regex.Match(text);
            return m.Success ? m : null;
        }
    }

    extension(Match match)
    {
        internal string? Group(int i) => match.Groups[i] is { Success: true } g ? g.Value : null;

        internal string? Group(string name) => match.Groups[name] is { Success: true } g ? g.Value : null;
    }
}
