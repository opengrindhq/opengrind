namespace OpenGrind.Session;

/// What Home and Lists make of `HomeFile`: pure, so both apps are tested on the same cases.
public sealed partial record HomeFile
{
    // Names

    /// What every screen calls a category. `catalogName` is for one this file doesn't have yet.
    public string NameOfCategory(string id, string? catalogName = null) => Names.FirstOrDefault(n => n.Category == id)?.Name ?? catalogName ?? id;

    /// A section's name as it is said now: a list of yours made before the categories got their names has the older ones.
    public string PresentName(string heading) => Names.FirstOrDefault(n => n.Formerly?.Contains(heading) == true)?.Name ?? heading;

    /// What every screen calls a catalog list.
    public string NameOfList(string id, string catalogName) => Lists.GetValueOrDefault(id)?.Name ?? catalogName;

    /// Names in one sentence: "Coding, system design and SQL". The first keeps its capital, and so do words like SQL and GenAI.
    public static string Joined(IReadOnlyList<string> names)
    {
        var words = names.Select((name, i) => i == 0 ? name : InSentence(name)).ToList();
        return words.Count < 2 ? words.FirstOrDefault() ?? "" : string.Join(", ", words.SkipLast(1)) + " and " + words[^1];
    }

    /// A name inside a sentence: "system design", but "SQL", "ML design" and "GenAI".
    public static string InSentence(string name) =>
        name.TakeWhile(c => c is not (' ' or '-')).Count(char.IsUpper) > 1 || name.Length == 0 ? name : char.ToLowerInvariant(name[0]) + name[1..];

    // What someone prepares for

    public Round? RoundOf(string id) => Rounds.FirstOrDefault(r => r.Id == id);

    /// The choices made, in the order they are offered. An id this file doesn't have is left out.
    public List<Choice> ChoicesOf(Preparing preparing) => [.. Choices.Where(c => preparing.Choices.Contains(c.Id))];

    public YearsType? YearsOf(Preparing preparing) => Years.FirstOrDefault(y => y.Id == preparing.Years);

    /// Home's tabs. A round two choices bring is there once.
    public List<Round> TabsFor(Preparing preparing)
    {
        var made = ChoicesOf(preparing).Select(c => c.Id).ToList();
        var chosen = made.Count == 0 ? Undecided : made;
        var without = YearsOf(preparing)?.Without ?? [];
        var ids = Everyone.ToList();
        foreach (var step in Plan.Where(s => s.Choices.Any(chosen.Contains)))
            ids.AddRange(step.Tabs.Where(t => !ids.Contains(t) && !without.Contains(t)).ToList());
        return [.. ids.Select(RoundOf).OfType<Round>()];
    }

    /// The line under Home's and Lists' titles: "Frontend and mobile, 3–5 years". Null while nothing was chosen.
    public string? LineFor(Preparing preparing)
    {
        var made = ChoicesOf(preparing).Select(c => c.Name).ToList();
        if (made.Count == 0) return null;
        var who = made.Count == Choices.Count ? $"All {Number(made.Count)}"
            : made.Count <= 3 ? Joined(made)
            : $"{made[0]}, {InSentence(made[1])} and {made.Count - 2} more";
        return YearsOf(preparing) is { } years ? $"{who}, {years.Name} years" : who;
    }

    private static string Number(int n) => n switch { 4 => "four", 5 => "five", 6 => "six", 7 => "seven", 8 => "eight", _ => n.ToString(System.Globalization.CultureInfo.InvariantCulture) };

    /// The roles and the level a company's page tries to open at, best first. Null level while no years were chosen.
    public (List<string> Families, string? Band) CompanyStart(Preparing preparing) =>
        ([.. ChoicesOf(preparing).Select(c => c.Family).Distinct()], YearsOf(preparing)?.Band);

    private static readonly List<string> Bands = ["intern", "entry", "mid", "senior", "staff", "principal"];

    /// The level a company's page opens at, of those it has (`bands`): the one wanted, else the nearest under it, else the nearest over it. Mid
    /// level when none is wanted, the level most people ask about.
    public static string? LevelNear(string? wanted, IReadOnlyList<string> bands)
    {
        var place = Bands.IndexOf(wanted ?? "mid");
        return Bands.Take(place + 1).LastOrDefault(bands.Contains) ?? Bands.Skip(place + 1).FirstOrDefault(bands.Contains) ?? bands.FirstOrDefault();
    }

    /// Home's last line: the rounds with no tab.
    public List<Round> AlsoHereBesides(List<Round> tabs) => [.. AlsoHere.Where(id => tabs.All(t => t.Id != id)).Select(RoundOf).OfType<Round>()];

    // Rounds of questions

    /// The round a question belongs to: its track's, else its category's. Null for a category this file doesn't have.
    public Round? RoundOf(string category, string track) =>
        Rounds.FirstOrDefault(r => r.Category == category && r.Track == track) ?? Rounds.FirstOrDefault(r => r.Category == category && r.Track is null)
            ?? Rounds.FirstOrDefault(r => r.Category == category);

