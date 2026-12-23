// Ported in part: `LocalProgress` in user.db for the marks, your lists, the pinned lists and companies, the goal and the saved, helpful and
// reported posts, the attempts from History, and the story and card reads the rows of a company's questions need. Missing: your posts, taps,
// the draft, statuses from History, and the rest of UserProgress.swift.
using System.Globalization;
using OpenGrind.Core;
using OpenGrind.Data;
using OpenGrind.Dossier;

namespace OpenGrind.Session;

public abstract class UserProgressError : Exception
{
    private UserProgressError(string message) : base(message) { }

    /// user.db can't be written (a newer app made it, an upgrade failed, no room): saving waits.
    public sealed class SavingPaused() : UserProgressError("Saving is paused: your progress file can't be written right now.")
    {
        public override bool Equals(object? obj) => obj is SavingPaused;
        public override int GetHashCode() => 1;
    }

    public sealed class Unsavable(string what) : UserProgressError($"Couldn't save {what}.")
    {
        public string What { get; } = what;
        public override bool Equals(object? obj) => obj is Unsavable other && other.What == What;
        public override int GetHashCode() => HashCode.Combine(2, What);
    }
}

/// `LocalProgress` kept in user.db: the same value the screens already hold, saved table by table. A save writes only
/// the tables that changed, in one transaction. When user.db can't be written (a newer app made it, an upgrade failed), saving waits and the
/// screens go on with what is in memory.
public sealed class UserProgressStore(UserStore user)
{
    public UserStore User { get; } = user;

    public bool CanSave => User.CanWrite;

    // Load

    /// What user.db holds. A table that can't be read leaves its part empty and the rest as it was.
    public LocalProgress Load()
    {
        if (User.Database is not { } db) return new LocalProgress();
        var marks = new Dictionary<string, LocalProgress.Mark>();
        var pinnedLists = new List<string>();
        var pinnedCompanies = new List<string>();
        var saved = new List<int>();
        var helpful = new List<int>();
        var reported = new List<int>();
        var myLists = new List<CatalogLists.List>();
        LocalProgress.GoalType? goal = null;
        string? lastList = null;
        void Read(string name, Action body)
        {
            try { body(); } catch (Exception error) { Log(name + ": " + error.Message); }
        }
        Read("mark", () => db.ForEachRow("SELECT question_id, status, at FROM mark", row =>
        {
            if (QuestionStatusExtensions.FromRawValue(row.Text(1)) is not { } status) return;
            marks[row.Text(0)] = new LocalProgress.Mark(status, UserTime.Date(row.Text(2)) ?? DateTimeOffset.UtcNow);
        }));
        Read("my_list", () => myLists = LoadLists(db));
        Read("pinned_list", () => pinnedLists.AddRange(db.Query("SELECT list_id FROM pinned_list ORDER BY pos").Select(r => r[0].TextValue).OfType<string>()));
        Read("follow", () => pinnedCompanies.AddRange(db.Query("SELECT company_id FROM follow ORDER BY company_id").Select(r => r[0].TextValue).OfType<string>()));
        Read("saved_post", () => db.ForEachRow("SELECT post_id, saved, helpful, flagged FROM saved_post ORDER BY post_id", row =>
        {
            if (row.Int(1) != 0) saved.Add(row.Int(0));
            if (row.Int(2) != 0) helpful.Add(row.Int(0));
            if (row.Int(3) != 0) reported.Add(row.Int(0));
        }));
        Read("goal", () =>
        {
            // `active_list` is the goal's list. With no goal it is the list you last worked in, which is also what an older
            // app's active list becomes.
            if (db.Query("SELECT company_id, target_on, active_list, title, family, band FROM goal WHERE id = 1").FirstOrDefault() is not { } row) return;
            if (row[0].TextValue is not null || row[1].TextValue is not null || row[3].TextValue is not null)
            {
                goal = new LocalProgress.GoalType(
                    row[3].TextValue ?? "", row[1].TextValue is { } day ? Day(day) : null, row[0].TextValue,
                    row[4].TextValue, row[5].TextValue, row[2].TextValue);
            }
            else
            {
                lastList = row[2].TextValue;
            }
        });
        return new LocalProgress { MyLists = myLists, Goal = goal, LastList = lastList, Marks = marks, PinnedLists = pinnedLists, PinnedCompanies = pinnedCompanies, SavedExperiences = saved, HelpfulExperiences = helpful, ReportedExperiences = reported };
    }

