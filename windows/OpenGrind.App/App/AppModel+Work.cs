// Ported in part: everything but `LibraryPlace.listWorkedIn`; navigation reads the list worked in from the path itself.
using System.Globalization;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

public sealed partial class AppModel
{
    private (int Revision, HashSet<string> Ids)? questionIdsCache;

    /// Every question the catalog has, read once per catalog revision.
    private HashSet<string> QuestionIds
    {
        get
        {
            if (questionIdsCache is { } cached && cached.Revision == CatalogRevision) return cached.Ids;
            var ids = (Repo?.QuestionCategories() ?? []).Keys.ToHashSet();
            questionIdsCache = (CatalogRevision, ids);
            return ids;
        }
    }

    /// How many questions a list has, once each, among those the catalog has: the one number every "N questions" shows.
    public int QuestionCount(ListView view)
    {
        var known = QuestionIds;
        return view.Items.Select(i => i.Id).Distinct().Count(known.Contains);
    }

    // What you have done

    private Dictionary<string, DateTimeOffset> storyDates = [];
    private Dictionary<string, CardMarkRecord> cardMarks = [];
    private (int Marks, int Rooms, int History, WorkFacts Facts)? workFactsMemo;
    private int roomsRevision;

    internal Dictionary<string, DateTimeOffset> StoryDates => storyDates;
    internal Dictionary<string, CardMarkRecord> CardMarks => cardMarks;

    /// Stories and card marks, read from user.db when it opens. The Windows rooms read them again when they change them.
    internal void ReadRooms()
    {
        if (ProgressStore is not { } store) return;
        storyDates = store.StoryDates();
        Rooms.Reload();
    }

    /// What you have done, read once from History, your marks, your stories and your cards, so a page never scans them row by row.
    public WorkFacts WorkFacts
    {
        get
        {
            if (workFactsMemo is { } memo && memo.Marks == marksRevision && memo.Rooms == roomsRevision && memo.History == historyRevision) return memo.Facts;
            var facts = new WorkFacts(History, progress.Marks, storyDates, cardMarks);
            workFactsMemo = (marksRevision, roomsRevision, historyRevision, facts);
            return facts;
        }
    }

    public QuestionStatus Status(string id) => WorkFacts.Status(id);

    // Pins

    public bool IsPinned(string company) => progress.PinnedCompanies.Contains(company);

    /// The pinned companies by name, wherever they are shown: pins are kept without an order, so none is made up that would change after a restart.
    public List<string> PinnedCompaniesByName => [.. progress.PinnedCompanies.OrderBy(CompanyName, StringComparer.CurrentCultureIgnoreCase)];

    // The goal

    public LocalProgress.GoalType? GoalForCompany(string company) => progress.Goal is { } goal && goal.Company == company ? goal : null;

    /// Whether this role and level at the company is the goal.
    public bool IsGoal(string company, string? family, string? band) =>
        progress.Goal is { } goal && goal.Company == company && goal.Family == family && goal.Band == band;

    /// The goal's list, when it has one the catalog knows.
    public ListView? GoalList => progress.Goal?.List is { } id ? List(id) : null;

    // What counts as done, by kind

    private (int Revision, Dictionary<string, WorkKind> Kinds)? workKindsMemo;

    /// Every catalog question's kind, read once per catalog.
    private Dictionary<string, WorkKind> WorkKindsOfCatalog
    {
        get
        {
            if (workKindsMemo is { } memo && memo.Revision == CatalogRevision) return memo.Kinds;
            var kinds = Repo?.WorkKinds() ?? [];
            workKindsMemo = (CatalogRevision, kinds);
            return kinds;
        }
    }

    private (int Revision, Dictionary<string, string> Rounds)? questionRoundsMemo;

    /// The round of `HomeFile` each catalog question belongs to, read once per catalog as the kinds are.
    public Dictionary<string, string> RoundsOfCatalog
    {
        get
        {
            if (questionRoundsMemo is { } memo && memo.Revision == CatalogRevision) return memo.Rounds;
            if (Repo is not { } repo) return [];
            var rounds = repo.QuestionRounds();
            questionRoundsMemo = (CatalogRevision, rounds);
            return rounds;
        }
    }

    private (int Revision, Dictionary<string, CatalogRepository.QuestionTraitsType> Traits)? questionTraitsMemo;

    /// Every catalog question's difficulty and whether it can be the interview, read once per catalog as the kinds are.
    private Dictionary<string, CatalogRepository.QuestionTraitsType> QuestionTraitsOfCatalog
    {
        get
        {
            if (questionTraitsMemo is { } memo && memo.Revision == CatalogRevision) return memo.Traits;
            var traits = Repo?.QuestionTraits() ?? [];
            questionTraitsMemo = (CatalogRevision, traits);
            return traits;
        }
    }