    /// How many tabs fit in `room`, given each one's width: all of them, or as many as leave room for More, never fewer than one. A tab
    /// picked under More takes More's place as its name, which can be the wider, so `more` is the widest it may be.
    public static int TabsThatFit(IReadOnlyList<double> widths, double gap, double more, double room)
    {
        if (widths.Sum() + gap * Math.Max(0, widths.Count - 1) <= room) return widths.Count;
        double used = more;
        var count = 0;
        foreach (var width in widths)
        {
            used += width + gap;
            if (used > room) break;
            count++;
        }
        return Math.Max(1, count);
    }

    // Ten questions to pick from

    /// The questions Home shows for a round: the first `count` of `lead`, then of `rest`. One you finished before today makes room for
    /// another, and one you finish today keeps its place and its tick until tomorrow. Only when nothing else is left do finished ones
    /// come back, so there are always `count` while the round has that many. `now` carries the time zone whose day it is.
    public static List<string> Shown(List<string> lead, Func<List<string>> rest, IReadOnlyDictionary<string, DateTimeOffset> done, DateTimeOffset now, int count = 10)
    {
        bool Open(string id) => !done.TryGetValue(id, out var at) || (at > DateTimeOffset.MinValue.AddDays(1) && at.ToOffset(now.Offset).Date == now.Date);
        var shown = lead.Where(Open).Take(count).ToList();
        if (shown.Count >= count) return shown;
        var all = lead.Concat(rest()).ToList();
        foreach (var keep in new[] { true, false })
            foreach (var id in all)
                if (shown.Count < count && Open(id) == keep && !shown.Contains(id)) shown.Add(id);
        return shown;
    }

    /// Home's Random question: any of `ids` you haven't done, never the one on screen while there is another. All done: any.
    public static string? Random(List<string> ids, Func<string, bool> done, string? current, Random? generator = null)
    {
        var others = ids.Where(id => id != current).ToList();
        var open = others.Where(id => !done(id)).ToList();
        var pool = open.Count == 0 ? others : open;
        return pool.Count == 0 ? ids.FirstOrDefault() : pool[(generator ?? System.Random.Shared).Next(pool.Count)];
    }

    // Lists

    /// Why a list stands on a card at the top of Lists.
    public enum CardKind { Goal, Pinned, Mine, Pick }

    public sealed record Card(string Id, CardKind Kind);

    /// How many cards show before See all.
    public const int CardsShown = 6;
    internal const int CardsInARow = 3;

    /// The first list of each tab.
    public static List<string> PicksFor(List<Round> tabs) => [.. tabs.Select(t => t.Lists.FirstOrDefault()).OfType<string>().Take(CardsShown)];

    /// The top of Lists: your goal's list, then pinned ones, then lists you made (`mine`, oldest first as they are kept, newest first
    /// here). Our picks fill what is left of the first row, or stand alone while you have none of your own.
    public static List<Card> Shelf(string? goal, IReadOnlyList<string> pinned, IReadOnlyList<string> mine, IReadOnlyList<string> picks)
    {
        var cards = new List<Card>();
        void Add(IEnumerable<string> ids, CardKind kind)
        {
            foreach (var id in ids) if (cards.All(c => c.Id != id)) cards.Add(new Card(id, kind));
        }
        if (goal is not null) Add([goal], CardKind.Goal);
        Add(pinned, CardKind.Pinned);
        Add(mine.Reverse(), CardKind.Mine);
        if (cards.Count == 0) return [.. picks.Select(id => new Card(id, CardKind.Pick))];
        var room = Math.Max(0, CardsInARow - cards.Count);
        Add(picks.Where(id => cards.All(c => c.Id != id)).Take(room).ToList(), CardKind.Pick);
        return cards;
    }

    /// The groups under the cards, those with a round of yours first, in your tabs' order. `lists` are the catalog's, with each one's
    /// category: a list this file doesn't name goes last in the group of its category's rounds, unless `repeats` says it holds
    /// exactly the questions of a list already there. A group left with no list is left out.
    public (List<Group> Open, List<Group> Folded) GroupsOf(IReadOnlyList<(string Id, string? Category)> lists, List<Round> tabs, Func<string, string, bool> repeats)
    {
        var named = Groups.Concat(Folded).SelectMany(g => g.Lists).ToHashSet();
        var there = lists.Select(l => l.Id).ToHashSet();
        Group? Filled(Group group)
        {
            var own = group.Lists.Where(there.Contains).ToList();
            foreach (var list in lists)
                if (!named.Contains(list.Id) && HomeOf(list.Category) == group.Name && !own.Any(id => repeats(list.Id, id))) own.Add(list.Id);
            return own.Count == 0 ? null : group with { Lists = own };
        }
        int First(Group group) => group.Rounds.Select(id => tabs.FindIndex(t => t.Id == id)).Where(i => i >= 0).DefaultIfEmpty(int.MaxValue).Min();
        // OrderBy is stable: groups with no round of yours keep the file's order.
        return ([.. Groups.OrderBy(First).Select(Filled).OfType<Group>()], [.. Folded.Select(Filled).OfType<Group>()]);
    }

