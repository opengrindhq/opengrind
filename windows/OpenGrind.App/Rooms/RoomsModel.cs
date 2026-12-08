using OpenGrind.Session;

namespace OpenGrind.App;

/// What a story's page and a card's panel share: the story question on screen with your stories for it, and every card's latest
/// mark. Both categories are in Explore like the others; a story opens as a page (`StoryPage`) and a card in a panel
/// beside its list (`CardPanel`). The engines are in OpenGrind.Session.
public sealed class RoomsModel : Observable
{
    private string? problem;
    public string? Problem
    {
        get => problem;
        private set => Set(ref problem, value);
    }

    // A story question

    private StoryQuestion? story;
    public StoryQuestion? Story
    {
        get => story;
        private set => Set(ref story, value);
    }

    private string? missingStory;
    /// The story question asked for isn't in the catalog.
    public string? MissingStory
    {
        get => missingStory;
        private set => Set(ref missingStory, value);
    }

    private List<Story> attached = [];
    public List<Story> Attached
    {
        get => attached;
        private set { attached = value; Changed(nameof(Attached)); }
    }

    private List<Story> suggestions = [];
    public List<Story> Suggestions
    {
        get => suggestions;
        private set { suggestions = value; Changed(nameof(Suggestions)); }
    }

    private List<Story> myStories = [];
    public List<Story> MyStories
    {
        get => myStories;
        private set { myStories = value; Changed(nameof(MyStories)); }
    }

    private StoryWritten? written;
    /// The first story just saved on the question on screen, for the page's card; null once it is dismissed or the page moves on.
    public StoryWritten? Written
    {
        get => written;
        private set
        {
            if (written == value) return;
            written = value;
            WrittenDrawn = false;
            Changed(nameof(Written));
        }
    }

    /// The card has drawn its moment, so coming back to the page doesn't play it again.
    public bool WrittenDrawn { get; set; }

    private HashSet<string> questionsWithStory = [];
    /// The questions with a story of yours on them, for the rows that list them.
    public HashSet<string> QuestionsWithStory
    {
        get => questionsWithStory;
        private set
        {
            questionsWithStory = value;
            Revision += 1;
            Changed(nameof(QuestionsWithStory));
        }
    }

    private Dictionary<string, DateTimeOffset> storyDates = [];
    /// When a story was last put on each of those questions, for "when last done".
    public Dictionary<string, DateTimeOffset> StoryDates
    {
        get => storyDates;
        private set { storyDates = value; Changed(nameof(StoryDates)); }
    }

    /// Moves whenever a story or a card mark changes what counts as done.
    public int Revision { get; private set; }
    /// A story being written and not saved yet, by question, kept while the app runs and in user.db after a pause in typing, so going back
    /// and coming again, or quitting, finds it. Whoever changes one calls `KeepDraftsSoon()`.
    public Dictionary<string, StoryDraft> Drafts { get; } = [];
    /// Changes to a saved story not saved yet, by story, kept the same way.
    public Dictionary<string, Story> Edits { get; } = [];

    // Cards

    private Dictionary<string, CardMarkRecord> marks = [];
    /// Every card's latest mark.
    public Dictionary<string, CardMarkRecord> Marks
    {
        get => marks;
        private set
        {
            marks = value;
            Revision += 1;
            Changed(nameof(Marks));
        }
    }

    /// Called after a story or a mark is saved, so Explore's status column reads it again. (The Mac's `changed`: `Observable.Changed` has
    /// the name here.)
    public Action Updated { get; set; } = () => { };

    private readonly Func<IRoomsSource?> source;
    private readonly Func<ICardMarkStoring> store;
    /// Where unsaved stories wait between visits; null keeps them only while the app runs.
    private readonly Func<IStoryDraftStoring?> draftStore;
    /// What the store holds of `Drafts` and `Edits` (an edit as its four fields), so a pause in typing writes only what changed.
    private readonly Dictionary<string, StoryDraft> keptDrafts = [];
    private readonly Dictionary<string, StoryDraft> keptEdits = [];
    /// The questions and stories whose draft the store has been asked for, so a draft cleared by saving is not read back.
    private readonly HashSet<string> draftsRead = [];
    private readonly HashSet<string> editsRead = [];
    private CancellationTokenSource? keepTask;
    /// The time a draft is kept at. Tests replace it.
    public Func<DateTimeOffset> Now { get; set; } = () => DateTimeOffset.UtcNow;

