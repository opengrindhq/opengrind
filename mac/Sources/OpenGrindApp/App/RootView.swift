import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// The main window: the library (sidebar and a content panel) or, while an interview is on,
/// the interview room and then its report, which take the whole window like a call would.
struct RootView: View {
    @Bindable var app: AppModel
    @Environment(\.openWindow) private var openWindow
    @Environment(\.accessibilityReduceMotion) private var systemReducesMotion

    var body: some View {
        let screen = app.windowScreen
        PageSwap(key: screen.key) {
            switch screen {
            case .recovery:
                RecoveryView(app: app)
            case .importing:
                ImportingView()
            case .requiredUpdate:
                RequiredUpdateView(app: app)
            case .firstLaunch:
                FirstLaunchView(app: app)
            case .interview(let interview):
                InterviewScreen(model: interview, app: app)
            case .practice(let practice):
                PracticeScreen(model: practice, app: app)
                    .id(ObjectIdentifier(practice))  // each question its own editor, even one opened straight after another
            case .systemDesign(let practice):
                SystemDesignScreen(model: practice, app: app)
                    .id(ObjectIdentifier(practice))  // each question its own board, even one opened straight after another
            case .library:
                LibraryScreen(app: app)
            }
        }
        // The shell and click tours click through the app's event queue while the app stays in
        // the background, where a click is otherwise taken as the window's activation.
        .allowsWindowActivationEvents(app.options.shellTour || app.options.clickTour || app.options.titleBarCheck ? true : nil)
        .background(Palette.base)
        // The main window, whichever screen is in it: a room keeps it too, so its sheets are seen (`windowHasSheet`). A screen
        // going away reports no window; the window itself stays.
        .background(WindowReporter { if let window = $0 { app.libraryWindow = window } })
        // From the window's very top, so the toolbar's row is the page's own top row.
        .ignoresSafeArea()
        .modifier(WindowTopRow())
        // A quit's question after the window was closed opens it again, with the room still in it.
        .onAppear { app.reopenWindow = { [openWindow] in openWindow(id: "main") } }
        // Over the library and every room: a save that failed during a practice is said there.
        .overlay(alignment: .top) { ProblemBanners(app: app) }
        .sheet(item: $app.listSheet) { sheet in
            ListSheetHost(app: app, start: sheet)
        }
        // The one start sheet for every session on every question. On the window, so an "again" from a report in
        // the room's window still has it once the room has gone.
        .sheet(item: Binding(get: { app.setup.flatMap { $0.isHelp ? nil : $0 } }, set: { if $0 == nil { app.closeStartSheet() } })) { setup in
            StartSheet(model: setup, app: app)
        }
        .clearGoalDialog(app: app, isPresented: $app.asksToClearGoal)
        // Back in a room where something was done. Nothing is lost either way, so nothing here is red. Return
        // stays, as End's own confirmation ignores Return: leaving ends the attempt, so it takes a click.
        .confirmationDialog(
            app.roomLeave?.title ?? "Leave?",
            isPresented: Binding(get: { app.roomLeave != nil }, set: { if !$0 { app.roomLeaveDismissed() } }),
            titleVisibility: .visible, presenting: app.roomLeave
        ) { words in
            Button(words.leave) { app.confirmRoomLeave() }
            Button(words.stay, role: .cancel) { app.cancelRoomLeave() }
                .keyboardShortcut(.defaultAction)
        } message: { words in
            Text(words.message)
        }
        .accountSheets(app: app, over: .window)
        // Every view that moves on its own reads this, not the system's setting alone.
        .environment(\.reducesMotion, systemReducesMotion || app.reducesAnimations)
    }
}

extension EnvironmentValues {
    /// Whether motion stays still: the system's Reduce Motion, or the app's own Reduce animations (`AppModel.reducesAnimations`).
    @Entry var reducesMotion = false
}

/// Where the account's sheets open from. A window shows one sheet at a time and keeps a second waiting until the first closes, so while
/// the start sheet is up they open over it, from inside it, and the window's own copies stay shut. Cancelling one leaves the sheet
/// underneath as it was.
enum AccountSheetHost: Equatable { case window, startSheet }

extension View {
    /// The sign-in, buy, plan and key sheets, and the account's alerts.
    func accountSheets(app: AppModel, over host: AccountSheetHost) -> some View {
        modifier(AccountSheets(app: app, host: host))
    }
}

private struct AccountSheets: ViewModifier {
    @Bindable var app: AppModel
    let host: AccountSheetHost

