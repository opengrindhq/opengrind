// Ported in part: the whole of Explore's state, filters, order and lists, with the card panel's deck.
using OpenGrind.Session;

namespace OpenGrind.App;

/// What narrows and orders Explore's list, and how far down it was. A place on the trail keeps this, so that a card opened from outside,
/// which puts Explore on the card's own track, doesn't lose the list you left.
public sealed record ExploreChoices(
    string Category, string? Track, int? Level, CatalogRepository.ExploreQuery.StatusType Status, CatalogRepository.CompanyRow? Company, string Search,
    bool WithAIOnly, bool WithLessonsOnly, ExploreModel.ColumnType Column, bool Reversed, bool ColumnChosen, double Scrolled)
{
    /// The same rows in the same order, however far down.
    public bool IsSameList(ExploreChoices other) => (other with { Scrolled = Scrolled }) == this;
}

/// The subject each category with a column of subjects was last on: a preference of this PC, kept across launches. Without `Defaults` (any
/// launch on a data folder of its own, so every tour) it lasts only as long as the model.
public sealed record ExploreSubjectMemory(LocalDefaults? Defaults = null)
{
    /// The PC's own preferences for a launch on the standard data folder, and nothing for any other.
    public static ExploreSubjectMemory ForData(string root, LocalDefaults settings)
    {
        var standard = OpenGrind.Runner.DataHome.Root;
        var same = string.Equals(System.IO.Path.GetFullPath(root).TrimEnd('\\'), System.IO.Path.GetFullPath(standard).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase);
        return new ExploreSubjectMemory(same ? settings : null);
    }

    public Dictionary<string, string> Load() => Defaults is null ? [] : new Dictionary<string, string>(Defaults.ExploreSubjects);

    public void Save(Dictionary<string, string> subjects)
    {
        if (Defaults is null) return;
        Defaults.ExploreSubjects = new Dictionary<string, string>(subjects);
        Defaults.Save();
    }
}

/// Part of a column of subjects: a name, when the column has groups, and its subjects.
public sealed record ExploreSubjectGroup(string? Name, List<CatalogRepository.Track> Subjects)
{
    public string Id => Name ?? "";
}

/// Explore's state: which category, track and filters, the order, and the list of matching ids. It lives as long as the app, so leaving
/// Explore and coming back keeps the place, the filters and the scroll. Rows aren't held here: the table asks for them near the screen.
public sealed partial class ExploreModel : Observable
{
    public enum ColumnType
    {
        /// `MostAsked` is the default order. No column title shows it: the title row names it (`OrderNote`).
        Title, Level, LastAsked, MostAsked,
    }

    public const string CodebaseCategory = "debug-review";
    /// The cards you have marked, on their own and in the order they come back.
    public const string ReviewTrack = "review";
    public const string CardsCategory = "fundamentals";

    private string category = "dsa";
    public string Category
    {
        get => category;
        set
        {
            var old = category;
            category = value;
            if (value != old) CategoryChanged(old);
        }
    }

    private string? track;
    public string? Track
    {
        get => track;
        set
        {
            var old = track;
            track = value;
            RememberSubject();
            if (value != old) Reload(resetScroll: true);
        }
    }

    private int? level;
    /// 1 easy, 2 medium, 3 hard (hard takes in expert).
    public int? Level
    {
        get => level;
        set { var old = level; level = value; if (value != old) Reload(resetScroll: true); }
    }

    private CatalogRepository.ExploreQuery.StatusType status = new CatalogRepository.ExploreQuery.StatusType.Any();
    public CatalogRepository.ExploreQuery.StatusType Status
    {
        get => status;
        set { var old = status; status = value; if (value != old) Reload(resetScroll: true); }
    }

    private CatalogRepository.CompanyRow? company;
    public CatalogRepository.CompanyRow? Company
    {
        get => company;
        set { var old = company; company = value; if (value?.Id != old?.Id) Reload(resetScroll: true); }
    }

    private bool withAIOnly;
    /// Codebase only: just the questions that offer a With AI format. The category opens with it on, since those are what's new, and the Format filter turns it off.
    public bool WithAIOnly
    {
        get => withAIOnly;
        set { var old = withAIOnly; withAIOnly = value; if (value != old) Reload(resetScroll: true); }
    }

    /// The category has a Format filter: Codebase, whose questions may offer an AI format or not.
    public bool HasFormatFilter => Category == CodebaseCategory;

