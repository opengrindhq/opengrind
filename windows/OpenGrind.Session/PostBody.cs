using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session;

/// A round's words: the stage and category the share form picks, the taxonomy's round kind the API takes, and the older word that older
/// posts carry and the older screens show (`older_words` in catalog/round-words.yaml; `RoundWordsTests` keeps the two equal).
public static class RoundWords
{
    /// The taxonomy's stages, in order.
    public static readonly (string Id, string Name)[] Stages =
    [
        ("oa", "Online assessment"), ("phone", "Phone screen"), ("take-home", "Take-home project"), ("loop", "The loop"), ("team-match", "Team match"),
    ];

    /// The seven categories as the catalog names them (`categories` in catalog/taxonomy.yaml; `RoundWordsTests` keeps the two equal).
    public static readonly (string Id, string Name)[] Categories =
    [
        ("dsa", "DSA"), ("build", "Build"), ("system-design", "System Design"), ("sql", "SQL"), ("behavioural", "Behavioural"),
        ("fundamentals", "Fundamentals"), ("debug-review", "Codebase"),
    ];

    public static string? NameOfCategory(string? id) => Categories.Where(c => c.Id == id).Select(c => c.Name).FirstOrDefault();

    /// What a round is, as its card says it: "The loop · SQL", "Online assessment · DSA", or only the stage when it was about none of the seven.
    public static string Title(Experience.Round round) =>
        string.Join(" · ", new[] { TitleOfStage(round.RoundStage), NameOfCategory(round.RoundCategory) }.OfType<string>());

    /// What a post of one round was: the stage, or in the loop the category. "Interview" when it says neither.
    public static string Shape(Experience.Round round) =>
        round.RoundStage == "loop" ? NameOfCategory(round.RoundCategory) ?? "Interview" : TitleOfStage(round.RoundStage);

    /// A stored stage, or one of the older round words, as the screens say it; a word nobody defined, capitalised.
    public static string TitleOfStage(string raw)
    {
        if (Stages.Any(s => s.Id == raw)) return Stages.First(s => s.Id == raw).Name;
        return RoundKindWords.Parse(raw) is { } kind ? kind.Title() : Capitalised(raw);
    }

    /// A stored level as the screens say it: the taxonomy's name for a band (`names`), or what someone typed.
    public static string TitleOfLevel(string raw, Dictionary<string, string> names) => names.TryGetValue(raw, out var name) ? name : Capitalised(raw);

    private static string Capitalised(string word) => word.Length == 0 ? word : char.ToUpperInvariant(word[0]) + word[1..];

    /// The round kind of a round of a category: what the API takes. A round about none of the seven is `other`.
    public static string KindForCategory(string? category) => category switch
    {
        "dsa" => "dsa",
        "build" => "lld",
        "system-design" => "system-design",
        "sql" => "sql",
        "behavioural" => "behavioural",
        "fundamentals" => "fundamentals",
        _ => "other",
    };

    /// The category a round kind belongs to; null for your own work and anything else.
    public static string? CategoryForKind(string kind) => kind switch
    {
        "dsa" => "dsa",
        "lld" or "machine-coding" or "implementation" => "build",
        "system-design" => "system-design",
        "sql" => "sql",
        "ml" or "fundamentals" => "fundamentals",
        "behavioural" => "behavioural",
        _ => null,
    };

    /// `older_words`: the older word that older posts carry and the older screens show, for a stage and a round kind.
    public static string ImportWord(string stage, string kind)
    {
        if (stage == "oa") return "online-assessment";
        if (stage == "phone") return "phone";
        return kind switch { "dsa" => "coding", "system-design" => "system-design", "behavioural" => "behavioral", _ => "other" };
    }

    /// The stage and round kind one of the older form's six words stands for.
    public static (string Stage, string Kind) Legacy(string word) => word switch
    {
        "online-assessment" => ("oa", "dsa"),
        "phone" => ("phone", "dsa"),
        "coding" => ("loop", "dsa"),
        "system-design" => ("loop", "system-design"),
        "behavioral" => ("loop", "behavioural"),
        _ => ("loop", "other"),
    };
}

/// A post as user.db and the outbox keep it: the API's Post (`formats/api.yaml`). The app's own `Experience` is rebuilt from
/// it for screens that still show one.
internal static class PostBody
{
    /// The stage and round kind the older share form's six kinds stand for.
    internal static (string Stage, string Kind) StageAndKind(string legacy) => RoundWords.Legacy(legacy);