    /// Whether these copies are the ones to show: the start sheet's while it is up, else the window's.
    private var mine: Bool { host == (app.setup != nil && app.setup?.isHelp != true ? .startSheet : .window) }

    func body(content: Content) -> some View {
        content
            .sheet(isPresented: Binding(get: { mine && app.isSignInPresented }, set: { if mine { app.isSignInPresented = $0 } })) {
                SignInSheet(app: app)
            }
            .sheet(item: Binding(get: { mine ? app.planBuy : nil }, set: { if mine { app.planBuy = $0 } })) { request in
                PlanBuySheet(app: app, request: request)
            }
            .sheet(item: Binding(get: { mine ? app.planSheet : nil }, set: { if mine { app.planSheet = $0 } }), onDismiss: {
                if mine { app.planSheetDismissed() }
            }) { request in
                PlanChoiceSheetView(app: app, request: request)
            }
            .alert("Sign out on this computer?",
                   isPresented: Binding(get: { mine && app.isSignOutConfirmPresented }, set: { if mine { app.isSignOutConfirmPresented = $0 } })) {
                Button("Cancel", role: .cancel) {}
                Button("Sign out") { app.signOut() }
                    .keyboardShortcut(.defaultAction)
            } message: {
                Text(SignOutWords.message(app))
            }
            .alert(app.linkConflict.map { "That \($0.displayName) account already has its own OpenGrind account" } ?? "",
                   isPresented: Binding(get: { mine && app.linkConflict != nil }, set: { if mine, !$0 { app.linkConflict = nil } })) {
                Button("OK") { app.linkConflict = nil }
                    .keyboardShortcut(.defaultAction)
            } message: {
                Text(app.linkConflict.map { "Sign out and sign in with \($0.displayName) to use that one." } ?? "")
            }
            // "Use my own key" over a room, which holds Settings: Keys as a sheet, as a paused room's Open Keys does.
            .sheet(isPresented: Binding(get: { mine && app.isKeySheetPresented }, set: { if mine { app.isKeySheetPresented = $0 } })) {
                VStack(spacing: 0) {
                    SettingsPaneView(app: app, pane: .keys)
                    Hairline()
                    HStack {
                        Text("Your own keys are used from the next session.")
                            .font(.ui(12))
                            .foregroundStyle(Palette.label3)
                        Spacer()
                        Button("Done") { app.isKeySheetPresented = false }
                            .buttonStyle(.opengrind(.primary, .medium))
                            .keyboardShortcut(.cancelAction)
                    }
                    .padding(14)
                }
                .frame(width: 720, height: 600)
                .background(Palette.panel)
            }
    }
}

/// What "Sign out on this computer?" says: the plan isn't cancelled, and who to sign in as to use it again.
enum SignOutWords {
    @MainActor static func message(_ app: AppModel) -> String {
        guard app.offersPlan, let account = app.account else {
            return "Your progress stays on this Mac. Anything waiting to send is sent when you sign in again."
        }
        let name = AccountWords.loginName(account, AccountWords.signedInWith(account)) ?? AccountWords.name(account)
        return "Your plan isn't cancelled. Sign in as \(name) on any computer to use it."
    }
}

/// What couldn't be saved or done, under the window's top row, until it is dismissed: a settings
/// problem, then one with your work.
private struct ProblemBanners: View {
    @Bindable var app: AppModel

    var body: some View {
        VStack(spacing: 0) {
            if let problem = app.settingsProblem {
                Banner(text: problem) { app.settingsProblem = nil }
                    .transition(.move(edge: .top).combined(with: .opacity))
            }
            if let problem = app.appProblem {
                Banner(text: problem) { app.appProblem = nil }
                    .transition(.move(edge: .top).combined(with: .opacity))
            }
        }
        .frame(maxWidth: 560)
        .padding(.top, Metrics.toolbarHeight)
        // Measured from the window's top, under the toolbar row, as the pages lay out.
        .ignoresSafeArea(edges: .top)
        .animation(.easeOut(duration: 0.2), value: app.settingsProblem)
        .animation(.easeOut(duration: 0.2), value: app.appProblem)
    }
}

/// A page in place of the last one, with no transition at all, even inside someone's `withAnimation`. SwiftUI keeps a view that is
/// leaving alive for as long as any animation runs over it, and the two pages are drawn together until then.
struct PageSwap<Page: View>: View {
    let key: String
    @ViewBuilder let page: () -> Page

