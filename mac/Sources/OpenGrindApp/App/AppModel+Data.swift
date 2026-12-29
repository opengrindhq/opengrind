import Foundation
import OpenGrindCore
import OpenGrindData
import OpenGrindDossier
import OpenGrindSession

/// Replies the API gave while a flush ran, kept until it is over and applied on the main actor.
final class Replies: @unchecked Sendable {
    private let lock = NSLock()
    private var items: [(OutboxItem, Data)] = []
    func add(_ item: OutboxItem, _ data: Data) { lock.withLock { items.append((item, data)) } }
    var all: [(OutboxItem, Data)] { lock.withLock { items } }
}

/// What the screens read as `app.evidence`: per-company sums.
struct CatalogEvidence {
    var companies: [String: CompanyEvidence]
}

/// What the library waits for before its pages can be read (`AppModel.catalogWait`).
enum CatalogWait: Equatable {
    /// catalog.db is being made from the shards that came with the app: once, and for a few seconds.
    case building
    /// catalog.db is opening.
    case opening
}

/// A tour's stop holding the library in a loading state (`AppModel.loadingHold`), as a slow machine shows it.
enum LoadingHold: Equatable {
    /// The catalog is opening: every page that reads it shows its skeleton.
    case pages
    /// The catalog is open and a page's own read is held: a question's statement, History's list.
    case content
    /// The question library is being made, as on a first launch.
    case firstLaunch
}

/// What a memoised Explore list was made from: the filters, and every revision that can change a row.
struct ExploreKey: Equatable {
    var filters: LibraryFilters
    var catalog: Int
    var status: Int
    var marks: Int
    var history: Int
    var listItems: Int
}

extension CatalogEntry {
    /// A listing entry from an Explore row: what a random pick and the tours need, with no second read.
    init(row: CatalogRepository.ExploreRow) {
        self.init(id: row.id, title: row.title, difficulty: row.difficulty, topics: [row.topic], status: row.catalogStatus,
                  modes: row.modes, domain: row.domain, category: row.category, answer: row.answer)
    }
}

/// Screens read catalog.db and user.db through `repo`; nothing here holds the catalog. Where an old screen asks for a
/// `CatalogEntry`, a `QuestionEvidence` or a `ListView`, the answer is made from rows when it is asked for.
extension AppModel {
    // MARK: - Opening

    /// Makes catalog.db usable, from the shards that came with the app when there is no good file (a few seconds the first time),
    /// then opens it for reading. Launches the crash guard sent to the bundled catalog start from it again.
    func openCatalog() async {
        defer { catalogOpenFinished = true }
        guard let server = ServerFile.config() ?? (launchDecision == .recovery ? nil : ServerConfig(host: ServerFile.defaultBaseURL.host() ?? "", fallback: nil, pointerKeys: [:], rescueKey: nil)),
              let config = try? CatalogConfig.standard(directory: paths.root, server: server)
        else {
            Log.error("catalog.db: the app's format files are missing; opening with nothing")
            return
        }
        let file = CatalogFile(config: config)
        // The plan's address is in the pointer that came with the app, known before the catalog is made (seconds on a first launch):
        // read now, so the start sheet shows the plan from its first moment.
        if pointerPlanBase == nil, let found = config.heldPointer()?.payload.planURL { notePlanBase(found) }
        let freshStart = launchDecision == .bundledCatalog
        isPreparingCatalog = true
        let ready = await Task.detached { () -> Bool in
            if freshStart { try? FileManager.default.removeItem(at: config.file) }
            return (try? file.ensureUsable(pagesLater: true)) != nil || file.isUsable()
        }.value
        isPreparingCatalog = false
        guard ready else { Log.error("catalog.db could not be made"); return }
        file.setOnReplaced { [weak self] in Task { @MainActor in self?.catalogRevision += 1 } }
        catalogFile = file
        let repository = CatalogRepository(file: file, userDatabase: userStore?.canWrite == true || userStore?.mode == .readOnly ? paths.userDatabase : nil)
        repo = repository
        // `repo` isn't observed: a page drawn before the catalog opened (the sidebar's counts, at a first launch) cached its empty
        // reads under this revision, the Companies page's "No companies yet" among them. A new revision reads them again, and
        // reloads the card marks, read once user.db and the catalog are both open.
        catalogRevision += 1
        syncClient = SyncClient(catalog: file, fetcher: URLSessionFetcher(session: catalogSession, client: ClientVersion.header), appVersion: StartUp.appVersion)
        testsCache = TestsCache(folder: paths.root.appending(path: "tests", directoryHint: .isDirectory), fetcher: URLSessionFetcher(session: catalogSession, client: ClientVersion.header))
        if let db = userStore?.database, userStore?.canWrite == true { outbox = Outbox(database: db) }
        await repointFormerIDs()
        refreshUpdateStatus()
        refreshPlanBase()
        // The question pages a first launch left out (seconds on a slow Mac), then the whole-file check (seconds on a big file): after
        // launch, off the main thread, below what the person is doing. A damaged file is made again.
        let fill = Task.detached(priority: .utility) { () -> Bool in
            do { return try file.fillPages() } catch {
                Log.error("catalog.db: the question pages couldn't be added (\(error.localizedDescription)); the next sync adds them")
                return false
            }
        }
        pagesFill = fill
        Task.detached(priority: .utility) {
            _ = await fill.value
            file.repairIfDamaged()
        }
        Task { if await fill.value { await afterCatalogChanged() } }
    }

