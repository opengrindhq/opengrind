import AppKit
import Foundation
import Observation
import OpenGrindAudio
import OpenGrindCore
import OpenGrindData
import OpenGrindDossier
import OpenGrindLLM
import OpenGrindRunner
import OpenGrindSession

/// The app's state: settings, keys, the problem catalog, History, toolchains, navigation, and
/// the interview in progress. One per launch, owned by `OpenGrindApp`, on the main actor.
///
/// Long-lived services (`SessionStore`, `LocalCodeRunner`, the lazily made `SpeechStack`) live
/// here so every interview shares them: the runner's toolchain detection and C++ runtime, and
/// the speech stack's loaded models, are paid for once per launch.
@MainActor @Observable
final class AppModel {
    /// The sidebar's places. `share` is the composer, reached from its own button. Behavioural and
    /// Fundamentals are categories in Explore, like the others: their questions open as pages.
    enum Section: String, Hashable, CaseIterable, Identifiable {
        case home, explore, lists, companies, feed, history, settings, share
        var id: String { rawValue }
        var title: String {
            switch self {
            case .home: "Home"
            case .explore: "Explore"
            case .lists: "Lists"
            case .companies: "Companies"
            case .feed: "Interview feed"
            case .history: "History"
            case .settings: "Settings"
            case .share: "Share your interview"
            }
        }
        var systemImage: String {
            switch self {
            case .home: "house"
            case .explore: "list.bullet.rectangle"
            case .lists: "square.stack.3d.up"
            case .companies: "building.2"
            case .feed: "waveform.path.ecg"
            case .history: "clock.arrow.circlepath"
            case .settings: "gearshape"
            case .share: "plus"
            }
        }
        /// The sidebar's navigation rows, in order (Settings sits at the bottom).
        static let navigation: [Section] = [.home, .explore, .lists, .companies, .feed, .history]
    }

    /// A page pushed inside a section: the back button pops it.
    enum Route: Hashable {
        case question(String)
        case list(String)
        case company(String)
        case experience(Int)
        /// A System Design question's page.
        case systemDesignQuestion(String)
        /// A Behavioural question's page: your story for it, the follow-ups and what a strong answer shows.
        case story(String)
    }

    /// The app model of this launch, for the AppKit delegate (quit while an interview runs).
    private(set) static weak var current: AppModel?

    let options: LaunchOptions
    let paths: OpenGrindPaths
    let keys: APIKeyStore
    /// Where the GitHub sign-in is kept (`Secrets`): the Keychain, or memory for tests, tours and the demo.
    @ObservationIgnored let accountStore: any AccountStoring
    let store: SessionStore
    let runner: LocalCodeRunner
    /// Records runs for the board's live try, on the runner above.
    @ObservationIgnored let traceRecorder: TraceRecorder
    /// Whether this Mac can record runs: learnt once, early, with the toolchains, so a session's start never waits on it. A
    /// session's prompts are fixed when it is made, so one made before this is known records nothing.
    @ObservationIgnored private(set) var canRecordRuns = false
    /// One key field per account (Settings → Keys); onboarding shares the Claude one.
    let keyControllers: [APIKeyAccount: APIKeyController]
    var claudeKey: APIKeyController { keyController(.anthropic) }
    @ObservationIgnored private let settingsStore: SettingsStore
    /// user.db, opened first at launch (`StartUp`). Nil on the recovery screen, which opens no database.
    @ObservationIgnored var userStore: UserStore?
    @ObservationIgnored var progressStore: UserProgressStore?
    /// A Build question's unfinished projects.
    @ObservationIgnored lazy var buildDrafts = BuildDraftStore(paths: paths)
    /// The tests a person added to coding questions in Practice: user.db when it is open, else in memory.
    @ObservationIgnored lazy var customTestStore: any CustomTestStoring = userStore.map { UserRoomsStorage(user: $0) } ?? RoomsMemoryStore()
    /// The Build format last started on each question from the start sheet, per question.
    var buildFormatChoice: [String: BuildFormat] = [:]
    /// The Codebase format last started on each question from the start sheet, per question.
    var codebaseFormatChoice: [String: CodebaseFormat] = [:]
    /// Attempts whose Codebase report or review is being written now: a second call for one waits for the first.
    var codebaseReportsWriting: Set<String> = []
    /// What the last save wrote, so the next one writes only the difference.
    @ObservationIgnored var lastSavedProgress: LocalProgress
    /// How this launch was decided (`LaunchGuard`): normal, the bundled catalog without sync, or the recovery screen.
    let launchDecision: LaunchGuard.Decision
    @ObservationIgnored let launchGuard: LaunchGuard?
    /// What the person should know about their progress file (damaged and put back, newer than this app, an upgrade that waits). Kept
    /// apart from `settingsProblem`, which a successful settings save clears.
    var userNotice: String?
    /// The step the launch before this one stopped at, for the recovery screen's report.
    let previousLaunchStep: String
    /// The one updater: started first by `StartUp`, asked by the recovery screen. Sparkle only on a person's own launch;
    /// tests, tours and the demo never check for updates.
    @ObservationIgnored let updater: any UpdaterHook
    var isRecovery: Bool { launchDecision == .recovery || tourShowsRecovery }
    /// The shell tour puts the recovery screen up for its picture; nothing else sets it.
    var tourShowsRecovery = false