    var body: some View {
        page()
            .id(key)
            .transaction(value: key) { transaction in
                transaction.animation = nil
                transaction.disablesAnimations = true
            }
    }
}

/// The library window: the sidebar on the window's base, and the section in one inset panel
/// beside it (Linear's and Arc's layout). Problems and Settings split the panel into a list and
/// a detail; History is one column so a report gets the width.
///
/// Laid out by hand rather than with `NavigationSplitView`: on macOS 26 the split view's
/// sidebar is a floating glass pane, which is the system's look and not this design's, and
/// glass can't be drawn by the app's own snapshots.
struct LibraryScreen: View {
    @Bindable var app: AppModel
    @AppStorage(LibraryDefaults.showSidebarKey) private var showSidebar = true
    /// The width the sidebar's rows need to stay on one line, measured from them (`SidebarFitKey`).
    @State private var sidebarFit: CGFloat?

    var body: some View {
        // The sidebar's width is the person's: drag the panel's edge. It stops at the narrowest width that fits.
        ResizableSplit(width: sidebarFit.map { SidePanelWidth.sidebar.fitting(content: $0) } ?? .sidebar, edge: .leading, divider: .panelEdge, showsSide: showSidebar,
                       stripTop: Metrics.toolbarHeight, name: "the sidebar") {
            section
                // The panel's part of the window's top row, behind the page: a page's header or scroll view in front keeps it.
                .background(alignment: .top) { if showSidebar { Color.clear.titleBarRow(height: Metrics.toolbarHeight - Metrics.gutter) } }
                .environment(\.panelTopIsTitleBar, showSidebar)
                .cardPopoverHost()
                .panel()
                .padding(.leading, showSidebar ? 0 : Metrics.gutter)
                .padding(.trailing, Metrics.gutter)
                // With the sidebar hidden the toolbar row, and in a window its traffic lights, sit over the panel's corner: the
                // panel starts below that row instead. In full screen the page draws the sidebar's toggle in that row itself.
                .padding(.top, showSidebar ? Metrics.gutter : Metrics.toolbarHeight)
                .padding(.bottom, Metrics.gutter)
        } side: {
            AppSidebar(app: app)
        }
        // The gutter above the panel, or with the sidebar hidden the whole row above it.
        .background(alignment: .top) { Color.clear.titleBarRow() }
        // Plus the sidebar's own 12 pt margin on each side.
        .onPreferenceChange(SidebarFitKey.self) { sidebarFit = $0 > 0 ? $0 + 24 : nil }
        // A goal set anywhere, read at launch or synced from another Mac takes Home's place.
        .onAppear { app.settleHome() }
        .onChange(of: app.showsHome) { app.settleHome() }
        .animation(.spring(duration: 0.35, bounce: 0.08), value: showSidebar)
        // Under a solution read across the window the page stays as it was, out of reach: its shortcuts are off while it is covered.
        .disabled(app.fullSolution != nil)
        .accessibilityHidden(app.searchBox != nil || app.fullSolution != nil)
        .background(Palette.base)
        .overlay {
            if let solution = app.fullSolution {
                FullSolutionWindow(app: app, solution: solution) { app.fullSolution = nil }
                    // A new question's solution is a new reader: its pages are written afresh, not found under the last one's keys.
                    .id(ObjectIdentifier(solution.place))
                    .transition(.opacity)
            }
        }
        .animation(.easeOut(duration: 0.15), value: app.fullSolution == nil)
        // Anywhere else, by search, the sidebar's menu or a room, leaves the solution with the page it was read on.
        .onChange(of: pageKey) { app.fullSolution = nil }
        .onDisappear { app.fullSolution = nil }
        // Sharing's own notices: a post live, one change asked, the goal's interview passed.
        .overlay(alignment: .bottomTrailing) {
            if !app.shareNotices.isEmpty, app.fullSolution == nil { ShareNoticeStack(app: app) }
        }
        .overlay {
            if let box = app.searchBox {
                SearchBox(app: app, model: box)
                    .transition(.opacity)
            }
        }
        .animation(.easeOut(duration: 0.12), value: app.searchBox == nil)
        .ignoresSafeArea()
        // Across the window the solution's row is a room's: Back past the traffic lights, and no sidebar to toggle.
        .windowChrome { if app.fullSolution == nil { sidebarToggle } else { RoomChromeSpace() } }
        .fullScreenRowItem(.leading) { if app.fullSolution == nil { sidebarToggle } }
        // Ask Sam's start sheet on a card or a story.
        .sheet(item: Binding(get: { app.helpStart }, set: { if $0 == nil { Task { await app.closeHelpStart() } } })) { sheet in
            HelpStartSheet(model: sheet, app: app)
        }
    }

