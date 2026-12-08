using System.Text.Json;
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session;

/// Stories, their uses, card marks, custom tests and unsaved story drafts in user.db, through the data layer's own handle (`UserStore`): the tables come from `formats/user.sql` with the rest of the schema,
/// every write is one transaction, and nothing is written while saving is paused (a newer app made the file, an upgrade failed, no room). Reads
/// work whenever the file is open.
public sealed class UserRoomsStorage(UserStore user) : IStoryStoring, ICardMarkStoring, ICustomTestStoring, IStoryDraftStoring
{
    private SQLiteDatabase Writable() => user.CanWrite && user.Database is { } db ? db : throw new UserProgressError.SavingPaused();

    // MARK: Stories

    public List<Story> AllStories()
    {
        var stories = new List<Story>();
        if (user.Database is not { } db) return stories;
        var themes = new Dictionary<string, List<string>>();
        db.ForEachRow("SELECT story_id, theme_id FROM story_theme ORDER BY theme_id", row =>
        {
            if (!themes.TryGetValue(row.Text(0), out var list)) themes[row.Text(0)] = list = [];
            list.Add(row.Text(1));
        });
        db.ForEachRow("SELECT id, title, situation, action, result, created_at, updated_at FROM story", row =>
            stories.Add(new Story(
                row.Text(1), id: row.Text(0), situation: row.Text(2), action: row.Text(3), result: row.Text(4),
                themes: themes.GetValueOrDefault(row.Text(0)) ?? [], createdAt: UserTime.Date(row.Text(5)) ?? DateTimeOffset.UnixEpoch,
                updatedAt: UserTime.Date(row.Text(6)) ?? DateTimeOffset.UnixEpoch)));
        return stories;
    }

    public void Save(Story story)
    {
        var db = Writable();
        db.Transaction(() =>
        {
            db.Execute("""
                INSERT INTO story (id, title, situation, action, result, created_at, updated_at) VALUES (?, ?, ?, ?, ?, ?, ?)
                ON CONFLICT(id) DO UPDATE SET title = excluded.title, situation = excluded.situation, action = excluded.action,
                  result = excluded.result, updated_at = excluded.updated_at
                """, SQLValue.T(story.Id), SQLValue.T(story.Title), SQLValue.T(story.Situation), SQLValue.T(story.Action), SQLValue.T(story.Result),
                SQLValue.T(UserTime.String(story.CreatedAt)), SQLValue.T(UserTime.String(story.UpdatedAt)));
            db.Execute("DELETE FROM story_theme WHERE story_id = ?", SQLValue.T(story.Id));
            foreach (var theme in story.Themes.Distinct().Order(StringComparer.Ordinal))
                db.Execute("INSERT INTO story_theme (story_id, theme_id) VALUES (?, ?)", SQLValue.T(story.Id), SQLValue.T(theme));
            return 0;
        });
    }

    public void Delete(string storyID)
    {
        var db = Writable();
        db.Transaction(() =>
        {
            // Spelled out, so it does not depend on the connection enforcing foreign keys.
            db.Execute("DELETE FROM story_use WHERE story_id = ?", SQLValue.T(storyID));
            db.Execute("DELETE FROM story_theme WHERE story_id = ?", SQLValue.T(storyID));
            db.Execute("DELETE FROM story_draft WHERE kind = 'edit' AND target = ?", SQLValue.T(storyID));
            db.Execute("DELETE FROM story WHERE id = ?", SQLValue.T(storyID));
            return 0;
        });
    }

    public void Attach(string storyID, string questionID, DateTimeOffset at)
    {
        var db = Writable();
        db.Transaction(() =>
        {
            db.Execute("""
                INSERT OR IGNORE INTO story_use (story_id, question_id, at)
                SELECT id, ?, ? FROM story WHERE id = ?
                """, SQLValue.T(questionID), SQLValue.T(UserTime.String(at)), SQLValue.T(storyID));
            return 0;
        });
    }

    public void Detach(string storyID, string questionID)
    {
        var db = Writable();
        db.Transaction(() =>
        {
            db.Execute("DELETE FROM story_use WHERE story_id = ? AND question_id = ?", SQLValue.T(storyID), SQLValue.T(questionID));
            return 0;
        });
    }

    public List<(string StoryID, string QuestionID)> Uses()
    {
        var uses = new List<(string, string)>();
        if (user.Database is not { } db) return uses;
        db.ForEachRow("SELECT story_id, question_id FROM story_use ORDER BY story_id, question_id", row => uses.Add((row.Text(0), row.Text(1))));
        return uses;
    }

