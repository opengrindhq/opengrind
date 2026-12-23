import Foundation
import OpenGrindData
import Testing
@testable import OpenGrindSession

/// Which Loop page a role and level get: the level's own, else the family's, else the company's; never another
/// company's. A contributed page carries no figures.
@Suite("Loop pages")
struct LoopPageTests {
    static func repo() throws -> (CatalogRepository, TemporaryDirectory) {
        let (repo, temp) = try CatalogRepositoryTests.repo()
        let db = try SQLiteDatabase(path: temp.url.appending(path: "catalog.db").path)
        defer { db.close() }
        try db.executeScript("""
            INSERT INTO stage VALUES ('oa', 'Online assessment', 0), ('loop', 'The loop', 3);
            INSERT INTO round_kind VALUES ('dsa', 'Coding', 'dsa', 0), ('behavioural', 'Behavioural', 'behavioural', 5);
            INSERT INTO named_round VALUES ('bar-raiser', 'Bar raiser');
            INSERT INTO ladder VALUES (1, 'swe', 'entry', 'SDE I', ''), (1, 'swe', 'mid', 'SDE II', ''), (1, 'swe', 'senior', 'SDE III', ''), (1, 'swe', 'staff', 'Staff', '');
            INSERT INTO loop VALUES (1, 1, 'swe', 'mid', 'reports', 'SDE II', 120, 70, 2, 4.0, 'level', '2026-11-08', 120);
            INSERT INTO loop VALUES (2, 1, 'swe', 'senior', 'contributed', 'SDE III', NULL, NULL, NULL, NULL, 'level', '2026-10-01', NULL);
            INSERT INTO loop VALUES (3, 1, 'swe', NULL, 'reports', 'Software engineer', 300, 200, 2, 4.0, 'family', '2026-11-08', NULL);
            INSERT INTO loop VALUES (4, 1, 'swe', 'staff', 'reports', 'Staff', 300, 200, 2, 4.0, 'family', '2026-11-08', 7);
            INSERT INTO loop_stage VALUES (1, 0, 'oa', 0.55, 90), (1, 1, 'loop', 0.8, NULL);
            INSERT INTO loop_round VALUES (1, 'loop', 0, 'dsa', 1.4, 60, '[]', '[]'), (1, 'loop', 1, 'behavioural', 1.1, 45, '[]', '[{"id": "bar-raiser", "n": 7}]');
            INSERT INTO loop_question VALUES (1, 'loop', 'dsa', 7, 12), (1, 'loop', 'dsa', 8, 4);
            INSERT INTO loop_stage VALUES (2, 0, 'loop', NULL, NULL);
            """)
        return (repo, temp)
    }

    @Test func aLevelWithItsOwnPageGetsItWithItsFigures() throws {
        let (repo, temp) = try Self.repo()
        withExtendedLifetime(temp) {}
        let page = try #require(repo.loopPage(company: "amazon", family: "swe", band: "mid"))
        #expect(page.basis == .reports && !page.isWider && page.reports == 120 && page.rounds == 4)
        #expect(page.stages.map(\.id) == ["oa", "loop"])
        let loop = try #require(page.stages.last)
        #expect(loop.rounds.map(\.kindName) == ["Coding", "Behavioural"], "the category's name, whatever the catalog calls the kind")
        #expect(loop.rounds.first?.questions.map(\.id) == ["q-7", "q-8"], "most reported first")
        #expect(loop.rounds.last?.named.first?.name == "Bar raiser" && loop.rounds.last?.named.first?.n == 7)
    }

    @Test func aContributedPageHasNoFigures() throws {
        let (repo, temp) = try Self.repo()
        withExtendedLifetime(temp) {}
        let page = try #require(repo.loopPage(company: "amazon", family: "swe", band: "senior"))
        #expect(page.basis == .contributed && !page.isWider)
        #expect(page.reports == nil && page.rounds == nil)
    }

    @Test func aLevelWithoutAPageGetsTheFamilysAndSaysSo() throws {
        let (repo, temp) = try Self.repo()
        withExtendedLifetime(temp) {}
        let page = try #require(repo.loopPage(company: "amazon", family: "swe", band: "entry"))
        #expect(page.isWider && page.scope == .family)
        #expect(repo.loopPage(company: "company-2", family: "swe", band: "mid") == nil, "nothing is borrowed from another company")
    }

    @Test func theLadderGoesFromJuniorToSenior() throws {
        let (repo, temp) = try Self.repo()
        withExtendedLifetime(temp) {}
        let ladder = repo.ladder(company: "amazon")
        #expect(ladder.count == 1 && ladder.first?.family.id == "swe")
        #expect(Set(ladder.first?.rungs.map(\.label) ?? []) == ["SDE I", "SDE II", "SDE III", "Staff"])
    }

    /// A level with reports but too few whole loops: the Publisher writes its row with the family's figures and its own count.
    @Test func aLevelsOwnRowWithTheFamilysFiguresSaysItIsWider() throws {
        let (repo, temp) = try Self.repo()
        withExtendedLifetime(temp) {}
        let page = try #require(repo.loopPage(company: "amazon", family: "swe", band: "staff"))
        #expect(page.isWider, "shown as the family's figures, not the level's")
    }

    @Test func aFamilyWithPagesButNoLadderStillHasAPlace() throws {
        let (repo, temp) = try Self.repo()
        withExtendedLifetime(temp) {}
        let db = try SQLiteDatabase(path: temp.url.appending(path: "catalog.db").path)
        try db.executeScript("""
            INSERT INTO role_family VALUES ('data-eng', 'Data engineer', 4);
            INSERT INTO level_band VALUES ('mid', 'Mid level', 2);
            INSERT INTO loop VALUES (5, 1, 'data-eng', 'mid', 'contributed', 'Data engineer', NULL, NULL, NULL, NULL, 'level', '2026-10-01', NULL);
            """)
        db.close()
        let ladder = repo.ladder(company: "amazon")
        let data = try #require(ladder.first { $0.family.id == "data-eng" })
        #expect(data.family.name == "Data engineer" && data.rungs.map(\.label) == ["Mid level"])
    }
}
