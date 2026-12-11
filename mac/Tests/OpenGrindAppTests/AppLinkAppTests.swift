import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// Links that open the app: each lands on its page in the catalog that ships with the app, a page the catalog doesn't have lands on the
/// nearest one with a note, and Copy link gives the page back as its web address.
@MainActor
@Suite("Links in the app")
struct AppLinkAppTests {
    private func app() async throws -> (AppModel, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil && !app.isCatalogOpening }
        return (app, temp)
    }

    private func firstQuestion(_ app: AppModel, category: String) throws -> String {
        var query = CatalogRepository.ExploreQuery()
        query.category = category
        query.sort = .title
        query.limit = 1
        return try #require(app.repo?.explore(query).first?.id)
    }

    @Test("A question's link opens its page, by its category", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func aQuestionOpensItsPage() async throws {
        let (app, temp) = try await app()
        _ = temp
        let dsa = try firstQuestion(app, category: "dsa")
        app.openLink("https://opengrind.dev/q/\(dsa)")
        #expect(app.path.last == .question(dsa))
        #expect(app.linkNote == nil)
        let design = try firstQuestion(app, category: "system-design")
        app.openLink("opengrind://q/\(design)")
        #expect(app.path.last == .systemDesignQuestion(design))
        #expect(app.pageLink == .question(design))
        app.back()
        #expect(app.path.last == .question(dsa), "a link is a move like any other: Back returns")
    }

    @Test("A question the catalog doesn't have opens Explore searching for it, with a note", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func anUnknownQuestionOpensExplore() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.openLink("opengrind://q/no-such-question-here")
        #expect(app.section == .explore && app.path.isEmpty)
        #expect(app.exploreScreenModel().search == "no such question here")
        #expect(app.linkNote != nil)
        app.go(.home)
        #expect(app.linkNote == nil, "the note goes with the next move")
    }

    @Test("A company link chooses the role and level; one the company doesn't have is left to the page, with a note", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func aCompanyLinkChoosesTheLevel() async throws {
        let (app, temp) = try await app()
        _ = temp
        let repo = try #require(app.repo)
        let company = try #require(repo.companies(mostQuestionsFirst: true).first { !repo.ladder(company: $0.id).isEmpty })
        let (family, rungs) = try #require(repo.ladder(company: company.id).first)
        let band = try #require(rungs.first?.band)
        app.openLink("opengrind://companies/\(company.id)/\(family.id)/\(band)")
        #expect(app.path.last == .company(company.id))
        #expect(app.memo("family") == family.id && app.memo("band") == band)
        #expect(app.linkNote == nil)
        #expect(app.pageLink == .company(company.id, family: family.id, band: band))
        app.openLink("opengrind://companies/\(company.id)/\(family.id)/not-a-band")
        #expect(app.memo("family") == family.id && app.memo("band") == nil)
        #expect(app.linkNote != nil)
        app.openLink("opengrind://companies/no-such-company")
        #expect(app.section == .companies && app.path.isEmpty && app.linkNote != nil)
    }

    @Test("Track and topic links open Explore narrowed to them", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func trackAndTopicLinksNarrowExplore() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.openLink("opengrind://topics/dynamic-programming/knapsack")
        let explore = app.exploreScreenModel()
        #expect(app.section == .explore && explore.category == "dsa" && explore.track == "dynamic-programming/knapsack")
        #expect(app.linkNote == nil)
        app.openLink("opengrind://topics/dynamic-programming/no-such-topic")
        #expect(explore.track == "dynamic-programming" && app.linkNote != nil)
        app.openLink("opengrind://questions/sql")
        #expect(explore.category == "sql")
    }

    @Test("Links that aren't the app's do nothing; the share form and the feed open as sections", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func otherLinks() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.home)
        app.openLink("https://opengrind.dev/pricing")
        app.openLink("https://example.com/q/two-sum")
        #expect(app.section == .home && app.path.isEmpty)
        app.openLink("opengrind://experiences/share")
        #expect(app.section == .share)
        app.openLink("opengrind://experiences")
        #expect(app.section == .feed)
    }

    @Test("A link's question over a room says what opening it ends, in Back's words")
    func theWordsOverARoom() {
        let practice = RoomLeaveWords.practice(counting: .attempted)
        let words = RoomLeaveWords.link(name: "Two Sum", ending: "practice", request: .ask(practice))
        #expect(words.title == "Open Two Sum?")
        #expect(words.message.hasPrefix("Opening it now ends the practice. What you wrote is saved to History"))
        #expect(words.leave == "End and open" && words.stay == "Open when I finish")
        let quiet = RoomLeaveWords.link(name: "Two Sum", ending: "interview", request: .now)
        #expect(quiet.message == "Opening it now ends the interview.")
    }
}