    /// Waits for the question pages a first launch adds after its first screen; at once on any other launch.
    func pagesReady() async {
        _ = await pagesFill?.value
    }

    /// What the library waits for before its pages can be read: the question library being made (a first launch, a damaged file),
    /// shown by the loading orb, or the catalog opening, shown by each page's skeleton. Nil once it is open.
    var catalogWait: CatalogWait? {
        if loadingHold == .firstLaunch || isPreparingCatalog { return .building }
        if loadingHold == .pages || isCatalogOpening { return .opening }
        return nil
    }

    /// Progress under an id a merged question used to have moves to the question that stayed, now and after every sync.
    func repointFormerIDs() async {
        guard let repo, let userStore, userStore.canWrite else { return }
        let former = repo.formerIDs()
        guard !former.isEmpty else { return }
        let moved = (try? userStore.repoint(former: former)) ?? 0
        guard moved > 0, let progressStore else { return }
        // What was just read is what is saved: there is nothing to write back.
        let loaded = progressStore.load()
        lastSavedProgress = loaded
        progress = loaded
        statusRevision += 1
        exploreModel?.refreshIfNeeded()
    }

    // MARK: - Sync

    /// Whether this launch keeps the catalog in step with the server. A tour photographs the catalog it was given (`sample_catalog.py`'s
    /// rows included) and the demo is scripted: neither syncs over it. Two launches in a row that stopped early (`bundledCatalog`) don't.
    /// Nor does a test's app: it would download and unpack the live catalog on the threads the tests run on.
    var syncsCatalog: Bool { !LaunchOptions.isTestProcess && !options.demo && !options.shellTour && !options.clickTour && !options.titleBarCheck && launchDecision == .normal }

    /// Asks whether the signed pointer changed and applies what did, in the background; never in front of a page.
    func syncCatalog() async {
        // The first sync would apply the same pages again from the bundle: it starts once they are in.
        await pagesReady()
        guard syncsCatalog, let syncClient, catalogSync != .syncing else { return }
        catalogSync = .syncing
        lastSyncAttempt = Date()
        let outcome = await syncClient.sync()
        let after = CatalogSyncState.after(outcome, at: Date())
        catalogSync = after.state
        catalogUnreachable = !after.reached
        switch outcome {
        case .offline, .upToDate:
            break
        case .unusable(let why):
            Log.error("Catalog pointer refused: \(why)")
        case .updated(let seq, let shards):
            Log.notice("Catalog seq \(seq): \(shards.joined(separator: ", "))")
            await afterCatalogChanged()
        case .rebuilt(let seq):
            Log.notice("Catalog rebuilt at seq \(seq)")
            await afterCatalogChanged()
        case .retryLater(let why), .applyFailed(_, let why):
            Log.error("Catalog sync: \(why)")
        }
        refreshUpdateStatus()
        refreshPlanBase()
        await flushOutbox()
        await flushFlags()
        // The account's answer changes by itself only while a post or flag waits for the server (AccountCheck).
        if AccountCheck.isDue(lastCheck: lastAccountCheck, waiting: accountIsWaiting, now: Date()) { await refreshAccount() }
    }