    // Save

    /// Writes what differs between `old` and `@new`. Does nothing, and says so, when saving is paused.
    public bool Save(LocalProgress @new, LocalProgress old)
    {
        if (!User.CanWrite || User.Database is not { } db) return false;
        db.Transaction(() =>
        {
            if (!SameMarks(@new.Marks, old.Marks))
            {
                db.Execute("DELETE FROM mark");
                foreach (var (id, mark) in @new.Marks.OrderBy(m => m.Key, StringComparer.Ordinal))
                    db.Execute("INSERT INTO mark VALUES (?, ?, ?)", SQLValue.T(id), SQLValue.T(mark.Status.RawValue), SQLValue.T(UserTime.String(mark.At)));
            }
            if (!(@new.MyLists.Count == old.MyLists.Count && @new.MyLists.Zip(old.MyLists).All(pair => CatalogListsCopy.Same(pair.First, pair.Second)))) SaveLists(@new.MyLists, db);
            if (!@new.PinnedLists.SequenceEqual(old.PinnedLists))
            {
                db.Execute("DELETE FROM pinned_list");
                for (var pos = 0; pos < @new.PinnedLists.Count; pos++)
                    db.Execute("INSERT OR IGNORE INTO pinned_list VALUES (?, ?)", SQLValue.T(@new.PinnedLists[pos]), SQLValue.I(pos));
            }
            if (!@new.PinnedCompanies.SequenceEqual(old.PinnedCompanies))
            {
                db.Execute("DELETE FROM follow");
                foreach (var id in @new.PinnedCompanies) db.Execute("INSERT OR IGNORE INTO follow VALUES (?)", SQLValue.T(id));
            }
            if (!@new.SavedExperiences.SequenceEqual(old.SavedExperiences) || !@new.HelpfulExperiences.SequenceEqual(old.HelpfulExperiences)
                || !@new.ReportedExperiences.SequenceEqual(old.ReportedExperiences))
            {
                db.Execute("DELETE FROM saved_post");
                var ids = new SortedSet<int>(@new.SavedExperiences.Concat(@new.HelpfulExperiences).Concat(@new.ReportedExperiences));
                foreach (var id in ids)
                    db.Execute("INSERT INTO saved_post VALUES (?, ?, ?, ?)", SQLValue.I(id), SQLValue.B(@new.SavedExperiences.Contains(id)),
                        SQLValue.B(@new.HelpfulExperiences.Contains(id)), SQLValue.B(@new.ReportedExperiences.Contains(id)));
            }
            var goalList = GoalRowList(@new);
            if (!Equals(@new.Goal, old.Goal) || goalList != GoalRowList(old))
            {
                if (@new.Goal is null && goalList is null)
                {
                    db.Execute("DELETE FROM goal");
                }
                else
                {
                    db.Execute("""
                        INSERT INTO goal (id, company_id, family, band, target_on, active_list, title) VALUES (1, ?, ?, ?, ?, ?, ?)
                        ON CONFLICT(id) DO UPDATE SET company_id = excluded.company_id, family = excluded.family, band = excluded.band,
                          target_on = excluded.target_on, active_list = excluded.active_list, title = excluded.title
                        """,
                        SQLValue.T(@new.Goal?.Company), SQLValue.T(@new.Goal?.Family), SQLValue.T(@new.Goal?.Band),
                        SQLValue.T(@new.Goal?.Date is { } date ? DayString(date) : null), SQLValue.T(goalList), SQLValue.T(@new.Goal?.Title));
                }
            }
        });
        return true;
    }