    /// `source` is the catalog (null while it is not open); every question's page is in it, so reading never waits on the network. `store`
    /// keeps stories as well as marks (`IStoryStoring`), as user.db and the memory store both do: C# has no type for both at once.
    /// `draftStore` defaults to `store` when that keeps drafts too, as user.db and the memory store do.
    public RoomsModel(Func<IRoomsSource?> source, Func<ICardMarkStoring> store, Func<IStoryDraftStoring?>? draftStore = null)
    {
        this.source = source;
        this.store = store;
        this.draftStore = draftStore ?? (() => this.store() as IStoryDraftStoring);
    }

    private IStoryStoring StoryStore => store() as IStoryStoring ?? throw new InvalidOperationException("This store keeps no stories.");

    /// Reads the marks again; call when the catalog or user.db changes.
    public void Reload()
    {
        try
        {
            Marks = store().AllMarks();
            StoryDates = StoryStore.StoryDates();
            QuestionsWithStory = [.. StoryStore.Uses().Select(u => u.QuestionID)];
        }
        catch (Exception e) { Fail(e); }
    }

    private void Fail(Exception error)
    {
        Problem = $"Could not read your saved data: {error.Message}";
        Log.Error($"rooms: {error}");
    }

    private void FailToSave(Exception error)
    {
        Problem = $"Could not save that: {error.Message}";
        Log.Error($"rooms: {error}");
    }

    // Stories

    /// Your stories with a question each is used on, for the search box. A story used on none has no page to open.
    public List<(Story Story, string Question)> StoriesInUse()
    {
        List<Story> stories;
        List<(string StoryID, string QuestionID)> uses;
        try
        {
            stories = new StoryBook(StoryStore).Stories();
            uses = StoryStore.Uses();
        }
        catch { return []; }
        var first = new Dictionary<string, string>();
        foreach (var use in uses) first.TryAdd(use.StoryID, use.QuestionID);
        return [.. stories.Where(s => first.ContainsKey(s.Id)).Select(s => (s, first[s.Id]))];
    }

    public Task OpenStory(string id)
    {
        // The same question again (Back to it): its stories may have changed on another question's page.
        if (Story?.Id == id)
        {
            try { RefreshStories(); } catch (Exception e) { Fail(e); }
            return Task.CompletedTask;
        }
        Problem = null;
        Story = null;
        Written = null;
        MissingStory = null;
        Attached = [];
        Suggestions = [];
        if (source() is not { } catalog) { MissingStory = id; return Task.CompletedTask; }
        try
        {
            Story = catalog.Story(id);
        }
        catch (Exception e)
        {
            MissingStory = id;
            Log.Error($"rooms: no story question {id}: {e}");
            return Task.CompletedTask;
        }
        ReadDraft(id);
        try { RefreshStories(); } catch (Exception e) { Fail(e); }
        return Task.CompletedTask;
    }

    private void RefreshStories()
    {
        if (Story is not { } question) return;
        var book = new StoryBook(StoryStore);
        Attached = book.Stories(answering: question.Id);
        foreach (var saved in Attached) ReadEdit(saved);
        Suggestions = book.Suggestions(question.Themes, question.Id);
        MyStories = book.Stories();
        try { StoryDates = StoryStore.StoryDates(); } catch { }
        var with = new HashSet<string>(questionsWithStory);
        var changed = Attached.Count == 0 ? with.Remove(question.Id) : with.Add(question.Id);
        if (changed) QuestionsWithStory = with;
    }

    /// Saves a new story and uses it on the open question. False when it couldn't be saved: the page keeps what was typed. The first story on a
    /// question puts up the page's card (`Written`); a change saved later doesn't.
    public bool SaveNewStory(string title, string situation, string action, string result)
    {
        if (Story is not { } question) return false;
        Problem = null;
        var first = Attached.Count == 0;
        try
        {
            var book = new StoryBook(StoryStore);
            var made = book.Save(title.Length == 0 ? question.Title : title, situation, action, result, question.Themes);
            book.Attach(made, question.Id);
            Drafts.Remove(question.Id);
            KeepDraftsNow();
            RefreshStories();
            if (first) Written = SolveMoment.StoryWrittenOf(question.Id, made.Title, situation, action, result, MyStories.Count, Uses(made));
            Updated();
            return true;
        }
        catch (Exception e)
        {
            FailToSave(e);
            return false;
        }
    }

    /// The story's card goes, and the story under it comes back to full.
    public void DismissWritten() => Written = null;