    func afterCatalogChanged() async {
        catalogRevision += 1
        await systemDesign.load(from: repo)
        await repointFormerIDs()
        await reloadHistory()
        // The sessions that moved change no count Explore watches.
        exploreModel?.refreshIfNeeded()
    }

    /// Where the API is: the signed pointer's `apiBase`, else the host in server.json.
    var apiBase: URL {
        if let override = settings.community.apiOverride { return override }
        if let base = syncClient?.currentPointer()?.payload.apiBase, let url = URL(string: base) { return url }
        return ServerFile.defaultBaseURL
    }

    var community: CommunityClient {
        CommunityClient(apiBase: apiBase, githubClientID: githubClientID, session: communitySession)
    }

    // MARK: - Lookups

    func entry(_ id: String) -> CatalogEntry? {
        _ = catalogRevision
        return listedForTests[id] ?? repo?.entry(id: id)
    }

    func companyName(_ id: String) -> String {
        _ = catalogRevision
        return repo?.companyName(id) ?? id.split(separator: "-").map { $0.prefix(1).uppercased() + $0.dropFirst() }.joined(separator: " ")
    }

    /// A session whose question is no longer in the catalog (removed, or merged into another and not mapped) stays in History, marked.
    /// Nothing is marked while the catalog isn't open.
    func isGone(_ id: String) -> Bool {
        guard let repo, !isPreparingCatalog else { return false }
        _ = catalogRevision
        return repo.rid(of: id) == nil && systemDesign.listing(id) == nil
    }

    func topicName(_ topic: String) -> String { repo?.topicName(topic) ?? topic }
    func topicGroupName(_ topic: String) -> String { repo?.topicGroupName(topic) ?? topic }

    /// Every company, with questions or not, as the Companies page lists it. Read from the catalog once per revision; the
    /// directory, the companies with questions and the page's two orders are all made from it.
    var allCompanyEntries: [CompanyBrowse.Entry] {
        _ = catalogRevision
        if let cached = allCompanyEntriesCache, cached.revision == catalogRevision { return cached.rows }
        let rows = (repo?.companies() ?? []).map { CompanyBrowse.Entry(id: $0.id, name: $0.name, questions: $0.questions, weight: $0.reports) }
        allCompanyEntriesCache = (catalogRevision, rows)
        return rows
    }

    /// Every company, for pickers. Made once per catalog revision.
    var companyDirectory: [CatalogCompanies.Company] {
        _ = catalogRevision
        if let cached = companyDirectoryCache, cached.revision == catalogRevision { return cached.rows }
        let rows = allCompanyEntries.map { CatalogCompanies.Company(id: $0.id, name: $0.name) }
        companyDirectoryCache = (catalogRevision, rows)
        return rows
    }

    /// Whether the catalog has a page for this company id, which a post's company name can open.
    func hasCompanyPage(_ id: String) -> Bool { !id.isEmpty && companyDirectory.contains { $0.id == id } }

    /// The companies that have questions, for the Companies page and the sidebar's count. Made once per catalog revision. A company
    /// with none is still in `companyDirectory` and found by search.
    var companiesWithQuestions: [CompanyBrowse.Entry] {
        _ = catalogRevision
        if let cached = companiesWithQuestionsCache, cached.revision == catalogRevision { return cached.rows }
        let rows = allCompanyEntries.filter { $0.questions > 0 }
        companiesWithQuestionsCache = (catalogRevision, rows)
        return rows
    }

    /// The companies with questions in one of the Companies page's orders, sorted once per catalog revision, so a pin or a change of
    /// order never sorts every name again.
    func companies(in order: CompanyBrowse.Order) -> [CompanyBrowse.Entry] {
        _ = catalogRevision
        if companyOrdersCache.revision != catalogRevision { companyOrdersCache = (catalogRevision, [:]) }
        if let rows = companyOrdersCache.rows[order] { return rows }
        let rows = CompanyBrowse.ordered(companiesWithQuestions, by: order)
        companyOrdersCache.rows[order] = rows
        return rows
    }