    private static bool SameMarks(Dictionary<string, LocalProgress.Mark> a, Dictionary<string, LocalProgress.Mark> b) =>
        a.Count == b.Count && a.All(x => b.TryGetValue(x.Key, out var other) && other == x.Value);

    // Stories and cards

    /// When a story was put on each question that has one.
    public Dictionary<string, DateTimeOffset> StoryDates()
    {
        var dates = new Dictionary<string, DateTimeOffset>();
        if (User.Database is not { } db) return dates;
        try
        {
            db.ForEachRow("SELECT question_id, max(at) FROM story_use GROUP BY question_id", row =>
                dates[row.Text(0)] = UserTime.Date(row.Text(1)) ?? DateTimeOffset.MinValue);
        }
        catch { }
        return dates;
    }

    /// The latest mark on each card.
    public Dictionary<string, CardMarkRecord> CardMarks()
    {
        var marks = new Dictionary<string, CardMarkRecord>();
        if (User.Database is not { } db) return marks;
        try
        {
            db.ForEachRow("SELECT question_id, mark, seen, at FROM card_mark", row =>
            {
                if (CardMarkExtensions.FromRawValue(row.Text(1)) is { } mark)
                    marks[row.Text(0)] = new CardMarkRecord(row.Text(0), mark, UserTime.Date(row.Text(3)) ?? DateTimeOffset.MinValue, row.Int(2));
            });
        }
        catch { }
        return marks;
    }

    /// What the goal row's `active_list` holds: the goal's list, or with no goal the list you last worked in.
    private static string? GoalRowList(LocalProgress progress) => progress.Goal is not null ? progress.Goal.List : progress.LastList;

    // Status and attempts

    /// What each question's status is, as `question_status` last stored it. Explore filters by it without reading History.
    public Dictionary<string, QuestionStatus> Statuses()
    {
        var result = new Dictionary<string, QuestionStatus>();
        if (User.Database is not { } db) return result;
        QuestionStatus[] byRank = [QuestionStatus.None, QuestionStatus.Attempted, QuestionStatus.SolvedWithHelp, QuestionStatus.Solved];
        try
        {
            db.ForEachRow("SELECT question_id, status FROM question_status", row => result[row.Text(0)] = byRank[Math.Max(0, Math.Min(3, row.Int(1)))]);
        }
        catch { }
        return result;
    }

    /// Keeps `question_status` current for one question.
    public void SetStatus(QuestionStatus status, DateTimeOffset? lastSolved, string question)
    {
        if (!User.CanWrite || User.Database is not { } db) return;
        try
        {
            db.Execute("""
                INSERT INTO question_status VALUES (?, ?, ?) ON CONFLICT(question_id) DO UPDATE SET status = excluded.status, last_solved = excluded.last_solved
                """, SQLValue.T(question), SQLValue.I((int)status), SQLValue.T(lastSolved is { } at ? UserTime.String(at) : null));
        }
        catch { }
    }

    /// Makes `question_status` say what History and the marks say, for `only` (or for every question that has either).
    /// Only rows that differ are written, so calling this after every session costs a read.
    public void RefreshStatuses(
        List<SessionHistoryEntry> history, Dictionary<string, LocalProgress.Mark> marks, HashSet<string>? only = null, Dictionary<string, string>? former = null)
    {
        if (!User.CanWrite || User.Database is not { } db) return;
        try { db.Transaction(() => Refresh(history, marks, only, former ?? [], db)); } catch (Exception error) { Log("question_status: " + error.Message); }
    }