    public Dictionary<string, DateTimeOffset> StoryDates()
    {
        var dates = new Dictionary<string, DateTimeOffset>();
        if (user.Database is not { } db) return dates;
        db.ForEachRow("SELECT question_id, max(at) FROM story_use GROUP BY question_id", row =>
            dates[row.Text(0)] = UserTime.Date(row.Text(1)) ?? DateTimeOffset.MinValue);
        return dates;
    }

    // MARK: Card marks

    public Dictionary<string, CardMarkRecord> AllMarks()
    {
        var marks = new Dictionary<string, CardMarkRecord>();
        if (user.Database is not { } db) return marks;
        db.ForEachRow("SELECT question_id, mark, seen, at FROM card_mark", row =>
        {
            if (CardMarkExtensions.FromRawValue(row.Text(1)) is not { } mark) return;
            marks[row.Text(0)] = new CardMarkRecord(row.Text(0), mark, UserTime.Date(row.Text(3)) ?? DateTimeOffset.UnixEpoch, row.Int(2));
        });
        return marks;
    }

    public void SetMark(CardMark mark, string questionID, DateTimeOffset at)
    {
        var db = Writable();
        db.Transaction(() =>
        {
            db.Execute("""
                INSERT INTO card_mark (question_id, mark, seen, at) VALUES (?, ?, 1, ?)
                ON CONFLICT(question_id) DO UPDATE SET mark = excluded.mark, seen = seen + 1, at = excluded.at
                """, SQLValue.T(questionID), SQLValue.T(mark.RawValue), SQLValue.T(UserTime.String(at)));
            return 0;
        });
    }

    // MARK: Custom tests

    public List<CustomTest> CustomTests(string question)
    {
        if (user.Database is not { } db) return [];
        string? text = null;
        db.ForEachRow("SELECT tests FROM custom_test WHERE question_id = ?", [SQLValue.T(question)], row => text = row.Text(0));
        return text is null ? [] : JsonSerializer.Deserialize(text, CoreJson.Default.CustomTestList) ?? [];
    }

    public void SaveCustomTests(List<CustomTest> tests, string question, DateTimeOffset at)
    {
        var db = Writable();
        var text = JsonSerializer.Serialize(tests, CoreJson.Default.CustomTestList);
        db.Transaction(() =>
        {
            if (tests.Count == 0)
            {
                db.Execute("DELETE FROM custom_test WHERE question_id = ?", SQLValue.T(question));
            }
            else
            {
                db.Execute("""
                    INSERT INTO custom_test (question_id, tests, at) VALUES (?, ?, ?)
                    ON CONFLICT(question_id) DO UPDATE SET tests = excluded.tests, at = excluded.at
                    """, SQLValue.T(question), SQLValue.T(text), SQLValue.T(UserTime.String(at)));
            }
            return 0;
        });
    }

    // MARK: Story drafts

    private static string KindName(StoryDraftKind kind) => kind == StoryDraftKind.New ? "new" : "edit";

    public StoryDraft? KeptStoryDraft(StoryDraftKind kind, string target)
    {
        if (user.Database is not { } db) return null;
        StoryDraft? draft = null;
        db.ForEachRow("SELECT title, situation, action, result FROM story_draft WHERE kind = ? AND target = ?", [SQLValue.T(KindName(kind)), SQLValue.T(target)],
            row => draft = new StoryDraft(row.Text(0), row.Text(1), row.Text(2), row.Text(3)));
        return draft;
    }

    public void SaveStoryDraft(StoryDraft draft, StoryDraftKind kind, string target, DateTimeOffset at)
    {
        var db = Writable();
        db.Transaction(() =>
        {
            db.Execute("""
                INSERT INTO story_draft (kind, target, title, situation, action, result, at) VALUES (?, ?, ?, ?, ?, ?, ?)
                ON CONFLICT(kind, target) DO UPDATE SET title = excluded.title, situation = excluded.situation, action = excluded.action,
                  result = excluded.result, at = excluded.at
                """, SQLValue.T(KindName(kind)), SQLValue.T(target), SQLValue.T(draft.Title), SQLValue.T(draft.Situation), SQLValue.T(draft.Action),
                SQLValue.T(draft.Result), SQLValue.T(UserTime.String(at)));
            return 0;
        });
    }

    public void ClearStoryDraft(StoryDraftKind kind, string target)
    {
        var db = Writable();
        db.Transaction(() =>
        {
            db.Execute("DELETE FROM story_draft WHERE kind = ? AND target = ?", SQLValue.T(KindName(kind)), SQLValue.T(target));
            return 0;
        });
    }
}