    /// A stage slug for whatever a tap holds: a stage already, or one of the older share form's round kinds.
    internal static string Stage(string value) =>
        new[] { "oa", "phone", "take-home", "loop", "team-match" }.Contains(value) ? value : StageAndKind(value).Stage;

    internal static string LegacyKind(string stage, string kind) => RoundWords.ImportWord(stage, kind);

    /// What `folding(options: [.diacriticInsensitive, .caseInsensitive])` does to the letters a company's name is likely to hold. The build is
    /// invariant-globalization, where `Normalize` does nothing, so the Latin letters with a mark are listed here, and a mark that is already a
    /// separate character is dropped.
    private static readonly (string From, char To)[] Folds =
    [
        ("ÀÁÂÃÄÅĀĂĄ", 'A'), ("àáâãäåāăą", 'a'), ("ÇĆĈĊČ", 'C'), ("çćĉċč", 'c'), ("ĎĐ", 'D'), ("ďđ", 'd'), ("ÈÉÊËĒĔĖĘĚ", 'E'), ("èéêëēĕėęě", 'e'),
        ("ĜĞĠĢ", 'G'), ("ĝğġģ", 'g'), ("ĤĦ", 'H'), ("ĥħ", 'h'), ("ÌÍÎÏĨĪĬĮİ", 'I'), ("ìíîïĩīĭįı", 'i'), ("Ĵ", 'J'), ("ĵ", 'j'), ("Ķ", 'K'), ("ķ", 'k'),
        ("ĹĻĽĿŁ", 'L'), ("ĺļľŀł", 'l'), ("ÑŃŅŇ", 'N'), ("ñńņň", 'n'), ("ÒÓÔÕÖØŌŎŐ", 'O'), ("òóôõöøōŏő", 'o'), ("ŔŖŘ", 'R'), ("ŕŗř", 'r'),
        ("ŚŜŞŠ", 'S'), ("śŝşš", 's'), ("ŢŤŦ", 'T'), ("ţťŧ", 't'), ("ÙÚÛÜŨŪŬŮŰŲ", 'U'), ("ùúûüũūŭůűų", 'u'), ("Ŵ", 'W'), ("ŵ", 'w'),
        ("ÝŶŸ", 'Y'), ("ýÿŷ", 'y'), ("ŹŻŽ", 'Z'), ("źżž", 'z'),
    ];