    internal static void Refresh(
        List<SessionHistoryEntry> history, Dictionary<string, LocalProgress.Mark> marks, HashSet<string>? only, Dictionary<string, string> former, SQLiteDatabase db)
    {
        var resolved = UserStore.Resolve(former);
        var stored = new Dictionary<string, (int Status, string? Solved)>();
        db.ForEachRow("SELECT question_id, status, last_solved FROM question_status", row => stored[row.Text(0)] = (row.Int(1), row.OptionalText(2)));
        // A session of a merged question counts for the question that stayed.
        var byQuestion = history.GroupBy(e => resolved.GetValueOrDefault(e.Problem.Id) ?? e.Problem.Id).ToDictionary(g => g.Key, g => g.ToList());
        var ids = only ?? byQuestion.Keys.Union(marks.Keys).Union(stored.Keys).ToHashSet();
        foreach (var id in ids)
        {
            var entries = byQuestion.GetValueOrDefault(id) ?? [];
            var mark = marks.GetValueOrDefault(id);
            var status = QuestionStatus.From(entries, mark);
            var solved = LastSolved(entries, mark, status) is { } at ? UserTime.String(at) : null;
            var isStored = stored.TryGetValue(id, out var row);
            if (status == QuestionStatus.None && mark is null)
            {
                if (isStored) db.Execute("DELETE FROM question_status WHERE question_id = ?", SQLValue.T(id));
            }
            else if (!isStored || row.Status != status.Rank || row.Solved != solved)
            {
                db.Execute("INSERT OR REPLACE INTO question_status VALUES (?, ?, ?)", SQLValue.T(id), SQLValue.I(status.Rank), SQLValue.T(solved));
            }
        }
    }

    /// When a question was last solved: the end of the newest session that solved it, or the mark that says so. (The Mac's is in `LegacyImport`.)
    internal static DateTimeOffset? LastSolved(List<SessionHistoryEntry> entries, LocalProgress.Mark? mark, QuestionStatus status)
    {
        if (!status.IsSolved) return null;
        var solved = entries.Where(e => QuestionStatus.From([e], null).IsSolved).Select(e => e.Outcome?.EndedAt ?? e.Practice?.EndedAt ?? e.Date);
        if (mark is { Status.IsSolved: true }) solved = solved.Append(mark.At);
        return solved.Select(at => (DateTimeOffset?)at).Max();
    }

    // Your lists and the goal

    internal static List<CatalogLists.List> LoadLists(SQLiteDatabase db)
    {
        var lists = new List<CatalogLists.List>();
        db.ForEachRow("SELECT id, name, description FROM my_list ORDER BY created_at, id", row =>
        {
            // Lists made before November 2026 carry the placeholder an empty description now is.
            var description = row.OptionalText(2) ?? "";
            lists.Add(new CatalogLists.List(row.Text(0), row.Text(1), CatalogLists.Kind.Mine, description == "Your list." ? "" : description));
        });
        foreach (var list in lists)
        {
            var top = new List<CatalogLists.Item>();
            var groups = new List<(string Name, List<CatalogLists.Item> Items, List<(string Name, List<CatalogLists.Item> Items)> Subs)>();
            db.ForEachRow("SELECT question_id, group_name, subgroup_name FROM my_list_item WHERE list_id = ? ORDER BY pos", [new SQLValue.Text(list.Id)], row =>
            {
                var item = new CatalogLists.Item(row.Text(0));
                if (row.OptionalText(1) is not { } saved) { top.Add(item); return; }
                // A section named for a category goes by the category's name of today.
                var group = HomeFile.Shared.PresentName(saved);
                var g = groups.FindIndex(x => x.Name == group);
                if (g < 0) { groups.Add((group, [], [])); g = groups.Count - 1; }
                if (row.OptionalText(2) is { } sub)
                {
                    var s = groups[g].Subs.FindIndex(x => x.Name == sub);
                    if (s >= 0) groups[g].Subs[s].Items.Add(item); else groups[g].Subs.Add((sub, [item]));
                }
                else
                {
                    groups[g].Items.Add(item);
                }
            });
            if (top.Count > 0) list.Items = top;
            if (groups.Count > 0)
            {
                list.Groups =
                [
                    .. groups.Select(g => new CatalogLists.Group(
                        g.Name, g.Items.Count == 0 ? null : g.Items,
                        g.Subs.Count == 0 ? null : [.. g.Subs.Select(s => new CatalogLists.Group(s.Name, s.Items))])),
                ];
            }
        }
        return lists;
    }