    private var sidebarToggle: some View {
        IconButton(systemImage: "sidebar.left", label: showSidebar ? "Hide the sidebar" : "Show the sidebar",
                   help: showSidebar ? "Hide the sidebar (⌃⌘S)" : "Show the sidebar (⌃⌘S)", isOn: false) { showSidebar.toggle() }
    }

    /// The section's page, or the page pushed on top of it, under the notices that concern the
    /// whole app: your progress file, and a newer version.
    @ViewBuilder private var section: some View {
        VStack(spacing: 0) {
            notices
            PageSwap(key: pageKey) {
                if let wait = app.catalogWait, let shape = waitingShape {
                    CatalogWaitView(wait: wait, shape: shape)
                        .transition(.opacity)
                } else if let route = app.path.last {
                    routePage(route)
                } else {
                    // One Back, in one place and look on every page: a section's first page reached
                    // by a link has the same row as a page pushed on top.
                    VStack(spacing: 0) {
                        if app.showsFirstPageBack {
                            PageHeader(app: app)
                                // The page's own top margin is for a page with nothing above it: under the row it is a pushed page's.
                                .padding(.bottom, Self.pushedPageTop - Metrics.pageTop)
                        }
                        sectionPage
                    }
                }
            }
            .frame(maxWidth: .infinity, maxHeight: .infinity)
            .animation(.easeOut(duration: 0.2), value: app.catalogWait)
        }
        .animation(.easeOut(duration: 0.2), value: app.userNotice)
        .animation(.easeOut(duration: 0.2), value: app.linkNote)
    }

    /// The skeleton a page shows while the catalog opens, shaped like the page; nil for a page that doesn't read the catalog, and for Home,
    /// which stands as it will be with its rows still coming.
    private var waitingShape: LoadingSkeleton.Shape? {
        if let route = app.path.last {
            switch route {
            case .question, .experience, .systemDesignQuestion, .story: return .page
            case .list, .company: return .rows
            }
        }
        switch app.section {
        case .lists: return .cards
        case .explore: return .table
        case .companies, .feed: return .rows
        case .home, .history, .share, .settings: return nil
        }
    }

    /// From the Back row to a pushed page's first line.
    private static let pushedPageTop: CGFloat = 14

    /// The page's identity for its transition.
    private var pageKey: String {
        app.section.rawValue + String(describing: app.path.last)
    }

    @ViewBuilder private var notices: some View {
        let progressNotice = app.userNotice
        let update: Bool = { if case .available = app.updateStatus { return !app.updateBannerDismissed } else { return false } }()
        if progressNotice != nil || update || app.linkNote != nil {
            VStack(spacing: 8) {
                if let note = app.linkNote {
                    NoticeBar(tone: .quiet, text: note) {
                        Button("OK") { app.linkNote = nil }
                            .buttonStyle(.opengrind(.secondary, .small))
                    }
                    .transition(.move(edge: .top).combined(with: .opacity))
                }
                if let progressNotice {
                    NoticeBar(tone: .warning, text: progressNotice) {
                        if !app.progressIsReadOnly {
                            Button("OK") { app.userNotice = nil }
                                .buttonStyle(.opengrind(.secondary, .small))
                        } else if app.updater.canUpdate {
                            Button("Update") { app.updater.checkNow() }
                                .buttonStyle(.opengrind(.secondary, .small))
                        }
                    }
                    .transition(.move(edge: .top).combined(with: .opacity))
                }
                UpdateBanner(app: app)
            }
            .padding(.horizontal, 24)
            .padding(.top, 16)
        }
    }

    @ViewBuilder private func routePage(_ route: AppModel.Route) -> some View {
        switch route {
        case .question(let id): QuestionView(app: app, id: id)
        case .list(let id):
            // The goal's list is the Goal page, wherever it is opened from.
            if let goal = app.progress.goal, app.showsGoalPage(forList: id) { GoalPage(app: app, goal: goal) } else { ListDetailView(app: app, id: id) }
        case .company(let id): CompanyScreen(app: app, id: id)
        case .experience(let id): ExperienceView(app: app, id: id)
        case .systemDesignQuestion(let id): SystemDesignQuestionView(app: app, id: id)
        case .story(let id): StoryPage(app: app, id: id)
        }
    }