    internal static string Slug(string text)
    {
        var folded = new StringBuilder();
        foreach (var c in text)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            if (c == 'ß') { folded.Append("ss"); continue; }
            folded.Append(Folds.FirstOrDefault(fold => fold.From.Contains(c)) is { From: not null } fold ? fold.To : c);
        }
        var @out = new StringBuilder();
        foreach (var ch in folded.ToString().ToLowerInvariant())
        {
            if (char.IsAsciiLetterOrDigit(ch)) @out.Append(ch);
            else if (@out.Length == 0 || @out[^1] != '-') @out.Append('-');
        }
        return @out.ToString().Trim('-');
    }

    /// The same two ids for the same input, so a post saved again is the same post: a UUID built from a hash.
    internal static string StableUUID(string text)
    {
        var b = SHA256.HashData(Encoding.UTF8.GetBytes(text))[..16];
        b[6] = (byte)((b[6] & 0x0F) | 0x40);
        b[8] = (byte)((b[8] & 0x3F) | 0x80);
        var hex = Convert.ToHexStringLower(b);
        return $"{hex[..8]}-{hex[8..12]}-{hex[12..16]}-{hex[16..20]}-{hex[20..]}";
    }

    /// `local` adds what only this PC keeps (when the post was made), so the body that is sent stays exactly the API's `Post`. The text is compact and
    /// key-sorted (`JSONValue.CompactText`): it doesn't write a slash as `\/` the way Foundation does, which no reader of it minds.
    internal static string? Body(Experience experience, string clientID, bool local = false)
    {
        var rounds = new List<JSONValue>();
        foreach (var round in experience.Rounds.OrderBy(r => r.Position))
        {
            // A round the form picked carries its stage and category; an older one only its word.
            var (stage, kind) = round.Stage is { } picked ? (picked, RoundWords.KindForCategory(round.Category)) : StageAndKind(round.Kind);
            var @out = new Dictionary<string, JSONValue> { ["stage"] = stage, ["kind"] = kind };
            if (round.Minutes is { } minutes) @out["minutes"] = minutes;
            if (round.Notes is { Length: > 0 } notes) @out["notes"] = notes;
            var questions = new List<JSONValue>();
            foreach (var reference in round.Questions)
            {
                var q = new Dictionary<string, JSONValue>();
                if (reference.Id is { } id)
                {
                    q["question_id"] = id;
                }
                else if (reference.Title is { } title)
                {
                    var request = new Dictionary<string, JSONValue> { ["client_key"] = StableUUID($"{clientID}|{title}"), ["title"] = title };
                    if (reference.Description is { Length: > 0 } description) request["description"] = description;
                    q["request"] = request;
                }
                else
                {
                    continue;
                }
                if (reference.Variant is { } variant) q["variant"] = variant;
                questions.Add(q);
            }
            if (questions.Count > 0) @out["questions"] = questions;
            rounds.Add(@out);
        }
        var post = new Dictionary<string, JSONValue>
        {
            ["client_id"] = clientID,
            ["company_id"] = Slug(experience.Company),
            ["interviewed_on"] = InterviewedOn(experience),
            ["rounds"] = rounds,
        };
        // Picked from the ladder: the family and band themselves. Typed: the words, which the review maps later.
        if (experience.Family is { } family && experience.Band is { } band)
        {
            post["family"] = family;
            post["band"] = band;
        }
        else
        {
            if (experience.Role is { Length: > 0 } role) post["role_text"] = role;
            if (experience.Level is { Length: > 0 } level) post["level_text"] = level;
        }
        if (experience.Location is { Length: > 0 } location) post["location"] = location;
        if (experience.Outcome is { } outcome) post["outcome"] = outcome;
        if (experience.Notes is { Length: > 0 } postNotes) post["notes"] = postNotes;
        if (experience.Name is { Length: > 0 } name) post["shown_name"] = name;
        if (local)
        {
            post["posted_at"] = UserTime.String(experience.PostedAt);
            post["company_name"] = experience.Company;  // the name as typed; `company_id` is its slug
        }
        return new JSONValue.Object(post).CompactText;
    }

    internal static string InterviewedOn(Experience experience)
    {
        var text = EvidenceDate.Month(experience.Date);
        return experience.Precision != "day" ? text : text + $"-{experience.Date.UtcDateTime.Day:00}";
    }

    /// The post as the screens show it. A queued post has no server id yet: it gets a negative number from its client id.
    internal static Experience? ExperienceFromBody(string body, int? serverID, string clientID)
    {
        JSONValue json;
        try { json = JSONValue.Parse(body); } catch (JsonException) { return null; }
        if (json is not JSONValue.Object) return null;
        var on = json["interviewed_on"]?.StringValue ?? "";
        var precision = on.Length > 7 ? "day" : "month";
        if (EvidenceDate.Parse(on) is not { } date) return null;
        var rounds = new List<Experience.Round>();
        foreach (var (round, index) in (json["rounds"]?.ArrayValue ?? []).Select((round, index) => (round, index)))
        {
            var questions = new List<Experience.QuestionRef>();
            foreach (var q in round["questions"]?.ArrayValue ?? [])
            {
                var request = q["request"];
                questions.Add(new Experience.QuestionRef(q["question_id"]?.StringValue, request?["title"]?.StringValue, request?["description"]?.StringValue, q["variant"]?.StringValue));
            }
            var stage = round["stage"]?.StringValue ?? "";
            var kind = round["kind"]?.StringValue ?? "";
            rounds.Add(new Experience.Round(
                index + 1, LegacyKind(stage, kind), (int?)round["minutes"]?.IntValue, round["notes"]?.StringValue, questions,
                stage.Length == 0 ? null : stage, RoundWords.CategoryForKind(kind)));
        }
        var id = serverID ?? -(int)(Math.Abs(StableHash(clientID) % 1_000_000_000) + 1);
        return new Experience(
            id, json["company_name"]?.StringValue ?? json["company_id"]?.StringValue ?? "", date, precision,
            json["posted_at"]?.StringValue is { } postedAt && UserTime.Date(postedAt) is { } posted ? posted : date, rounds,
            role: json["role_text"]?.StringValue, level: json["level_text"]?.StringValue, location: json["location"]?.StringValue,
            outcome: json["outcome"]?.StringValue, notes: json["notes"]?.StringValue, name: json["shown_name"]?.StringValue, helpful: 0);
    }

    /// FNV-1a over the UTF-8 bytes, kept to 62 bits.
    internal static long StableHash(string text)
    {
        ulong hash = 1469598103934665603;
        foreach (var b in Encoding.UTF8.GetBytes(text)) hash = unchecked((hash ^ b) * 1099511628211);
        return (long)(hash >> 2);
    }
}
