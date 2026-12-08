namespace OpenGrind.Session;

/// A story you tell: what was happening, what you did, what came of it. Written once, used on any question it fits.
public sealed record Story
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string Situation { get; set; }
    public string Action { get; set; }
    public string Result { get; set; }
    /// Theme ids from the catalog. A story is suggested on questions that share one.
    public List<string> Themes { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public Story(
        string title, string? id = null, string situation = "", string action = "", string result = "", List<string>? themes = null,
        DateTimeOffset? createdAt = null, DateTimeOffset? updatedAt = null)
    {
        Id = id ?? Guid.NewGuid().ToString().ToUpperInvariant();
        Title = title; Situation = situation; Action = action; Result = result;
        Themes = themes ?? [];
        CreatedAt = createdAt ?? DateTimeOffset.UtcNow;
        UpdatedAt = updatedAt ?? CreatedAt;
    }

    /// Nothing written yet in the three parts.
    public bool IsBlank => new[] { Situation, Action, Result }.All(text => text.Trim().Length == 0);

    /// Swift's synthesized `==`: the themes by content.
    public bool Equals(Story? other) =>
        other is not null && Id == other.Id && Title == other.Title && Situation == other.Situation && Action == other.Action && Result == other.Result &&
        Themes.SequenceEqual(other.Themes) && CreatedAt == other.CreatedAt && UpdatedAt == other.UpdatedAt;

    public override int GetHashCode() => HashCode.Combine(Id, Title, Situation, Action, Result);
}

/// Where stories live. The data layer's `UserStore` keeps them in user.db (until it does, `RoomsMemoryStore` holds them).
public interface IStoryStoring
{
    /// When a story was last put on each question that has one.
    Dictionary<string, DateTimeOffset> StoryDates() => [];
    List<Story> AllStories();
    /// Inserts a story or replaces the one with the same id, with its themes.
    void Save(Story story);
    /// Removes a story, its themes and its uses.
    void Delete(string storyID);
    void Attach(string storyID, string questionID, DateTimeOffset at);
    void Detach(string storyID, string questionID);
    /// `(story id, question id)` for every use.
    List<(string StoryID, string QuestionID)> Uses();
}

/// Your stories and where they are used. A story is saved once and attached to as many questions as it fits; changing it
/// changes it everywhere, since a question points at the story and holds no copy.
public sealed class StoryBook
{
    public IStoryStoring Store { get; }
    private readonly Func<DateTimeOffset> now;

    public StoryBook(IStoryStoring store, Func<DateTimeOffset>? now = null)
    {
        Store = store; this.now = now ?? (() => DateTimeOffset.UtcNow);
    }

    /// Newest change first.
    public List<Story> Stories() =>
        Store.AllStories().OrderByDescending(s => s.UpdatedAt).ThenByDescending(s => s.Id, StringComparer.Ordinal).ToList();

    public Story Save(string title, string situation, string action, string result, List<string>? themes = null)
    {
        var story = new Story(
            title.Trim(), situation: situation, action: action, result: result, themes: (themes ?? []).Distinct().ToList(), createdAt: now());
        Store.Save(story);
        return story;
    }

    /// Replaces a story's text; its id, its uses and its creation date stay.
    public Story Update(Story story)
    {
        story = story with { Themes = story.Themes.Distinct().ToList(), UpdatedAt = now() };
        Store.Save(story);
        return story;
    }

    public void Delete(Story story) => Store.Delete(story.Id);

    public void Attach(Story story, string questionID) => Store.Attach(story.Id, questionID, now());
    public void Detach(Story story, string questionID) => Store.Detach(story.Id, questionID);

    /// The stories you have attached to this question.
    public List<Story> Stories(string answering)
    {
        var ids = Store.Uses().Where(u => u.QuestionID == answering).Select(u => u.StoryID).ToHashSet();
        return Stories().Where(s => ids.Contains(s.Id)).ToList();
    }

    /// The questions this story answers.
    public List<string> Questions(Story story) =>
        Store.Uses().Where(u => u.StoryID == story.Id).Select(u => u.QuestionID).Order(StringComparer.Ordinal).ToList();

    /// Stories that could answer a question with these themes and are not attached yet: most shared themes first, then the
    /// story used on fewest questions (so a rarely used one is offered before the one you always reach for), then newest.
    public List<Story> Suggestions(List<string> forThemes, string questionID)
    {
        var wanted = forThemes.ToHashSet();
        var uses = Store.Uses();
        var attached = uses.Where(u => u.QuestionID == questionID).Select(u => u.StoryID).ToHashSet();
        var useCount = uses.GroupBy(u => u.StoryID).ToDictionary(g => g.Key, g => g.Count());
        return Stories()
            .Select(story => (Story: story, Shared: attached.Contains(story.Id) ? 0 : wanted.Intersect(story.Themes).Count()))
            .Where(x => x.Shared > 0)
            .OrderByDescending(x => x.Shared)
            .ThenBy(x => useCount.GetValueOrDefault(x.Story.Id))
            .ThenByDescending(x => x.Story.UpdatedAt)
            .ThenByDescending(x => x.Story.Id, StringComparer.Ordinal)
            .Select(x => x.Story)
            .ToList();
    }
}
