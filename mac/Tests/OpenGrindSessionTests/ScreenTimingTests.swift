import Foundation
import OpenGrindData
import Testing
@testable import OpenGrindSession

/// The reads behind Home, a question's page and a company's page, timed. Bounds are loose so a busy Mac passes.
@Suite("Screen timings")
struct ScreenTimingTests {
    static func median(_ runs: Int, _ body: () -> Void) -> Double {
        (0..<runs).map { _ -> Double in
            let start = ContinuousClock.now
            body()
            let elapsed = ContinuousClock.now - start
            return Double(elapsed.components.attoseconds) / 1e15 + Double(elapsed.components.seconds) * 1000
        }.sorted()[runs / 2]
    }

    @Test func homeAPageAndACompanyAreQuick() throws {
        let (repo, temp) = try LoopPageTests.repo()
        withExtendedLifetime(temp) {}
        let home = Self.median(101) {
            _ = repo.categories()
            _ = repo.companies(limit: 4)
            _ = repo.lists()
        }
        let page = Self.median(101) {
            _ = repo.entry(id: "q-77")
            _ = repo.page(id: "q-77")
        }
        let facts = Self.median(101) { _ = repo.facts(for: "q-77") }
        let company = Self.median(51) {
            _ = repo.ladder(company: "amazon")
            _ = repo.loopPage(company: "amazon", family: "swe", band: "mid")
            for category in repo.categories() { _ = repo.companyQuestions(company: "amazon", category: category.id, family: "swe", band: "mid") }
        }
        print("Screen timings: home \(home) ms, page \(page) ms, its counts \(facts) ms, company \(company) ms")
        withinBudget(home < 10 && page < 5 && facts < 10 && company < 30, "home \(home), page \(page), facts \(facts), company \(company) ms")
    }
}