    /// True when it was saved; the page says so only then.
    public bool Update(Story story)
    {
        Problem = null;
        try
        {
            new StoryBook(StoryStore).Update(story);
            Edits.Remove(story.Id);
            KeepDraftsNow();
            RefreshStories();
            return true;
        }
        catch (Exception e)
        {
            FailToSave(e);
            return false;
        }
    }

    public void Attach(Story story)
    {
        if (Story is not { } current) return;
        Problem = null;
        try { new StoryBook(StoryStore).Attach(story, current.Id); RefreshStories(); Updated(); }
        catch (Exception e) { FailToSave(e); }
    }

    public void Detach(Story story)
    {
        if (Story is not { } current) return;
        Problem = null;
        Edits.Remove(story.Id);
        Written = null;
        KeepDraftsNow();
        try { new StoryBook(StoryStore).Detach(story, current.Id); RefreshStories(); Updated(); }
        catch (Exception e) { FailToSave(e); }
    }

    /// How many questions a story is on, for the question before it is deleted.
    public int Uses(Story story)
    {
        try { return StoryStore.Uses().Count(u => u.StoryID == story.Id); }
        catch { return 0; }
    }

    /// Deletes a story, from every question it is on.
    public void Delete(Story story)
    {
        Problem = null;
        try
        {
            new StoryBook(StoryStore).Delete(story);
            Edits.Remove(story.Id);
            Written = null;
            KeepDraftsNow();
            // It may have been on other questions, and `RefreshStories` only updates the one on screen.
            QuestionsWithStory = [.. StoryStore.Uses().Select(u => u.QuestionID)];
            RefreshStories();
            Updated();
        }
        catch (Exception e)
        {
            FailToSave(e);
        }
    }

    // Drafts

    /// The draft kept for a question's story, once, when its page opens: what is in memory is newer and stays.
    private void ReadDraft(string id)
    {
        if (!draftsRead.Add(id) || Drafts.ContainsKey(id) || draftStore() is not { } drafts) return;
        StoryDraft? kept;
        try { kept = drafts.KeptStoryDraft(StoryDraftKind.New, id); } catch { return; }
        if (kept is null) return;
        Drafts[id] = kept;
        keptDrafts[id] = kept;
    }

    /// The change kept for a saved story, once: the story as saved with the kept fields in place.
    private void ReadEdit(Story saved)
    {
        if (!editsRead.Add(saved.Id) || Edits.ContainsKey(saved.Id) || draftStore() is not { } drafts) return;
        StoryDraft? kept;
        try { kept = drafts.KeptStoryDraft(StoryDraftKind.Edit, saved.Id); } catch { return; }
        if (kept is null) return;
        keptEdits[saved.Id] = kept;
        var story = StoryWith(saved, kept);
        if (DraftOf(story) != DraftOf(saved)) Edits[saved.Id] = story;
    }

    public static StoryDraft DraftOf(Story story) => new(story.Title, story.Situation, story.Action, story.Result);

    public static Story StoryWith(Story saved, StoryDraft draft) =>
        saved with { Title = draft.Title, Situation = draft.Situation, Action = draft.Action, Result = draft.Result };

    /// Keeps the drafts a moment after the last change to one.
    public void KeepDraftsSoon()
    {
        keepTask?.Cancel();
        var cancel = new CancellationTokenSource();
        keepTask = cancel;
        _ = KeepDraftsAfter(cancel.Token);
    }

    private async Task KeepDraftsAfter(CancellationToken token)
    {
        try { await Task.Delay(TimeSpan.FromMilliseconds(400), token); } catch (OperationCanceledException) { return; }
        if (token.IsCancellationRequested) return;
        KeepDraftsNow();
    }

    /// Writes what changed in the drafts and clears what was saved or dropped. Leaving the page and quitting come here; so does a story's
    /// save, before the page reads the drafts again.
    public void KeepDraftsNow()
    {
        keepTask?.Cancel();
        keepTask = null;
        if (draftStore() is not { } drafts) return;
        var wanted = Edits.ToDictionary(e => e.Key, e => DraftOf(e.Value));
        Sync(Drafts, keptDrafts, StoryDraftKind.New, drafts);
        Sync(wanted, keptEdits, StoryDraftKind.Edit, drafts);
    }