    private bool withLessonsOnly;
    /// Only questions that open Learn and Interview. Offered where some of the category's questions do and some don't (DSA and System
    /// Design today); elsewhere it filters nothing, so the menu isn't shown and the choice is ignored.
    public bool WithLessonsOnly
    {
        get => withLessonsOnly;
        set { var old = withLessonsOnly; withLessonsOnly = value; if (value != old) Reload(resetScroll: true); }
    }

    /// The category mixes questions with Learn and Interview and questions without, so the Includes menu is shown.
    public bool OffersLessonFilter { get; private set; }
    /// Whether each category mixes them, read once per catalog: it doesn't change with the other filters, so the menu never comes and goes
    /// while you narrow the list.
    private (int Revision, Dictionary<string, bool> ByCategory) lessonMix = (-1, []);

    private string search = "";
    public string Search
    {
        get => search;
        set
        {
            var old = search;
            if (value == old) return;
            search = value;
            // A new search starts at the best match, until a column is picked: one begun, or one cleared. A column picked before the search
            // began sorted the whole list, not this search.
            if (IsBlank(value) || IsBlank(old)) ColumnChosen = false;
            Reload(resetScroll: true);
        }
    }

    /// The column the list is sorted by, and whether it is turned around.
    public ColumnType Column { get; private set; } = ColumnType.MostAsked;
    public bool Reversed { get; private set; }
    /// A column title was clicked: it sorts even while searching.
    public bool ColumnChosen { get; private set; }

    /// The categories that have questions (`AppModel.ShownCategories`).
    public List<CatalogRepository.Category> Categories { get; private set; } = [];
    /// The categories have been read at least once.
    public bool CategoriesRead { get; private set; }
    /// The catalog has no questions at all, so there is nothing to browse (not a filter that matches nothing).
    public bool HasNoQuestions => CategoriesRead && Categories.Count == 0;
    public List<CatalogRepository.Track> Tracks { get; private set; } = [];

    /// The tracks that get a chip. A category's only track holds what All holds, so its chip would filter nothing.
    public static List<CatalogRepository.Track> TrackChips(List<CatalogRepository.Track> tracks, string? chosen) =>
        tracks.Count > 1 || tracks.Any(t => t.Id == chosen) ? tracks : [];

    /// All alone would be a chip that can never change anything. A category with a column of subjects has no chips.
    public bool ShowsTrackChips => !UsesSubjectColumn && ShowsTrackChipsFor(Tracks, Track);

    public static bool ShowsTrackChipsFor(List<CatalogRepository.Track> tracks, string? chosen) => chosen is not null || TrackChips(tracks, chosen).Count > 0;

    /// How many questions match.
    public int Count { get; private set; }
    /// The rooms some playable question on the list has. Random offers only these: a list of core questions has no interview.
    public HashSet<SessionKind> ListedModes { get; private set; } = [];

    private double tableWidth;
    /// The width the table lays its columns out in, so the header above it lines up.
    public double TableWidth { get => tableWidth; set => Set(ref tableWidth, value); }
    /// How many cards you have marked. None is Review with nothing in it yet.
    public int ReviewCount { get; private set; }

    public ExploreTableController Table { get; } = new();
    private readonly AppModel? app;
    private int loadedRevision = -1;
    /// Set while several filters change at once, so the list is read once at the end.
    private bool holdsReload;
    /// The ids on the list now, once something has asked. A step through cards must not read them again.
    private List<string>? listedCache;
    /// Review's order, fixed when it is opened: a card you mark stays where it is until you come back.
    private (List<long> Ids, int Catalog)? heldReview;
    public ExploreSubjectMemory SubjectMemory { get; }
    /// The subject last chosen in each category with a column. Checked against the catalog when read, not when written.
    private readonly Dictionary<string, string> rememberedSubjects;

    /// Rises on every change the screen shows: it reads the model again once.
    public event Action? Updated;
    private void Notify() => Updated?.Invoke();

    public ExploreModel(AppModel app, ExploreSubjectMemory? subjectMemory = null)
    {
        this.app = app;
        SubjectMemory = subjectMemory ?? new ExploreSubjectMemory();
        rememberedSubjects = SubjectMemory.Load();
        Table.Load = Rows;
        Table.Open = row => Open(row);
        Table.MenuForRow = MenuFor;
        // A table moved into a page that is coming up is laid out at no width for a moment: that isn't its width, and would shuffle the rows
        // above it while the page arrives.
        Table.WidthChanged = width =>
        {
            if (width <= 1 || Math.Abs(TableWidth - width) <= 0.5) return;
            TableWidth = width;
            Notify();
        };
    }