    internal static void SaveLists(List<CatalogLists.List> lists, SQLiteDatabase db)
    {
        var made = DateTimeOffset.MinValue;
        SaveLists(lists, db, keepingOthers: false, ref made);
    }

    /// Writes lists in order. `keepingOthers` leaves the lists already there alone (the import adds one at a time); `createdAt` is
    /// the time of the last list made, so a new one is always a second after it and the order survives.
    internal static void SaveLists(List<CatalogLists.List> lists, SQLiteDatabase db, bool keepingOthers, ref DateTimeOffset createdAt)
    {
        var last = createdAt;
        var existing = new Dictionary<string, string>();
        foreach (var row in db.Query("SELECT id, created_at FROM my_list"))
        {
            if (row[0].TextValue is { } id) existing[id] = row[1].TextValue ?? "";
        }
        if (!keepingOthers)
        {
            db.Execute("DELETE FROM my_list_item");
            db.Execute("DELETE FROM my_list");
            last = existing.Values.Select(UserTime.Date).OfType<DateTimeOffset>().DefaultIfEmpty(DateTimeOffset.MinValue).Max();
        }
        else
        {
            foreach (var list in lists)
            {
                db.Execute("DELETE FROM my_list_item WHERE list_id = ?", SQLValue.T(list.Id));
                db.Execute("DELETE FROM my_list WHERE id = ?", SQLValue.T(list.Id));
            }
        }
        foreach (var list in lists)
        {
            string? created = keepingOthers ? null : existing.GetValueOrDefault(list.Id);
            if (created is null)
            {
                var date = Max(DateTimeOffset.UtcNow, last.AddSeconds(1));
                if (keepingOthers) date = last.AddSeconds(1);
                last = date;
                created = UserTime.String(date);
            }
            db.Execute("INSERT INTO my_list VALUES (?, ?, ?, ?)", SQLValue.T(list.Id), SQLValue.T(list.Name), SQLValue.T(list.Description), SQLValue.T(created));
            var pos = 0;
            void Add(List<CatalogLists.Item>? items, string? group, string? sub)
            {
                foreach (var item in items ?? [])
                {
                    db.Execute("INSERT INTO my_list_item VALUES (?, ?, ?, ?, ?)", SQLValue.T(list.Id), SQLValue.I(pos), SQLValue.T(item.Id), SQLValue.T(group), SQLValue.T(sub));
                    pos++;
                }
            }
            Add(list.Items, null, null);
            foreach (var group in list.Groups ?? [])
            {
                Add(group.Items, group.Name, null);
                foreach (var sub in group.Groups ?? []) Add(sub.AllItems.Count == 0 ? null : sub.Items ?? sub.AllItems, group.Name, sub.Name);
            }
        }
        createdAt = last;
    }

    private static DateTimeOffset Max(DateTimeOffset a, DateTimeOffset b) => a >= b ? a : b;

    // Attempts

    /// Records every session in History as an attempt, new ones only. The files stay where they are.
    public void IndexAttempts(List<SessionHistoryEntry> history, Dictionary<string, string>? former = null)
    {
        if (!User.CanWrite || User.Database is not { } db) return;
        try { db.Transaction(() => Index(history, former ?? [], db)); } catch { }
    }