    /// What the Companies search finds, with or without questions, closest name first; nil with nothing typed. Searched once per
    /// query and catalog revision: the page is drawn again for every pin, hover and choice.
    func companyMatches(for query: String) -> [CompanyBrowse.Entry]? {
        guard !query.isEmpty else { return nil }
        if let cached = companyMatchesCache, cached.revision == catalogRevision, cached.query == query { return cached.rows }
        companySearches += 1
        let found = (repo?.companies(search: query) ?? []).map { CompanyBrowse.Entry(id: $0.id, name: $0.name, questions: $0.questions, weight: $0.reports) }
        let rows = CompanyBrowse.searchResults(found, query: query)
        companyMatchesCache = (catalogRevision, query, rows)
        return rows
    }

    /// What each company asks in sum, from `c_stats`. The screens read `evidence.companies[id]`.
    var evidence: CatalogEvidence {
        _ = catalogRevision
        if let cached = companyEvidenceCache, cached.revision == catalogRevision { return CatalogEvidence(companies: cached.rows) }
        var rows: [String: CompanyEvidence] = [:]
        for c in repo?.companies() ?? [] {
            rows[c.id] = CompanyEvidence(questions: c.questions, times: c.times, last: c.lastOn.flatMap(EvidenceDate.parse), rounds: [:], experiences: 0)
        }
        companyEvidenceCache = (catalogRevision, rows)
        return CatalogEvidence(companies: rows)
    }

    /// Reports of one question, as the question page and Explore's filters read them.
    func questionEvidence(_ id: String) -> QuestionEvidence? {
        _ = catalogRevision
        guard let facts = repo?.facts(for: id), !facts.isEmpty else { return nil }
        var companies: [String: QuestionEvidence.CompanyCount] = [:]
        for c in facts.companies where c.total > 0 {
            companies[c.id] = .init(
                n: c.total, last: c.lastOn.flatMap(EvidenceDate.parse), months: c.months,
                windowCounts: ["6mo": c.last6mo, "12mo": c.last12mo, "all": c.total])
        }
        let months = Dictionary(facts.months.map { ($0.month, $0.n) }, uniquingKeysWith: +)
        return QuestionEvidence(
            total: facts.total, last: facts.lastOn.flatMap(EvidenceDate.parse), months: months, companies: companies,
            windowCounts: ["90d": facts.last90d, "6mo": facts.last6mo, "12mo": facts.last12mo, "all": facts.total])
    }

    /// The companies a question is linked to, likeliest first, as the Asked at tab reads them. Off the main thread, so a story or a card is up before this is back.
    func askedAt(_ id: String) async -> AskedAtRead {
        guard let repo else { return AskedAtRead(question: id, companies: []) }
        let companies = await Task.detached { repo.facts(for: id)?.companies ?? [] }.value
        return AskedAtRead(question: id, companies: companies)
    }

    /// A question's sightings. One that came from a post links to it only when the post can be opened: the catalog keeps it, or it
    /// is one of yours.
    func sightings(for id: String, fetch: Bool = true) async -> [Sighting] {
        guard let repo else { return [] }
        let mine = Set(progress.myPosts.map(\.experience.id))
        return await Task.detached {
            repo.sightings(for: id).map { row in
                Sighting(
                    company: row.company, date: EvidenceDate.parse(row.on) ?? .distantPast, precision: row.postID == nil ? "month" : (row.on.count > 7 ? "day" : "month"),
                    round: row.stage, level: row.band, location: row.location, variant: row.variant,
                    experience: row.postID.flatMap { row.postKept || mine.contains($0) ? $0 : nil })
            }
        }.value
    }

    // MARK: - Explore