    @ViewBuilder private var sectionPage: some View {
        switch app.section {
        case .home:
            // With a goal Home is gone: `settleHome` moves to the Goal page as soon as the goal appears.
            if app.showsHome { HomeScreen(app: app) } else { Color.clear }
        case .explore:
            ExploreScreen(app: app, model: app.exploreScreenModel())
        case .lists:
            ListsView(app: app)
        case .companies:
            CompaniesView(app: app)
        case .feed:
            FeedView(app: app)
        case .share:
            ShareView(app: app)
        case .settings:
            ResizableSplit(width: .settingsList, edge: .leading, name: "the list of settings") {
                SettingsPaneView(app: app, pane: app.settingsPane)
            } side: {
                SettingsPaneList(app: app)
            }
        case .history:
            HistoryStack(app: app)
        }
    }
}

/// A library page while the catalog isn't open yet: the orb while the question library is made, once, at a first launch; otherwise
/// the page's skeleton, after a moment.
struct CatalogWaitView: View {
    let wait: CatalogWait
    let shape: LoadingSkeleton.Shape

    var body: some View {
        switch wait {
        case .building:
            LoadingOrb(status: "Building your question library…", detail: "This happens once and takes a few seconds.")
        case .opening:
            LoadingSkeleton(shape: shape)
        }
    }
}

extension View {
    /// The window's top row: no title, no toolbar background, and one real toolbar item (a
    /// pane toggle or a way back) so the unified toolbar keeps its 52 pt row, where the
    /// traffic lights sit beside the item. Everything else in that row is drawn by the screen.
    func windowChrome<Item: View>(@ViewBuilder item: () -> Item) -> some View {
        let item = item()
        return toolbar {
            ToolbarItem(placement: .navigation) { item }
                .sharedBackgroundVisibility(.hidden)
        }
        .toolbar(removing: .title)
        .toolbarBackgroundVisibility(.hidden, for: .windowToolbar)
    }
}

/// The brand, Share your interview, the places, your goal, what you pinned, Settings, and where the catalog stands.
struct AppSidebar: View {
    @Bindable var app: AppModel

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            HStack(spacing: 10) {
                BrandMark(size: 22)
                Text("Open\(Text("Grind").foregroundStyle(Palette.label3))")
                    .font(.ui(15, .semibold))
                    .tracking(-0.3)
                    .foregroundStyle(Palette.label)
            }
            .padding(.leading, 10)
            .padding(.top, Metrics.toolbarHeight + 10)
            .padding(.bottom, 14)
            .accessibilityElement(children: .combine)
            .accessibilityLabel("OpenGrind")

            SidebarSearchRow { app.openSearch() }
                .padding(.horizontal, 2)
                .padding(.bottom, 8)

            ShareButton(selected: app.sidebarLit == .section(.share)) { app.go(.share) }
                .padding(.horizontal, 2)
                .padding(.bottom, 12)
                .disabled(app.progressIsReadOnly)