    /// A question's difficulty, for a filter over a whole list; null for one the catalog doesn't have.
    public Difficulty? RowDifficulty(string id) => QuestionTraitsOfCatalog.TryGetValue(id, out var t) ? t.Difficulty : null;

    /// Whether a question opens Learn and Interview.
    public bool OpensLessons(string id) => QuestionTraitsOfCatalog.TryGetValue(id, out var t) && t.OpensLessons;

    /// Whether a question can be the timed interview.
    public bool CanBeInterview(string id) => QuestionTraitsOfCatalog.TryGetValue(id, out var t) && t.CanBeInterview;

    /// A question's kind; null for one not in the catalog.
    public WorkKind? WorkKindOf(string id) => WorkKindsOfCatalog.TryGetValue(id, out var kind) ? kind : null;

    /// The one count of a list: done and total, as a whole and by kind. Every page that counts reads this.
    public WorkTally Tally(ListView view, CatalogLists.Tier? tier = null)
    {
        var kinds = WorkKindsOfCatalog;
        return WorkTally.Of(
            view.Items.Where(i => tier is null || i.ResolvedTier == tier).Select(i => i.Id),
            id => kinds.TryGetValue(id, out var k) ? k : null,
            WorkFacts);
    }

    // The goal

    /// The goal has no list to show. Never while the catalog is still opening: a curated list can't be found until it is.
    public bool GoalNeedsAList => progress.Goal is not null && GoalList is null && !IsCatalogOpening;

    /// What the goal is called: its title, else its list's name as the list's page shows it, else its company's, so an old goal saved without
    /// a title still has a name. A title that is only the list's full name is the list's name too.
    public string GoalName(LocalProgress.GoalType goal)
    {
        var view = goal.List is { } id ? List(id) : null;
        if (goal.Title.Length > 0 && goal.Title != view?.Name && goal.Title != (goal.List is { } was ? HomeFile.Shared.Lists.GetValueOrDefault(was)?.Formerly : null)) return goal.Title;
        if (view is not null) return ShortName(view);
        if (goal.Title.Length > 0) return goal.Title;
        if (goal.Company is { } company) return CompanyName(company);
        return "Your goal";
    }

    /// How far along the goal is; null with no goal or no list yet.
    public WorkTally? GoalTally => GoalList is { } list ? Tally(list) : null;

    /// The list something works through when it needs one: the goal's, else the last one you worked in, else the first pinned.
    public ListView? WorkingList
    {
        get
        {
            if (GoalList is { } goal) return goal;
            if (progress.LastList is { } id && List(id) is { } last) return last;
            return progress.PinnedLists.Select(List).OfType<ListView>().FirstOrDefault();
        }
    }

    /// The pinned lists the sidebar shows as rows: the goal's own list is the goal tile, so it isn't drawn twice.
    public List<ListView> SidebarPinnedLists => [.. progress.PinnedLists.Where(id => id != progress.Goal?.List).Select(List).OfType<ListView>()];

    /// Sets the one goal, replacing any other.
    public void SetGoal(string title, string? list, DateTimeOffset? date = null, string? company = null, string? family = null, string? band = null)
    {
        UpdateProgress(p => p with { Goal = new LocalProgress.GoalType(title.Trim(), date, company, family, band, list) });
    }

    /// Makes a list of any kind the goal. A goal that keeps its list keeps its company, role and level, and so does one getting its first list.
    public void SetGoalOn(string listID, string title, DateTimeOffset? date = null, bool isFirstList = false)
    {
        var plan = PlanParts(listID);
        var kept = progress.Goal?.List == listID || isFirstList ? progress.Goal : null;
        SetGoal(title, listID, date, plan?.Company ?? kept?.Company, plan?.Family ?? kept?.Family, plan?.Band ?? kept?.Band);
    }

    /// Whether a list can be offered as the goal: it has questions to work through. The goal's own list stays on offer, emptied or not, so its
    /// name and date can still be changed.
    public bool CanBeGoal(ListView view) => progress.Goal?.List == view.Id || QuestionCount(view) > 0;

    /// The goal that would go if `listID` became the goal. Null when nothing is chosen, when there is no goal, and when `listID` is the goal's
    /// own list, which is only an edit.
    public LocalProgress.GoalType? GoalReplacedBy(string? listID) =>
        listID is not null && progress.Goal is { } goal && goal.List != listID ? goal : null;

    /// Whether the goal sheet, opened on `preselected`, is changing the goal rather than offering another list in its place.
    public bool IsChangingGoal(string? openedOn) => progress.Goal is { } goal && goal.List == openedOn;

    /// Whether the goal sheet offers Clear goal: whenever it is titled Change goal, from wherever it was opened.
    public bool GoalCanBeCleared => progress.Goal is not null;