    /// How many times `progress` has changed, each one a save: for the tests that say a big change is made in one.
    @ObservationIgnored private(set) var progressChanges = 0
    /// Marks, your lists, pins, drafts, your posts: saved on every change.
    var progress: LocalProgress {
        didSet {
            guard progress != oldValue else { return }
            progressChanges &+= 1
            if progress.marks != oldValue.marks { marksRevision &+= 1 }
            saveProgress()
        }
    }
    @ObservationIgnored var questionFlagStore: UserFlagStore?
    /// The first launch after the update is bringing the old progress files into user.db, off the main thread: the window says so.
    var isImportingProgress = false
    /// The questions you flagged, with the notes not sent yet: saved on every change.
    var questionFlags: [LocalQuestionFlag] {
        didSet { if questionFlags != oldValue { saveQuestionFlags() } }
    }
    /// A flush of the outbox is going, so a flag not sent yet may be on its way.
    var isSendingFlags = false
    /// The flag a request carries right now: it can't change until the reply is in.
    var flagOnTheWire: String?
    /// What `AppModel+Flags` keeps between flushes.
    @ObservationIgnored var flagSending = FlagSending()
    /// catalog.db and what keeps it current. Screens ask `repo` and hold no copy of the catalog; `catalogRevision`
    /// changes when the data under them did, so the ones that read it draw again.
    @ObservationIgnored var catalogFile: CatalogFile?
    @ObservationIgnored var repo: CatalogRepository?
    @ObservationIgnored var syncClient: SyncClient?
    @ObservationIgnored var testsCache: TestsCache?
    @ObservationIgnored var outbox: Outbox?
    var catalogRevision = 0 { didSet { rooms?.reload() } }
    @ObservationIgnored var feedCache: (revision: Int, posts: [Experience])?
    /// The feed with your own posts merged in and sorted, for one revision of the catalog and one state of your posts.
    @ObservationIgnored var mergedFeedCache: (revision: Int, mine: [LocalProgress.MyPost], posts: [Experience])?
    @ObservationIgnored var savedFeedCache: (revision: Int, ids: Set<Int>, mine: [LocalProgress.MyPost], posts: [Experience])?
    /// How many times the merged feed was built, for a test that asking again doesn't.
    @ObservationIgnored var feedBuilds = 0
    @ObservationIgnored var companyEvidenceCache: (revision: Int, rows: [String: CompanyEvidence])?
    @ObservationIgnored var topCompaniesCache: (revision: Int, rows: [String: [String]]) = (0, [:])
    /// How many times a row's companies were read, for a test that drawing again doesn't.
    @ObservationIgnored var topCompaniesReads = 0
    @ObservationIgnored var companyDirectoryCache: (revision: Int, rows: [CatalogCompanies.Company])?
    @ObservationIgnored var companiesWithQuestionsCache: (revision: Int, rows: [CompanyBrowse.Entry])?
    @ObservationIgnored var allCompanyEntriesCache: (revision: Int, rows: [CompanyBrowse.Entry])?
    @ObservationIgnored var companyOrdersCache: (revision: Int, rows: [CompanyBrowse.Order: [CompanyBrowse.Entry]]) = (-1, [:])
    /// The Companies search's last answer, so drawing the page again never searches again.
    @ObservationIgnored var companyMatchesCache: (revision: Int, query: String, rows: [CompanyBrowse.Entry])?
    /// How many times the Companies search read the catalog, for a test that drawing again doesn't.
    @ObservationIgnored var companySearches = 0
    /// Questions whose hidden tests couldn't be fetched (offline, first time): their room runs the examples and says Submit needs a download.
    var testsMissing: Set<String> = []
    /// Bumped when progress or History changes what a status or a solved mark says, so a memoised Explore list is made again.
    @ObservationIgnored var statusRevision = 0
    @ObservationIgnored var exploreMemo: (key: ExploreKey, rows: [CatalogRepository.ExploreRow], byID: [String: CatalogRepository.ExploreRow])?
    @ObservationIgnored var listsCache = CatalogListCache()
    /// What an online assessment draws from, read once per catalog revision (`assessmentEntries`).
    @ObservationIgnored var assessmentEntriesCache: (revision: Int, entries: [CatalogEntry])?
    /// catalog.db is being made from the bundled shards (first launch, a damaged file): about a second, without the question pages.
    var isPreparingCatalog = false
    /// The question pages a first launch adds after its first screen (`CatalogFile.fillPages`); true when it added any. A page's read
    /// waits for it (`pagesReady`).
    @ObservationIgnored var pagesFill: Task<Bool, Never>?
    /// `openCatalog` has come back, with a catalog or without one. Until then an empty answer from the catalog says nothing.
    var catalogOpenFinished = false
    /// The launch's own work is done: the catalog opened (and a selection it doesn't list let go), History read, the first sync
    /// tried. Tests wait for it before they put up what that work could take down.
    @ObservationIgnored private(set) var launchWorkDone = false
    /// The catalog hasn't opened yet. Nothing that needs it is missing: it just isn't here yet.
    var isCatalogOpening: Bool { repo == nil && !catalogOpenFinished }
    /// History has been read once this launch. Until then an empty History says nothing.
    var historyRead = false
    /// A tour's stop holding the library in a loading state, to take its picture (`SharedTour`'s `loading:` stops). Never set otherwise.
    var loadingHold: LoadingHold?
    /// Explore's place, filters and list: kept for the whole launch (`exploreScreenModel()`).
    @ObservationIgnored var exploreModel: ExploreModel?
    /// What the signed pointer says about this version: current, an update to offer, or one that is required.
    var updateStatus = SyncClient.UpdateStatus.current
    /// "Later" on the update banner: it stays away until the next launch.
    var updateBannerDismissed = false
    /// Where the catalog stands against the server.
    var catalogSync = CatalogSyncState.idle
    /// When the last sync began, so a failed one is tried again after a while (`becameActive`).
    @ObservationIgnored var lastSyncAttempt: Date?
    /// When this launch last asked the API about the account (AccountCheck).
    @ObservationIgnored var lastAccountCheck: Date?
    /// The system sees a network path (`NetworkWatch`).
    var hasNetwork = true
    /// The last catalog request couldn't reach the server. Cleared when one gets through or
    /// the network comes back.
    var catalogUnreachable = false
    /// What catalog requests go through; tests replace it.
    @ObservationIgnored var catalogSession = URLSession.shared
    /// Nil once `stopWatchingNetwork()` has run (tests, which decide what the network is).
    @ObservationIgnored var networkWatch: NetworkWatch?
    /// What API requests go through; tests replace it.
    @ObservationIgnored var communitySession = URLSession.shared
    /// Signed in with GitHub or Google (Keychain), for sharing and "asked this too".
    var account: CommunityClient.Account? {
        didSet {
            // Clients built for a plan session read the session through this, so a sign-in after a 401 reaches their next Retry.
            planSession.set(account?.session ?? "", account: account?.accountID)
            // Another session, or none: what a request began under is no longer this account's to write (`refreshPlan`).
            if account?.session != oldValue?.session { planGeneration &+= 1 }
        }
    }
    /// The signed-in session as plan clients read it, and which plan request is the newest: a reply is kept only if nothing
    /// (a newer request, a sign-out, another account) has happened since it began.
    @ObservationIgnored let planSession = PlanSession("")
    @ObservationIgnored var planGeneration = 0
    /// Opens a checkout or manage page in the browser; tests replace it.
    @ObservationIgnored var openPlanURL: (URL) -> Void = { NSWorkspace.shared.open($0) }
    /// How many plan requests are in flight, whatever order their replies come in: `isPlanBusy` is true while any is.
    @ObservationIgnored var planInFlight = 0
    /// A sign-in again that came back as another OpenGrind account, held until the person says to switch to it. It is not saved, no
    /// write is sent under it and no client uses it until then.
    var pendingAccountSwitch: CommunityClient.Account?
    /// The paid plan as last seen: from the last fetch, kept on disk so the start check needs no network. Nil when
    /// signed out or never fetched.
    var plan: PlanState?
    /// Why the last fetch of the plan, a checkout or the manage page failed, in words.
    var planProblem: String?
    /// A plan fetch, a checkout or the manage page is in flight.
    var isPlanBusy = false
    /// The plan page being asked for now (checkout, a pack, manage), so its button can say so.
    var planPageOpening: PlanChoiceSheet.Choice?
    /// The sheet that says the plan has nothing to run on, with what to do about it; nil when it isn't up.
    var planSheet: PlanSheetRequest?
    /// The buy sheet (`PlanBuySheet`): the two offers, then the wait while paying in the browser, then done; nil when it isn't up.
    var planBuy: PlanBuyRequest?
    /// "Sign out on this computer?" is asked.
    var isSignOutConfirmPresented = false
    /// Adding this login answered 409: it already has its own OpenGrind account (`LinkConflictAlert`).
    var linkConflict: CommunityClient.Login?
    /// The sidebar's account popover is open.
    var isAccountPopoverPresented = false
    /// A tour's sample plan: nothing asks the plan's server, so what it set stays as it is.
    @ObservationIgnored var planIsSample = false
    /// A tour's sample says a session runs on the plan, for Sign out's disabled look (`SampleAccount`).
    var samplePlanSessionRunning = false
    /// Where the plan's server is, for tests, which have no signed pointer to carry one. Observed, like `pointerPlanBase`.
    var planBaseOverride: URL?
    /// The signed pointer's `planBase`, read at launch and after each sync (`refreshPlanBase`), so a view that asks whether the
    /// plan is offered is drawn again when the pointer brings one.
    var pointerPlanBase: URL?
    /// Why the last plan request failed, sorted, for the card's and the sheet's buttons (sign in again, update, try again).
    var planFailure: PlanFailure?
    /// Settings → Keys as a sheet over a room, which holds Settings (`useOwnKey`).
    var isKeySheetPresented = false
    /// The key sheet waits for the plan sheet to go first: two sheets can't be up at once.
    @ObservationIgnored var keySheetAfterPlanSheet = false
    /// `ownKeysCanRun`, kept for what it was worked out from.
    @ObservationIgnored var ownKeysMemo: (key: Int, value: Bool)?
    @ObservationIgnored lazy var planCache = PlanCache(fileURL: paths.planFile)
    /// Open while the sign-in sheet shows; `signInReason` says what it's for.
    var isSignInPresented = false
    var signInReason: String?
    /// The login the sheet starts at once when it opens ("Add Google" in Settings), instead of asking which.
    var signInAutoStart: CommunityClient.Login?
    /// The sheet signs in with a login the account already holds, instead of adding one.
    var signInAgain = false
    /// The app's own notices about sharing, at the top right of the library (`ShareNotices`).
    var shareNotices: [ShareNotice] = []
    /// The post just shared: Share shows its done screen until the page is left.
    var shareDone: Experience?
    /// Asks the API's question matcher; tests and tours put a fake here. Nil uses the API.
    @ObservationIgnored var questionMatcher: (any QuestionMatching)?

