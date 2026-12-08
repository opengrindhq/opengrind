import Foundation

/// Where the library is: a section, the pages pushed in it, the report open in History, the
/// Settings pane, and what the page on top had chosen (its tab, its level, its filters).
struct LibraryPlace: Hashable {
    var section: AppModel.Section
    var path: [AppModel.Route] = []
    /// History's open reports, the last on screen. Only History has them.
    var reports: [String] = []
    /// Only Settings has one.
    var settingsPane: SettingsPane?
    /// What the page on top had chosen, so coming back finds it as it was. Not part of which
    /// place it is.
    var memo: [String: String] = [:]
    /// Explore's list as this place left it. Explore's own pages always have it; another page only when a card opened from it changed the list.
    var explore: ExploreChoices?

    init(section: AppModel.Section, path: [AppModel.Route] = [], reports: [String] = [], settingsPane: SettingsPane? = nil,
         memo: [String: String] = [:], explore: ExploreChoices? = nil) {
        self.section = section
        self.path = path
        self.reports = section == .history ? reports : []
        self.settingsPane = section == .settings ? settingsPane : nil
        self.memo = memo
        self.explore = explore
    }

    /// Whether two places show the same page, whatever was chosen on it. Explore showing another list isn't the same page: Back returns to the list you left.
    func isSame(as other: LibraryPlace) -> Bool {
        section == other.section && path == other.path && reports == other.reports && settingsPane == other.settingsPane && !showsAnotherList(than: other)
    }

    /// Whether both places are one section's first page, whatever is chosen or open on it: moving between them leaves the page on screen.
    func isSameFirstPage(as other: LibraryPlace) -> Bool {
        section == other.section && path.isEmpty && other.path.isEmpty && reports.isEmpty && other.reports.isEmpty
    }

    private func showsAnotherList(than other: LibraryPlace) -> Bool {
        guard section == .explore, path.isEmpty, let explore, let theirs = other.explore else { return false }
        return !explore.isSameList(as: theirs)
    }

    /// The page on screen at this place: the last pushed page, else the open report.
    var top: AppModel.Route? { path.last }
}

/// The way back and the way forward through the library. Every move records
/// where the person was; Back returns there exactly, and Forward undoes a Back. A move from the
/// sidebar starts a new trail. Pure, so its rules are tested without a window.
struct NavigationTrail: Equatable {
    /// Enough for any session; the oldest steps go first.
    static let limit = 64

    private(set) var back: [LibraryPlace] = []
    private(set) var forward: [LibraryPlace] = []

    var previous: LibraryPlace? { back.last }
    var next: LibraryPlace? { forward.last }

    /// A move from `here` to `there`: `here` goes on the way back and the way forward is
    /// dropped, as in a browser. Staying on the same page records nothing.
    mutating func move(from here: LibraryPlace, to there: LibraryPlace) {
        guard !here.isSame(as: there) else { return }
        back.append(here)
        if back.count > Self.limit { back.removeFirst(back.count - Self.limit) }
        forward.removeAll()
    }

    /// The place to show for Back, with `here` kept for Forward; nil when there is no way back.
    mutating func stepBack(from here: LibraryPlace) -> LibraryPlace? {
        guard let target = back.popLast() else { return nil }
        forward.append(here)
        return target
    }

    /// The place to show for Forward, with `here` kept for Back; nil when nothing was undone.
    mutating func stepForward(from here: LibraryPlace) -> LibraryPlace? {
        guard let target = forward.popLast() else { return nil }
        back.append(here)
        return target
    }

    mutating func clear() {
        back.removeAll()
        forward.removeAll()
    }

    /// Changes every recorded place (a post that got its server id, a page that is gone), then
    /// drops places that became the page next to them or the one on screen (`current`), so Back
    /// never lands on the page it leaves.
    mutating func rewrite(current: LibraryPlace, _ change: (inout LibraryPlace) -> Void) {
        back = Self.collapsed(back.map { var place = $0; change(&place); return place } + [current]).dropLast()
        forward = Self.collapsed(forward.map { var place = $0; change(&place); return place } + [current]).dropLast()
    }

    /// Takes a page that is gone (a deleted list or post) out of every recorded place: a place
    /// that showed it shows what was under it.
    mutating func remove(_ route: AppModel.Route, current: LibraryPlace) {
        rewrite(current: current) { place in
            if let index = place.path.firstIndex(of: route) { place.path.removeSubrange(index...) }
        }
    }

    /// Takes a report that is gone out of every recorded place.
    mutating func removeReport(_ id: String, current: LibraryPlace) {
        rewrite(current: current) { place in
            if let index = place.reports.firstIndex(of: id) { place.reports.removeSubrange(index...) }
        }
    }

    /// Neighbours that are the same page become one; the last of a run is kept, with its memo.
    private static func collapsed(_ places: [LibraryPlace]) -> [LibraryPlace] {
        var out: [LibraryPlace] = []
        for place in places {
            if let last = out.last, last.isSame(as: place) { out[out.count - 1] = place } else { out.append(place) }
        }
        return out
    }
}
