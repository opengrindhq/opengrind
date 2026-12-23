// Ported in part: every type, without their JSON coding (nothing on Windows reads the evidence files yet).
using System.Globalization;
using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// Dates in the evidence: `2026-10-30`, `2026-10`, or a full ISO timestamp.
public static class EvidenceDate
{
    private static readonly string[] Iso = ["yyyy-MM-dd'T'HH:mm:ssK", "yyyyMMdd'T'HHmmssK"];

    public static DateTimeOffset? Parse(string text)
    {
        if (DateTimeOffset.TryParseExact(text, Iso, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var stamp)) return stamp.ToUniversalTime();
        var parts = text.Split('-', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => int.TryParse(p, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var n) ? n : (int?)null)
            .OfType<int>().ToList();
        if (parts.Count == 0) return null;
        var year = parts[0];
        if (year < 1 || year > 9999) return null;
        var month = parts.Count > 1 ? parts[1] : 1;
        var day = parts.Count > 2 ? parts[2] : 1;
        // Out-of-range parts roll over, as DateComponents does.
        try { return new DateTimeOffset(year, 1, 1, 0, 0, 0, TimeSpan.Zero).AddMonths(month - 1).AddDays(day - 1); }
        catch (ArgumentOutOfRangeException) { return null; }
    }

    /// `yyyy-mm` for a date, in UTC: the month buckets the job counts in.
    public static string Month(DateTimeOffset date)
    {
        var utc = date.ToUniversalTime();
        return $"{utc.Year:D4}-{utc.Month:D2}";
    }

    /// The last `count` months, oldest first, ending with the current one.
    public static List<string> RecentMonths(int count, DateTimeOffset? now = null)
    {
        var at = (now ?? DateTimeOffset.UtcNow).ToUniversalTime();
        return Enumerable.Range(0, Math.Max(0, count)).Reverse().Select(back => Month(at.AddMonths(-back))).ToList();
    }
}

/// How far back "asked within" looks.
[JsonConverter(typeof(RawEnum<EvidenceWindow>))]
public enum EvidenceWindow
{
    [JsonStringEnumMemberName("30d")] Days30,
    [JsonStringEnumMemberName("90d")] Days90,
    [JsonStringEnumMemberName("6mo")] Months6,
    [JsonStringEnumMemberName("12mo")] Months12,
    [JsonStringEnumMemberName("all")] Ever,
}

public static class EvidenceWindowExtensions
{
    extension(EvidenceWindow window)
    {
        public string Id => RawEnum.Of(window);
        /// `rawValue`: `q_stats`' own words.
        public string RawValue => window switch
        {
            EvidenceWindow.Days30 => "30d",
            EvidenceWindow.Days90 => "90d",
            EvidenceWindow.Months6 => "6mo",
            EvidenceWindow.Months12 => "12mo",
            _ => "all",
        };

        public string Title => window switch
        {
            EvidenceWindow.Days30 => "30 days",
            EvidenceWindow.Days90 => "90 days",
            EvidenceWindow.Months6 => "6 months",
            EvidenceWindow.Months12 => "1 year",
            _ => "Ever",
        };

        public string ShortTitle => window switch
        {
            EvidenceWindow.Days30 => "30 d",
            EvidenceWindow.Days90 => "90 d",
            EvidenceWindow.Months6 => "6 mo",
            EvidenceWindow.Months12 => "12 mo",
            _ => "All",
        };

        /// Months counted: the current one plus the ones before it. Counts are kept per month, so "30 days" is this month and the last.
        public int? Months => window switch
        {
            EvidenceWindow.Days30 => 2,
            EvidenceWindow.Days90 => 3,
            EvidenceWindow.Months6 => 6,
            EvidenceWindow.Months12 => 12,
            _ => null,
        };

        public bool Includes(string month, DateTimeOffset? now = null)
        {
            if (window.Months is not { } months) return true;
            return string.CompareOrdinal(month, EvidenceDate.RecentMonths(months, now).FirstOrDefault() ?? "") >= 0;
        }

        public bool Includes(DateTimeOffset date, DateTimeOffset? now = null) => window.Includes(EvidenceDate.Month(date), now);
    }
}

/// One question's counts: overall and per company, per month.
public sealed record QuestionEvidence
{
    public int Total { get; set; }
    public DateTimeOffset? Last { get; set; }
    public Dictionary<string, int> Months { get; set; }
    public Dictionary<string, CompanyCount> Companies { get; set; }
    /// Reports in each window as `q_stats` counts them (`90d`, `6mo`, `12mo`, `all`). When present they answer `Times`.
    public Dictionary<string, int>? WindowCounts { get; set; }