    /// Saved to `settings.json` on every change.
    var settings: OpenGrindSettings {
        didSet {
            if settings != oldValue { saveSettings() }
            BoardMotion.shared.reduced = reducesAnimations
            if settings.recognition.model != oldValue.recognition.model || settings.voice.engine != oldValue.voice.engine {
                if let speechDownloadsTracker { forgetUnneededVoiceModels(in: speechDownloadsTracker) }
            }
            if settings.appearance != oldValue.appearance {
                appearanceOverride = nil
                applyAppearance()
            }
            if settings.accent != oldValue.accent || settings.appIconMatchesAccent != oldValue.appIconMatchesAccent {
                if settings.accent != oldValue.accent { accentOverride = nil }
                applyColorTheme()
            }
        }
    }
    /// Whether the app's decoration stays still (Settings → Appearance → Reduce animations): your choice, else whether this is a low-end
    /// machine. A tour never asks the machine, so its pictures are the same on every one. The root view puts it in the environment.
    var reducesAnimations: Bool { settings.reducesAnimations(lowEnd: !options.isTour && Self.lowEndMachine) }
    private static let lowEndMachine = LowEndMachine.current

    /// A problem reading or writing settings, shown as a banner. The next settings save that works clears it.
    var settingsProblem: String?
    /// Something that went wrong with what you did: progress, a vote, a report or a flag that couldn't be saved, a post the server
    /// refused, a session that couldn't be deleted. Shown over every screen, a room's too, until it is dismissed; a settings save
    /// never clears it.
    var appProblem: String?
    /// A link opened the nearest page to the one it named: said under the top row until dismissed or the next move (`AppModel+Links`).
    var linkNote: String?
    /// A link that waits: for the catalog to open at launch, or for the room on screen to go ("Open when I finish").
    @ObservationIgnored var waitingLink: AppLink?
    /// The link whose question is up over a room, and whether leaving for it saves what was done there (Back's Leave) or, with nothing
    /// done, drops it.
    @ObservationIgnored var linkOverRoom: (link: AppLink, asked: Bool)?
    /// `--appearance=` for this launch, until the setting is changed.
    private(set) var appearanceOverride: AppAppearance?

    /// The appearance on screen: the launch flag's, else the setting's. Setting it saves the
    /// setting and switches every window at once, the editor included.
    var appearance: AppAppearance {
        get { appearanceOverride ?? settings.appearance }
        set {
            appearanceOverride = nil
            if settings.appearance == newValue { applyAppearance() } else { settings.appearance = newValue }
        }
    }

    /// `--accent=` for this launch, until the setting is changed.
    private(set) var accentOverride: String?

    /// The colour theme on screen: the launch flag's, else the setting's. Setting it saves the
    /// setting and recolours every window at once, the web pages and the Dock icon included.
    var colorTheme: ColorTheme {
        get { ColorTheme.named(accentOverride ?? settings.accent) }
        set {
            accentOverride = nil
            if settings.accent == newValue.id { applyColorTheme() } else { settings.accent = newValue.id }
        }
    }

    private(set) var practiced: Set<String> = []
    private(set) var history: [SessionHistoryEntry] = [] { didSet { historyRevision &+= 1 } }
    /// Move when History or the marks change, so `workFacts` is read once for each state of them.
    @ObservationIgnored var historyRevision = 0
    @ObservationIgnored var marksRevision = 0
    @ObservationIgnored var workFactsMemo: (key: [Int], facts: WorkFacts)?
    @ObservationIgnored var workKindsMemo: (revision: Int, kinds: [String: WorkKind])?
    @ObservationIgnored var questionRoundsMemo: (revision: Int, rounds: [String: String])?
    @ObservationIgnored var questionTraitsMemo:(revision: Int, traits: [String: CatalogRepository.QuestionTraits])?
    /// How many times the traits were read whole: once per catalog.
    @ObservationIgnored var questionTraitsReads = 0
    /// Nil until detection finishes (it runs `python3 --version` and friends, ~0.5 s).
    private(set) var toolchains: ToolchainReport?
    /// When the toolchains were last looked for, and whether a look is under way: a Check again
    /// that finds the same languages still shows it looked.
    private(set) var toolchainsCheckedAt: Date?
    private(set) var isCheckingToolchains = false
    /// How long to wait before each new look when this Mac didn't answer in time; tests set none or zero.
    @ObservationIgnored var toolchainRetryDelays: [Duration] = [.seconds(5), .seconds(20)]