    /// The rows for the filters on screen. Made again only when the filters or the data under them change.
    var exploreRows: [CatalogRepository.ExploreRow] {
        _ = progress.marks.count
        _ = history.count
        let key = ExploreKey(
            filters: filters, catalog: catalogRevision, status: statusRevision, marks: progress.marks.count, history: history.count,
            listItems: filters.list.flatMap { list($0) }?.items.count ?? 0)
        if let memo = exploreMemo, memo.key == key { return memo.rows }
        guard let repo else { return [] }
        var query = CatalogRepository.ExploreQuery()
        query.search = filters.search
        query.difficulties = filters.difficulties
        query.domain = filters.domain
        query.track = filters.topic
        query.company = filters.company
        query.askedWithin = filters.askedWithin
        query.countWindow = filters.countWindow
        switch filters.status {
        case .any: query.status = .any
        case .notStarted: query.status = .notStarted
        case .attempted: query.status = .attempted
        case .solved: query.status = .solved
        }
        switch filters.modes {
        case .any: break
        case .learn: query.modes = [.learn]
        case .interview: query.modes = [.interview]
        case .both: query.modes = [.learn, .interview]
        }
        if let listID = filters.list { query.restrictTo = Set(list(listID)?.items.map(\.id) ?? []) }
        switch filters.sort {
        case .lastAsked: query.sort = .lastAsked
        case .timesAsked: query.sort = .timesAsked
        case .difficulty: query.sort = .difficulty
        case .title: query.sort = .title
        }
        let rows = repo.explore(query)
        exploreMemo = (key, rows, Dictionary(rows.map { ($0.id, $0) }, uniquingKeysWith: { a, _ in a }))
        return rows
    }

    /// The library under `filters` (which only the demo sets) as listing entries. With no filter, every question a session can be held on.
    var visibleProblems: [CatalogEntry] { exploreRows.map(CatalogEntry.init(row:)) }

    /// Every question, by title, for the tours and the demo.
    func allEntries(limit: Int? = nil) -> [CatalogEntry] {
        guard let repo else { return [] }
        var query = CatalogRepository.ExploreQuery()
        query.sort = .title
        query.limit = limit
        return repo.explore(query).map(CatalogEntry.init(row:))
    }

    /// The categories that have questions, in the catalog's order. One the catalog names before it has any is hidden everywhere it
    /// would be a place to go (Home, Explore), and shows by itself once questions arrive.
    var shownCategories: [CatalogRepository.Category] {
        _ = catalogRevision
        return (repo?.categories() ?? []).filter { $0.count > 0 }
    }

    /// What Explore shows beside a row, from the row itself: no second read.
    func exploreRow(_ id: String) -> CatalogRepository.ExploreRow? { exploreMemo?.byID[id] }

    func lastAsked(_ id: String) -> Date {
        guard let on = exploreRow(id)?.lastOn else { return .distantPast }
        return EvidenceDate.parse(on) ?? .distantPast
    }

    // MARK: - Lists

    /// The catalog's lists, without items: paths and classics. Loop plans and company lists are left out whatever the
    /// published catalog still holds.
    var catalogLists: [CatalogLists.List] {
        _ = catalogRevision
        return (repo?.lists() ?? []).filter { CatalogListCache.isShown($0.kind) }
    }

    /// Every list the Lists screen shows: the catalog's, then yours.
    var allLists: [ListView] {
        _ = catalogRevision
        let mine = progress.myLists.map { ListView(list: $0, members: nil, isMine: true) }
        let repo = repo
        let views = listsCache.views(revision: catalogRevision, heads: { repo?.lists() ?? [] }) { head in
            repo?.list(id: head.id).map { ListView(list: $0, members: nil, isMine: false) }
        }
        return views + mine
    }

    /// The company a Loop plan is for, from its id: `plan-<company>--<family>--<band>`.
    nonisolated static func planCompany(_ id: String) -> String? {
        guard id.hasPrefix("plan-") else { return nil }
        return id.dropFirst(5).components(separatedBy: "--").first.flatMap { $0.isEmpty ? nil : $0 }
    }

    /// The company, role and level in a Loop plan's id; the role and level are nil in a company's whole plan.
    nonisolated static func planParts(_ id: String) -> (company: String, family: String?, band: String?)? {
        guard id.hasPrefix("plan-") else { return nil }
        let parts = id.dropFirst(5).components(separatedBy: "--")
        guard let company = parts.first, !company.isEmpty else { return nil }
        func part(_ i: Int) -> String? { i < parts.count && !parts[i].isEmpty ? parts[i] : nil }
        return (company, part(1), part(2))
    }