    public CatalogRepository.ExploreQuery Query
    {
        get
        {
            var query = new CatalogRepository.ExploreQuery
            {
                Category = Category,
                Track = IsReview ? null : Track,
                Status = Status,
                Company = Company?.Id,
                Search = Search,
                WithAI = HasFormatFilter && WithAIOnly,
            };
            if (OffersLessonFilter && WithLessonsOnly) query.Modes = [SessionKind.Learn, SessionKind.Interview];
            if (Level is { } l) query.Difficulties = [l == 1 ? OpenGrind.Core.Difficulty.Easy : l == 2 ? OpenGrind.Core.Difficulty.Medium : OpenGrind.Core.Difficulty.Hard];
            // Typing a search puts the best match first, unless a column was picked.
            query.Sort = SortsByBestMatch ? CatalogRepository.ExploreQuery.SortType.Relevance : Column.Sort();
            query.Reversed = Reversed;
            return query;
        }
    }

    public string CategoryName => Categories.FirstOrDefault(c => c.Id == Category)?.Name ?? "";

    /// Review is on: the marked cards, in their own order. A search looks only through them.
    public bool IsReview => Track == ReviewTrack;

    /// A column of subjects instead of chips and an All: these categories are read one subject at a time.
    public bool UsesSubjectColumn => UsesSubjectColumnFor(Category);
    public static bool UsesSubjectColumnFor(string category) => category == "system-design" || category == CardsCategory;

    /// Each subject's count under the search and the filters (a company, a difficulty, a status): what clicking it would list. Always counted
    /// the way the list is: the catalog's own number counts only a question's main topic, so Arrays said 650 over a list of 1,908 that also
    /// holds the questions with Arrays as a second topic.
    public Dictionary<string, int> FilteredCounts { get; private set; } = [];
    /// The whole category under the same search and filters, for the All chip: with Google chosen, how many of Google's questions there are.
    public int AllCount { get; private set; }
    /// The number shown beside a subject or on a chip: what clicking it would list.
    public int ShownCount(CatalogRepository.Track t) => FilteredCounts.TryGetValue(t.Id, out var n) ? n : t.Count;

    /// The tracks the column lists.
    public List<CatalogRepository.Track> Subjects => [.. Tracks.Where(t => t.Count > 0)];
    /// A catalog with no subjects in the category falls back to the whole of it, with no column.
    public bool ShowsSubjectColumn => UsesSubjectColumn && Subjects.Count > 0;
    public List<ExploreSubjectGroup> SubjectGroups => SubjectGroupsOf(Category, Subjects);
    /// Where a first visit starts: the column's top subject. Review is above it, but it is empty until you mark a card.
    public string? FirstSubject => SubjectGroups.FirstOrDefault()?.Subjects.FirstOrDefault()?.Id;
    /// The row lit in the column. A search looks only through it; the column's numbers say where else it finds something.
    public string? SelectedSubject => Track;

    /// A search that finds nothing in the subject lit but something in another, which the column's numbers show.
    public bool SearchMatchesElsewhere
    {
        get
        {
            if (!ShowsSubjectColumn || IsBlank(Search) || Count != 0) return false;
            return Subjects.Any(s => s.Id != Track && ShownCount(s) > 0);
        }
    }

    /// Cards from more than one subject on the list, which no lit row in the column names: Review. Their rows say their subject.
    public bool MixesSubjects => Kind == ExploreLayout.KindType.Cards && IsReview;
    /// Review with no card marked yet, which is a different thing from a filter emptying it.
    public bool IsReviewUnused => IsReview && ReviewCount == 0;

    /// What the table is headed with beside the column.
    public string Heading => IsReview ? "Review" : Tracks.FirstOrDefault(t => t.Id == Track)?.Name ?? CategoryName;