    /// Whether the goal sheet is giving a goal without a list a new one (Choose a list), which keeps the goal. The goal may never have had one,
    /// or the catalog may have retired it.
    public bool GivesGoalItsFirstList(string? openedOn) =>
        progress.Goal is { } goal && GoalList is null && (openedOn is null || openedOn == goal.List);

    /// What the goal sheet says before you confirm: null when the goal stays on its list or there is none to lose. A name that stays means the
    /// goal is moving to another list, not going, so the words say that and what it stops being tied to.
    public string? GoalNote(string? openedOn, string? chosen, string name)
    {
        if (GivesGoalItsFirstList(openedOn) || chosen is null || GoalReplacedBy(chosen) is not { } goal) return null;
        var old = GoalName(goal);
        var @new = name.Trim();
        var listName = List(chosen)?.Name ?? @new;
        if (@new != old || old == listName) return GoalWords.Replacing(old, @new);
        var lostCompany = goal.Company is { } company && PlanParts(chosen)?.Company != company ? CompanyName(company) : null;
        return GoalWords.Moving(old, listName, lostCompany);
    }

    /// Whether some choice in the goal sheet could bring `GoalNote`, so the sheet keeps room for it.
    public bool GoalNoteCanAppear(string? openedOn) => progress.Goal is not null && !GivesGoalItsFirstList(openedOn);

    /// Clear goal, wherever it is offered, asks first: the goal's name and date can't be got back.
    public void AskToClearGoal()
    {
        if (progress.Goal is null || ProgressIsReadOnly) return;
        AsksToClearGoal = true;
    }

    /// No goal: the list it pointed at is the one you were working in, and its page stays as it is. With its list gone there is nothing to
    /// show there, so it goes to Home.
    public void ClearGoal()
    {
        var onGoalPage = GoalList is null && progress.Goal?.List is { } id && Path.Count > 0 && Path[^1] is Route.List last && last.Id == id;
        var lastList = progress.Goal?.List is { } kept && List(kept) is not null ? kept : progress.LastList;
        UpdateProgress(p => p with { Goal = null, LastList = lastList });
        if (onGoalPage) Show(Section.Home);
    }

    // Pins

    public bool IsPinnedList(string id) => progress.PinnedLists.Contains(id);

    // Lists of your own

    private List<string> ListNames(string? except) => [.. AllLists.Where(l => l.Id != except).Select(l => l.Name)];

    /// Whether another list already has this name, whatever its case.
    public bool IsListNameTaken(string name, string? except = null) => ListNames(except).Any(n => ListMaking.SameName(n, name));

    /// Whether a list can be given this name now: something is typed, no other list has it, and lists can be changed.
    public bool CanUseListName(string name, string? except = null)
    {
        var trimmed = name.Trim();
        return trimmed.Length > 0 && !IsListNameTaken(trimmed, except) && !ProgressIsReadOnly;
    }

    /// Whether a company's list can be made with what is in its name field. An empty field takes the suggested name, numbered if it is taken,
    /// so only a name that was typed can clash.
    public bool CanCreateList(string typed) => !IsListNameTaken(typed) && !ProgressIsReadOnly;

    /// `wanted`, numbered if another list has it.
    public string UniqueListName(string wanted, string? except = null) => ListMaking.UniqueName(wanted, ListNames(except));

    public string NewListID(string name)
    {
        var slug = ProblemLibrary.Slug(name);
        var baseID = slug.Length == 0 ? "my-list" : "my-" + slug;
        var id = baseID;
        var n = 2;
        while (progress.MyLists.Any(l => l.Id == id)) { id = $"{baseID}-{n}"; n += 1; }
        return id;
    }

    /// The tracks a list can be made from, each with its question count.
    public List<CatalogRepository.Track> ListSourceTracks => [.. (Repo?.Tracks() ?? []).Where(t => t.Count > 0)];

    /// A source as it stands now, in the order its page shows it.
    public ListMaking.Source? ListSourceNow(ListSource source)
    {
        switch (source)
        {
            case ListSource.Track track:
                return Repo?.TrackSource(track.Id);
            case ListSource.List list:
                if (List(list.Id) is not { } view) return null;
                return new ListMaking.Source(view.Name, [.. Placements(view).Select(p => (p.Item, p.Groups))]);
            default:
                return null;
        }
    }

    /// Reads every question's category once and answers by name, as Explore shows it. One lookup for one action, never one per row.
    public Func<string, string?> QuestionCategoryName()
    {
        var names = new Dictionary<string, string>();
        foreach (var category in Repo?.Categories() ?? []) names.TryAdd(category.Id, category.Name);
        var categories = Repo?.QuestionCategories() ?? [];
        return id => categories.TryGetValue(id, out var category) && names.TryGetValue(category, out var name) ? name : null;
    }

