using OpenGrind.Core;

namespace OpenGrind.Session;

/// Stories, their uses and card marks kept in memory. It stands in for user.db until the data layer's `UserStore` implements
/// `IStoryStoring` and `ICardMarkStoring` on its own handle (user.db has one owner); the tests use it for the same reason.
/// Nothing here survives a restart.
public sealed class RoomsMemoryStore : IStoryStoring, ICardMarkStoring, ICustomTestStoring, IStoryDraftStoring
{
    private readonly Lock gate = new();
    private readonly Dictionary<string, Story> stories = [];
    private readonly List<(string StoryID, string QuestionID)> used = [];
    private readonly Dictionary<string, DateTimeOffset> usedAt = [];
    private readonly Dictionary<string, CardMarkRecord> marks = [];
    private readonly Dictionary<string, List<CustomTest>> custom = [];
    private readonly Dictionary<string, StoryDraft> storyDrafts = [];

    public List<Story> AllStories()
    {
        lock (gate) return [.. stories.Values];
    }

    public void Save(Story story)
    {
        lock (gate) stories[story.Id] = story;
    }

    public void Delete(string storyID)
    {
        lock (gate)
        {
            stories.Remove(storyID);
            storyDrafts.Remove($"edit:{storyID}");
            used.RemoveAll(u => u.StoryID == storyID);
        }
    }

    public void Attach(string storyID, string questionID, DateTimeOffset at)
    {
        lock (gate)
        {
            if (!stories.ContainsKey(storyID) || used.Any(u => u.StoryID == storyID && u.QuestionID == questionID)) return;
            used.Add((storyID, questionID));
            usedAt[questionID] = usedAt.TryGetValue(questionID, out var known) && known > at ? known : at;
        }
    }

    public Dictionary<string, DateTimeOffset> StoryDates()
    {
        lock (gate) return usedAt.Where(p => used.Any(u => u.QuestionID == p.Key)).ToDictionary(p => p.Key, p => p.Value);
    }

    public void Detach(string storyID, string questionID)
    {
        lock (gate) used.RemoveAll(u => u.StoryID == storyID && u.QuestionID == questionID);
    }

    public List<(string StoryID, string QuestionID)> Uses()
    {
        lock (gate)
        {
            return used.OrderBy(u => u.StoryID, StringComparer.Ordinal).ThenBy(u => u.QuestionID, StringComparer.Ordinal).ToList();
        }
    }

    public Dictionary<string, CardMarkRecord> AllMarks()
    {
        lock (gate) return new Dictionary<string, CardMarkRecord>(marks);
    }

    public void SetMark(CardMark mark, string questionID, DateTimeOffset at)
    {
        lock (gate) marks[questionID] = new CardMarkRecord(questionID, mark, at, (marks.GetValueOrDefault(questionID)?.Seen ?? 0) + 1);
    }

    public List<CustomTest> CustomTests(string question)
    {
        lock (gate) return custom.TryGetValue(question, out var tests) ? [.. tests] : [];
    }

    public void SaveCustomTests(List<CustomTest> tests, string question, DateTimeOffset at)
    {
        lock (gate)
        {
            if (tests.Count == 0) custom.Remove(question);
            else custom[question] = [.. tests];
        }
    }

    // MARK: Story drafts

    public StoryDraft? KeptStoryDraft(StoryDraftKind kind, string target)
    {
        lock (gate) return storyDrafts.TryGetValue(DraftKey(kind, target), out var draft) ? draft with { } : null;
    }

    public void SaveStoryDraft(StoryDraft draft, StoryDraftKind kind, string target, DateTimeOffset at)
    {
        lock (gate) storyDrafts[DraftKey(kind, target)] = draft with { };
    }

    public void ClearStoryDraft(StoryDraftKind kind, string target)
    {
        lock (gate) storyDrafts.Remove(DraftKey(kind, target));
    }

    private static string DraftKey(StoryDraftKind kind, string target) => $"{(kind == StoryDraftKind.New ? "new" : "edit")}:{target}";
}