    /// Fundamentals' subjects under the headings they are read by. The ids come from the taxonomy, and this is how the app shows them, so it
    /// is kept here. A subject not named here joins the last group, so a new one is never out of reach.
    private static readonly (string Name, string[] Ids)[] fundamentalsGroups =
    [
        ("CS BASICS", ["os", "networks", "databases", "oop", "concepts"]),
        ("LANGUAGES", ["python", "java", "javascript", "c-cpp", "go", "kotlin", "csharp"]),
        ("WEB AND PRACTICE", ["web", "engineering"]),
        ("DATA AND ML", ["ml-theory", "stats", "data-tools"]),
    ];

    public static List<ExploreSubjectGroup> SubjectGroupsOf(string category, List<CatalogRepository.Track> tracks)
    {
        if (category != CardsCategory) return tracks.Count == 0 ? [] : [new ExploreSubjectGroup(null, tracks)];
        var named = fundamentalsGroups.SelectMany(g => g.Ids).ToHashSet();
        var others = tracks.Where(t => !named.Contains(t.Id)).ToList();
        var last = fundamentalsGroups.Length - 1;
        var groups = new List<ExploreSubjectGroup>();
        for (var index = 0; index < fundamentalsGroups.Length; index++)
        {
            var group = fundamentalsGroups[index];
            var listed = group.Ids.Select(id => tracks.FirstOrDefault(t => t.Id == id)).OfType<CatalogRepository.Track>().ToList();
            if (index == last) listed.AddRange(others);
            if (listed.Count > 0) groups.Add(new ExploreSubjectGroup(group.Name, listed));
        }
        return groups;
    }

    /// A subject chosen in the column. A search carries on in it.
    public void ChooseSubject(string id)
    {
        if (Track == id) return;
        Track = id;
    }

    private void RememberSubject()
    {
        if (!UsesSubjectColumn || Track is not { } t || rememberedSubjects.GetValueOrDefault(Category) == t) return;
        rememberedSubjects[Category] = t;
        SubjectMemory.Save(rememberedSubjects);
    }

    private bool IsSubject(string? id) => id == ReviewTrack ? Kind == ExploreLayout.KindType.Cards : Subjects.Any(s => s.Id == id);

    /// What the category's questions are answered with, which decides the columns and the filters.
    public ExploreLayout.KindType Kind => ExploreLayout.KindOf(Category);

    /// Another category: its own tracks, and no filter left over that it has no use for (a difficulty on stories, a solved status on cards,
    /// a story status on code). A company suits every kind.
    private void CategoryChanged(string old)
    {
        Batch(() =>
        {
            Track = null;
            WithAIOnly = HasFormatFilter;
            if (ExploreLayout.KindOf(old) != Kind)
            {
                Level = null;
                Status = new CatalogRepository.ExploreQuery.StatusType.Any();
                // A name sorts anything; any other order is the old kind's own or a column the new kind may not have.
                if (Column != ColumnType.Title) { Column = DefaultColumn(Kind); Reversed = false; ColumnChosen = false; }
            }
            Table.Kind = Kind;
            Table.Wide = ExploreLayout.WideOf(Category);
        });
    }

    public ExploreChoices Choices =>
        new(Category, Track, Level, Status, Company, Search, WithAIOnly, WithLessonsOnly, Column, Reversed, ColumnChosen, Table.ScrollTop);

    /// Back to a list left earlier. The list already on screen keeps its scroll and isn't read again.
    public void Restore(ExploreChoices saved)
    {
        if (saved.IsSameList(Choices)) return;
        Batch(() =>
        {
            Category = saved.Category;
            Track = saved.Track;
            Level = saved.Level;
            Status = saved.Status;
            Company = saved.Company;
            Search = saved.Search;
            WithAIOnly = saved.WithAIOnly;
            WithLessonsOnly = saved.WithLessonsOnly;
            Column = saved.Column;
            Reversed = saved.Reversed;
            ColumnChosen = saved.ColumnChosen;
        });
        Table.ScrollTop = saved.Scrolled;
    }

    /// Several changes, and the list read once after them.
    private void Batch(Action changes)
    {
        var outer = holdsReload;
        holdsReload = true;
        changes();
        holdsReload = outer;
        if (!outer) Reload(resetScroll: true);
    }

    /// A category opened from outside Explore (a card on Home): with no search, company, level or status left from before. A category with
    /// chips shows all of it; one with a column shows the subject it was last on. Codebase opens on its With AI questions.
    public void Show(string id)
    {
        Batch(() =>
        {
            ClearFilters();
            Category = id;
            WithAIOnly = HasFormatFilter;
        });
    }

