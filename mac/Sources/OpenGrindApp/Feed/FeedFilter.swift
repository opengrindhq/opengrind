import Foundation
import OpenGrindSession

/// What narrows the feed: your companies (the goal's and the pinned ones), all of them or the posts you saved; then the kind of
/// round and the level.
struct FeedFilter: Equatable {
    enum Scope: String, CaseIterable, Hashable {
        case yours, all, saved
        var title: String {
            switch self {
            case .yours: "Your companies"
            case .all: "All"
            case .saved: "Saved"
            }
        }
    }

    /// A kind of round, by the categories it was about.
    enum Kind: String, CaseIterable, Hashable {
        case coding, systemDesign = "system-design", behavioural

        var title: String {
            switch self {
            case .coding: "Coding"
            case .systemDesign: "System design"
            case .behavioural: "Behavioural"
            }
        }

        /// Coding is every category that is written as code.
        var categories: Set<String> {
            switch self {
            case .coding: ["dsa", "sql", "build", "debug-review"]
            case .systemDesign: ["system-design"]
            case .behavioural: ["behavioural"]
            }
        }

        func matches(_ post: Experience) -> Bool {
            post.rounds.contains { $0.roundCategory.map(categories.contains) ?? false }
        }
    }

    var scope: Scope
    var kind: Kind?
    var level: String?

    var isFiltered: Bool { kind != nil || level != nil }

    /// `saved` is passed whole, not picked out of `feed`: the feed holds only the newest few hundred posts, and a saved one can be older.
    func inScope(_ feed: [Experience], yours: Set<String>, saved: [Experience] = []) -> [Experience] {
        switch scope {
        case .all: feed
        case .yours: feed.filter { yours.contains($0.company) }
        case .saved: saved
        }
    }

    func posts(_ feed: [Experience], yours: Set<String>, saved: [Experience] = []) -> [Experience] {
        inScope(feed, yours: yours, saved: saved).filter { post in
            (kind == nil || kind?.matches(post) == true) && (level == nil || Self.level(of: post) == level)
        }
    }

    /// A post's level as the level menu lists it.
    static func level(of post: Experience) -> String? {
        post.level?.trimmingCharacters(in: .whitespaces).nilIfEmpty
    }

    /// The levels the posts have, for the level menu: the most common first.
    static func levels(in posts: [Experience]) -> [String] {
        var counts: [String: Int] = [:]
        for post in posts { if let level = level(of: post) { counts[level, default: 0] += 1 } }
        return counts.sorted { ($0.value, $1.key) > ($1.value, $0.key) }.map(\.key)
    }

    /// A level no post in view has can't be picked from the menu, so it can't stay chosen once the view narrows.
    mutating func keepOnlyWhatIsIn(_ posts: [Experience]) {
        if let chosen = level, !posts.contains(where: { Self.level(of: $0) == chosen }) { level = nil }
    }

    // MARK: Grouping

    struct Group: Equatable {
        var title: String
        var posts: [Experience]
    }

    /// The posts, newest first, under "This week", "Last week", then their month ("November", or "November 2025" in another year).
    static func groups(_ posts: [Experience], now: Date = Date(), calendar: Calendar = .current) -> [Group] {
        var groups: [Group] = []
        for post in posts.sorted(by: { $0.postedAt > $1.postedAt }) {
            let title = groupTitle(post.postedAt, now: now, calendar: calendar)
            if groups.last?.title == title { groups[groups.count - 1].posts.append(post) } else { groups.append(Group(title: title, posts: [post])) }
        }
        return groups
    }

    static func groupTitle(_ date: Date, now: Date, calendar: Calendar) -> String {
        if let week = calendar.dateInterval(of: .weekOfYear, for: now) {
            if date >= week.start { return "This week" }
            if let last = calendar.date(byAdding: .weekOfYear, value: -1, to: week.start), date >= last { return "Last week" }
        }
        let parts = calendar.dateComponents([.year, .month], from: date)
        let month = calendar.standaloneMonthSymbols[(parts.month ?? 1) - 1]
        return parts.year == calendar.component(.year, from: now) ? month : "\(month) \(parts.year ?? 0)"
    }
}

/// "3 of 12 posts", for a list a filter has narrowed. Nothing when every row is showing, since the sidebar has the count, or when none is, since the empty state says so.
enum FilteredCount {
    static func line(shown: Int, total: Int, noun: String) -> String? {
        guard shown > 0, shown < total else { return nil }
        return "\(shown.formatted()) of \(total.formatted()) \(noun)s"
    }
}