    public QuestionEvidence(int total, DateTimeOffset? last, Dictionary<string, int> months, Dictionary<string, CompanyCount> companies,
        Dictionary<string, int>? windowCounts = null)
    {
        Total = total; Last = last; Months = months; Companies = companies; WindowCounts = windowCounts;
    }

    public sealed record CompanyCount
    {
        public int N { get; set; }
        public DateTimeOffset? Last { get; set; }
        public Dictionary<string, int> Months { get; set; }
        /// Reports in each window as `qc` counts them (`6mo`, `12mo`, `all`).
        public Dictionary<string, int>? WindowCounts { get; set; }

        public CompanyCount(int n, DateTimeOffset? last, Dictionary<string, int> months, Dictionary<string, int>? windowCounts = null)
        {
            N = n; Last = last; Months = months; WindowCounts = windowCounts;
        }

        /// The window's count, or one made from the months. A window neither holds (`qc` keeps no 90-day count) is never answered with
        /// another window's count: it counts what the months show, which is none when they weren't read.
        public int Times(EvidenceWindow window, DateTimeOffset? now = null)
        {
            if (WindowCounts?.TryGetValue(window.Id, out var counted) == true) return counted;
            return window == EvidenceWindow.Ever ? N : Months.Where(m => window.Includes(m.Key, now)).Sum(m => m.Value);
        }

        /// The months of the window, each with its count, when they add up to the company's count for it. Null when there is no split
        /// by month or it disagrees with the count: nothing is drawn from a split that does not match the figure beside it.
        public Dictionary<string, int>? MonthSplit(EvidenceWindow window, DateTimeOffset? now = null)
        {
            var inside = Months.Where(m => window.Includes(m.Key, now)).ToDictionary(m => m.Key, m => m.Value);
            var sum = inside.Values.Sum();
            return sum > 0 && sum == Times(window, now) ? inside : null;
        }
    }

    /// The window's count, or one made from the months, never another window's.
    public int Times(EvidenceWindow window, DateTimeOffset? now = null)
    {
        if (WindowCounts?.TryGetValue(window.Id, out var counted) == true) return counted;
        return window == EvidenceWindow.Ever ? Total : Months.Where(m => window.Includes(m.Key, now)).Sum(m => m.Value);
    }

    /// Companies that asked it within `window`, most times first.
    public List<(string Id, CompanyCount Count, int Times)> CompaniesIn(EvidenceWindow window, DateTimeOffset? now = null) =>
        Companies.Select(pair => (Id: pair.Key, Count: pair.Value, Times: pair.Value.Times(window, now)))
            .Where(c => c.Times > 0)
            .OrderByDescending(c => c.Times)
            .ThenByDescending(c => c.Count.Last ?? DateTimeOffset.MinValue)
            .ToList();
}

/// One time a company asked a question.
public sealed record Sighting
{
    public string Company { get; set; }
    public DateTimeOffset Date { get; set; }
    /// `day`, `month`, `quarter`, or `reported` (only the post's date is known).
    public string Precision { get; set; }
    public string? Round { get; set; }
    public int? RoundPosition { get; set; }
    public string? Level { get; set; }
    public string? Location { get; set; }
    public string? Variant { get; set; }
    /// The OpenGrind post it came from, if any.
    public int? Experience { get; set; }

    public Sighting(string company, DateTimeOffset date, string precision, string? round = null, int? roundPosition = null, string? level = null,
        string? location = null, string? variant = null, int? experience = null)
    {
        Company = company; Date = date; Precision = precision; Round = round;
        RoundPosition = roundPosition; Level = level; Location = location; Variant = variant;
        Experience = experience;
    }
}

/// What a company asks, in sum.
public sealed record CompanyEvidence(int Questions, int Times, DateTimeOffset? Last, Dictionary<string, int> Rounds, int Experiences)
{
    public int Questions { get; set; } = Questions;
    public int Times { get; set; } = Times;
    public DateTimeOffset? Last { get; set; } = Last;
    /// Round kind → sightings, over the last six months.
    public Dictionary<string, int> Rounds { get; set; } = Rounds;
    public int Experiences { get; set; } = Experiences;
}

/// A company list's members as of the last weekly rebuild, with what changed.
public sealed record CompanyListMembers(DateTimeOffset? BuiltAt, List<CompanyListMembers.Member> Items, List<string>? Added = null, List<string>? Dropped = null)
{
    public DateTimeOffset? BuiltAt { get; set; } = BuiltAt;
    public List<Member> Items { get; set; } = Items;
    public List<string>? Added { get; set; } = Added;
    /// Questions that left the list at the last rebuild. Solved ones stay visible under "Dropped".
    public List<string>? Dropped { get; set; } = Dropped;

    public sealed record Member(string Id, int Times, string? Group = null)
    {
        public string Id { get; set; } = Id;
        public int Times { get; set; } = Times;
        public string? Group { get; set; } = Group;
    }
}

