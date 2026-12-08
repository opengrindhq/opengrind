import Foundation
import OpenGrindCore
import OpenGrindData
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// Every question the bundled catalog lists opens its page: read the way the page reads it (`QuestionPageSource`), a Codebase question
/// as one, with its brief in each of its languages, and every other kind as a catalog question.
@Suite("Every listed question's page reads")
struct QuestionPageLoadTests {
    @Test(.enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func everyListedQuestionLoadsTheWayItsPageDoes() throws {
        let root = URL(fileURLWithPath: #filePath).deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent()
        let server = try #require(ServerConfig.decode(try Data(contentsOf: root.deletingLastPathComponent().appending(path: "formats/server.json"))))
        let temp = TemporaryDirectory("opengrind-pages")
        let config = CatalogConfig(directory: temp.url, server: server, schema: try .bundled(), rules: try .bundled(),
                                   bundled: BundledShards(folder: BundledPaths.shards))
        let file = CatalogFile(config: config)
        try file.ensureUsable()
        let repo = CatalogRepository(file: file, userDatabase: nil)
        var everything = CatalogRepository.ExploreQuery()
        everything.everyCategory = true
        var failures: [String] = []
        var codebase: [String] = []
        var read = 0
        for row in repo.explore(everything) {
            let entry = try #require(repo.entry(id: row.id))
            // These open pages of their own (`pageRoute(forQuestion:)`): a story's, a card's panel, a System Design question's.
            if ["behavioural", "fundamentals", "system-design"].contains(entry.domain) { continue }
            read += 1
            do {
                switch QuestionPageSource.of(entry) {
                case .codebase:
                    codebase.append(entry.id)
                    let question = try repo.codebaseQuestion(id: entry.id, hiddenTests: nil)
                    for language in question.languages where question.rendered(in: language).statement.isEmpty {
                        failures.append("\(entry.id): no brief in \(language.rawValue)")
                    }
                case .catalogQuestion:
                    _ = try repo.catalogQuestion(id: entry.id, hiddenTests: nil)
                }
            } catch {
                failures.append("\(entry.id): \(error.localizedDescription)")
            }
        }
        #expect(read > 1_000)
        #expect(failures.isEmpty, "\(failures.count) pages don't read: \(failures.prefix(20).joined(separator: "; "))")
        #expect(codebase.contains("clinic-month-end"), "an app task is read as a Codebase question")
    }
}