    func list(_ id: String) -> ListView? {
        if let mine = progress.myLists.first(where: { $0.id == id }) { return ListView(list: mine, members: nil, isMine: true) }
        if let view = listsCache.view(id, revision: catalogRevision) { return view }
        // A list the gallery has not read yet is read alone. A plan or a company list a published catalog still holds is not one.
        guard let full = repo?.list(id: id), CatalogListCache.isShown(full.kind) else { return nil }
        return ListView(list: full, members: nil, isMine: false)
    }

    // MARK: - Feed

    /// The feed: published posts, plus your own until the feed has them.
    ///
    /// The merged, sorted list is kept for the catalog's revision and your posts as they are: a page asks for it several times a
    /// draw, and the titles of the trail ask too.
    var feed: [Experience] {
        _ = catalogRevision
        if let merged = mergedFeedCache, merged.revision == catalogRevision, merged.mine == progress.myPosts { return merged.posts }
        let published: [Experience]
        if let cached = feedCache, cached.revision == catalogRevision {
            published = cached.posts
        } else {
            published = repo?.posts() ?? []
            if repo != nil { feedCache = (catalogRevision, published) }
        }
        let ids = Set(published.map(\.id))
        let mine = progress.myPosts.map(\.experience).filter { !ids.contains($0.id) }
        let merged = (mine + published).sorted { $0.postedAt > $1.postedAt }
        feedBuilds += 1
        if repo != nil { mergedFeedCache = (catalogRevision, progress.myPosts, merged) }
        return merged
    }

    /// The posts you saved, newest first, however old. Save is on every post's page, and the feed lists only the newest few hundred.
    var savedFeed: [Experience] {
        let feed = feed
        let ids = progress.savedPosts
        if let cached = savedFeedCache, cached.revision == catalogRevision, cached.ids == ids, cached.mine == progress.myPosts { return cached.posts }
        let posts = Self.savedPosts(ids, feed: feed) { repo?.post(id: $0) }
        if repo != nil { savedFeedCache = (catalogRevision, ids, progress.myPosts, posts) }
        return posts
    }

    /// A saved post from the feed, or read on its own when the feed doesn't list it. One the catalog no longer has is left out.
    static func savedPosts(_ ids: Set<Int>, feed: [Experience], read: (Int) -> Experience?) -> [Experience] {
        let listed = Dictionary(feed.map { ($0.id, $0) }, uniquingKeysWith: { first, _ in first })
        return ids.compactMap { listed[$0] ?? read($0) }.sorted { ($0.postedAt, $0.id) > ($1.postedAt, $1.id) }
    }

    /// A company's posts, newest first: the catalog's, read on their own, and yours until the catalog has them.
    func posts(about company: String, limit: Int) -> (rows: [Experience], total: Int) {
        let published = repo?.posts(company: company, limit: limit) ?? []
        let held = progress.myPosts.map(\.experience).filter { mine in mine.company == company && repo?.post(id: mine.id) == nil }
        let rows = (held + published).sorted { $0.postedAt > $1.postedAt }
        return (rows, held.count + (repo?.postCount(company: company) ?? 0))
    }

    /// A post: from the feed, or read on its own when the feed doesn't list it.
    func experience(_ id: Int) -> Experience? { feed.first { $0.id == id } ?? repo?.post(id: id) }

    // MARK: - Pages and dossiers

    /// Every question has its page on this Mac, so reading never waits on the network. What a room needs beyond it, a design question's
    /// nothing and a code question's hidden tests, is fetched by `loadDossier`.
    func ensureQuestion(_ id: String) async throws {
        guard entry(id) != nil || systemDesign.listing(id) != nil else { return }
    }

    /// The question as published (statement, editorial, solutions). Reads the page in catalog.db.
    func loadCatalogQuestion(_ id: String, fetch: Bool = true) async throws -> CatalogQuestion {
        await pagesReady()
        guard let repo else { throw ProblemLibraryError.notFound(id: id) }
        return try await Task.detached { try repo.catalogQuestion(id: id, hiddenTests: nil) }.value
    }