    /// A list of any kind as a new list of yours, with its sections. The id of the copy, or null if the list couldn't be read.
    public string? DuplicateList(string id, string name)
    {
        if (ListSourceNow(new ListSource.List(id)) is not { } source) return null;
        return MakeList(UniqueListName(name), [source]);
    }

    /// One new list of yours from several sources. A question in two of them is in it once.
    public string? CombineLists(List<ListSource> picks, string name)
    {
        if (name.Trim().Length == 0) return null;
        var sources = picks.Select(ListSourceNow).OfType<ListMaking.Source>().ToList();
        if (sources.Count == 0) return null;
        return MakeList(UniqueListName(name), sources, QuestionCategoryName());
    }

    /// The same, and the goal too when that was asked and the new list has questions to work through.
    public string? CombineLists(List<ListSource> picks, string name, bool makeGoal, DateTimeOffset? date)
    {
        if (CombineLists(picks, name) is not { } id) return null;
        if (makeGoal && List(id) is { } view && CanBeGoal(view)) SetGoalOn(id, view.Name, date);
        return id;
    }

    /// Where making a list ends up: on its page, which is the Goal page when the list became the goal. `goalWas` is the goal's list before it
    /// was made: a goal moved off the page on screen takes that page's place, as Set a goal's does.
    public void ShowMade(string listID, string? goalWas)
    {
        if (progress.Goal?.List == listID) ShowGoalPage(goalWas); else Open(new Route.List(listID));
    }

    /// How many questions these picks make together, how many are repeats that appear once, and what combining them does to their sections.
    /// `addingTo` is the list of yours they would go into.
    public (int Questions, int Repeats, string? Note) CombineTally(List<ListSource> picks, string? addingTo = null)
    {
        var sources = picks.Select(ListSourceNow).OfType<ListMaking.Source>().ToList();
        var target = addingTo is { } id ? progress.MyLists.FirstOrDefault(l => l.Id == id) : null;
        var tally = ListMaking.Tally(sources, target);
        return (tally.Questions, tally.Repeats, ListMaking.CombineNote(sources, target, sources.Count == 0 ? null : QuestionCategoryName()));
    }

    private string MakeList(string name, List<ListMaking.Source> sources, Func<string, string?>? categoryOf = null)
    {
        var id = NewListID(name);
        var made = ListMaking.Adding(sources, new CatalogLists.List(id, name, CatalogLists.Kind.Mine, ""), categoryOf);
        UpdateProgress(p => p with { MyLists = [.. p.MyLists, made] });
        return id;
    }

    // MARK: - A company's questions as a list

    /// What "Create a list" and "Make this my goal" on a company's page start from. Null with no catalog.
    public CompanyListDraft? CompanyListDraft(string id, string? family, string? band, bool makeGoal = false)
    {
        if (Repo is not { } repo) return null;
        var sections = WorkKindWords.Sections(repo.Categories(), repo.CompanyQuestionCounts(id, family, band));
        var ladder = repo.Ladder(id).FirstOrDefault(e => e.Family.Id == family);
        var level = ladder.Family is { } found ? ladder.Rungs.FirstOrDefault(r => r.Band == band)?.Label ?? found.Name : "";
        var atLevel = sections.FirstOrDefault()?.Categories.FirstOrDefault() is { } category && repo.CompanyQuestions(id, category, family, band, limit: 1).AtLevel;
        return new CompanyListDraft(id, CompanyName(id), family, band, level, atLevel, sections, makeGoal);
    }

    /// The list a company's page makes: its questions as they stand now, a section for each kind of work, in one change to your lists.
    /// With `makeGoal` it is also the goal, which remembers the company, role and level it came from.
    public string CreateList(CompanyListDraft draft, string typed, bool makeGoal, DateTimeOffset? date)
    {
        var sections = draft.Sections.Select(section => (section.Name, Questions: section.Categories.SelectMany(category =>
            Repo?.CompanyQuestions(draft.Company, category, draft.Family, draft.Band, limit: null).Rows.Select(r => r.Id) ?? []).ToList())).ToList();
        var name = draft.Name(typed);
        var id = CreateList(name, sections);
        if (makeGoal) SetGoal(List(id)?.Name ?? name, id, date, draft.Company, draft.Family, draft.Band);
        return id;
    }

    /// Copies more sources into a list of yours, on the same rules. False when it isn't yours.
    public bool AddLists(List<ListSource> picks, string id)
    {
        var index = progress.MyLists.FindIndex(l => l.Id == id);
        if (index < 0) return false;
        var grown = ListMaking.Adding([.. picks.Select(ListSourceNow).OfType<ListMaking.Source>()], progress.MyLists[index], QuestionCategoryName());
        UpdateProgress(p => p with { MyLists = [.. p.MyLists.Select((l, i) => i == index ? grown : l)] });
        return true;
    }
}