    var section: Section = .home {
        didSet { if section != oldValue { path = [] } }
    }
    /// System Design's listing and filters.
    let systemDesign = SystemDesignModel()
    /// Behavioural and Fundamentals: the story on screen, your stories and the card marks.
    var rooms: RoomsModel!
    /// The orders pages step through, by the token a page keeps in its memo (`AppModel+Navigation`).
    @ObservationIgnored var decks: [(token: String, deck: QuestionDeck)] = []
    /// The open System Design question: it takes the window like a practice room does.
    var systemDesignPractice: SystemDesignPractice? { didSet { if systemDesignPractice !== oldValue { roomsChanged() } } }
    /// The question page's solution, read across the whole window over the library. Leaving the page closes it.
    var fullSolution: PageSolution?
    /// Pages pushed in the current section, the last on screen.
    var path: [Route] = []
    /// The way back and forward (`AppModel+Navigation`).
    var trail = NavigationTrail()
    /// What the page on screen has chosen (its tab, its level), kept with its place on the trail. No view observes it: a page saving a
    /// choice must not redraw itself for that.
    @ObservationIgnored var pageMemo: [String: String] = [:] {
        didSet {
            let card = OpenCard(memo: pageMemo)
            if card != openCard { openCard = card }
            let companies = CompanyBrowse.Choices(memo: pageMemo)
            if companies != companiesChoices { companiesChoices = companies }
            let drawn = pageMemo.filter { Self.drawnMemos.contains($0.key) }
            if drawn != drawnMemo { drawnMemo = drawn }
        }
    }
    /// The choices Home and Lists draw straight from, out of `pageMemo` where their pages see them change: a page that reads one with `memo`
    /// as it draws would keep the click and show nothing. The other pages hold their choices in a state of their own that starts from the memo.
    private(set) var drawnMemo: [String: String] = [:]
    /// A page that draws from another choice names it here.
    static let drawnMemos: Set = [HomeScreen.roundMemo, ListsView.allCardsMemo, ListsView.foldedMemo]
    /// What Companies shows, out of `pageMemo` where its page sees it change. The page draws only from this, and its
    /// controls write only the memo (`chooseCompanies`), so what Back brings back is what was on screen.
    private(set) var companiesChoices = CompanyBrowse.Choices()
    /// Counts arrivals at Companies, which then takes who is pinned afresh.
    var companiesArrivals = 0
    /// The card in this page's panel, out of `pageMemo` where views can see it change. It is what the panel and the lit row draw from.
    private(set) var openCard: OpenCard?
    /// Explore's list as it was when a card opened from this page changed it. Only pages outside Explore have one: Back and Forward to the page put the list back.
    @ObservationIgnored var exploreAsLeft: ExploreChoices?
    /// Counts `openCompany` landing on the company page already on screen, which then reads its new tab, role and level.
    var companyLandings = 0
    var filters = LibraryFilters()
    /// The question whose start sheet is up. Set by a tour, it opens the question's page and the sheet over it, as its Practice
    /// would; a random interview clears it so nothing gives the pick away.
    var selectedProblemID: String? {
        get { setup?.isRandom == false && setup?.isDesign == false ? setup?.entry.id : nil }
        set {
            guard newValue != selectedProblemID else { return }
            guard let id = newValue else {
                if setup?.isRandom == false { replaceSetup(with: nil) }
                return
            }
            if !path.contains(.question(id)) {
                let home: Section = [.settings, .history, .share].contains(section) ? .explore : section
                navigate(to: LibraryPlace(section: home, path: [.question(id)]))
            }
            if let entry = entry(id) { replaceSetup(with: makeSetup(for: entry, isRandom: false)) }
        }
    }
    /// The start sheet: up while this is set, for one question or a random pick.
    private(set) var setup: SetupModel?
    /// How many setups were made, for a test that one choice makes one.
    @ObservationIgnored private(set) var setupsMade = 0
    /// History's navigation stack: session ids whose reports are open, the last on screen.
    var historyPath: [String] = []
    var settingsPane = SettingsPane.keys
    /// The interview room (and then its report), which takes over the window.
    private(set) var interview: InterviewModel? { didSet { if interview !== oldValue { roomsChanged() } } }
    /// A practice attempt (no AI), which takes over the window like the room.
    private(set) var practice: PracticeModel? { didSet { if practice !== oldValue { roomsChanged() } } }
    /// Help's start sheet over the place it was asked from, while it is open.
    var helpStart: SetupModel?
    /// The attempt waiting under a help room: off screen, not closed, and saved only once.
    private(set) var attemptUnderHelp: (any HelpedAttempt)?
    /// The practice attempt waiting under a help room, when help joined one.
    var practiceUnderHelp: PracticeModel? { attemptUnderHelp as? PracticeModel }
    /// Turning help off, while it runs: the practice is already back on screen, but the help session is still ending (its final
    /// quiet code check included) and saved only after. Finish and quit await it, so "with help" is never lost.
    var helpTurnOff: Task<(any HelpedAttempt)?, Never>?
    var isTurningOffHelp: Bool { helpTurnOff != nil }
    /// The attempt's run count and language as help joined, to catch up on what changed in the help room once it has left.
    @ObservationIgnored var helpJoinMark: (runs: Int, language: CodeLanguage)?
    /// A card whose answer was revealed in a help room: the card's panel, drawn afresh as help leaves, opens it revealed.
    @ObservationIgnored var cardRevealedInHelp: String?
    /// What builds the AI side; practice never calls it (`AIFactories`). Tests replace it.
    @ObservationIgnored var factories = AIFactories.live
    /// Whether a question page and the start sheet load the speech models ahead of Start (`preloadSpeech`). Off in tests,
    /// which would otherwise load this Mac's real models.
    @ObservationIgnored var preloadsSpeech = true
    /// Questions a test lists without a catalog database, found by `entry(_:)` before the catalog. Always empty in the app.
    @ObservationIgnored var listedForTests: [String: CatalogEntry] = [:]
    /// Keys the provider accepted at a Start this run, with the key's change count then: not asked about again.
    @ObservationIgnored var keysAcceptedThisRun: [APIKeyAccount: Int] = [:]
    /// How long Start waits for a provider's answer about a key before starting without it.
    @ObservationIgnored var keyCheckTimeout: Duration = .seconds(5)
    /// The first screen is up, over the whole window: what you are preparing for (`FirstLaunchView`).
    var isOnboardingPresented = false
    /// Clear goal is being confirmed. Asked from the window's root too, except in the goal's own sheet, where nothing at the root can show.
    var asksToClearGoal = false
    /// The sheet for making a list, adding to one, or setting the goal, while it is open (Lists/ListSheets.swift).
    var listSheet: ListSheet?
    /// Settings → Voice → Add a voice, while its sheet is open.
    private(set) var addVoice: AddVoiceModel?
    /// ⌘F asked for Explore's search and no field has the focus yet (`SearchWell`). It lasts while
    /// Explore's list is on screen: going elsewhere drops it.
    var searchFocusPending = false
    /// The search box while it is open (⌘K).
    var searchBox: SearchBoxModel?
    /// The library's window, which the search box opens over.
    @ObservationIgnored weak var libraryWindow: NSWindow? {
        didSet { if oldValue !== libraryWindow { watchSheets(of: libraryWindow) } }
    }
    /// A sheet is attached to the library's window. Kept by the window's own will-begin and did-end notifications, because
    /// AppKit's `attachedSheet` can't be observed: what reads this redraws when a sheet comes or goes (`watchSheets(of:)`).
    var windowHasSheet = false
    @ObservationIgnored var sheetWatch: [NSObjectProtocol] = []
    /// The pages opened last, for the search box when nothing is typed.
    @ObservationIgnored var recentPlaces = RecentPlaces(stored: [])
    /// Where the model's remembered choices live (recent places, onboarding seen, a voice download asked for): the app's own
    /// defaults, or a suite of its own for a test app, so apps made by tests running side by side don't read each other's.
    @ObservationIgnored let defaults: UserDefaults
    /// The demo assistant's pace and a room's limit for reading the editor at its end: the app's own values; a test app sets an
    /// instant assistant and a hang-catcher limit, as its one main thread is shared by every suite.
    @ObservationIgnored var demoAssistantPacing: ScriptedChatModel.Pacing = .realistic
    @ObservationIgnored var roomCodeReadTimeout: Duration = .seconds(2)
    /// How long after a change a Codebase practice is kept again; a test app keeps only on Back and quitting, so nothing it checks
    /// moves under it.
    @ObservationIgnored var codebaseKeepPause: Duration? = .seconds(2)
    /// A question whose room is being opened straight from its Practice button, while its problem is read.
    var practiceOpening: String?
    /// The step on from a finished question of a list or round, while its room shows it.
    var practiceStep: PracticeStep?
    /// Back in a room asks this first, when something was done there (App/AppModel+RoomLeaving.swift).
    var roomLeave: RoomLeaveWords?
    /// A room is being left: Back and the sheet wait until it has gone.
    var isLeavingRoom = false
    /// Where a room was started from when starting it put the question's page on screen (a list, a company, Explore): a room's
    /// Back goes there, not to a page the person never opened (`roomOrigin(for:)`).
    var roomStartedFrom: LibraryPlace?

    @ObservationIgnored private var speechStack: SpeechStack?
    @ObservationIgnored private var voiceSamplePlayer: VoiceSamplePlayer?
    @ObservationIgnored private var speechDownloadsTracker: SpeechDownloads?
    /// Set (a moment after) the tracker is made, so the sidebar sees it without making one.
    private var speechDownloadsMade = false
    /// The microphone permission as last seen: read at launch, when the app comes back to the
    /// front (System Settings may have changed it), and after the app asks. Observed, so the
    /// start sheet follows it.
    private(set) var microphone = SpeechStack.microphoneAuthorization
    @ObservationIgnored private var becameActiveObserver: (any NSObjectProtocol)?
    @ObservationIgnored static let onboardingDefaultsKey = "onboardingCompleted"

    /// - Parameters:
    ///   - runner: the code runner every session shares; tests pass one with fixed toolchains so a test app never probes this Mac.
    ///   - defaults: where remembered choices are kept; tests pass a suite of their own.
    init(options: LaunchOptions, runner: LocalCodeRunner? = nil, defaults: UserDefaults = .standard) {
        self.options = options
        self.defaults = defaults
        recentPlaces = RecentPlaces(stored: defaults.stringArray(forKey: RecentPlaces.defaultsKey) ?? [])
        Log.echoToStandardError = options.demo
        var paths = options.resolvedDataRoot.map { OpenGrindPaths(root: $0) } ?? .standard
        paths.localCatalog = options.catalogDirectory
        self.paths = paths
        if options.usesKeychain && !LaunchOptions.isTestProcess {
            let root = paths.root
            updater = SparkleUpdater(feed: {
                ServerFile.config().flatMap { try? CatalogConfig.standard(directory: root, server: $0) }?.heldPointer()?.payload.mac?.update
            })
        } else {
            updater = NoUpdater()
        }
        // The launch, in this order: count it, start the updater, open user.db, then the rest.
        // A real launch (and a tour) brings old progress in off the main thread; a test's data root does it in place.
        let launch = StartUp.run(paths: paths, countsCrashes: options.resolvedDataRoot == nil && !options.demo, updater: updater,
                                 deferImport: options.resolvedDataRoot == nil || options.snapshotDirectory != nil)
        launchDecision = launch.decision
        launchGuard = launch.launchGuard
        previousLaunchStep = launch.previousStep
        userStore = launch.user
        progressStore = launch.user.map(UserProgressStore.init)
        questionFlagStore = launch.user.map(UserFlagStore.init)
        let saved = progressStore?.load() ?? LocalProgress()
        progress = saved
        lastSavedProgress = saved
        questionFlags = questionFlagStore?.load() ?? []
        userNotice = launch.user?.noticeText(extra: launch.importNotes)
        isImportingProgress = launch.importPending
        // Tests, tours and the demo never touch the Keychain or the environment's key (`Secrets`).
        keys = Secrets.keys(for: options)
        accountStore = Secrets.account(for: options)
        store = SessionStore(paths: paths)
        self.runner = runner ?? LocalCodeRunner()
        traceRecorder = TraceRecorder(runner: self.runner)
        let keyStore = keys
        keyControllers = Dictionary(uniqueKeysWithValues: APIKeyAccount.allCases.map { ($0, APIKeyController(account: $0, keys: keyStore)) })
        settingsStore = SettingsStore(paths: paths)
        let (loaded, problem) = settingsStore.loadOrDefaults()
        settings = loaded
        if settingsProblem == nil { settingsProblem = problem }
        appearanceOverride = options.appearance
        accentOverride = options.accent
        Self.current = self
        BoardMotion.shared.reduced = reducesAnimations
        rooms = RoomsModel(
            source: { [weak self] in self?.repo },
            // user.db when it is open; in memory (nothing kept) when the launch has no user.db.
            store: userStore.map { UserRoomsStorage(user: $0) } ?? RoomsMemoryStore())
        rooms.reload()
        // A story saved or a card marked changes what Explore's status column says.
        rooms.changed = { [weak self] in self?.statusRevision += 1 }
        applyAppearance()
        applyColorTheme()
        Log.notice("OpenGrind starting; data in \(paths.root.path)\(options.demo ? " (demo)" : "")")
        for problem in options.problems { Log.error("Launch argument: \(problem)") }

        if launchDecision != .recovery, options.forceOnboarding || (!options.demo && !options.screensTour && !options.themesTour && options.sharedTour == nil && !options.startSheetTour && !options.shellTour && !options.clickTour && !options.titleBarCheck && !options.reportLook && !options.designTour && !options.systemDesignTour && !options.systemDesignOpen && !options.solutionTour && !defaults.bool(forKey: Self.onboardingDefaultsKey)) {
            isOnboardingPresented = true
        }
        account = accountStore.load()
        planSession.set(account?.session ?? "", account: account?.accountID)
        plan = account == nil ? nil : planCache.load()
        // Asked once at launch, so the card and the start check aren't left on what an earlier launch saw. A pointer that brings
        // the address later asks then (`refreshPlanBase`).
        if account != nil, offersPlan { Task { await self.refreshPlan() } }
        networkWatch = NetworkWatch { [weak self] available in self?.networkChanged(available) }
        becameActiveObserver = NotificationCenter.default.addObserver(
            forName: NSApplication.didBecomeActiveNotification, object: nil, queue: .main
        ) { [weak self] _ in
            MainActor.assumeIsolated { self?.refreshMicrophone() }
        }
        guard launchDecision != .recovery else {
            Log.error("Recovery screen: the last launch stopped at \(previousLaunchStep)")
            return
        }
        // Open catalog.db first (from the shards that came with the app when there is no good file), then ask the pointer whether
        // anything is new. Two launches in a row that stopped early use the bundled catalog and don't sync.
        Task {
            if launch.importPending { await self.bringInOldProgress() }
            await self.loadCatalog()
            // The catalog is open: this launch got past the steps that could crash it.
            self.firstScreenShown()
            // A link that launched the app opens now that there is a catalog to find its page in.
            self.openWaitingLink()
            await self.reloadHistory()
            await self.syncCatalog()
            self.launchWorkDone = true
        }
        Task {
            // A look that answers later, whoever started it (a Run, a lesson), puts what it found on screen and settles the live try.
            await self.runner.onDetection { [weak self] found in Task { @MainActor in self?.heard(found) } }
            await self.detectToolchains()
        }
        resumeVoiceDownloadIfAsked()
    }

