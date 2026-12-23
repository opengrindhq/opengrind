import AppKit
import Foundation
@testable import OpenGrindApp
@testable import OpenGrindData
@testable import OpenGrindSession
import SwiftUI
import Testing

/// The last read of the branch before a person reviews it: the moves and lines it found wrong.
@MainActor
@Suite("Last audit")
struct LastAuditTests {
    private func catalogApp() async throws -> (AppModel, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        return (app, temp)
    }

    private func source(_ path: String) throws -> String {
        let sources = URL(fileURLWithPath: #filePath).deletingLastPathComponent().appending(path: "../../Sources/OpenGrindApp").standardized
        return try String(contentsOf: sources.appending(path: path), encoding: .utf8)
    }

    // MARK: Back

    @Test("A setup that was used leaves no step that goes nowhere, and the question comes back as it was", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func usedSetupLeavesNoDeadBack() async throws {
        let (app, temp) = try await catalogApp()
        _ = temp
        let question = try #require(app.allEntries().first { $0.isPlayable && $0.supports(.learn) }?.id)
        app.go(.explore)
        app.open(.question(question))
        app.setMemo("tab", "solutions")
        app.startSession(on: question, kind: .learn)
        #expect(app.path == [.question(question)] && app.setup?.kind == .learn)

        let room = PracticeFixtures.model()
        app.showPractice(room)
        #expect(app.path == [.question(question)])
        #expect(app.trail.previous?.isSame(as: app.place) != true, "Back would have named the page it is on")
        #expect(app.backTitle == "Explore")
        #expect(app.memo("tab") == "solutions")
        room.close()
    }

    @Test("Edit and share again keeps the way back to the post that was refused")
    func reopeningKeepsBack() {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let post = Experience(id: 7, company: "amazon", date: Date(), precision: "month", postedAt: Date(), rounds: [])
        app.progress.myPosts.append(.init(experience: post, status: "hidden", reason: "It names a person."))
        app.go(.feed)
        app.open(.experience(7))
        app.reopenAsDraft(post)
        #expect(app.section == .share && app.canGoBack)
        app.back()
        #expect(app.section == .feed && app.path == [.experience(7)])
    }

    @Test("Sharing a post put back from a refused one takes its place, and only while it is still refused")
    func reopenedPostIsReplaced() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.outbox != nil }
        func refused(_ id: Int) -> Experience { Experience(id: id, company: "amazon", date: Date(), precision: "month", postedAt: Date(), rounds: []) }
        func send() throws -> Int {
            let clientID = UUID().uuidString.lowercased()
            let local = Experience(id: OutboxQueue.localID(for: clientID), company: "amazon", date: Date(), precision: "month", postedAt: Date(),
                                   rounds: [.init(position: 1, kind: "coding", questions: [.init(id: "two-sum")])])
            try app.savePost(local, clientID: clientID)
            return local.id
        }
        app.progress.myPosts.append(.init(experience: refused(7), status: "hidden", reason: "It names a person."))
        app.progress.myPosts.append(.init(experience: refused(8), status: "hidden", reason: "It names a person."))

        app.go(.feed)
        app.open(.experience(7))
        app.reopenAsDraft(refused(7))
        let first = try send()
        #expect(app.progress.myPosts.map(\.experience.id) == [8, first], "the new post stands in the old one's place")
        #expect(app.progress.draft == nil)
        #expect(app.outbox?.items().contains { $0.kind == "removePost" && $0.id == "remove:7" } == true, "the server drops it too")
        app.back()
        #expect(app.path != [.experience(7)], "Back doesn't return to a post that has gone")

        app.reopenAsDraft(refused(8))
        app.progress.myPosts[0].status = "live"     // the review changed its mind while the draft was open
        let second = try send()
        #expect(app.progress.myPosts.map(\.experience.id) == [8, first, second])

        app.progress.draft = ShareDraft()
        let third = try send()
        #expect(app.progress.myPosts.count == 4 && app.progress.myPosts.last?.experience.id == third, "an ordinary draft replaces nothing")
    }

    @Test("Picking a row leaves the search box ready for the next search")
    func pickingKeepsTheSearch() throws {
        #expect(try !source("Lists/ListSheets.swift").contains("searchHasFocus = false"))
        #expect(try !source("Lists/NewListSheet.swift").contains("searchHasFocus = false"))
    }