    private void Sync(Dictionary<string, StoryDraft> wanted, Dictionary<string, StoryDraft> kept, StoryDraftKind kind, IStoryDraftStoring drafts)
    {
        foreach (var (target, draft) in wanted.ToList())
        {
            if (kept.TryGetValue(target, out var known) && known == draft) continue;
            try { drafts.SaveStoryDraft(draft, kind, target, Now()); kept[target] = draft with { }; }
            catch (Exception e) { Log.Error($"rooms: draft not kept: {e}"); }
        }
        foreach (var target in kept.Keys.Where(t => !wanted.ContainsKey(t)).ToList())
        {
            try { drafts.ClearStoryDraft(kind, target); kept.Remove(target); }
            catch (Exception e) { Log.Error($"rooms: draft not cleared: {e}"); }
        }
    }

    // Cards

    /// A card as published, answer included: the panel shows the answer only once it is revealed.
    public OpenGrind.Session.Card? Card(string id)
    {
        try { return source()?.Card(id); }
        catch { return null; }
    }

    /// Saves how well you knew a card. True when it was saved; the page moves on only then.
    public bool Mark(CardMark mark, string card, DateTimeOffset? at = null)
    {
        Problem = null;
        var when = at ?? DateTimeOffset.UtcNow;
        try
        {
            store().SetMark(mark, card, when);
            var next = new Dictionary<string, CardMarkRecord>(marks)
            {
                [card] = new CardMarkRecord(card, mark, when, (marks.GetValueOrDefault(card)?.Seen ?? 0) + 1),
            };
            Marks = next;
            Updated();
            return true;
        }
        catch (Exception e)
        {
            FailToSave(e);
            return false;
        }
    }
}

/// The questions a page steps through, each once and in order: a round's questions.
public sealed class QuestionDeck : IEquatable<QuestionDeck>
{
    /// Where a page keeps its deck's token (`AppModel.OpenQuestion`).
    public const string MemoKey = "deck";

    public List<string> Ids { get; }
    /// What is being gone through, when it has a name: a round, a list.
    public string? Title { get; set; }
    /// The question's page shows where it is in the deck. A list's does not: there, only a finished practice steps on.
    public bool ShowsBar { get; set; } = true;
    /// Each question's number on a list with no sections, and the largest. The rows show these numbers whatever the filters hide,
    /// so where they exist the counter says them too: a deck holds only the rows the filters leave, and its own count would put a second number
    /// beside the row's.
    public Dictionary<string, int> Places { get; } = [];
    public int PlaceCount { get; }

    /// The deck always holds `current`: a list that lost it since shows the question alone. `placeCount` is for a deck made again from a kept
    /// one, whose places are only its own questions'.
    public QuestionDeck(IEnumerable<string> ids, string current, string? title = null, bool showsBar = true, Dictionary<string, int>? places = null, int? placeCount = null)
    {
        var seen = new HashSet<string>();
        var unique = ids.Where(seen.Add).ToList();
        Ids = unique.Contains(current) ? unique : [current];
        Title = title;
        ShowsBar = showsBar;
        if (places is { Count: > 0 })
        {
            var held = Ids.ToHashSet();
            foreach (var (id, place) in places) if (held.Contains(id)) Places[id] = place;
            PlaceCount = placeCount ?? places.Values.Max();
        }
    }

    public int? Position(string id) => Ids.IndexOf(id) is >= 0 and var i ? i : null;

    /// Where a question is, as its counter says it: "9 of 140", the number its row shows, on a numbered list; its place among the deck's
    /// questions otherwise.
    public (int Place, int Count)? Counter(string id)
    {
        if (Places.TryGetValue(id, out var place)) return (place, PlaceCount);
        return Position(id) is { } at ? (at + 1, Ids.Count) : null;
    }

    public string? Before(string id) => Position(id) is { } i and > 0 ? Ids[i - 1] : null;

    public string? After(string id) => Position(id) is { } i && i + 1 < Ids.Count ? Ids[i + 1] : null;

    /// What comes after `id` that is still to do, going round to the start: null once nothing else is.
    public string? NextToDo(string id, Func<string, bool> isToDo)
    {
        if (Position(id) is not { } index) return null;
        return Ids.Skip(index + 1).Concat(Ids.Take(index)).FirstOrDefault(isToDo);
    }

    public bool Equals(QuestionDeck? other) =>
        other is not null && Ids.SequenceEqual(other.Ids) && Title == other.Title && ShowsBar == other.ShowsBar && PlaceCount == other.PlaceCount
        && Places.Count == other.Places.Count && Places.All(p => other.Places.TryGetValue(p.Key, out var v) && v == p.Value);

    public override bool Equals(object? obj) => Equals(obj as QuestionDeck);

    public override int GetHashCode() => HashCode.Combine(Ids.Count, Title, ShowsBar, PlaceCount);
}