    /// A round, whole, from Home: its category, on the round's own subject where it has one, with nothing narrowing it, so the list is as long
    /// as Home said.
    public void Show(HomeFile.Round round)
    {
        Batch(() =>
        {
            ClearFilters();
            Category = round.Category;
            Track = round.Track;
            WithAIOnly = false;
        });
    }

    /// The list is in best-match order: a search, and no column picked.
    public bool SortsByBestMatch => !IsBlank(Search) && !ColumnChosen;

    public static bool IsBlank(string text) => text.Trim(' ', '\t').Length == 0;

    /// Click a column's title: sort by it, turn it around if it already is, and a third click goes back to the list's own order. While the
    /// best match leads, the first click picks the column, whichever it is.
    public void Sort(ColumnType column)
    {
        if (IsReview) return;
        if (Column == column && !SortsByBestMatch)
        {
            if (Reversed) { UseDefaultOrder(); return; }
            Reversed = true;
        }
        else
        {
            Column = column;
            Reversed = false;
        }
        ColumnChosen = true;
        Reload(resetScroll: true);
    }

    /// What a column's title says it does under the pointer. The list's own order has no third state to go back to.
    public string SortHelp(ColumnType column, string name) =>
        column == DefaultColumn(Kind)
            ? $"Sort by {name}. The list starts this way. Click again to turn it around."
            : $"Sort by {name}. Click again to turn it around, and a third time to put it back.";

    /// The list's own order: most asked first, or the best match during a search.
    public void UseDefaultOrder()
    {
        Column = DefaultColumn(Kind);
        Reversed = false;
        ColumnChosen = false;
        Reload(resetScroll: true);
    }

    /// The order a list of this kind is in until a title is clicked. Cards have no reports to rank by, so they go easiest first, and that is
    /// the Difficulty title's own order: its first click turns it around rather than choosing what is already there.
    public static ColumnType DefaultColumn(ExploreLayout.KindType kind) => kind == ExploreLayout.KindType.Cards ? ColumnType.Level : ColumnType.MostAsked;

    /// The list is sorted by a column whose title the table is too narrow to show, so no arrow can say what order it is in.
    public bool SortsByHiddenColumn
    {
        get
        {
            if (Column != ColumnType.LastAsked || SortsByBestMatch || IsReview) return false;
            return !new ExploreGrid(TableWidth, Kind).Cell.ShowsLastAsked;
        }
    }

    /// The order named beside the first column's title, when no arrow says it. Stories and cards have no reports yet, so most asked would
    /// say nothing true about them.
    public string? OrderNote
    {
        get
        {
            if (SortsByBestMatch) return "best match first";
            if (SortsByHiddenColumn) return Reversed ? "asked longest ago first" : "asked most recently first";
            return Column == ColumnType.MostAsked && !Reversed && Kind == ExploreLayout.KindType.Questions ? "most asked first" : null;
        }
    }

    /// The order a column shows when it is the sort, as an arrow; none while the best match leads.
    public string? Arrow(ColumnType column)
    {
        if (Column != column || SortsByBestMatch || IsReview) return null;
        var naturallyDown = column == ColumnType.LastAsked;
        return naturallyDown != Reversed ? "↓" : "↑";
    }

    /// Reads the categories and ids again if the catalog or anyone's progress changed since.
    public void RefreshIfNeeded()
    {
        if (app is null) return;
        var revision = unchecked(app.CatalogRevision * 1_000_003 + app.StatusRevision);
        if (revision == loadedRevision) return;
        loadedRevision = revision;
        Categories = app.ShownCategories;
        CategoriesRead = true;
        if (KeepsToShownCategory()) Reload(resetScroll: false); else Notify();
    }

    /// A category with no questions isn't shown: one that had none (or lost them) gives way to the first that has some. False when that
    /// change has read the list already.
    private bool KeepsToShownCategory()
    {
        if (Categories.Count == 0 || Categories.Any(c => c.Id == Category)) return true;
        Category = Categories[0].Id;
        return false;
    }