    /// Where the recovery screen's report goes. The signed pointer's `apiBase` once there is one (`SyncClient`), else the host in server.json.
    var recoveryAPIBase: URL { apiBase }

    /// The privacy policy, a page the API Worker serves beside the API: the same host as `apiBase`, so a fork's server serves its own.
    var privacyPolicyURL: URL { apiBase.appending(path: "privacy") }

    /// The first screen is up, so this launch wasn't a crash.
    func firstScreenShown() {
        guard !isRecovery else { return }
        launchGuard?.reachedFirstScreen()
    }

    // MARK: - Services

    /// The key field for `account`.
    func keyController(_ account: APIKeyAccount) -> APIKeyController {
        keyControllers[account]!
    }

    /// The speech stack, made on first use: only voice modes, onboarding's model downloads and
    /// the voice settings need it, and a text-only session should never create one.
    func speech() -> SpeechStack {
        if let speechStack { return speechStack }
        let stack = factories.speechStack(paths)
        speechStack = stack
        return stack
    }

    /// Starts loading the speech models a `kind` session in `mode` would use, so its Start finds them warm: they are let go a
    /// few minutes after the last voice session (`SpeechIdleRelease`). Only for Learn, Interview and help in a mode with
    /// speech; practice and typed sessions never make the speech stack. Only models already on disk.
    func preloadSpeech(kind: SessionKind, mode: IOMode, voice: VoiceSettings) {
        guard preloadsSpeech, !options.demo, kind != .practice, mode != .text else { return }
        let stack = speech()
        let recognition = settings.recognition
        Task { await stack.preload(mode: mode, voice: voice, recognition: recognition) }
    }

    /// The one voice sample player, made on first use. The demo's plays nothing (the demo
    /// makes no sound), so the tour can press it.
    var voiceSample: VoiceSamplePlayer {
        if let voiceSamplePlayer { return voiceSamplePlayer }
        let player: VoiceSamplePlayer
        if options.demo {
            player = .silent()
        } else {
            let stack = speech()
            player = VoiceSamplePlayer(backend: .init(
                voice: { await stack.voice(for: $0) },
                makeOutput: { [weak self] engine in
                    let speed = await self?.settings.speakingSpeed ?? .normal
                    return try await stack.makeSampleOutput(voice: engine, speed: speed)
                }))
        }
        voiceSamplePlayer = player
        return player
    }

    /// Samples wait while an interview is open: it owns the audio, and its voice is in use.
    var canPlayVoiceSample: Bool { interview == nil && practice == nil }

    /// Stops a sample if one was ever started.
    func stopVoiceSample() {
        voiceSamplePlayer?.stop()
    }

    /// Speech models on disk and downloading, made on first use (it needs the speech stack).
    var speechDownloads: SpeechDownloads {
        if let speechDownloadsTracker { return speechDownloadsTracker }
        let tracker = SpeechDownloads(speech: speech())
        speechDownloadsTracker = tracker
        // Not set here: this is often reached from a view's body, which mustn't change what other views observe.
        Task { @MainActor [weak self] in self?.speechDownloadsMade = true }
        return tracker
    }

    /// Reads the microphone permission again; assigns only on a change.
    func refreshMicrophone() {
        let now = SpeechStack.microphoneAuthorization
        if now != microphone { microphone = now }
    }

    /// Asks macOS for the microphone if it hasn't been asked, then reads the answer.
    func requestMicrophone() async {
        if SpeechStack.microphoneAuthorization == .notDetermined {
            _ = await SpeechStack.requestMicrophoneAccess()
        }
        refreshMicrophone()
    }

    /// The tracker if something has made it, for screens that show a download only when there is one (the sidebar).
    var speechDownloadsIfMade: SpeechDownloads? {
        speechDownloadsMade ? speechDownloadsTracker : nil
    }

    /// The collaborators for one interview, through `factories`.
    func services(for setup: InterviewSetup) -> SessionServices {
        factories.sessionServices(self, setup)
    }

    /// The real collaborators: the demo's scripted models, or the settings' models and keys.
    func liveServices(for setup: InterviewSetup) -> SessionServices {
        if options.demo {
            return SessionServices(
                models: .provided(DemoFailures.models(for: setup.problem, language: setup.language, learn: setup.isLearn, board: setup.board, walkthrough: setup.walks)),
                runner: runner, store: store, baseEngineSettings: DemoInterview.engineSettings,
                modelCheck: DemoFailures.modelCheck,
                modelSwitch: DemoFailures.modelSwitch(for: setup.problem, language: setup.language, board: setup.board))
        }
        // The recorder only once its canRecord() has said yes; until then a lesson records nothing and has no try.
        return SessionServices(models: .factory(keys), speech: setup.mode == .text ? nil : speech(), runner: runner, store: store,
                               runRecorder: canRecordRuns ? traceRecorder : nil, plan: planAccess)
    }

    // MARK: - Loading

