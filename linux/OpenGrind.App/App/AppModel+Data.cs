using OpenGrind.Core;
using OpenGrind.Data;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

public static class CatalogEntryExtensions
{
    extension(CatalogEntry)
    {
        public static CatalogEntry Of(CatalogRepository.ExploreRow row) =>
            new(row.Id, row.Title, row.Difficulty, [row.Topic], status: row.CatalogStatus, modes: row.Modes, domain: row.Domain, category: row.Category, answer: row.Answer);
    }
}

public enum CatalogWait
{
    Building,
    Opening,
}

public enum LoadingHold
{
    Pages,
    Content,
    FirstLaunch,
}

public sealed partial class AppModel
{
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
            if (pointerPlanBase is null && config.HeldPointer()?.Payload.PlanURL is { } found) NotePlanBase(found);
            var freshStart = LaunchDecision == LaunchGuard.Decision.BundledCatalog;
            IsPreparingCatalog = true;
            var ready = await Task.Run(() =>
            {
                if (freshStart) { try { File.Delete(config.File); } catch { } }
                try { file.EnsureUsable(pagesLater: true); } catch (Exception e) { Log.Error($"catalog.db: {e.Message}"); }
                return file.IsUsable();
            });
            IsPreparingCatalog = false;
            Changed(nameof(CatalogWait));
            if (!ready) { Log.Error("catalog.db could not be made"); return; }
            var later = OnWindowThread();
            file.SetOnReplaced(() => later(() => CatalogRevision += 1));
            CatalogFile = file;
            var user = UserStore;
            var userFile = user is { CanWrite: true } or { Mode: UserMode.ReadOnly } ? user.Config.File : null;
            Repo = new CatalogRepository(file, userFile);
            SyncClient = new SyncClient(file, new URLSessionFetcher(ClientVersion.Header), ClientVersion.Current);
            TestsCache = new TestsCache(System.IO.Path.Combine(Options.DataRoot, "tests"), new URLSessionFetcher(ClientVersion.Header));
            RefreshUpdateStatus();
            RefreshPlanBase();
            CatalogRevision += 1;
            await SystemDesign.Load(Repo);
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
                if (!await fill) return;
                CatalogRevision += 1;
                await SystemDesign.Load(Repo);
            }
        }
        finally
        {
            IsPreparingCatalog = false;
            IsCatalogOpening = false;
            Changed(nameof(CatalogWait));
        }
    }

    internal void LoadCatalogForTest(CatalogFile file)
    {
        CatalogFile = file;
        var user = UserStore;
        var userFile = user is { CanWrite: true } or { Mode: UserMode.ReadOnly } ? user.Config.File : null;
        Repo = new CatalogRepository(file, userFile);
        IsPreparingCatalog = false;
        IsCatalogOpening = false;
        Changed(nameof(CatalogWait));
        CatalogRevision += 1;
    }

    public CatalogWait? CatalogWait
    {
        get
        {
            if (LoadingHold == global::OpenGrind.App.LoadingHold.FirstLaunch || IsPreparingCatalog) return global::OpenGrind.App.CatalogWait.Building;
            if (LoadingHold == global::OpenGrind.App.LoadingHold.Pages || IsCatalogOpening) return global::OpenGrind.App.CatalogWait.Opening;
            return null;
        }
    }

    public async Task PagesReady()
    {
        if (PagesFill is { } fill) await fill;
    }

    private static byte[] ReadAll(Stream stream)
    {
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        return copy.ToArray();
    }

    public TestsCache? TestsCache { get; private set; }
    public string ShardBase => SyncClient?.CurrentPointer()?.Payload.ShardBase ?? ServerFile.DefaultBaseURL.AbsoluteUri;
    public bool SyncsCatalog => SyncClient is not null && LaunchDecision == LaunchGuard.Decision.Normal;

    public async Task SyncCatalog()
    {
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
        RefreshPlanBase();
        RefreshUpdateStatus();
        if (Account is not null && AccountCheck.IsDue(LastAccountCheck, AccountIsWaiting, DateTimeOffset.Now)) _ = RefreshAccount();
        if (outcome is SyncOutcome.Updated or SyncOutcome.Rebuilt)
        {
            CatalogRevision += 1;
            await SystemDesign.Load(Repo);
        }
    }

    public string TopicGroupName(string topic) => Repo?.TopicGroupName(topic) ?? topic;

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

    public async Task<AskedAtRead> AskedAt(string id)
    {
        if (Repo is not { } repo) return new AskedAtRead(id, []);
        var companies = await Task.Run(() => repo.Facts(id)?.Companies ?? []);
        return new AskedAtRead(id, companies);
    }

    public async Task<List<Sighting>> Sightings(string id, bool fetch = true)
    {
        _ = fetch;
        if (Repo is not { } repo) return [];
        return await Task.Run(() => repo.Sightings(id).Select(row => new Sighting(
            row.Company, EvidenceDate.Parse(row.On) ?? DateTimeOffset.MinValue, row.PostID is null ? "month" : (row.On.Length > 7 ? "day" : "month"),
            round: row.Stage, level: row.Band, location: row.Location, variant: row.Variant,
            experience: row.PostID is { } post && row.PostKept ? post : null)).ToList());
    }

    public Task EnsureQuestion(string id) => Task.CompletedTask;

    public async Task<CatalogQuestion> LoadCatalogQuestion(string id, bool fetch = true)
    {
        _ = fetch;
        await PagesReady();
        if (Repo is not { } repo) throw new ProblemLibraryError.NotFound(id);
        return await Task.Run(() => repo.CatalogQuestionFor(id, null));
    }

    public HashSet<string> TestsMissing { get; } = [];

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

    public List<CompanyBrowse.Entry> Companies(CompanyBrowse.Order order)
    {
        if (companyOrdersCache.Revision != CatalogRevision) companyOrdersCache = (CatalogRevision, []);
        if (companyOrdersCache.Rows.TryGetValue(order, out var rows)) return rows;
        rows = CompanyBrowse.Ordered(CompaniesWithQuestions, order);
        companyOrdersCache.Rows[order] = rows;
        return rows;
    }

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

    public List<CatalogRepository.Category> ShownCategories => [.. (Repo?.Categories() ?? []).Where(c => c.Count > 0)];

    // Lists

    private CatalogListCache listsCache = new();
    public List<CatalogLists.List> CatalogListHeads => [.. (Repo?.Lists() ?? []).Where(l => CatalogListCache.IsShown(l.Kind))];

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

    public static string? PlanCompany(string id)
    {
        if (!id.StartsWith("plan-", StringComparison.Ordinal)) return null;
        var company = id[5..].Split("--")[0];
        return company.Length == 0 ? null : company;
    }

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
        if (Repo?.List(id) is not { } full || !CatalogListCache.IsShown(full.Kind)) return null;
        return new ListView(full, false);
    }

    private (int Revision, Dictionary<string, string?> Rows) topicNamesCache = (-1, []);

    public string TopicName(string topic)
    {
        if (topicNamesCache.Revision != CatalogRevision) topicNamesCache = (CatalogRevision, []);
        if (!topicNamesCache.Rows.TryGetValue(topic, out var name)) topicNamesCache.Rows[topic] = name = Repo?.TopicName(topic);
        return name ?? topic;
    }

    private (int Revision, Dictionary<string, List<string>> Rows) topCompaniesCache = (-1, []);

    public string? TopCompanies(string id)
    {
        if (topCompaniesCache.Revision != CatalogRevision) topCompaniesCache = (CatalogRevision, []);
        if (!topCompaniesCache.Rows.TryGetValue(id, out var names)) topCompaniesCache.Rows[id] = names = Repo?.TopCompanies(id) ?? [];
        return names.Count == 0 ? null : string.Join(", ", names);
    }

    public CatalogEntry? Entry(string id)
    {
        _ = CatalogRevision;
        return Repo?.Entry(id);
    }

    public bool HasCompanyPage(string id) => id.Length > 0 && AllCompanyEntries.Any(c => c.Id == id);

    // Feed

    private (int Revision, List<LocalProgress.MyPost> Mine, List<Experience> Posts)? mergedFeedCache;
    private (int Revision, List<Experience> Posts)? feedCache;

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

    public List<Experience> SavedFeed
    {
        get
        {
            var repo = Repo;
            return SavedPosts(progress.SavedPosts, Feed, id => repo?.PostById(id));
        }
    }

    public static List<Experience> SavedPosts(HashSet<int> ids, List<Experience> feed, Func<int, Experience?> read)
    {
        var listed = new Dictionary<int, Experience>();
        foreach (var post in feed) listed.TryAdd(post.Id, post);
        return [.. ids.Select(id => listed.TryGetValue(id, out var post) ? post : read(id)).OfType<Experience>().OrderByDescending(p => p.PostedAt).ThenByDescending(p => p.Id)];
    }

    public (List<Experience> Rows, int Total) Posts(string company, int limit)
    {
        var published = Repo?.Posts(company, limit) ?? [];
        var held = progress.MyPosts.Select(p => p.Experience).Where(mine => mine.Company == company && Repo?.PostById(mine.Id) is null).ToList();
        var rows = held.Concat(published).OrderByDescending(p => p.PostedAt).ToList();
        return (rows, held.Count + (Repo?.PostCount(company) ?? 0));
    }

    public Experience? ExperienceById(int id) => Feed.FirstOrDefault(p => p.Id == id) ?? Repo?.PostById(id);
    public int CurrentPostID(int id) => id;

    // Codebase question reading (shared by QuestionView and M3 Codebase room)

    private readonly Dictionary<string, CodebaseFormat> codebaseFormatChoice = [];

    public CodebaseFormat? CodebaseFormatFor(string id, List<CodebaseFormat> offered)
    {
        if (codebaseFormatChoice.TryGetValue(id, out var picked) && offered.Contains(picked)) return picked;
        return offered.Count > 0 ? offered[0] : null;
    }

    public async Task<CodebaseQuestion> LoadCodebaseQuestion(string id, bool fetch = true)
    {
        if (Repo is not { } repo || Entry(id) is not { } entry) throw new ProblemLibraryError.NotFound(id);
        byte[]? tests = null;
        if (fetch && entry.HasCodeJudge && repo.TestsFile(id) is { } file && TestsCache is { } cache)
        {
            try
            {
                tests = await cache.Tests(file.Hash, ShardBase, [file.Hash]);
                TestsMissing.Remove(id);
            }
            catch (Exception error)
            {
                TestsMissing.Add(id);
                Log.Error($"Hidden tests for {id}: {error.Message}");
            }
        }
        return await Task.Run(() => repo.CodebaseQuestionFor(id, tests));
    }

    public Func<Task<CodebaseHeldBack>> CodebaseHeldBackLoader(string id)
    {
        var repo = Repo;
        var cache = TestsCache;
        var shardBase = ShardBase;
        return async () =>
        {
            if (repo is null || cache is null || repo.HeldFile(id) is not { } file) throw new ProblemLibraryError.NotFound(id);
            return CodebasePage.HeldBack(await cache.Tests(file.Hash, shardBase, [file.Hash]));
        };
    }

    public CodeLanguage CodebaseLanguage(CodebaseQuestion question)
    {
        foreach (var preferred in new[] { Settings.Interview.CodebaseLanguage, (CodeLanguage?)Settings.Interview.Language })
            if (preferred is { } language && question.Languages.Contains(language)) return language;
        return question.Languages.Count > 0 ? question.Languages[0] : CodeLanguage.Python;
    }
}