    public void Reload(bool resetScroll)
    {
        if (holdsReload || app?.Repo is not { } repo) return;
        if (Categories.Count == 0)
        {
            Categories = app.ShownCategories;
            if (!KeepsToShownCategory()) return;
        }
        Tracks = [.. repo.Tracks().Where(t => t.CategoryID == Category)];
        OffersLessonFilter = MixesLessons(app, repo);
        FilteredCounts = Tracks.ToDictionary(t => t.Id, t =>
        {
            var each = Query;
            each.Track = t.Id;
            each.Sort = CatalogRepository.ExploreQuery.SortType.Title;
            return repo.ExploreCount(each);
        });
        var whole = Query;
        whole.Track = null;
        whole.Sort = CatalogRepository.ExploreQuery.SortType.Title;
        AllCount = repo.ExploreCount(whole);
        ReviewCount = Kind == ExploreLayout.KindType.Cards ? MarkedCards(app, repo).Count : 0;
        // A category with a column is always on one of its subjects, however it was reached. Setting the track reads the list again.
        if (UsesSubjectColumn && !IsSubject(Track))
        {
            var next = rememberedSubjects.TryGetValue(Category, out var remembered) && IsSubject(remembered) ? remembered : FirstSubject;
            if (next != Track)
            {
                Track = next;
                return;
            }
        }
        var ids = IsReview ? ReviewIDs(app, repo, resetScroll) : repo.ExploreIDs(Query);
        if (!IsReview) heldReview = null;
        Count = ids.Count;
        ListedModes = repo.ExploreModes(Query);
        // Before the rows are drawn, so they are drawn once with the columns they need.
        Table.MixesSubjects = MixesSubjects;
        Table.Kind = Kind;
        Table.Wide = ExploreLayout.WideOf(Category);
        Table.Show(ids, resetScroll);
        listedCache = null;
        SettleOpenCard(app);
        Notify();
    }

    /// The rows changed under an open card: it closes if it has gone from the list, and otherwise steps through the new order.
    private void SettleOpenCard(AppModel app)
    {
        if (app.CurrentSection != AppModel.Section.Explore || app.Path.Count > 0 || app.OpenCardID is null) return;
        app.SettleOpenCard(Kind == ExploreLayout.KindType.Cards ? ListedIDs() : [], CategoryName);
    }

    /// Some of the category's questions open Learn and Interview and some don't. Two counts over the category alone, once per catalog.
    private bool MixesLessons(AppModel app, CatalogRepository repo)
    {
        if (lessonMix.Revision != app.CatalogRevision) lessonMix = (app.CatalogRevision, []);
        if (lessonMix.ByCategory.TryGetValue(Category, out var known)) return known;
        var all = new CatalogRepository.ExploreQuery { Category = Category, Sort = CatalogRepository.ExploreQuery.SortType.Title };
        var total = repo.ExploreCount(all);
        all.Modes = [SessionKind.Learn, SessionKind.Interview];
        var taught = repo.ExploreCount(all);
        var mixes = taught > 0 && taught < total;
        lessonMix.ByCategory[Category] = mixes;
        return mixes;
    }

    /// Every marked card this category has, whatever else narrows the list.
    private List<long> MarkedCards(AppModel app, CatalogRepository repo) =>
        repo.ExploreIDs(new CatalogRepository.ExploreQuery { Category = Category, RestrictTo = [.. app.Marks.Keys] });

    /// Review: what the filters let through, Didn't know first, then Partly, then the ones you knew, each group oldest first.
    private List<long> ReviewIDs(AppModel app, CatalogRepository repo, bool reread)
    {
        if (!reread && heldReview is { } held && held.Catalog == app.CatalogRevision) return held.Ids;
        var marked = Query;
        marked.RestrictTo = [.. app.Marks.Keys];
        var rids = repo.ExploreIDs(marked);
        var ids = repo.QuestionIDs(rids);
        if (ids.Count != rids.Count) return rids;
        var ridOf = new Dictionary<string, long>();
        for (var i = 0; i < ids.Count; i++) ridOf.TryAdd(ids[i], rids[i]);
        var ordered = CardReview.Shelves(app.Marks, [.. ids]).SelectMany(s => s.Ids).Select(id => ridOf.GetValueOrDefault(id)).ToList();
        heldReview = (ordered, app.CatalogRevision);
        return ordered;
    }

    /// A card opened from outside Explore: Fundamentals on the card's own track, with nothing left from before.
    public void ShowCard(string id)
    {
        if (app is null) return;
        var main = app.Entry(id)?.Topics.FirstOrDefault()?.Split('/')[0];
        var known = app.Repo?.Tracks().Any(t => t.CategoryID == CardsCategory && t.Id == main) == true;
        Batch(() =>
        {
            ClearFilters();
            Category = CardsCategory;
            Track = known ? main : null;
        });
    }