    func loadCatalog() async {
        await openCatalog()
        let count = repo?.questionCount ?? 0
        await systemDesign.load(from: repo)
        Log.notice("Catalog: \(count) problems")
        if let id = selectedProblemID, entry(id) == nil, !options.demo { selectedProblemID = nil }
        if options.shellTour, !ScreensTour.started {
            ScreensTour.started = true
            Task { await ShellTour.run(self) }
        } else if options.clickTour, !ScreensTour.started {
            ScreensTour.started = true
            Task { await ClickTour.run(self) }
        } else if options.titleBarCheck, !ScreensTour.started {
            ScreensTour.started = true
            Task { await TitleBarCheck.run(self) }
        } else if options.screensTour, !ScreensTour.started {
            ScreensTour.started = true
            Task { await ScreensTour.run(self) }
        } else if options.themesTour, !ScreensTour.started {
            ScreensTour.started = true
            Task { await ThemesTour.run(self) }
        } else if options.sharedTour != nil, !ScreensTour.started {
            ScreensTour.started = true
            Task { await SharedTour.run(self) }
        } else if options.startSheetTour, !ScreensTour.started {
            ScreensTour.started = true
            Task { await StartSheetTour.run(self) }
        } else if options.systemDesignTour, !ScreensTour.started {
            ScreensTour.started = true
            Task { await SystemDesignTour.run(self) }
        } else if options.designTour, !ScreensTour.started {
            ScreensTour.started = true
            Task { await DesignRoomTour.run(self) }
        } else if options.codebaseTour, !ScreensTour.started {
            ScreensTour.started = true
            Task { await CodebaseRoomTour.run(self) }
        } else if options.buildTour, !ScreensTour.started {
            ScreensTour.started = true
            Task { await BuildRoomTour.run(self) }
        } else if options.solutionTour, !ScreensTour.started {
            ScreensTour.started = true
            Task { await SolutionTour.run(self) }
        } else if options.reportLook, !ScreensTour.started {
            ScreensTour.started = true
            Task { await ReportLookTour.run(self) }
        } else if options.systemDesignOpen, systemDesignPractice == nil {
            Task { await SystemDesignTour.openFirstSolution(self) }
        } else if options.demo, options.demoStartsInterview, interview == nil, setup == nil, !options.screensTour, !options.titleBarCheck { startDemo() }
    }

    func reloadHistory() async {
        let store = store
        let loaded = await Task.detached { store.history() }.value
        // A session of a question that was merged into another shows under the question that stayed.
        let former = UserStore.resolve(repo?.formerIDs() ?? [:])
        var entries = loaded
        for index in entries.indices {
            if let kept = former[entries[index].record.problem.id] { entries[index].record.problem.id = kept }
        }
        history = entries
        historyRead = true
        practiced = Set(entries.filter(\.isComplete).map(\.problem.id))
        // A page that isn't a session's (Your progress, an online assessment's) stays while it still has something to show.
        for id in historyPath where !HistoryPage.keeps(id, in: entries) { forgetReport(id) }
        historyPath.removeAll { id in !HistoryPage.keeps(id, in: entries) }
        statusRevision += 1
        // user.db keeps an index of attempts and each question's status, so Explore can join on them. Marks are read
        // here, now, not before the History scan began.
        progressStore?.indexAttempts(entries, former: former)
        progressStore?.refreshStatuses(history: entries, marks: progress.marks, former: former)
    }

    /// Looks for the toolchains: at launch, and again on Check again (the runner forgets what it found first). A language this Mac
    /// didn't answer about in time shows "Couldn't check just now", never "Not found", and is looked for again after each of
    /// `toolchainRetryDelays`, while the button says it is checking.
    func detectToolchains() async {
        guard !isCheckingToolchains else { return }
        isCheckingToolchains = true
        defer { isCheckingToolchains = false }
        if toolchainsCheckedAt != nil { await runner.redetect() }
        var found = await runner.detection()
        for delay in toolchainRetryDelays where !found.isComplete {
            publishToolchains(found)
            Log.notice("Toolchains: no answer in time for \(found.unchecked.map(\.displayName).sorted().joined(separator: ", ")); looking again")
            try? await Task.sleep(for: delay)
            found = await runner.detection()
        }
        publishToolchains(found)
        // The runner keeps a complete answer, so this reads what was just found. An incomplete one is settled by the look that
        // completes it, whoever asks for it (`heard`); asked here, it would start another look and read "no" for a Python unanswered.
        if found.isComplete { canRecordRuns = await traceRecorder.canRecord() }
    }

    /// A look the runner made for anyone. While the app's own look runs, it publishes what it finds itself.
    func heard(_ found: ToolchainDetection) {
        guard !isCheckingToolchains else { return }
        publishToolchains(found)
        // Only a complete answer: the recorder's own look would otherwise start another, and an unchecked Python is not a "no".
        if found.isComplete { Task { canRecordRuns = await traceRecorder.canRecord() } }
    }

    private func publishToolchains(_ found: ToolchainDetection) {
        toolchains = ToolchainReport(found)
        toolchainsCheckedAt = Date()
        Log.notice("Toolchains: \(found.toolchains.map(\.version).joined(separator: ", "))")
    }

    // MARK: - Library

    /// Finished sessions, newest first, for the sidebar's Recent list.
    var recentSessions: [SessionHistoryEntry] {
        Array(history.filter { $0.isComplete && $0.hasOwnRow && $0.problem.sessionFormat != .systemDesign }.prefix(3))
    }

    /// The problems in History, for Learn's teacher to connect a new one to: the same kind of session only.
    func priorProblems(excluding problemID: String) -> [PriorProblem] {
        let format: SessionFormat = entry(problemID)?.domain == "system-design" || systemDesign.listing(problemID) != nil ? .systemDesign
            : entry(problemID)?.isBuild == true ? .build : .coding
        return SessionStore.priorProblems(from: history.filter { $0.problem.sessionFormat == format }, excluding: problemID, topics: { self.entry($0)?.topics.map(self.topicName) ?? [] })
    }

    /// Whether the library may start something new: not while a room is open or a setup is
    /// connecting (picking another problem then used to open the old one's room anyway).
    var canStartSomethingNew: Bool { interview == nil && practice == nil && systemDesignPractice == nil }

    /// A random question from `ids` (a list's), else from what the library shows (`randomCandidates`),
    /// straight to its setup. An interview keeps the question's name hidden until the report; Learn and
    /// Practice show it. `RandomPick` says which questions each kind leans towards.
    func startRandom(_ kind: SessionKind, from ids: [String]? = nil) {
        guard isWindowFree else { return }
        startRandom(kind, among: ids.map { $0.compactMap { entry($0) } } ?? randomCandidates())
    }

    /// What Random draws from with no list given: the list Explore shows while Explore is on screen,
    /// with its category, track, filters and search; else every question. The demo's own filters
    /// (`filters`) come first.
    func randomCandidates() -> [CatalogEntry] {
        randomList?.listedEntries() ?? visibleProblems
    }

    /// Explore's list while Explore is the page, the one Random draws from.
    private var randomList: ExploreModel? {
        !filters.isFiltering && section == .explore && path.isEmpty ? exploreModel : nil
    }

    /// Whether Random of this kind has anything to pick: not while a room is open, and on Explore only if a listed
    /// question has that room (the 60 low-level design questions have only Practice). Anywhere else the whole library draws.
    func canStartRandom(_ kind: SessionKind) -> Bool {
        !isNavigationHeld && !isSheetUp && (randomList?.listedModes.contains(kind) ?? true)
    }

    func startRandom(_ kind: SessionKind, among candidates: [CatalogEntry]) {
        guard isWindowFree else { return }
        let playable = candidates.filter { $0.supports(kind) }
        guard let pool = openableNow(playable) else { return }
        let last = history.first(where: \.isComplete)?.problem.id
        guard let id = RandomPick.choose(from: pool.map { ($0.id, status(of: $0.id)) }, for: kind, last: last),
              let pick = pool.first(where: { $0.id == id }) else { return }
        guard kind == .interview else {
            startSession(on: pick.id, kind: kind)
            return
        }
        // The pick's sheet over the page being browsed, which stays as it is: nothing on screen names the question.
        selectedProblemID = nil
        replaceSetup(with: SetupModel(app: self, entry: pick, isRandom: true, kind: .interview))
        setupsMade += 1
    }

    /// "Random interview": a hidden pick from the current filter (or from `ids`, for an
    /// assessment from a list).
    func startRandomInterview(from ids: [String]? = nil) { startRandom(.interview, from: ids) }

    /// Help → Welcome to OpenGrind…: the first screen again, with what was chosen. Never over a room or a sheet.
    func presentWelcome() {
        guard isWindowFree else { return }
        isOnboardingPresented = true
    }

    /// ⌘F: Explore's search, from wherever the library is, or Companies' own search with Companies on screen. Nothing moves behind
    /// a room, a setup that is connecting or a sheet.
    func focusSearch() {
        guard isWindowFree else { return }
        if !searchesCompanies, section != .explore || !path.isEmpty { show(.explore) }
        searchFocusPending = true
    }

    /// Companies is on screen, so ⌘F searches its companies rather than Explore's questions.
    var searchesCompanies: Bool { section == .companies && path.isEmpty }