            ScrollView {
                VStack(alignment: .leading, spacing: 2) {
                    // With a goal its tile stands where Home was, and the rows move down under it.
                    if let goal = app.progress.goal {
                        SidebarGoal(app: app, goal: goal)
                            .padding(.bottom, 10)
                            .transition(.move(edge: .top).combined(with: .opacity))
                    }
                    ForEach(app.sidebarSections) { section in
                        SidebarRow(
                            title: section.title, systemImage: section.systemImage, count: count(for: section),
                            selected: app.sidebarLit == .section(section)
                        ) {
                            app.go(section)
                        }
                        .transition(.opacity)
                    }
                    let pinned = app.sidebarPinnedLists
                    if !pinned.isEmpty || !app.progress.pinnedCompanies.isEmpty {
                        SectionLabel("Pinned")
                            .padding(.leading, 10)
                            .padding(.top, 22)
                            .padding(.bottom, 8)
                        ForEach(pinned) { list in
                            PinnedListRow(name: app.shortName(of: list), progress: app.progress(of: list), selected: app.sidebarLit == .list(list.id)) {
                                app.goPinned(.list(list.id), in: .lists)
                            }
                            .contextMenu {
                                Button("Open") { app.goPinned(.list(list.id), in: .lists) }
                                Button("Unpin") { app.togglePin(list.id) }
                                if list.isMine {
                                    Divider()
                                    Button("Rename…") { app.listSheet = .rename(list.id) }
                                        .disabled(app.progressIsReadOnly)
                                }
                            }
                        }
                        ForEach(app.pinnedCompaniesByName, id: \.self) { company in
                            PinnedCompanyRow(name: app.companyName(company), selected: app.sidebarLit == .company(company)) {
                                app.goPinned(.company(company), in: .companies)
                            }
                            .contextMenu {
                                Button("Open") { app.goPinned(.company(company), in: .companies) }
                                Button("Unpin") { app.togglePin(company: company) }
                            }
                        }
                    }
                }
                .animation(.spring(duration: 0.35, bounce: 0.08), value: app.showsHome)
            }
            .scrollIndicators(.never)
            if app.progressIsReadOnly {
                Label("Read only, nothing saves", systemImage: "lock")
                    .font(.ui(11.5, .semibold))
                    .foregroundStyle(Palette.warning)
                    .padding(.horizontal, 9)
                    .frame(height: 26)
                    .background(Palette.warningFill, in: RoundedRectangle(cornerRadius: 7, style: .continuous))
                    .padding(.bottom, 8)
                    .help(app.readOnlyReason)
            }
            SidebarRow(title: "Settings", systemImage: "gearshape", count: nil, selected: app.sidebarLit == .section(.settings)) {
                app.go(.settings)
            }
            SidebarAccountRow(app: app)
                .padding(.top, 4)
            if let downloads = app.speechDownloadsIfMade, downloads.voice != .idle {
                VoiceDownloadLine(downloads: downloads) { app.showSettings(.voice) }
                    .transition(.opacity)
            }
            SidebarFooter(app: app, appearance: $app.appearance)
        }
        .padding(.horizontal, 12)
        // Empty space here is the window's own, as in the top row. It sits behind the rows, so a click on a row never waits on it.
        .background { Color.clear.actsAsTitleBar() }
        .background(alignment: .topLeading) { fitProbe }
    }

    /// The real rows again, each at the width it needs, to tell the split how narrow the sidebar may go. A name that is long
    /// (a goal's, a pinned list's) is held to the sidebar's usual width and cut there, so it never decides the minimum.
    private var fitProbe: some View {
        let cap = Metrics.sidebarWidth - 24
        return VStack(alignment: .leading, spacing: 0) {
            ShareButton(selected: false) {}.padding(.horizontal, 2)
            ForEach(app.sidebarSections) { section in
                SidebarRow(title: section.title, systemImage: section.systemImage, count: count(for: section), selected: false) {}
            }
            SidebarRow(title: "Settings", systemImage: "gearshape", count: nil, selected: false) {}
            if let downloads = app.speechDownloadsIfMade, downloads.voice != .idle {
                VoiceDownloadLine.widest
            }
            if let goal = app.progress.goal {
                SidebarGoal(app: app, goal: goal).frame(maxWidth: cap)
            }
            ForEach(app.sidebarPinnedLists) { list in
                PinnedListRow(name: app.shortName(of: list), progress: app.progress(of: list), selected: false) {}.frame(maxWidth: cap)
            }
            ForEach(app.pinnedCompaniesByName, id: \.self) { company in
                PinnedCompanyRow(name: app.companyName(company), selected: false) {}.frame(maxWidth: cap)
            }
        }
        .reportsSidebarFit()
    }

    /// A section's count, or none: a zero says nothing a person needs.
    private func count(for section: AppModel.Section) -> Int? {
        rawCount(for: section).flatMap { $0 > 0 ? $0 : nil }
    }

    private func rawCount(for section: AppModel.Section) -> Int? {
        switch section {
        case .explore: app.repo?.questionCount
        case .lists: app.allLists.count
        case .companies: app.companiesWithQuestions.count
        case .feed: app.feed.isEmpty ? nil : app.feed.count
        case .history: app.history.count(where: \.hasOwnRow)
        default: nil
        }
    }
}

/// "+ Share your interview" at the top of the sidebar: a secondary button with only its plus in the accent, as Ask Sam is, so the page's own filled button stays the one accent on screen.
private struct ShareButton: View {
    let selected: Bool
    let action: () -> Void