    /// The group a list no group names belongs to: that of its category's first round.
    private string? HomeOf(string? category)
    {
        if (category is null) return null;
        var own = Rounds.FirstOrDefault(r => r.Category == category && r.Track is null) ?? Rounds.FirstOrDefault(r => r.Category == category);
        return own is null ? null : Groups.Concat(Folded).FirstOrDefault(g => g.Rounds.Contains(own.Id))?.Name;
    }
}

/// One round's share of a list or a goal.
public sealed record RoundTally(string Round, List<string> Questions, int Done)
{
    public string Id => Round;
    public int Total => Questions.Count;

    /// The rounds a list's questions fall in, in `HomeFile.Rounds`' order, each with its questions in the list's. A question listed twice
    /// counts once. `roundOf` gives null for a question not in the catalog, which is left out.
    public static List<RoundTally> Of(IEnumerable<string> ids, Func<string, string?> roundOf, Func<string, bool> isDone, HomeFile? file = null)
    {
        var questions = new Dictionary<string, List<string>>();
        foreach (var id in ids.Distinct())
        {
            if (roundOf(id) is not { } round) continue;
            if (!questions.TryGetValue(round, out var own)) questions[round] = own = [];
            own.Add(id);
        }
        return [.. (file ?? HomeFile.Shared).Rounds.Where(r => questions.ContainsKey(r.Id)).Select(r => new RoundTally(r.Id, questions[r.Id], questions[r.Id].Count(isDone)))];
    }
}

// Reads
public sealed partial class CatalogRepository
{
    /// Every question of a round, as Explore would list it.
    public static ExploreQuery QueryFor(HomeFile.Round round) =>
        new() { Category = round.Category, Track = round.Track, Sort = ExploreQuery.SortType.TimesAsked, CountWindow = EvidenceWindow.Ever };

    /// How many questions a round has: the number on Home's See all.
    public int QuestionCountOf(HomeFile.Round round) => ExploreCount(QueryFor(round));

    /// A round's own questions for Home, best first: what was asked lately, the most asked, or our picks that the catalog has.
    public List<string> LeadIDs(HomeFile.Round round)
    {
        switch (round.Shows)
        {
            case HomeFile.ShowsType.Lately:
                var query = QueryFor(round);
                query.AskedWithin = EvidenceWindow.Months6;
                query.CountWindow = EvidenceWindow.Months6;
                return QuestionIDs(ExploreIDs(query));
            case HomeFile.ShowsType.Picks:
                return [.. (round.Picks ?? []).Where(id => Rid(id) is not null)];
            default:
                return AllIDs(round);
        }
    }

    /// Every question of a round, the most asked first.
    public List<string> AllIDs(HomeFile.Round round) => QuestionIDs(ExploreIDs(QueryFor(round)));

    /// The rows for a round's tab on Home (`HomeFile.Shown`).
    public List<ExploreRow> HomeRows(HomeFile.Round round, IReadOnlyDictionary<string, DateTimeOffset> done, DateTimeOffset? now = null) =>
        RowsOf(HomeFile.Shown(LeadIDs(round), () => AllIDs(round), done, now ?? DateTimeOffset.Now));

    /// What Random question picks from on a round's tab: what was asked lately, else the whole round.
    public List<string> RandomPool(HomeFile.Round round)
    {
        var lately = round.Shows == HomeFile.ShowsType.Lately ? LeadIDs(round) : [];
        return lately.Count == 0 ? AllIDs(round) : lately;
    }

    /// The rows of these questions, in their order; ones the catalog doesn't have are left out.
    public List<ExploreRow> RowsOf(List<string> ids)
    {
        var found = Explore(new ExploreQuery { EveryCategory = true, RestrictTo = [.. ids] }).ToDictionary(r => r.Id);
        return [.. ids.Select(id => found.GetValueOrDefault(id)).OfType<ExploreRow>()];
    }

    /// Every question's round, read in one go, for a list's tabs and tallies.
    public Dictionary<string, string> QuestionRounds(HomeFile? file = null)
    {
        var rounds = new Dictionary<string, string>();
        if (Db() is not { } db) return rounds;
        file ??= HomeFile.Shared;
        var known = new Dictionary<(string, string), string?>();
        try
        {
            db.ForEachRow("SELECT id, category_id, COALESCE(track_id, '') FROM question", row =>
            {
                var key = (row.Text(1), row.Text(2));
                if (!known.TryGetValue(key, out var round)) known[key] = round = file.RoundOf(key.Item1, key.Item2)?.Id;
                if (round is not null) rounds[row.Text(0)] = round;
            });
        }
        catch { }
        return rounds;
    }
}