    func makeSetup(for entry: CatalogEntry, isRandom: Bool, kind: SessionKind? = nil, prefill: StartPrefill? = nil, run: AssessmentRunSheet? = nil) -> SetupModel {
        setupsMade += 1
        return SetupModel(app: self, entry: entry, isRandom: isRandom, kind: kind, prefill: prefill, run: run)
    }

    func replaceSetup(with model: SetupModel?) {
        if let old = setup, old !== model {
            old.markDiscarded()
            Task { await old.discard() }
        }
        setup = model
    }

    /// The start sheet's Cancel (or Escape): the sheet goes, and anything it was preparing with it. Not while a Codebase room
    /// is being opened from it, which has its own way back.
    func closeStartSheet() {
        guard let setup, setup.codebase?.isStarting != true else { return }
        replaceSetup(with: nil)
    }

    /// Remembers the setup screen's choices as the next defaults. The caller passes the old value for a choice the sheet didn't offer.
    func rememberChoices(language: CodeLanguage, durationMinutes: Double, strictness: Strictness, teaching: TeachingStyle, mode: IOMode, voice: VoiceSettings) {
        settings.interview.language = language
        settings.interview.durationMinutes = durationMinutes
        settings.interview.strictness = strictness
        settings.interview.teaching = teaching
        if !options.demo { settings.interview.mode = mode }
        settings.voice = voice
    }

    // MARK: - Cloned voices

    var clonedVoiceFiles: ClonedVoiceFiles { ClonedVoiceFiles(paths: paths.audio) }

    /// Opens Add a voice for the view `host` (nil: whichever Voice pane is showing).
    func presentAddVoice(host: UUID?) {
        guard addVoice == nil else { return }
        stopVoiceSample()
        addVoice = AddVoiceModel(
            host: host, backend: addVoiceBackend(),
            recorder: VoiceRecorder(environment: options.demo ? .demo : .microphone),
            player: options.demo ? SilentClipPlayer() : SpeakerClipPlayer())
    }

    /// The sheet closed; `voice` is the one it made, if Save was pressed.
    func closeAddVoice(saving voice: ClonedVoice?) {
        if let voice { addClonedVoice(voice) }
        addVoice = nil
    }

    /// Adds a voice to the list and makes it the interviewer's.
    func addClonedVoice(_ voice: ClonedVoice) {
        var updated = settings
        updated.clonedVoices.removeAll { $0.id == voice.id }
        updated.clonedVoices.append(voice)
        updated.voice = .clone(voice.id)
        settings = updated
    }

    func renameClonedVoice(_ id: UUID, to name: String) {
        let name = name.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !name.isEmpty, let index = settings.clonedVoices.firstIndex(where: { $0.id == id }) else { return }
        settings.clonedVoices[index].name = name
    }

    /// Deletes a voice and its files. Whatever had it chosen (Settings, an open setup) goes
    /// back to the default voice.
    func deleteClonedVoice(_ id: UUID) {
        guard let voice = settings.clonedVoices.first(where: { $0.id == id }) else { return }
        if voiceSamplePlayer?.current?.cloneID == id { stopVoiceSample() }
        var updated = settings
        updated.clonedVoices.removeAll { $0.id == id }
        if updated.voice.cloneID == id { updated.voice = VoiceSettings() }
        settings = updated
        if setup?.voice.cloneID == id { setup?.voice = VoiceSettings() }
        clonedVoiceFiles.delete(voice)
        if let speechStack { Task { await speechStack.forgetClone(id) } }
    }

    /// Reading, cloning and deleting for Add a voice. The demo's writes its clip under the
    /// demo's data root and makes no voice: it walks through the steps and its sample is silent.
    private func addVoiceBackend() -> AddVoiceModel.Backend {
        let files = clonedVoiceFiles
        let read: @Sendable (URL) async throws -> [Float] = { url in
            try await Task.detached { try VoiceClip.read(url) }.value
        }
        if options.demo {
            return AddVoiceModel.Backend(
                read: read,
                clone: { id, clip, progress in
                    try files.write(clip, for: id)
                    for fraction in [0.0, 0.3, 0.65, 1.0] {
                        await progress(.downloadingEncoder(fraction: fraction))
                        try await Task.sleep(for: .milliseconds(600))
                    }
                    await progress(.encoding)
                    try await Task.sleep(for: .milliseconds(900))
                },
                discard: { id in files.delete(id: id) })
        }
        let stack = speech()
        return AddVoiceModel.Backend(
            read: read,
            clone: { id, clip, progress in
                try files.write(clip, for: id)
                try await stack.cloneVoice(id, progress: progress)
            },
            discard: { id in
                files.delete(id: id)
                await stack.forgetClone(id)
            })
    }

    // MARK: - History

    /// "Practice again" and "Interview again" from an attempt or a report: the question's start sheet, filled in from that attempt
    /// (its session, format, language, talk mode and length). A random interview's question is shown named: the
    /// same question is what was asked for.
    func practiseAgain(problemID: String, sessionID: String? = nil) {
        guard canStartSomethingNew, let entry = entry(problemID) else { return }
        let attempt = sessionID.flatMap { id in history.first { $0.id == id } }
        showStartSheet(for: entry, kind: nil, prefill: attempt.map(StartPrefill.init(entry:)))
    }

    // MARK: - The room

    func enterRoom(_ model: InterviewModel) {
        stopVoiceSample()
        model.flagOffer = flagSubject(model.setup.problem.id)
        model.overview = entry(model.setup.problem.id)?.overview
        interview = model
        setup = nil
        selectedProblemID = nil
        if options.demo, options.autoplay, !DemoFailureTour.isRunning, !DemoReportTour.isRunning, !DemoLearnTour.isRunning, !DemoHelpTour.isRunning {
            Task { await DemoAutoplay.run(model, app: self) }
        }
    }

    /// Puts a practice room on screen, in place of the setup or an interview room
    /// (`continueWithoutInterviewer`).
    func showPractice(_ model: PracticeModel) {
        stopVoiceSample()
        model.flagOffer = flagSubject(model.problem.id)
        model.overview = entry(model.problem.id)?.overview
        interview = nil
        practice = model
        setup = nil
        selectedProblemID = nil
        practiceStep = nil
    }

    /// Puts a help room over the attempt it joined: the attempt leaves the screen, open, and waits. A page under
    /// it (one that makes no attempt) simply stays where it is, under the room.
    func showHelpRoom(_ room: InterviewModel, over attempt: any HelpedAttempt) {
        stopVoiceSample()
        room.flagOffer = flagSubject(room.setup.problem.id)
        room.overview = entry(room.setup.problem.id)?.overview
        attemptUnderHelp = attempt
        if attempt === practice { practice = nil }
        interview = room
        helpStart = nil
    }

    /// Takes the help room off screen and puts its attempt back, as it was left. Returns it; nil when no help room is up.
    @discardableResult
    func clearHelpRoom() -> (any HelpedAttempt)? {
        guard let under = attemptUnderHelp else { return nil }
        interview = nil
        attemptUnderHelp = nil
        if let under = under as? PracticeModel { practice = under }
        return under
    }

    /// Takes the practice room off screen (`leavePractice` closes it first).
    func clearPractice() {
        practice = nil
        practiceStep = nil
    }

    /// Takes a finished room off screen without opening its report (the summary's "Interview on
    /// this" goes to the setup instead).
    func leaveRoomQuietly() {
        guard let interview else { return }
        interview.close()
        self.interview = nil
        Task { await reloadHistory() }
    }

    /// Takes a closed interview room off screen, leaving the page under it as it was (Back in a room).
    func clearInterview() {
        interview = nil
    }

    /// Back from the room (after its report) to History, with the session's report open.
    func leaveRoom() {
        let sessionID = interview?.sessionDirectoryID
        interview?.close()
        interview = nil
        showAfterRoom(sessionID: sessionID) { [self] in
            if section != .explore || !path.isEmpty { show(.explore) }
        }
    }

    /// Out of a room: its saved session's page at once, so the library's last page never shows between the two (`HistoryStack` waits for
    /// the list). `otherwise` runs when nothing was saved, or the session turns out not to be there once the list has been read again.
    func showAfterRoom(sessionID: String?, otherwise: @escaping () -> Void) {
        if let sessionID { openReport(sessionID) } else { otherwise() }
        Task {
            await reloadHistory()
            if let sessionID, !history.contains(where: { $0.id == sessionID }) { otherwise() }
        }
    }

