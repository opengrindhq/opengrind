import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession

/// The search box (⌘K) and what its rows do.
extension AppModel {
    /// Over a library page only: never over a room, a System Design board, a setup that is connecting or a sheet.
    var canOpenSearch: Bool {
        guard canStartSomethingNew, !isNavigationHeld, !isRecovery, !isImportingProgress, !showsRequiredUpdate, repo != nil else { return false }
        guard !isSheetUp else { return false }
        guard let window = libraryWindow else { return true }
        return !hasWindowSheet && (NSApp.keyWindow == nil || NSApp.keyWindow === window)
    }

    /// One of the window's own sheets or questions is up: another can't show over it, and would be left waiting until this one closes.
    var isSheetUp: Bool {
        isOnboardingPresented || listSheet != nil || isSignInPresented || planSheet != nil || isKeySheetPresented || asksToClearGoal
            || roomLeave != nil || helpStart != nil || setup != nil
    }

    /// The search box or a sheet is over the page: nothing may open on it.
    var isPageCovered: Bool { searchBox != nil || isSheetUp }

    /// Whether a menu command may change the page or start something: not under a room or a setup that is connecting, and not under a sheet.
    /// The sheets a page holds itself (Flag, "I was asked this too", a report's transcript) the model can't see, and the page would go away
    /// with its sheet and whatever was typed in it. The window can.
    var isWindowFree: Bool { !isNavigationHeld && !isSheetUp && !hasWindowSheet }

    /// A sheet is on the library's window. Reads the observed `windowHasSheet` first, so a view or property that asks is told when
    /// the sheet goes; AppKit's own answer is the second look, for a sheet whose notification hasn't come.
    var hasWindowSheet: Bool { windowHasSheet || libraryWindow?.attachedSheet != nil }

    /// Follows the sheets of the library's window, or none. The window's notifications fire for its own sheets only.
    func watchSheets(of window: NSWindow?) {
        for token in sheetWatch { NotificationCenter.default.removeObserver(token) }
        sheetWatch = []
        windowHasSheet = window?.attachedSheet != nil
        guard let window else { return }
        let center = NotificationCenter.default
        sheetWatch = [
            center.addObserver(forName: NSWindow.willBeginSheetNotification, object: window, queue: nil) { [weak self] _ in
                MainActor.assumeIsolated { self?.windowHasSheet = true }
            },
            center.addObserver(forName: NSWindow.didEndSheetNotification, object: window, queue: nil) { [weak self] _ in
                MainActor.assumeIsolated { self?.windowHasSheet = false }
            },
        ]
    }

    /// A menu command that changes page.
    func whenNoSheetIsUp(_ move: () -> Void) {
        guard isWindowFree else { return }
        move()
    }

    func openSearch() {
        guard searchBox == nil, canOpenSearch else { return }
        searchBox = SearchBoxModel(app: self)
    }

    func closeSearch() { searchBox = nil }

    func toggleSearch() {
        if searchBox != nil { closeSearch() } else { openSearch() }
    }

    /// Return, or a click: the row's page.
    func open(_ hit: SearchHit) {
        if case .more(let group) = hit.target {
            searchBox?.expand(group)
            return
        }
        closeSearch()
        switch hit.target {
        case .question(let id): openQuestion(id)
        case .list(let id): open(.list(id), in: .lists)
        case .company(let id): open(.company(id), in: .companies)
        case .more: break
        }
    }

    /// ⌘Return: Practice on the question; on a list, on the first question not done yet, with the list to step through.
    /// A row with no Practice opens instead.
    func practice(_ hit: SearchHit) {
        guard hit.canPractice else { return open(hit) }
        closeSearch()
        switch hit.target {
        case .question(let id):
            startSession(on: id, kind: .practice)
        case .list(let id):
            guard let view = list(id) else { return }
            startPractice(among: deckIDs(of: view), named: shortName(of: view), on: .list(id), in: .lists)
        case .company, .more:
            open(hit)
        }
    }

    private func startPractice(among deck: [String], named name: String, on route: Route, in section: Section) {
        open(route, in: section)
        guard let first = deck.first(where: { isOpenWork($0) && !isCard($0) }) else { return }
        openQuestion(first, deck: deck, deckTitle: name, showsBar: false)
        startSession(on: first, kind: .practice)
    }

    /// Not done yet, and something can be done with it.
    func isOpenWork(_ id: String) -> Bool { !isDone(id) && entry(id)?.isPlayable == true }

    // MARK: - Recent places

    func noteRecentPlace(_ route: Route?) {
        guard !options.isTour, !options.demo, let target = route?.searchTarget else { return }
        recentPlaces.note(target)
        defaults.set(recentPlaces.stored, forKey: RecentPlaces.defaultsKey)
    }

    /// The places that can still be opened, the page on screen and the card open beside it left out.
    func recentHits() -> [SearchHit] {
        let here = [openCardID.map(SearchHit.Target.question), path.last?.searchTarget]
        return recentPlaces.targets.filter { !here.contains($0) }.compactMap(recentHit).prefix(6).map { $0 }
    }

    private func recentHit(_ target: SearchHit.Target) -> SearchHit? {
        switch target {
        case .question(let id):
            guard let entry = entry(id) else { return nil }
            let opensAPage = ["behavioural", "fundamentals"].contains(entry.domain)
            return SearchHit(
                id: "recent-q-\(id)", kind: .question, target: target, title: entry.title, difficulty: opensAPage ? nil : entry.difficulty,
                canPractice: !opensAPage && entry.isPlayable && entry.supports(.practice))
        case .list(let id):
            guard let view = list(id) else { return nil }
            return SearchHit(
                id: "recent-l-\(id)", kind: .list, target: target, title: view.name, detail: Format.count(questionCount(of: view), "question"),
                canPractice: progress.goal?.list != id && !view.items.isEmpty)
        case .more:
            return nil
        case .company(let id):
            let name = companyName(id)
            return name.isEmpty ? nil : SearchHit(id: "recent-c-\(id)", kind: .company, target: target, title: name)
        }
    }
}
