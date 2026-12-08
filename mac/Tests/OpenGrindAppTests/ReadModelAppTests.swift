import Foundation
import OpenGrindData
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The app on the read model: it opens on the shards that came with it, with the network off, and writes wait in the outbox.
@MainActor
@Suite("The app on the read model", .serialized)
struct ReadModelAppTests {
    nonisolated static var bundled: Bool { FileManager.default.fileExists(atPath: BundledPaths.shards.appending(path: "latest.json").path) }

    @Test("First launch opens every page with no network", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func opensOffline() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil }
        let count = try #require(app.repo?.questionCount)
        #expect(count > 4_000)
        let id = try #require(app.allEntries(limit: 1).first?.id)
        #expect(app.repo?.page(id: id) != nil)
        #expect(app.entry(id) != nil)
        #expect(!app.isGone(id) && app.isGone("a-question-nobody-has"))
        // Stories and cards have rooms of their own, so the coding list leaves them out.
        let inRooms = (app.repo?.categories() ?? []).filter { ["behavioural", "fundamentals"].contains($0.id) }.reduce(0) { $0 + $1.count }
        #expect(app.visibleProblems.count == count - inRooms)
    }

    @Test("A tap with no connection waits in the outbox and loses nothing", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func tapQueues() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil && app.outbox != nil }
        try await app.tap(question: "two-sum", company: "acme", month: "2026-10", round: "coding", level: nil, location: nil, variant: nil)
        #expect(app.outbox?.count == 1)
        #expect(app.progress.taps.count == 1)
        // The same tap again is the same write.
        try await app.tap(question: "two-sum", company: "acme", month: "2026-10", round: "coding", level: nil, location: nil, variant: nil)
        #expect(app.outbox?.count == 1)
        #expect(try app.userStore?.database?.scalarInt("SELECT count(*) FROM my_tap") == 1)
    }

    @Test("A share is saved first, as unsent, and the draft goes only then", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func postQueues() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.outbox != nil }
        let queue = try #require(app.outboxQueue)
        let clientID = UUID().uuidString.lowercased()
        let experience = Experience(
            id: OutboxQueue.localID(for: clientID), company: "acme", date: Date(), precision: "month", postedAt: Date(),
            rounds: [.init(position: 1, kind: "coding", questions: [.init(id: "two-sum")])])
        #expect(try queue.post(experience, clientID: clientID))
        app.progress.myPosts.append(.init(experience: experience, status: "unsent", clientID: clientID))
        #expect(app.outbox?.items().first?.kind == "createPost")
        #expect(try app.userStore?.database?.scalarText("SELECT status FROM my_post") == "unsent")
        #expect(app.experience(experience.id) != nil, "it shows at once, before it is sent")
    }
}

enum BundledPaths {
    static let shards = URL(fileURLWithPath: #filePath).deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent()
        .appending(path: "Sources/OpenGrindData/Resources/Shards")

    /// Whether `scripts/bundle-shards.sh` has been run: tests that open the app on the real catalog skip, with that reason, when not.
    static var available: Bool {
        TestInputs.need(FileManager.default.fileExists(atPath: shards.appending(path: "latest.json").path), "the bundled shards",
                        run: "mac/scripts/bundle-shards.sh")
    }
}

@MainActor
@Suite("The feed is built once for what it is made of")
struct FeedMemoTests {
    @Test("Asking again builds nothing; a new post of yours or a new catalog revision builds it again",
          .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func mergedFeedIsKept() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil }
        let first = app.feed
        let builds = app.feedBuilds
        #expect(app.feed.map(\.id) == first.map(\.id))
        #expect(app.feedBuilds == builds, "the second ask reads the kept list")

        let mine = Experience(id: -7, company: "acme", date: Date(), precision: "month", postedAt: Date(),
                              rounds: [.init(position: 1, kind: "coding", questions: [.init(id: "two-sum")])])
        app.progress.myPosts.append(.init(experience: mine, status: "held"))
        #expect(app.feed.first?.id == -7, "your post leads: newest first")
        #expect(app.feedBuilds == builds + 1)
        _ = app.feed
        #expect(app.feedBuilds == builds + 1)

        app.progress.myPosts.removeAll()
        #expect(!app.feed.contains { $0.id == -7 })
        app.catalogRevision += 1
        _ = app.feed
        #expect(app.feedBuilds == builds + 3, "a new revision reads the catalog's posts again")
    }
}