    var body: some View {
        Button(action: action) {
            HStack(spacing: 7) {
                Image(systemName: "plus").font(.ui(11.5, .bold)).foregroundStyle(Palette.accentText)
                Text("Share your interview")
            }
            .frame(maxWidth: .infinity)
        }
        .buttonStyle(.opengrind(.secondary, .medium))
        .overlay {
            if selected {
                RoundedRectangle(cornerRadius: 11, style: .continuous).strokeBorder(Palette.accentRing, lineWidth: 1.5).padding(-3)
            }
        }
        .help("Share the questions you were asked")
    }
}

/// A pinned company in the sidebar: it opens the company's page.
private struct PinnedCompanyRow: View {
    let name: String
    let selected: Bool
    let action: () -> Void
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 8, style: .continuous)
        Button(action: action) {
            HStack(spacing: 9) {
                CompanyTile(name: name, size: 18)
                    .frame(width: 20)
                Text(name)
                    .font(.ui(12.5, .medium))
                    .foregroundStyle(selected || hovering ? Palette.label : Palette.label2)
                    .lineLimit(1)
                    .help(name)
                Spacer(minLength: 4)
            }
            .padding(.horizontal, 10)
            .frame(height: 30)
            .background {
                if selected { shape.fill(Palette.panel).overlay(shape.strokeBorder(Palette.line, lineWidth: 1)) } else if hovering { shape.fill(Palette.fill) }
            }
            .contentShape(shape)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
    }
}

/// A pinned list's ring in the sidebar, filling in green as its questions are done.
private struct MiniRing: View {
    let value: Double

    var body: some View {
        ZStack {
            Circle().inset(by: 2).stroke(Palette.glyph3.opacity(0.55), lineWidth: 2.4)
            if value > 0 {
                Circle().inset(by: 2).trim(from: 0, to: max(0.06, min(1, value)))
                    .stroke(Palette.positive, style: StrokeStyle(lineWidth: 2.4, lineCap: .round))
                    .rotationEffect(.degrees(-90))
            }
        }
        .frame(width: 18, height: 18)
        .accessibilityHidden(true)
    }
}

private struct PinnedListRow: View {
    let name: String
    let progress: (solved: Int, total: Int)
    let selected: Bool
    let action: () -> Void
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 8, style: .continuous)
        Button(action: action) {
            HStack(spacing: 9) {
                MiniRing(value: HomeProgress.fraction(progress.solved, of: progress.total)).frame(width: 20)
                Text(name)
                    .font(.ui(12.5, .medium))
                    .foregroundStyle(selected || hovering ? Palette.label : Palette.label2)
                    .lineLimit(1)
                    .help(name)
                Spacer(minLength: 4)
                if progress.total > 0 {
                    Text("\(Int((Double(progress.solved) / Double(progress.total) * 100).rounded()))%")
                        .font(.mono(10.5, .medium))
                        .foregroundStyle(Palette.label3)
                }
            }
            .padding(.horizontal, 10)
            .frame(height: 30)
            .background {
                if selected { shape.fill(Palette.panel).overlay(shape.strokeBorder(Palette.line, lineWidth: 1)) } else if hovering { shape.fill(Palette.fill) }
            }
            .contentShape(shape)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
    }
}

/// A navigation row: 32 tall, icon and label, a mono count on the right. Selected, it is a
/// raised tile with a hairline, the way the panel beside it is.
struct SidebarRow: View {
    let title: String
    let systemImage: String
    let count: Int?
    let selected: Bool
    var onBase = true
    let action: () -> Void
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 8, style: .continuous)
        Button(action: action) {
            HStack(spacing: 10) {
                Image(systemName: systemImage)
                    .font(.ui(14))
                    .foregroundStyle(selected ? Palette.label : Palette.label2)
                    .frame(width: 20)
                Text(title)
                    .font(.ui(13, .medium))
                    .foregroundStyle(selected || hovering ? Palette.label : Palette.label2)
                Spacer(minLength: 4)
                if let count {
                    Text("\(count)")
                        .font(.mono(11, .medium))
                        .foregroundStyle(Palette.label3)
                }
            }
            .padding(.horizontal, 10)
            .frame(height: 32)
            .background {
                if selected {
                    shape.fill(onBase ? Palette.panel : Palette.raised)
                        .overlay(shape.strokeBorder(Palette.line, lineWidth: 1))
                        .shadow(color: Palette.panelShadow, radius: onBase ? 2 : 0, y: 1)
                } else if hovering {
                    shape.fill(Palette.fill)
                }
            }
            .contentShape(shape)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .animation(.easeOut(duration: 0.12), value: hovering)
        .accessibilityAddTraits(selected ? .isSelected : [])
    }
}