    /// The `--demo` launch: a text interview on the first (or chosen) problem, started at once.
    private func startDemo() {
        guard let repo else { return }
        var first = CatalogRepository.ExploreQuery()
        first.sort = .title
        first.limit = 1
        let entry = options.demoProblemID.flatMap { entry($0) } ?? repo.explore(first).first.flatMap { entry($0.id) }
        guard let entry else {
            Log.error("Demo: the problem library is empty; nothing to interview on.")
            return
        }
        Log.notice("Demo: starting a text interview on \(entry.id)")
        let model = makeSetup(for: entry, isRandom: false)
        model.mode = .text
        setup = model
        Task { await model.start() }
    }

    // MARK: - Settings

    private func saveSettings() {
        do {
            try settingsStore.save(settings)
            settingsProblem = nil
        } catch {
            settingsProblem = "Settings couldn't be saved: \(error.localizedDescription)"
        }
    }

    /// Sets `NSApp.appearance`, which every window, sheet, popover and menu follows, and with
    /// them the palette's dynamic colours. The editor's web page is told separately
    /// (`InterviewScreen`), because "match the app" is resolved in Swift.
    func applyAppearance() {
        let target: NSAppearance? = switch appearance {
        case .system: nil
        case .light: NSAppearance(named: .aqua)
        case .dark: NSAppearance(named: .darkAqua)
        }
        let app = NSApplication.shared
        guard app.appearance?.name != target?.name else { return }
        app.appearance = target
        Log.notice("Appearance: \(appearance.rawValue)")
    }

    /// Light to dark, or dark to light, from what is on screen (the system's look under Match the system): a room's theme switch and ⌥⌘L.
    /// Match the system stays in Settings.
    func switchTheme() {
        let dark = NSApplication.shared.effectiveAppearance.bestMatch(from: [.aqua, .darkAqua]) == .darkAqua
        appearance = dark ? .light : .dark
    }

    /// Puts `colorTheme` on screen (`ThemeState`, which `Palette` and the web pages follow) and
    /// gives the Dock its icon (`dockIconToRemember` says what the Dock plug-in is told).
    func applyColorTheme() {
        let theme = colorTheme
        if ThemeState.shared.current != theme {
            ThemeState.shared.current = theme
            Log.notice("Colour: \(theme.id)")
            NotificationCenter.default.post(name: .colorThemeDidChange, object: nil)
        }
        AppIcon.apply(settings.appIconMatchesAccent ? theme : .default,
                      remember: Self.dockIconToRemember(settings: settings, options: options))
    }

    /// The theme whose icon the Dock plug-in shows while the app is closed: the saved choice's, never `--accent=`'s, which
    /// is for this launch only. Nil when this launch mustn't tell the plug-in at all: a tour, the demo or a launch on another
    /// data root must not change the person's own Dock.
    static func dockIconToRemember(settings: OpenGrindSettings, options: LaunchOptions) -> ColorTheme? {
        guard !options.isTour, !options.demo, options.dataRoot == nil else { return nil }
        return settings.appIconMatchesAccent ? ColorTheme.named(settings.accent) : .default
    }

    /// The first screen is done with: what was chosen is kept, or with nil ("Just looking around") whatever was there stays.
    func completeOnboarding(_ chosen: Preparing? = nil) {
        if let chosen { settings.preparing = chosen }
        defaults.set(true, forKey: Self.onboardingDefaultsKey)
        isOnboardingPresented = false
    }

    // MARK: - Quitting

    /// How long a quit waits for a report that is being written before abandoning it: long
    /// enough for one that was nearly done, short enough that quitting still feels like it.
    nonisolated static let quitReportGrace: Duration = .seconds(12)

    /// Whether quitting now needs to finish something first: a live interview to end and save,
    /// a report being written, or a draft worth keeping (the same test the draft's own save uses).
    var needsCleanupBeforeQuit: Bool {
        helpStart != nil || helpTurnOff != nil || interview.map { $0.isLive || $0.isFinishing }
            ?? practice.map { !$0.isFinished && ($0.hasWork || $0.build?.hasProgress == true) }
            ?? systemDesignPractice?.board.hasDrawn ?? false
    }

    /// Asks before quitting when a Build draft couldn't be saved; the room promised the draft is kept. Swapped in tests.
    @ObservationIgnored var confirmQuitWithoutDraft: @MainActor (String) async -> Bool = AppModel.askToQuitWithoutDraft

    /// Whether the quit goes ahead: after the cleanup, unless a draft couldn't be saved and the person keeps the app open.
    /// A tour or a capture copy never waits on a question: it closes itself.
    func shouldQuit() async -> Bool {
        guard let reason = await prepareForQuit() else { return true }
        if options.isTour || options.snapshotDirectory != nil { return true }
        return await confirmQuitWithoutDraft(reason)
    }

    /// The question's words: the reason as one sentence, then what quitting loses.
    static func quitWithoutDraftText(_ reason: String) -> String {
        "\(PracticeModel.asSentence(reason)) If you quit now, what you changed since it was last saved is lost."
    }

    /// The system's quit confirmation, as a sheet on the window. Cancel is the default, so Return and Escape keep the app open.
    /// The window is brought back first when it was closed, minimised or hidden, so the question and the room are both seen.
    static func askToQuitWithoutDraft(_ reason: String) async -> Bool {
        let alert = NSAlert()
        alert.alertStyle = .warning
        alert.messageText = "Quit without saving your draft?"
        alert.informativeText = quitWithoutDraftText(reason)
        alert.addButton(withTitle: "Cancel")
        alert.addButton(withTitle: "Quit anyway").hasDestructiveAction = true
        NSApp.activate()
        guard let window = await AppModel.current?.windowForQuestion() else { return alert.runModal() == .alertSecondButtonReturn }
        let response = await withCheckedContinuation { (done: CheckedContinuation<NSApplication.ModalResponse, Never>) in
            alert.beginSheetModal(for: window) { done.resume(returning: $0) }
        }
        return response == .alertSecondButtonReturn
    }

    /// Opens the main window again after it was closed. Set by the window's root view; nil in tests that don't make one.
    @ObservationIgnored var reopenWindow: (@MainActor () -> Void)?

    /// The window a question that must be seen goes on, shown again first. Closing the window quits the app, so a quit's question can
    /// come after the window has gone: it is opened again, and the room is still the app's, so Cancel leaves it on screen. Nil when
    /// no window could be shown; a sheet never goes on a window nobody can see.
    func windowForQuestion() async -> NSWindow? {
        if NSApp.isHidden { NSApp.unhide(nil) }
        if let window = libraryWindow, window.isMiniaturized { window.deminiaturize(nil) }
        if libraryWindow?.isVisible != true { reopenWindow?() }
        for _ in 0..<50 where libraryWindow?.isVisible != true { try? await Task.sleep(for: .milliseconds(20)) }
        guard let window = libraryWindow, window.isVisible, window.attachedSheet == nil else { return nil }
        return window
    }

    /// Ends a running interview without a report (saving the transcript, the code as it is on
    /// screen, and the outcome), or gives a report already being written `quitReportGrace` and
    /// then abandons it. Either way History shows the session finished and can write the report.
    /// Returns why a Build draft couldn't be saved, before anything else is closed, or nil.
    @discardableResult
    func prepareForQuit(grace: Duration = AppModel.quitReportGrace) async -> String? {
        // A story typed and not yet saved waits in user.db for the next visit.
        rooms?.keepDraftsNow()
        // A help start still connecting is given up, its session discarded.
        if helpStart != nil { await closeHelpStart() }
        // Help ends first, and a turn-off already in flight is waited for, so its practice is back and is saved with it.
        if interview?.isHelp == true || helpTurnOff != nil { await turnOffHelp(steppingOn: false) }
        // A practice attempt is saved as it stands. A Build project stays a draft, to come back to.
        if let practice {
            // An online assessment's clock stops; the part under way is saved as it stands.
            practice.assessment?.stop()
            if practice.build != nil {
                guard await practice.flushBuildDraft() else { return practice.saveProblem ?? PracticeModel.draftProblemPrefix }
            } else if practice.keepsToResume {
                // A Codebase practice stays unfinished, to resume.
                guard await practice.flushCodebaseKeep() else { return practice.saveProblem ?? PracticeModel.draftProblemPrefix }
            } else {
                await practice.finish()
            }
        }
        // The last strokes of a system design drawing, from before the board went still.
        await closeSystemDesign()
        guard let interview else { return nil }
        await interview.endForQuit(grace: grace)
        return nil
    }
}
