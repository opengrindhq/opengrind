namespace OpenGrind.Session;

/// A story being written or changed and not saved yet: what a person typed in its four fields.
public sealed record StoryDraft
{
    public string Title { get; set; } = "";
    public string Situation { get; set; } = "";
    public string Action { get; set; } = "";
    public string Result { get; set; } = "";

    public StoryDraft(string title = "", string situation = "", string action = "", string result = "")
    {
        Title = title; Situation = situation; Action = action; Result = result;
    }

    /// Nothing written in the three parts (a name alone is not a story).
    public bool IsEmpty => Situation.Length == 0 && Action.Length == 0 && Result.Length == 0;
}

/// Which story a draft belongs to.
public enum StoryDraftKind
{
    /// A story not written yet, on a question (the target is the question).
    New,
    /// A change to a saved story (the target is the story).
    Edit,
}

/// Where unsaved stories wait between visits (`story_draft` in user.db), one draft to a kind and target.
public interface IStoryDraftStoring
{
    StoryDraft? KeptStoryDraft(StoryDraftKind kind, string target);
    void SaveStoryDraft(StoryDraft draft, StoryDraftKind kind, string target, DateTimeOffset at);
    /// Forgets the draft; none kept is no error.
    void ClearStoryDraft(StoryDraftKind kind, string target);
}