    internal static void Index(List<SessionHistoryEntry> history, Dictionary<string, string> former, SQLiteDatabase db)
    {
        var resolved = UserStore.Resolve(former);
        foreach (var entry in history)
        {
            var id = entry.Record.SessionID.ToString().ToLowerInvariant();
            var kind = RawEnum.Of(entry.Kind);
            var ended = entry.Outcome?.EndedAt ?? entry.Practice?.EndedAt;
            var format = entry.Record.BuildFormat is { } build ? RawEnum.Of(build) : entry.Record.CodebaseFormat is { } codebase ? RawEnum.Of(codebase) : null;
            db.Execute("""
                INSERT INTO attempt (session_id, question_id, kind, started_at, ended_at, outcome, path, format) VALUES (?, ?, ?, ?, ?, ?, ?, ?)
                ON CONFLICT(session_id) DO UPDATE SET kind = excluded.kind, ended_at = excluded.ended_at, outcome = excluded.outcome, question_id = excluded.question_id, format = excluded.format
                """,
                SQLValue.T(id), SQLValue.T(resolved.GetValueOrDefault(entry.Problem.Id) ?? entry.Problem.Id), SQLValue.T(kind),
                SQLValue.T(UserTime.String(entry.Record.StartedAt)), SQLValue.T(ended is { } e ? UserTime.String(e) : null),
                SQLValue.T(OutcomeWord(entry)), SQLValue.T("sessions/" + Path.GetFileName(entry.Directory)), SQLValue.T(format));
        }
    }

    /// The format of the newest attempt on a question that has one: where its page starts.
    public BuildFormat? LastBuildFormat(string question)
    {
        if (User.Database is not { } db) return null;
        string? word;
        try { word = db.ScalarText("SELECT format FROM attempt WHERE question_id = ? AND format IS NOT NULL ORDER BY started_at DESC LIMIT 1", SQLValue.T(question)); }
        catch { return null; }
        return word is null ? null : RawEnum.Parse<BuildFormat>(word);
    }

    /// The word an attempt's row keeps for how a session ended.
    internal static string? OutcomeWord(SessionHistoryEntry entry)
    {
        if (entry.Practice is { } practice)
        {
            if (practice.FinalTally is not { } run) return "attempted";
            return run.Total > 0 && run.Passed == run.Total ? "passed" : "failed";
        }
        if (entry.Record.Kind == SessionKind.Learn) return entry.Outcome is null ? null : "learned";
        if (entry.Record.Kind == SessionKind.Help) return entry.Outcome is null ? null : "helped";
        if (entry.Outcome is not { } outcome) return null;
        return outcome.Overall is { } overall ? RawEnum.Of(overall) : "ended";
    }

    // Helpers

    /// A goal's day is the calendar day the person picked, in their own time zone, and comes back as the start of that day there.
    public static string DayString(DateTimeOffset date, TimeZoneInfo? zone = null)
    {
        var local = TimeZoneInfo.ConvertTime(date, zone ?? TimeZoneInfo.Local);
        return string.Create(CultureInfo.InvariantCulture, $"{local.Year:D4}-{local.Month:D2}-{local.Day:D2}");
    }

    public static DateTimeOffset? Day(string text, TimeZoneInfo? zone = null)
    {
        var parts = text.Split('-', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => int.TryParse(p, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var n) ? n : (int?)null)
            .OfType<int>().ToList();
        if (parts.Count != 3) return null;
        zone ??= TimeZoneInfo.Local;
        try
        {
            var midnight = new DateTime(parts[0], parts[1], parts[2], 0, 0, 0, DateTimeKind.Unspecified);
            // A day whose midnight a clock change skipped starts an hour later.
            if (zone.IsInvalidTime(midnight)) midnight = midnight.AddHours(1);
            return new DateTimeOffset(midnight, zone.GetUtcOffset(midnight));
        }
        catch (ArgumentOutOfRangeException)
        {
            return null;
        }
    }

    private static void Log(string message) => Console.Error.WriteLine("user.db: " + message);
}