/// Whether the catalog is current, with a dot, and the appearance switch. The dot and its words
/// are a button that checks again.
private struct SidebarFooter: View {
    @Bindable var app: AppModel
    @Binding var appearance: AppAppearance

    var body: some View {
        // The words go when there is no room for them: the dot stays, and its help says the same.
        ViewThatFits(in: .horizontal) {
            row(showsText: true)
            row(showsText: false)
        }
        .padding(.horizontal, 2)
        .padding(.vertical, 14)
    }

    private func row(showsText: Bool) -> some View {
        HStack(spacing: 6) {
            Button { Task { await app.syncCatalog() } } label: {
                HStack(spacing: 6) {
                    StatusDot(color: color, size: 6, ringed: app.catalogSync != .syncing)
                        .frame(width: 12)
                    if showsText {
                        Text(text)
                            .font(.ui(11.5, .medium))
                            .foregroundStyle(Palette.label3)
                            .lineLimit(1)
                            .fixedSize()
                    }
                }
                .padding(.vertical, 4)
                .padding(.trailing, 4)
                .contentShape(Rectangle())
            }
            .buttonStyle(HoverLift())
            .disabled(app.options.demo || !app.syncsCatalog || app.catalogSync == .syncing)
            .layoutPriority(1)
            .help(help)
            .accessibilityLabel("Question updates: \(text)")
            .accessibilityHint(app.syncsCatalog ? "Checks for new questions and counts" : "")
            Spacer(minLength: 4)
            AppearanceSwitch(selection: $appearance)
        }
    }

    private var text: String {
        app.options.demo ? "Scripted demo" : app.catalogSync.footerText(checks: app.syncsCatalog)
    }

    private var color: Color {
        switch app.catalogSync {
        case .upToDate: Palette.positive
        case .offline, .failed: Palette.warning
        default: Palette.label3
        }
    }

    private var help: String {
        app.options.demo ? "A scripted demo: nothing is checked or downloaded." : app.catalogSync.footerHelp(checks: app.syncsCatalog)
    }
}

/// Three icons in a small track: match the system, light, dark.
struct AppearanceSwitch: View {
    @Binding var selection: AppAppearance
    @Namespace private var namespace

    var body: some View {
        HStack(spacing: 1) {
            ForEach(AppAppearance.allCases) { option in
                let selected = option == selection
                Button {
                    withAnimation(.spring(duration: 0.3, bounce: 0.12)) { selection = option }
                } label: {
                    Image(systemName: option.systemImage)
                        .font(.ui(11, .medium))
                        .foregroundStyle(selected ? Palette.label : Palette.label3)
                        .frame(width: 22, height: 20)
                        .background {
                            if selected {
                                ThumbShape(shape: RoundedRectangle(cornerRadius: 5, style: .continuous))
                                    .matchedGeometryEffect(id: "thumb", in: namespace)
                            }
                        }
                        .contentShape(Rectangle())
                }
                .buttonStyle(.plain)
                .help(option.title)
                .accessibilityLabel("Appearance: \(option.title)")
                .accessibilityAddTraits(selected ? .isSelected : [])
            }
        }
        .padding(2)
        .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 7, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 7, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }
}

extension AppAppearance {
    var title: String {
        switch self {
        case .system: "Match the system"
        case .light: "Light"
        case .dark: "Dark"
        }
    }

    var systemImage: String {
        switch self {
        case .system: "desktopcomputer"
        case .light: "sun.max"
        case .dark: "moon"
        }
    }
}

/// A calm empty state for a detail column: a glyph on a soft tile, a title, one line.
struct EmptyDetail: View {
    let title: String
    let systemImage: String
    let message: String

    var body: some View {
        VStack(spacing: 12) {
            Image(systemName: systemImage)
                .font(.ui(22, .regular))
                .foregroundStyle(Palette.label2)
                .frame(width: 52, height: 52)
                .background(Palette.raised, in: RoundedRectangle(cornerRadius: 14, style: .continuous))
                .overlay(RoundedRectangle(cornerRadius: 14, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
            Text(title)
                .font(.ui(16, .semibold))
                .tracking(-0.2)
                .foregroundStyle(Palette.label)
            Text(message)
                .font(.ui(13))
                .foregroundStyle(Palette.label2)
                .multilineTextAlignment(.center)
                .frame(maxWidth: 320)
        }
        .frame(maxWidth: .infinity, maxHeight: .infinity)
    }
}