    /// The set a card steps through here, for the set's card at its end: the subject lit in the column, and the next one down it that lists a card.
    public CardSetNaming CardSet()
    {
        if (Kind != ExploreLayout.KindType.Cards) return new CardSetNaming();
        if (IsReview) return new CardSetNaming(Heading);
        var subjects = SubjectGroups.SelectMany(g => g.Subjects).ToList();
        CardNextSet? next = null;
        var index = subjects.FindIndex(t => t.Id == Track);
        if (index >= 0 && subjects.Skip(index + 1).FirstOrDefault(t => ShownCount(t) > 0) is { } after)
            next = new CardNextSet(after.Name, () => OpenSet(after.Id));
        return new CardSetNaming(Heading, next);
    }

    /// Next set: that subject's list, with its first card you don't know yet open beside it.
    public void OpenSet(string id)
    {
        if (app is null) return;
        ChooseSubject(id);
        var ids = ListedIDs();
        if ((ids.FirstOrDefault(i => app.Rooms.Marks.GetValueOrDefault(i)?.Mark != CardMark.Knew) ?? ids.FirstOrDefault()) is not { } first) return;
        app.ShowCard(first, ids, CategoryName);
    }

    /// The card in the panel changed: its row is lit and kept in sight.
    public void PanelMoved(string? id) => Table.SetCurrent(id is null ? null : app?.Repo?.Rid(id));

    private List<CatalogRepository.ExploreRow> Rows(List<long> rids) =>
        rids.Count == 0 ? [] : app?.Repo?.ExploreRows(rids, Query) ?? [];

    /// A question opens where it is answered: its page, or a story's. A card opens beside the list, and a story steps through the stories listed.
    public void Open(CatalogRepository.ExploreRow row, bool toggles = true)
    {
        if (app is null) return;
        switch (Kind)
        {
            case ExploreLayout.KindType.Cards:
            case ExploreLayout.KindType.Stories:
                app.OpenRow(row.Id, ListedIDs(), CategoryName, toggles);
                break;
            default:
                app.OpenQuestion(row.Id);
                break;
        }
    }

    /// The questions listed now, in the list's order.
    public List<string> ListedIDs()
    {
        if (listedCache is { } cached) return cached;
        var listed = app?.Repo?.QuestionIDs(Table.Ids) ?? [];
        listedCache = listed;
        return listed;
    }

    /// What Random opened last, so that pressing it again after Back never brings the same one.
    private string? lastRandom;

    /// Random: opens one you haven't done from what the filters show, never the one just shown while there is another.
    public string? OpenRandom()
    {
        if (app is null) return null;
        var ids = ListedIDs();
        if (HomeFile.Random(ids, app.IsDone, app.OpenCardID ?? lastRandom) is not { } id) return null;
        lastRandom = id;
        if (Kind == ExploreLayout.KindType.Questions) app.OpenQuestion(id);
        else app.OpenRow(id, ids, CategoryName, toggles: false);
        return id;
    }

    /// The questions listed now, as a random pick wants them: read in one go with each row's rooms, not one read per question.
    public List<CatalogEntry> ListedEntries()
    {
        if (app?.Repo is not { } repo) return [];
        return [.. repo.Explore(Query).Select(CatalogEntry.Of)];
    }

    /// Takes off what narrows the list. A subject in the column doesn't narrow anything: there is no whole list to go back to.
    public void ClearFilters()
    {
        Batch(() =>
        {
            if (!UsesSubjectColumn) Track = null;
            Level = null;
            Status = new CatalogRepository.ExploreQuery.StatusType.Any();
            Company = null;
            Search = "";
            WithAIOnly = false;
            WithLessonsOnly = false;
        });
    }
}

public static class ExploreColumnExtensions
{
    extension(ExploreModel.ColumnType column)
    {
        public CatalogRepository.ExploreQuery.SortType Sort() => column switch
        {
            ExploreModel.ColumnType.Title => CatalogRepository.ExploreQuery.SortType.Title,
            ExploreModel.ColumnType.Level => CatalogRepository.ExploreQuery.SortType.Difficulty,
            ExploreModel.ColumnType.LastAsked => CatalogRepository.ExploreQuery.SortType.LastAsked,
            _ => CatalogRepository.ExploreQuery.SortType.TimesAsked,
        };
    }
}
