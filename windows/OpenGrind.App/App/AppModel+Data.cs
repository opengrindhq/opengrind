// Ported in part: opening the catalog from the bundled shards and user.db, a sync, the categories, companies, lists, entries and the feed the
// screens read, and what a question's page reads: its topics, evidence, sightings, page and dossier. Missing: Explore's memo,
// the outbox, your posts and the rest of AppModel+Data.swift.
using OpenGrind.Core;
using OpenGrind.Data;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

public static class CatalogEntryExtensions
{
    extension(CatalogEntry)
    {
        /// A listing entry from an Explore row: what a random pick and the tours need, with no second read.
        public static CatalogEntry Of(CatalogRepository.ExploreRow row) =>
            new(row.Id, row.Title, row.Difficulty, [row.Topic], status: row.CatalogStatus, modes: row.Modes, domain: row.Domain, category: row.Category, answer: row.Answer);
    }
}

/// What the library waits for before its pages can be read (`AppModel.CatalogWait`).
public enum CatalogWait
{
    /// catalog.db is being made from the shards that came with the app: once, and for a few seconds.
    Building,
    /// catalog.db is opening.
    Opening,
}

/// A tour's stop holding the library in a loading state (`AppModel.LoadingHold`), as a slow machine shows it.
public enum LoadingHold
{
    /// The catalog is opening: every page that reads it shows its skeleton.
    Pages,
    /// The catalog is open and a page's own read is held: a question's statement, History's list.
    Content,
    /// The question library is being made, as on a first launch.
    FirstLaunch,
}

public sealed partial class AppModel
{
    // Opening