    /// The whole dossier. A question in a built catalog folder (`--catalog-dir`) comes from there; otherwise it is the catalog's page, and
    /// for one with a code judge its hidden tests, fetched once (`fetch`) and then kept. Offline without them the dossier has the examples only, and `testsMissing`
    /// says so.
    func loadDossier(id: String, fetch: Bool = true) async throws -> ProblemDossier {
        let library = paths.problemLibrary()
        if let local = try? await Task.detached(operation: { try library.load(id: id) }).value { return local }
        await pagesReady()
        guard let repo, let entry = entry(id) else { throw ProblemLibraryError.notFound(id: id) }
        if entry.domain == "system-design" {
            let question = try await Task.detached { try repo.systemDesignQuestion(id: id) }.value
            guard let dossier = question.interviewDossier(trackName: systemDesign.trackName(question.track)) else { throw ProblemLibraryError.notFound(id: id) }
            return dossier
        }
        var tests: Data?
        if entry.hasCodeJudge, let file = repo.testsFile(id: id), let cache = testsCache {
            if fetch {
                do {
                    tests = try await cache.tests(hash: file.hash, shardBase: shardBase, protecting: [file.hash])
                    testsMissing.remove(id)
                } catch {
                    testsMissing.insert(id)
                    Log.error("Hidden tests for \(id): \(error.localizedDescription)")
                }
            } else {
                tests = await Task.detached { cache.read(file.hash) }.value
            }
        }
        let question = try await Task.detached { try repo.catalogQuestion(id: id, hiddenTests: tests) }.value
        return try question.dossier()
    }

    /// Where shards and tests are served from: the signed pointer's `shardBase`.
    var shardBase: String {
        syncClient?.currentPointer()?.payload.shardBase ?? ServerFile.defaultBaseURL.absoluteString
    }

    /// What a random pick may land on. Every question opens offline, so this is every candidate; a code question's tests download when
    /// its room opens.
    func openableNow(_ candidates: [CatalogEntry]) -> [CatalogEntry]? { candidates }

    // MARK: - Outbox

    /// Sends what is waiting: posts, taps, votes and post flags, oldest first, with the API host from the pointer. A write that can't go
    /// stays, and the next sync or launch tries again. Question flags are sent by their own flush.
    func flushOutbox() async {
        guard let outbox, !options.demo || flagSending.sendsInDemo else { return }
        let sender = OutboxSender(apiBase: apiBase, session: account?.session, client: ClientVersion.header, urlSession: communitySession)
        let replies = Replies()
        let attention = await outbox.flush(kinds: OutboxSender.kinds) { item in
            await sender.send(item) { item, data in replies.add(item, data) }
        }
        for (item, data) in replies.all { outboxReceived(item, data) }
        if attention == .signInNeeded, !isSignInPresented { signInReason = "to send what is waiting" }
        if case .rejected(let message)? = attention { appProblem = message }
    }

    /// The API took a post: its server id and review status go on the record.
    func outboxReceived(_ item: OutboxItem, _ data: Data) {
        guard item.kind == "createPost", let json = (try? JSONSerialization.jsonObject(with: data)) as? [String: Any],
              let id = json["id"] as? Int, let status = json["status"] as? String,
              let index = progress.myPosts.firstIndex(where: { $0.clientID == item.id }) else { return }
        let old = progress.myPosts[index].experience.id
        progress.myPosts[index].experience.id = id
        progress.myPosts[index].status = status
        progress.myPosts[index].reason = json["reason"] as? String
        // The page open on the post, and the sets keyed by its id, follow it to the number the API gave it.
        if old != id {
            path = path.map { $0 == .experience(old) ? .experience(id) : $0 }
            trail.rewrite(current: place) { place in place.path = place.path.map { $0 == .experience(old) ? .experience(id) : $0 } }
            progress.savedExperiences = progress.savedExperiences.map { $0 == old ? id : $0 }
            progress.helpfulExperiences = progress.helpfulExperiences.map { $0 == old ? id : $0 }
        }
    }

    /// The number a post goes by now. One of yours is saved under a temporary number until the API gives it its own, and anything still holding the old one finds it here.
    func currentPostID(_ id: Int) -> Int {
        guard id < 0 else { return id }
        return progress.myPosts.first { $0.clientID.map(OutboxQueue.localID) == id }?.experience.id ?? id
    }

    var outboxQueue: OutboxQueue? { outbox.map(OutboxQueue.init) }
}