    @Test("Back finds Companies where it was left, deep in its one list", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func companiesKeepTheirPlace() async throws {
        let (app, temp) = try await catalogApp()
        _ = temp
        let count = app.companiesWithQuestions.count
        try #require(count > 100, "a catalog with companies")
        let first = Hosted(CompaniesView(app: app), height: 500)
        try await first.settle(until: "every company in one list") { (first.mainScroll?.documentView?.frame.height ?? 0) > CGFloat(count) * 50 }
        let scroll = try #require(first.mainScroll)
        let tall = scroll.documentView?.frame.height ?? 0
        #expect(tall > CGFloat(count) * 50, "every company in one list: \(tall) points for \(count) companies")
        scroll.contentView.scroll(to: NSPoint(x: 0, y: 3000))
        scroll.reflectScrolledClipView(scroll.contentView)
        first.settle()
        #expect(app.memo("scrollY.companies") != nil)

        let back = Hosted(CompaniesView(app: app), height: 500)
        try await back.settle(until: "came back at 3000") { abs((back.mainScroll?.contentView.bounds.origin.y ?? 0) - 3000) < 40 }
    }

    @Test("Companies draws its one list of every company in under a quarter of a second", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func companiesOpenQuickly() async throws {
        let (app, temp) = try await catalogApp()
        _ = temp
        _ = app.companies(in: .mostAsked)    // the catalog read, which the sidebar's count has done before the page opens
        for (width, height) in [(CGFloat(870), CGFloat(732)), (1770, 1000)] {
            let start = Date()
            let host = NSHostingView(rootView: CompaniesView(app: app).frame(width: width, height: height))
            host.frame = NSRect(x: 0, y: 0, width: width, height: height)
            let window = NSWindow(contentRect: host.frame, styleMask: [.titled], backing: .buffered, defer: false)
            window.contentView = host
            host.layoutSubtreeIfNeeded()
            host.display()
            let took = Date().timeIntervalSince(start)
            Log.notice("Companies drew at \(Int(width)) wide in \(Int(took * 1000)) ms")
            withinBudget(took < 0.25, "\(width) wide took \(took) s")
        }
    }

    @Test("Back finds Companies with its choices, and the sidebar starts it afresh", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func companiesKeepTheirChoices() async throws {
        let (app, temp) = try await catalogApp()
        _ = temp
        let company = try #require(app.companiesWithQuestions.first?.id)
        app.go(.companies)
        // The page's controls make their choices this way, and the page draws only `companiesChoices`.
        app.chooseCompanies { $0.show = .pinned }
        app.chooseCompanies { $0.type("am") }
        app.chooseCompanies { $0.pick(.name) }
        let kept = app.companiesChoices
        #expect(kept.show == .pinned && kept.order == .name && kept.search == "am" && !kept.sortsByBestMatch)

        let arrivals = app.companiesArrivals
        app.open(.company(company))
        app.back()
        #expect(app.section == .companies && app.path.isEmpty)
        #expect(app.companiesChoices == kept, "Back finds Pinned, the search and A to Z picked for it")
        #expect(app.companiesArrivals == arrivals + 1, "the page is told it was reached, so it takes who is pinned afresh")

        app.forward()
        app.back()
        #expect(app.companiesChoices == kept, "and again after Forward")

        app.go(.home)
        app.go(.companies)
        let fresh = app.companiesChoices
        #expect(fresh == CompanyBrowse.Choices(), "the sidebar starts at All, Most asked first, no search")

        // The sidebar's Companies from a company under it: the page on screen follows the fresh choices, not the ones it had.
        app.chooseCompanies { $0.show = .pinned }
        app.open(.company(company))
        app.go(.companies)
        #expect(app.companiesChoices == CompanyBrowse.Choices())
    }

    @Test("Scrolling Companies never draws it again, and its search runs once per query", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func companiesScrollWithoutDrawingAgain() async throws {
        let (app, temp) = try await catalogApp()
        _ = temp
        app.go(.companies)
        app.chooseCompanies { $0.type("a") }
        // What the page draws from: a scroll writes its place into the memo, and none of this may change for it.
        final class Seen: @unchecked Sendable { var redrawn = false }
        let seen = Seen()
        withObservationTracking {
            _ = app.companiesChoices
            _ = app.memo("scrollY.companies")
            _ = app.companiesArrivals
        } onChange: { seen.redrawn = true }
        for y in 1...200 { app.setMemo("scrollY.companies", String(y)) }
        #expect(!seen.redrawn, "a scroll point is not a choice")

        let searches = app.companySearches
        let first = try #require(app.companyMatches(for: "a"))
        for _ in 0..<50 { _ = app.companyMatches(for: "a") }
        #expect(app.companySearches == searches + 1, "drawing again finds the same answer without searching")
        #expect(app.companyMatches(for: "a") == first)
        _ = app.companyMatches(for: "am")
        #expect(app.companySearches == searches + 2, "a new query searches")
        #expect(app.companyMatches(for: "") == nil)
    }

    @Test("⌘F on Companies stays there for its own search; from elsewhere it still opens Explore", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func searchOnCompanies() async throws {
        let (app, temp) = try await catalogApp()
        _ = temp
        app.go(.companies)
        app.focusSearch()
        #expect(app.section == .companies && app.path.isEmpty && app.searchFocusPending, "Companies' field takes the request")
        if let company = app.companiesWithQuestions.first?.id {
            app.open(.company(company))
            #expect(!app.searchFocusPending, "another page drops it")
            app.focusSearch()
            #expect(app.section == .explore, "a company's page has no search of its own")
        }
    }

    @Test func pinnedWithNothingPinnedSaysSoEvenWithASearch() {
        #expect(CompaniesView.emptyNote(show: .pinned, query: "am", nothingPinned: true)?.title == "Nothing pinned yet",
                "no name could match, so the search isn't blamed")
        #expect(CompaniesView.emptyNote(show: .pinned, query: "", nothingPinned: true)?.title == "Nothing pinned yet")
        #expect(CompaniesView.emptyNote(show: .pinned, query: "am", nothingPinned: false)?.title == "No pinned company matches “am”")
        #expect(CompaniesView.emptyNote(show: .all, query: "zz", nothingPinned: true)?.title == "No company matches “zz”")
        #expect(CompaniesView.emptyNote(show: .all, query: "", nothingPinned: true) == nil)
    }

    @Test("Every page Back returns to keeps its scroll")
    func everyPageKeepsItsScroll() throws {
        for (file, key) in [("Companies/CompaniesView.swift", "scrollY.companies"), ("Lists/ListsView.swift", "scrollY.lists"),
                            ("Report/HistoryView.swift", "scrollY.history"), ("Feed/FeedView.swift", "scrollY.feed")] {
            #expect(try source(file).contains(".keepsScrollPlace(app, key: \"\(key)\")"), "\(file)")
        }
    }

    // MARK: Your post gets its number

    @Test("A post the API just numbered is still found by the number it had")
    func postKeepsItsPlaceWhenNumbered() {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let clientID = "a-client-id"
        let local = OutboxQueue.localID(for: clientID)
        let post = Experience(id: local, company: "acme", date: Date(), precision: "month", postedAt: Date(), rounds: [])
        app.progress.myPosts.append(.init(experience: post, status: "unsent", clientID: clientID))
        #expect(app.currentPostID(local) == local, "not sent yet")

        let item = OutboxItem(seq: 1, id: clientID, kind: "createPost", target: nil, body: "{}", tries: 0, nextAt: nil)
        app.outboxReceived(item, Data(#"{"id":42,"status":"held"}"#.utf8))
        #expect(app.currentPostID(local) == 42)
        #expect(app.currentPostID(7) == 7, "someone else's post")
        #expect(app.currentPostID(-5) == -5, "a number nobody has")
    }

    // MARK: Share

    @Test("Anything typed or added counts as a draft, and starting over leaves a blank form with your name offered")
    func startOver() {
        #expect(ShareDraft().isEmpty)
        var typed = ShareDraft()
        typed.location = "Remote"
        #expect(!typed.isEmpty)
        var outcome = ShareDraft()
        outcome.outcome = "offer"
        #expect(!outcome.isEmpty)
        var rounds = ShareDraft()
        rounds.rounds.append(.init())
        #expect(!rounds.isEmpty, "a round added by mistake is one to get rid of")

        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        app.account = CommunityClient.Account(session: "s", login: "someone", since: "2016-09-13", canPost: true)
        app.progress.draft = typed
        app.startBlankDraft()
        #expect(app.progress.draft?.isEmpty == true && app.progress.draft?.shownName == "someone")
    }

    // MARK: Search

    @Test("The move keys show only with rows to move through", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func moveKeysNeedRows() async throws {
        let (app, temp) = try await catalogApp()
        _ = temp
        app.recentPlaces = RecentPlaces(targets: [])
        app.openSearch()
        let box = try #require(app.searchBox)
        #expect(!box.canMove && box.showsFooter, "the line saying what it searches stays")

        box.text = "qzxqzxqzx"
        try await eventually { box.isEmptyResult }
        #expect(!box.canMove && !box.showsFooter)

        box.text = "two sum"
        try await eventually { !box.hits.isEmpty }
        #expect(box.canMove && box.showsFooter)
    }

    // MARK: Lines that fit

    @Test("Explore's companies are cut to whole names")
    func wholeNames() {
        let width: (String) -> CGFloat = { CGFloat($0.count) }
        let list = "Amazon, Goldman Sachs, Microsoft"
        #expect(ExploreLayout.wholeNames(list, room: 100, width: width) == list)
        #expect(ExploreLayout.wholeNames(list, room: 25, width: width) == "Amazon, Goldman Sachs")
        #expect(ExploreLayout.wholeNames(list, room: 10, width: width) == "Amazon")
        #expect(ExploreLayout.wholeNames("Goldman Sachs", room: 5, width: width) == "Goldman Sachs", "one name has nothing to give up")
    }

    @Test("Asked at gives up whole names and says how many")
    func askedAtShape() {
        #expect(AskedAtShape.tries(rounds: ["The loop", "online assessment", "phone screen"], levels: []) == [
            "The loop, online assessment, phone screen", "The loop, online assessment +1", "The loop +2",
        ])
        let both = AskedAtShape.tries(rounds: ["The loop", "phone screen"], levels: ["Mid level", "Senior"])
        #expect(both == [
            "The loop, phone screen  ·  Mid level, Senior", "The loop, phone screen  ·  Mid level +1", "The loop +1  ·  Mid level +1", "The loop +1",
        ])
        #expect(AskedAtShape.tries(rounds: [], levels: ["Senior"]) == ["Senior"])
        #expect(AskedAtShape.tries(rounds: ["The loop"], levels: ["Senior"]) == ["The loop  ·  Senior", "The loop"])
        #expect(AskedAtShape.tries(rounds: [], levels: []) == [""])
    }

    // MARK: Settings

    @Test("A preset's key line is one short line, and two keys are keys")
    func presetKeyLine() {
        #expect(PresetTile.keyLine(providers: ["Claude"], missing: ["Claude"]) == "Needs Claude key")
        #expect(PresetTile.keyLine(providers: ["Claude"], missing: []) == "Claude key ready")
        #expect(PresetTile.keyLine(providers: ["Claude", "Gemini"], missing: ["Claude", "Gemini"]) == "Needs both keys")
        #expect(PresetTile.keyLine(providers: ["Claude", "Gemini"], missing: ["Gemini"]) == "Needs Gemini key")
        #expect(PresetTile.keyLine(providers: ["Claude", "Gemini"], missing: []) == "Both keys ready")
    }

    // MARK: Double-clicks

    @Test("A filter chip acts once on a double-click")
    func doubleClicksActOnce() throws {
        #expect(try source("Lists/ListDetailView.swift").contains("Button { RowClick.onFirst(toggle) }"))
    }

    // MARK: The feed with nothing to show

    /// Where the page's title starts: the first column that differs from the window's own colour, across the title's line.
    private func titleLeft(_ hosted: Hosted) throws -> CGFloat {
        let view = hosted.view
        let rep = try #require(view.bitmapImageRepForCachingDisplay(in: view.bounds))
        view.cacheDisplay(in: view.bounds, to: rep)
        let scale = CGFloat(rep.pixelsWide) / view.bounds.width
        let top = Int(Metrics.pageTop * scale), bottom = Int((Metrics.pageTop + 30) * scale)
        func colour(_ x: Int, _ y: Int) -> NSColor? { rep.colorAt(x: x, y: y)?.usingColorSpace(.sRGB) }
        let paper = try #require(colour(0, top))
        for x in 0..<rep.pixelsWide {
            for y in top..<bottom {
                guard let seen = colour(x, y) else { continue }
                if abs(seen.redComponent - paper.redComponent) + abs(seen.greenComponent - paper.greenComponent) + abs(seen.blueComponent - paper.blueComponent) > 0.3 {
                    return CGFloat(x) / scale
                }
            }
        }
        Issue.record("no title on the page")
        return -1
    }

    @Test("The feed's title and tabs stay on the page's margin when there is no post to show")
    func feedHeaderKeepsItsPlace() throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let post = Experience(id: -7, company: "acme", date: Date(), precision: "month", postedAt: Date(),
                              rounds: [.init(position: 1, kind: "coding", questions: [.init(id: "two-sum")])])
        app.progress.myPosts.append(.init(experience: post, status: "held"))
        app.progress.pinnedCompanies = []
        func left(scope: FeedFilter.Scope, level: String? = nil) throws -> CGFloat {
            app.setMemo("scope", scope.rawValue)
            app.setMemo("level", level)
            return try titleLeft(Hosted(FeedView(app: app), width: 1100, height: 732))
        }

        let reading = try left(scope: .all)
        #expect(reading > 20, "the page's margin with a post in the list: \(reading)")
        for (name, seen) in try [("Saved with nothing saved", left(scope: .saved)),
                                 ("Your companies with none chosen", left(scope: .yours)),
                                 ("a filter that matches nothing", left(scope: .all, level: "no such level"))] {
            #expect(abs(seen - reading) <= 1, "\(name): the title starts at \(seen), not \(reading)")
        }
    }
}