/// An interview experience posted on OpenGrind.
public sealed record Experience
{
    public int Id { get; set; }
    public string Company { get; set; } = "";
    public string? Role { get; set; }
    public string? Level { get; set; }
    public string? Location { get; set; }
    /// The interview date, at `Precision`.
    public DateTimeOffset Date { get; set; }
    public string Precision { get; set; } = "month";
    public string? Outcome { get; set; }
    public string? Notes { get; set; }
    /// The name the poster chose to show; null when posted anonymously.
    public string? Name { get; set; }
    public int Helpful { get; set; }
    public DateTimeOffset PostedAt { get; set; }
    public List<Round> Rounds { get; set; } = [];
    /// The role family and level band, when they were picked from the company's ladder; `Role` and `Level` then hold the ladder's words for
    /// showing.
    public string? Family { get; set; }
    public string? Band { get; set; }

    public Experience() { }

    public Experience(
        int id, string company, DateTimeOffset date, string precision, DateTimeOffset postedAt, List<Round> rounds, string? role = null, string? level = null,
        string? location = null, string? outcome = null, string? notes = null, string? name = null, int helpful = 0)
    {
        Id = id; Company = company; Role = role; Level = level; Location = location; Date = date; Precision = precision; Outcome = outcome;
        Notes = notes; Name = name; Helpful = helpful; PostedAt = postedAt; Rounds = rounds;
    }

    public sealed record Round
    {
        public int Position { get; set; }
        /// The older word for the round (`RoundWords.ImportWord`), which the older screens show.
        public string Kind { get; set; } = "";
        public int? Minutes { get; set; }
        public string? Notes { get; set; }
        public List<QuestionRef> Questions { get; set; } = [];
        /// Where in the process (oa, phone, take-home, loop, team-match) and which of the seven categories, as the share form picks them. Null
        /// on a round that came in with only a word.
        public string? Stage { get; set; }
        public string? Category { get; set; }

        public Round() { }

        public Round(int position, string kind, int? minutes = null, string? notes = null, List<QuestionRef>? questions = null, string? stage = null, string? category = null)
        {
            Position = position; Kind = kind; Minutes = minutes; Notes = notes; Questions = questions ?? []; Stage = stage; Category = category;
        }

        /// The stage, read from the older word when that is all the round has.
        public string RoundStage => Stage ?? RoundWords.Legacy(Kind).Stage;
        /// Which of the seven categories it was about; null for none of them.
        public string? RoundCategory => Stage is null ? RoundWords.CategoryForKind(RoundWords.Legacy(Kind).Kind) : Category;
    }

    /// A catalog question, or one the catalog doesn't have yet (Reported).
    public sealed record QuestionRef(string? Id = null, string? Title = null, string? Description = null, string? Variant = null);

    /// Every catalog question asked, in round order.
    public List<string> QuestionIDs => [.. Rounds.SelectMany(r => r.Questions.Select(q => q.Id).OfType<string>())];

    /// What the whole interview was, when one word is true of all of it: a lone round's own word, or the stage every round shared. Null when the
    /// rounds were at different stages. Only the rounds can say then, and no label stands in for them.
    public string? Shape
    {
        get
        {
            if (Rounds.Count == 0) return null;
            var first = Rounds[0];
            if (Rounds.Count == 1) return RoundWords.Shape(first);
            return Rounds.All(r => r.RoundStage == first.RoundStage) ? RoundWords.TitleOfStage(first.RoundStage) : null;
        }
    }
}

/// Round kinds as the API stores them.
public enum RoundKind { OnlineAssessment, Phone, Coding, SystemDesign, Behavioral, Other }

public static class RoundKindWords
{
    private static readonly (RoundKind Kind, string Raw, string Title)[] all =
    [
        (RoundKind.OnlineAssessment, "online-assessment", "Online assessment"), (RoundKind.Phone, "phone", "Phone screen"), (RoundKind.Coding, "coding", WorkKind.Coding.Title()),
        (RoundKind.SystemDesign, "system-design", WorkKind.SystemDesign.Title()),
        // The app's spelling; the stored word stays the API's.
        (RoundKind.Behavioral, "behavioral", "Behavioural"), (RoundKind.Other, "other", "Other"),
    ];

    public static string Raw(this RoundKind kind) => all.First(a => a.Kind == kind).Raw;
    public static string Title(this RoundKind kind) => all.First(a => a.Kind == kind).Title;
    public static RoundKind? Parse(string raw) => all.Where(a => a.Raw == raw).Select(a => (RoundKind?)a.Kind).FirstOrDefault();
    public static string Title(string raw) => Parse(raw) is { } kind ? kind.Title() : raw;
    /// Whether questions from the catalog are asked in it.
    public static bool TakesQuestions(this RoundKind kind) => kind != RoundKind.Behavioral;
}