    /// Makes catalog.db usable, from the shards that came with the app when there is no good file (a few seconds the first time), then
    /// opens it for reading.
    public async Task OpenCatalog()
    {
        try
        {
            using var stream = typeof(AppModel).Assembly.GetManifestResourceStream("formats/server.json");
            var bytes = stream is null ? null : ReadAll(stream);
            if (bytes is null || ServerConfig.Decode(bytes) is not { } server)
            {
                Log.Error("catalog.db: the app's format files are missing; opening with nothing");
                return;
            }
            var config = CatalogConfig.Standard(Options.DataRoot, server);
            var file = new CatalogFile(config);
            // The plan's address is in the pointer that came with the app, known before the catalog is made (seconds on a first launch):
            // read now, so the welcome sheet shows the plan from its first moment.
            if (pointerPlanBase is null && config.HeldPointer()?.Payload.PlanURL is { } found) NotePlanBase(found);
            // Two launches in a row that stopped early start again from the catalog that came with the app.
            var freshStart = LaunchDecision == LaunchGuard.Decision.BundledCatalog;
            IsPreparingCatalog = true;
            var ready = await Task.Run(() =>
            {
                if (freshStart) { try { System.IO.File.Delete(config.File); } catch { } }
                try { file.EnsureUsable(pagesLater: true); } catch (Exception e) { Log.Error($"catalog.db: {e.Message}"); }
                return file.IsUsable();
            });
            IsPreparingCatalog = false;
            Changed(nameof(CatalogWait));
            if (!ready) { Log.Error("catalog.db could not be made"); return; }
            var ui = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
            file.SetOnReplaced(() => ui?.TryEnqueue(() => CatalogRevision += 1));
            CatalogFile = file;
            // user.db (your pins, marks and saved posts) was opened first at launch (`StartUp`). It joins catalog reads only while it can be read.
            var user = UserStore;
            var userFile = user is { CanWrite: true } or { Mode: UserMode.ReadOnly } ? user.Config.File : null;
            Repo = new CatalogRepository(file, userFile);
            SyncClient = new SyncClient(file, new URLSessionFetcher(ClientVersion.Header), ClientVersion.Current);
            TestsCache = new TestsCache(System.IO.Path.Combine(Options.DataRoot, "tests"), new URLSessionFetcher(ClientVersion.Header));
            RepointFormerIDs();
            RefreshUpdateStatus();
            RefreshPlanBase();
            await CatalogChanged();
            // The question pages a first launch left out: seconds on a slow PC, so after the first screen, on a thread below what the person
            // is doing. Unpacking them leaves a few hundred MB the collector would keep: given back as soon as they are in.
            var fill = Task.Factory.StartNew(() =>
            {
                Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
                try
                {
                    if (!file.FillPages()) return false;
                    GC.Collect(2, GCCollectionMode.Aggressive, blocking: true, compacting: true);
                    return true;
                }
                catch (Exception e)
                {
                    Log.Error($"catalog.db: the question pages couldn't be added ({e.Message}); the next sync adds them");
                    GC.Collect(2, GCCollectionMode.Aggressive, blocking: true, compacting: true);
                    return false;
                }
            }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            PagesFill = fill;
            _ = AfterFill();
            async Task AfterFill()
            {
                if (await fill) await AfterCatalogChanged();
            }
        }
        finally
        {
            IsPreparingCatalog = false;
            IsCatalogOpening = false;
            Changed(nameof(CatalogWait));
        }
    }

    /// What the library waits for before its pages can be read: the question library being made (a first launch, a damaged file), shown by
    /// the loading orb, or the catalog opening, shown by each page's skeleton. Null once it is open.
    public CatalogWait? CatalogWait
    {
        get
        {
            if (LoadingHold == global::OpenGrind.App.LoadingHold.FirstLaunch || IsPreparingCatalog) return global::OpenGrind.App.CatalogWait.Building;
            if (LoadingHold == global::OpenGrind.App.LoadingHold.Pages || IsCatalogOpening) return global::OpenGrind.App.CatalogWait.Opening;
            return null;
        }
    }

    /// Waits for the question pages a first launch adds after its first screen; at once on any other launch.
    public async Task PagesReady()
    {
        if (PagesFill is { } fill) await fill;
    }

    /// Progress under an id a merged question used to have moves to the question that stayed, now and after every sync.
    private void RepointFormerIDs()
    {
        if (Repo is not { } repo || UserStore is not { CanWrite: true } user || ProgressStore is not { } store) return;
        var former = repo.FormerIDs();
        if (former.Count == 0) return;
        var moved = 0;
        try { moved = user.Repoint(former); } catch (Exception e) { Log.Error($"user.db: {e.Message}"); }
        if (moved == 0) return;
        // What was just read is what is saved: there is nothing to write back.
        var loaded = store.Load();
        lastSavedProgress = loaded;
        Progress = loaded;
        StatusRevision += 1;
    }

    private static byte[] ReadAll(Stream stream)
    {
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        return copy.ToArray();
    }

    /// The tests the questions run against, kept on this PC (Settings → Account & data). Null until the catalog is open.
    public TestsCache? TestsCache { get; private set; }

    /// Where shards and tests are served from: the signed pointer's `shardBase`.
    public string ShardBase => SyncClient?.CurrentPointer()?.Payload.ShardBase ?? ServerFile.DefaultBaseURL.AbsoluteUri;

    /// Whether this launch checks the server for a newer catalog.
    public bool SyncsCatalog => SyncClient is not null && LaunchDecision == LaunchGuard.Decision.Normal;

    /// Asks the server for a newer catalog. A sync never blocks a page: every page reads the copy on this PC.
    public async Task SyncCatalog()
    {
        // The first sync would apply the same pages again from the bundle: it starts once they are in.
        await PagesReady();
        if (!SyncsCatalog || SyncClient is null || CatalogSync is CatalogSyncState.Syncing) return;
        CatalogSync = new CatalogSyncState.Syncing();
        LastSyncAttempt = DateTimeOffset.Now;
        SyncOutcome outcome;
        try { outcome = await Task.Run(SyncClient.Sync); } catch (Exception e) { outcome = new SyncOutcome.ApplyFailed(1, e.Message); }
        var after = CatalogSyncState.After(outcome, DateTimeOffset.Now);
        CatalogSync = after.State;
        CatalogUnreachable = !after.Reached;
        Changed(nameof(CatalogUnreachable));
        // The pointer may have brought the plan's address, or an update to offer.
        RefreshPlanBase();
        RefreshUpdateStatus();
        // The account's answer changes by itself only while a post or flag waits for the server (AccountCheck).
        if (Account is not null && AccountCheck.IsDue(LastAccountCheck, AccountIsWaiting, DateTimeOffset.Now)) _ = RefreshAccount();
        if (outcome is SyncOutcome.Updated or SyncOutcome.Rebuilt) await AfterCatalogChanged();
    }

    private async Task AfterCatalogChanged()
    {
        await CatalogChanged();
        RepointFormerIDs();
        await ReloadHistory();
    }

    /// Screens read the catalog again, then the system design list. A screen that fails to redraw is logged and doesn't keep the list
    /// from loading: it was left empty for the session when a question page's rebuild threw.
    private async Task CatalogChanged()
    {
        try { CatalogRevision += 1; }
        catch (Exception e) { Log.Error($"A screen couldn't redraw for the catalog's change: {e.Message}"); }
        await SystemDesign.Load(Repo);
    }

    // Lookups

    public string TopicGroupName(string topic) => Repo?.TopicGroupName(topic) ?? topic;

    /// Reports of one question, as the question page and Explore's filters read them.
    public QuestionEvidence? QuestionEvidenceFor(string id)
    {
        if (Repo?.Facts(id) is not { } facts || facts.IsEmpty) return null;
        var companies = new Dictionary<string, QuestionEvidence.CompanyCount>();
        foreach (var c in facts.Companies.Where(c => c.Total > 0))
        {
            companies[c.Id] = new QuestionEvidence.CompanyCount(
                c.Total, c.LastOn is { } on ? EvidenceDate.Parse(on) : null, c.Months,
                new Dictionary<string, int> { ["6mo"] = c.Last6mo, ["12mo"] = c.Last12mo, ["all"] = c.Total });
        }
        var months = new Dictionary<string, int>();
        foreach (var (month, n) in facts.Months) months[month] = months.GetValueOrDefault(month) + n;
        return new QuestionEvidence(
            facts.Total, facts.LastOn is { } last ? EvidenceDate.Parse(last) : null, months, companies,
            new Dictionary<string, int> { ["90d"] = facts.Last90d, ["6mo"] = facts.Last6mo, ["12mo"] = facts.Last12mo, ["all"] = facts.Total });
    }

    /// The companies a question is linked to, likeliest first, as the Asked at tab reads them. Off the UI thread, so a story or a card is
    /// up before this is back.
    public async Task<AskedAtRead> AskedAt(string id)
    {
        if (Repo is not { } repo) return new AskedAtRead(id, []);
        var companies = await Task.Run(() => repo.Facts(id)?.Companies ?? []);
        return new AskedAtRead(id, companies);
    }

    /// A question's sightings. One that came from a post links to it only when the post can be opened: the catalog keeps it. (Your own
    /// posts aren't on Windows yet.)
    public async Task<List<Sighting>> Sightings(string id, bool fetch = true)
    {
        if (Repo is not { } repo) return [];
        return await Task.Run(() => repo.Sightings(id).Select(row => new Sighting(
            row.Company, EvidenceDate.Parse(row.On) ?? DateTimeOffset.MinValue, row.PostID is null ? "month" : (row.On.Length > 7 ? "day" : "month"),
            round: row.Stage, level: row.Band, location: row.Location, variant: row.Variant,
            experience: row.PostID is { } post && row.PostKept ? post : null)).ToList());
    }

    // Pages and dossiers

    /// Every question has its page on this PC, so reading never waits on the network. What a room needs beyond it, a design question's
    /// nothing and a code question's hidden tests, is fetched by `LoadDossier`.
    public Task EnsureQuestion(string id) => Task.CompletedTask;

    /// The question as published (statement, editorial, solutions). Reads the page in catalog.db.
    public async Task<CatalogQuestion> LoadCatalogQuestion(string id, bool fetch = true)
    {
        await PagesReady();
        if (Repo is not { } repo) throw new ProblemLibraryError.NotFound(id);
        return await Task.Run(() => repo.CatalogQuestionFor(id, null));
    }

    /// Questions whose hidden tests couldn't be fetched (offline, say): their dossier has the examples only, and Practice says so.
    public HashSet<string> TestsMissing { get; } = [];

    /// The whole dossier: the catalog's page, and for one with a code judge its hidden tests, fetched once (`fetch`) and then kept. Offline
    /// without them the dossier has the examples only, and `TestsMissing` says so. A system design question's is its interview dossier.
    public async Task<ProblemDossier> LoadDossier(string id, bool fetch = true)
    {
        await PagesReady();
        if (Repo is not { } repo || Entry(id) is not { } entry) throw new ProblemLibraryError.NotFound(id);
        if (entry.Domain == "system-design")
        {
            var design = await Task.Run(() => repo.SystemDesignQuestionFor(id));
            return design.InterviewDossier(SystemDesign.TrackName(design.Track)) ?? throw new ProblemLibraryError.NotFound(id);
        }
        byte[]? tests = null;
        if (entry.HasCodeJudge && repo.TestsFile(id) is { } file && TestsCache is { } cache)
        {
            if (fetch)
            {
                try
                {
                    tests = await cache.Tests(file.Hash, ShardBase, [file.Hash]);
                    TestsMissing.Remove(id);
                }
                catch (Exception e)
                {
                    TestsMissing.Add(id);
                    Log.Error($"Hidden tests for {id}: {e.Message}");
                }
            }
            else
            {
                tests = await Task.Run(() => cache.Read(file.Hash));
            }
        }
        var question = await Task.Run(() => repo.CatalogQuestionFor(id, tests));
        return question.Dossier();
    }

    // Companies

    private (int Revision, List<CompanyBrowse.Entry> Rows)? allCompanyEntriesCache;
    private (int Revision, List<CompanyBrowse.Entry> Rows)? companiesWithQuestionsCache;
    private (int Revision, Dictionary<CompanyBrowse.Order, List<CompanyBrowse.Entry>> Rows) companyOrdersCache = (-1, []);
    private (int Revision, string Query, List<CompanyBrowse.Entry> Rows)? companyMatchesCache;

    public List<CompanyBrowse.Entry> AllCompanyEntries
    {
        get
        {
            if (allCompanyEntriesCache is { } cached && cached.Revision == CatalogRevision) return cached.Rows;
            var rows = (Repo?.Companies() ?? []).Select(c => new CompanyBrowse.Entry(c.Id, c.Name, c.Questions, c.Reports)).ToList();
            allCompanyEntriesCache = (CatalogRevision, rows);
            return rows;
        }
    }

    /// The companies that have questions, for the Companies page and the sidebar's count. Made once per catalog revision.
    public List<CompanyBrowse.Entry> CompaniesWithQuestions
    {
        get
        {
            if (companiesWithQuestionsCache is { } cached && cached.Revision == CatalogRevision) return cached.Rows;
            var rows = AllCompanyEntries.Where(c => c.Questions > 0).ToList();
            companiesWithQuestionsCache = (CatalogRevision, rows);
            return rows;
        }
    }

    /// The companies with questions in one of the Companies page's orders, sorted once per catalog revision.
    public List<CompanyBrowse.Entry> Companies(CompanyBrowse.Order order)
    {
        if (companyOrdersCache.Revision != CatalogRevision) companyOrdersCache = (CatalogRevision, []);
        if (companyOrdersCache.Rows.TryGetValue(order, out var rows)) return rows;
        rows = CompanyBrowse.Ordered(CompaniesWithQuestions, order);
        companyOrdersCache.Rows[order] = rows;
        return rows;
    }

    /// What the Companies search finds, with or without questions, closest name first; null with nothing typed.
    public List<CompanyBrowse.Entry>? CompanyMatches(string query)
    {
        if (query.Length == 0) return null;
        if (companyMatchesCache is { } cached && cached.Revision == CatalogRevision && cached.Query == query) return cached.Rows;
        var found = (Repo?.Companies(search: query) ?? []).Select(c => new CompanyBrowse.Entry(c.Id, c.Name, c.Questions, c.Reports)).ToList();
        var rows = CompanyBrowse.SearchResults(found, query);
        companyMatchesCache = (CatalogRevision, query, rows);
        return rows;
    }

    public string CompanyName(string id) => Repo?.CompanyName(id) ?? id;

    // Categories

    /// The categories that have questions, in the catalog's order. One the catalog names before it has any is hidden everywhere it would
    /// be a place to go (Home, Explore), and shows by itself once questions arrive.
    public List<CatalogRepository.Category> ShownCategories => [.. (Repo?.Categories() ?? []).Where(c => c.Count > 0)];

    // Lists

    private CatalogListCache listsCache = new();

    /// The catalog's lists, without items: paths and classics. Loop plans and company lists are left out whatever the published catalog
    /// still holds.
    public List<CatalogLists.List> CatalogListHeads => [.. (Repo?.Lists() ?? []).Where(l => CatalogListCache.IsShown(l.Kind))];

    /// Every list the Lists screen shows: the catalog's, then yours.
    public List<ListView> AllLists
    {
        get
        {
            var repo = Repo;
            var mine = progress.MyLists.Select(l => new ListView(l, true));
            var views = listsCache.Views(CatalogRevision, () => repo?.Lists() ?? [], head => repo?.List(head.Id) is { } full ? new ListView(full, false) : null);
            return [.. views, .. mine];
        }
    }

    /// The company a Loop plan is for, from its id: `plan-<company>--<family>--<band>`.
    public static string? PlanCompany(string id)
    {
        if (!id.StartsWith("plan-", StringComparison.Ordinal)) return null;
        var company = id[5..].Split("--")[0];
        return company.Length == 0 ? null : company;
    }

    /// The company, role and level in a Loop plan's id; the role and level are null in a company's whole plan.
    public static (string Company, string? Family, string? Band)? PlanParts(string id)
    {
        if (!id.StartsWith("plan-", StringComparison.Ordinal)) return null;
        var parts = id[5..].Split("--");
        if (parts[0].Length == 0) return null;
        string? Part(int i) => i < parts.Length && parts[i].Length > 0 ? parts[i] : null;
        return (parts[0], Part(1), Part(2));
    }

    public ListView? List(string id)
    {
        if (progress.MyLists.FirstOrDefault(l => l.Id == id) is { } mine) return new ListView(mine, true);
        if (listsCache.View(id, CatalogRevision) is { } view) return view;
        // A list the gallery has not read yet is read alone. A plan or a company list a published catalog still holds is not one.
        if (Repo?.List(id) is not { } full || !CatalogListCache.IsShown(full.Kind)) return null;
        return new ListView(full, false);
    }

    private (int Revision, Dictionary<string, string?> Rows) topicNamesCache = (-1, []);

    /// A topic's name; the id itself for one the catalog doesn't name.
    public string TopicName(string topic)
    {
        if (topicNamesCache.Revision != CatalogRevision) topicNamesCache = (CatalogRevision, []);
        if (!topicNamesCache.Rows.TryGetValue(topic, out var name)) topicNamesCache.Rows[topic] = name = Repo?.TopicName(topic);
        return name ?? topic;
    }

    private (int Revision, Dictionary<string, List<string>> Rows) topCompaniesCache = (-1, []);

    /// "Microsoft, Amazon, Google": who asks it most, written as Explore writes them; null with none. The row keeps as many whole names as its
    /// room holds. Every row asks as it draws, so each question is read once per catalog.
    public string? TopCompanies(string id)
    {
        if (topCompaniesCache.Revision != CatalogRevision) topCompaniesCache = (CatalogRevision, []);
        if (!topCompaniesCache.Rows.TryGetValue(id, out var names)) topCompaniesCache.Rows[id] = names = Repo?.TopCompanies(id) ?? [];
        return names.Count == 0 ? null : string.Join(", ", names);
    }

    // Lookups

    public CatalogEntry? Entry(string id)
    {
        _ = CatalogRevision;
        return Repo?.Entry(id);
    }

    /// Whether the catalog has a page for this company id, which a post's company name can open.
    public bool HasCompanyPage(string id) => id.Length > 0 && AllCompanyEntries.Any(c => c.Id == id);

    // Feed

    private (int Revision, List<LocalProgress.MyPost> Mine, List<Experience> Posts)? mergedFeedCache;
    private (int Revision, List<Experience> Posts)? feedCache;

    /// The feed: published posts, plus your own until the feed has them. The merged, sorted list is kept for the catalog's revision and your
    /// posts as they are.
    public List<Experience> Feed
    {
        get
        {
            _ = CatalogRevision;
            if (mergedFeedCache is { } merged && merged.Revision == CatalogRevision && ReferenceEquals(merged.Mine, progress.MyPosts)) return merged.Posts;
            List<Experience> published;
            if (feedCache is { } cached && cached.Revision == CatalogRevision) published = cached.Posts;
            else
            {
                published = Repo?.Posts() ?? [];
                if (Repo is not null) feedCache = (CatalogRevision, published);
            }
            var ids = published.Select(p => p.Id).ToHashSet();
            var mine = progress.MyPosts.Select(p => p.Experience).Where(p => !ids.Contains(p.Id));
            var all = mine.Concat(published).OrderByDescending(p => p.PostedAt).ToList();
            if (Repo is not null) mergedFeedCache = (CatalogRevision, progress.MyPosts, all);
            return all;
        }
    }

    /// The posts you saved, newest first, however old. Save is on every post's page, and the feed lists only the newest few hundred.
    public List<Experience> SavedFeed
    {
        get
        {
            var repo = Repo;
            return SavedPosts(progress.SavedPosts, Feed, id => repo?.PostById(id));
        }
    }

    /// A saved post from the feed, or read on its own when the feed doesn't list it. One the catalog no longer has is left out.
    public static List<Experience> SavedPosts(HashSet<int> ids, List<Experience> feed, Func<int, Experience?> read)
    {
        var listed = new Dictionary<int, Experience>();
        foreach (var post in feed) listed.TryAdd(post.Id, post);
        return [.. ids.Select(id => listed.TryGetValue(id, out var post) ? post : read(id)).OfType<Experience>().OrderByDescending(p => p.PostedAt).ThenByDescending(p => p.Id)];
    }

    /// A company's posts, newest first: the catalog's, read on their own, and yours until the catalog has them.
    public (List<Experience> Rows, int Total) Posts(string company, int limit)
    {
        var published = Repo?.Posts(company, limit) ?? [];
        var held = progress.MyPosts.Select(p => p.Experience).Where(mine => mine.Company == company && Repo?.PostById(mine.Id) is null).ToList();
        var rows = held.Concat(published).OrderByDescending(p => p.PostedAt).ToList();
        return (rows, held.Count + (Repo?.PostCount(company) ?? 0));
    }

    /// A post: from the feed, or read on its own when the feed doesn't list it.
    public Experience? ExperienceById(int id) => Feed.FirstOrDefault(p => p.Id == id) ?? Repo?.PostById(id);

    /// The number a post goes by now. One of yours is saved under a temporary number until the API gives it its own; Windows has none of those
    /// yet, so a number is always its own.
    public int CurrentPostID(int id) => id;
}
