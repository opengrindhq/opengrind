import Foundation
import OpenGrindCore
import OpenGrindData
import Testing
@testable import OpenGrindSession

@Suite("Catalog repository")
struct CatalogRepositoryTests {
    static func repo() throws -> (CatalogRepository, TemporaryDirectory) {
        let temp = TemporaryDirectory("opengrind-repo")
        let (repo, _) = try ReadModelBudgetTests.build(scale: 1, in: temp.url)
        let db = try SQLiteDatabase(path: temp.url.appending(path: "catalog.db").path)
        defer { db.close() }
        try db.executeScript("""
            INSERT INTO category VALUES ('build', 'Build', 'design', 2, 1);
            INSERT INTO track VALUES ('lld', 'build', 'Low-level design', 1, 1);
            INSERT INTO topic VALUES ('lld/parking-lot', 'lld', 'Parking lot');
            INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
              VALUES (900001, 'design-a-parking-lot', 'build', 'lld', 'lld/parking-lot', 'Design a Parking Lot', 'A discussion', '', 3, 'design', 'verified', 7);
            INSERT INTO question_former VALUES ('old-two-sum', 'q-1');
            INSERT INTO question_fts(question_fts) VALUES ('rebuild');
            """)
        return (repo, temp)
    }

    @Test func aBuildQuestionAnsweredByDesignIsADiscussionWithNoCodeJudge() throws {
        let (repo, temp) = try Self.repo()
        withExtendedLifetime(temp) {}
        let lld = try #require(repo.entry(id: "design-a-parking-lot"))
        #expect(lld.domain == "system-design")
        #expect(!lld.hasCodeJudge)
        #expect(lld.category == "build" && lld.answer == "design")
        let code = try #require(repo.entry(id: "q-5"))
        #expect(code.hasCodeJudge && code.domain == "dsa")
        var designOnly = CatalogRepository.ExploreQuery()
        designOnly.domain = "system-design"
        #expect(repo.explore(designOnly).map(\.id) == ["design-a-parking-lot"])
        var codeOnly = CatalogRepository.ExploreQuery()
        codeOnly.domain = "dsa"
        #expect(!repo.explore(codeOnly).contains { $0.id == "design-a-parking-lot" })
        #expect(repo.systemDesignListings().map(\.id) == ["design-a-parking-lot"])
    }

    @Test func onlyCodeSQLAndCodebaseQuestionsShowTheirSummaryAsAnOverview() {
        func entry(_ domain: String, summary: String = "Find the two positions that add up to the target.") -> CatalogEntry {
            CatalogEntry(id: "q", title: "Q", difficulty: .easy, topics: [], summary: summary, domain: domain)
        }
        for domain in ["dsa", "sql", "codebase"] {
            #expect(entry(domain).overview == "Find the two positions that add up to the target.")
        }
        for domain in ["behavioural", "fundamentals", "system-design", "build"] {
            #expect(entry(domain).overview == nil)
        }
        #expect(entry("dsa", summary: "").overview == nil)
    }

    @Test func theRoomsOfAListAreTheOnesSomePlayableQuestionOnItHas() throws {
        let (repo, temp) = try Self.repo()
        var build = CatalogRepository.ExploreQuery()
        build.category = "build"
        #expect(repo.exploreModes(build) == Set(SessionKind.allCases))
        let db = try SQLiteDatabase(path: temp.url.appending(path: "catalog.db").path)
        // Core questions, which is what all of Build is today, have Practice only; a reported one has no room at all.
        try db.executeScript("""
            UPDATE question SET modes = 1 WHERE id = 'design-a-parking-lot';
            INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
              VALUES (900002, 'design-a-reported-one', 'build', 'lld', 'lld/parking-lot', 'Design a Reported One', '', '', 3, 'design', 'reported', 7);
            """)
        db.close()
        #expect(repo.exploreModes(build) == [.practice], "Random has no interview or lesson to offer here")
        var nothing = build
        nothing.search = "zzzzqq"
        #expect(repo.exploreModes(nothing).isEmpty)
    }

    @Test func aCompanysQuestionsAreCountedAtTheLevelAskedFor() throws {
        let (repo, temp) = try Self.repo()
        let db = try SQLiteDatabase(path: temp.url.appending(path: "catalog.db").path)
        var script = "INSERT INTO company (cid, id, name) VALUES (990002, 'level-test', 'Level Test');\n"
        for n in 1...30 {
            script += "INSERT INTO qc (cid, rid, n_all, score) VALUES (990002, (SELECT rid FROM question WHERE id = 'q-\(n)'), 1, \(n));\n"
            if n <= 27 { script += "INSERT INTO qc_level (cid, family, band, rid, n, score) VALUES (990002, 'swe', 'mid', (SELECT rid FROM question WHERE id = 'q-\(n)'), 1, \(n));\n" }
        }
        try db.executeScript(script)
        db.close()
        let category = try #require(repo.entry(id: "q-1")?.category)
        // A level with reports has its own count, which a level without them doesn't borrow.
        #expect(repo.companyQuestionCounts(company: "level-test", family: "swe", band: "mid")[category] == 27)
        #expect(repo.companyQuestionCounts(company: "level-test", family: "swe", band: "staff")[category] == 30)
        #expect(repo.companyQuestionCounts(company: "level-test")[category] == 30)
        let first = repo.companyQuestions(company: "level-test", category: category, family: "swe", band: "mid")
        #expect(first.atLevel && first.rows.count == 25, "25 until Show all, which the count says is more")
        #expect(repo.companyQuestions(company: "level-test", category: category, family: "swe", band: "mid", limit: nil).rows.count == 27)
    }

    @Test func aCompanysPostsAreReadOnTheirOwn() throws {
        let (repo, temp) = try Self.repo()
        let db = try SQLiteDatabase(path: temp.url.appending(path: "catalog.db").path)
        var script = """
            INSERT INTO company (cid, id, name) VALUES (990003, 'quiet-test', 'Quiet Test');
            INSERT INTO company (cid, id, name) VALUES (990004, 'busy-test', 'Busy Test');
            INSERT INTO post (post_id, cid, role, on_date, posted_at) VALUES (800, 990003, 'Engineer', '2024-01-10', '2024-01-12T10:00:00Z');

            """
        for n in 0..<5 { script += "INSERT INTO post (post_id, cid, role, on_date, posted_at) VALUES (\(810 + n), 990004, 'Engineer', '2026-10-0\(n + 1)', '2026-10-1\(n)T10:00:00Z');\n" }
        try db.executeScript(script)
        db.close()
        // The quiet company's only post is older than the newest posts of all companies.
        #expect(repo.posts(limit: 3).map(\.company).allSatisfy { $0 == "busy-test" })
        #expect(repo.posts(company: "quiet-test", limit: 100).map(\.id) == [800])
        #expect(repo.postCount(company: "quiet-test") == 1)
        #expect(repo.posts(company: "busy-test", limit: 2).map(\.id) == [814, 813], "newest first, up to the limit")
        #expect(repo.postCount(company: "busy-test") == 5, "the count isn't the limit")
        #expect(repo.levelBandNames().isEmpty || repo.levelBandNames()["mid"] != nil)
    }

    @Test func aPostIsReadOnItsOwnAndASightingKnowsWhetherItsPostIsKept() throws {
        let (repo, temp) = try Self.repo()
        let db = try SQLiteDatabase(path: temp.url.appending(path: "catalog.db").path)
        try db.executeScript("""
            INSERT INTO company (cid, id, name) VALUES (990001, 'acme-test', 'Acme Test');
            INSERT INTO post (post_id, cid, role, on_date, posted_at) VALUES (701, 990001, 'Engineer', '2026-09-14', '2026-09-20T10:00:00Z');
            INSERT INTO post (post_id, cid, role, on_date, posted_at) VALUES (702, 990001, 'Engineer', '2026-10-02', '2026-10-05T10:00:00Z');
            INSERT INTO post_round (post_id, pos, stage, kind) VALUES (701, 0, 'onsite', 'coding');
            INSERT INTO post_round (post_id, pos, stage, kind) VALUES (702, 0, 'loop', 'sql');
            INSERT INTO sighting (rid, cid, on_date, post_id) VALUES ((SELECT rid FROM question WHERE id = 'q-1'), 990001, '2026-09-14', 701);
            INSERT INTO sighting (rid, cid, on_date, post_id) VALUES ((SELECT rid FROM question WHERE id = 'q-1'), 990001, '2026-08-01', 650);
            """)
        db.close()
        // Older than the newest one: not in a feed of one, found on its own, with its rounds.
        #expect(repo.posts(limit: 1).map(\.id) == [702])
        let older = try #require(repo.post(id: 701))
        #expect(older.company == "acme-test" && older.rounds.count == 1)
        #expect(repo.post(id: 650) == nil)
        let sql = try #require(repo.post(id: 702)?.rounds.first)
        #expect(sql.stage == "loop" && sql.category == "sql", "a catalog post's round says what it was, as one shared here does")
        let sightings = repo.sightings(for: "q-1").filter { $0.company == "acme-test" }
        #expect(sightings.first { $0.postID == 701 }?.postKept == true)
        #expect(sightings.first { $0.postID == 650 }?.postKept == false, "a post the catalog no longer keeps can't be opened")
    }

    @Test func aCompanysMonthsAreCountedFromItsSightings() throws {
        let (repo, temp) = try Self.repo()
        let db = try SQLiteDatabase(path: temp.url.appending(path: "catalog.db").path)
        try db.executeScript("""
            INSERT INTO company (cid, id, name) VALUES (990002, 'monthly-test', 'Monthly Test');
            INSERT INTO company (cid, id, name) VALUES (990003, 'no-split-test', 'No Split Test');
            INSERT INTO qc (cid, rid, n_all, n_6mo, n_12mo, last_on) VALUES (990002, (SELECT rid FROM question WHERE id = 'q-1'), 3, 3, 3, '2026-10');
            INSERT INTO qc (cid, rid, n_all, n_6mo, n_12mo, last_on) VALUES (990003, (SELECT rid FROM question WHERE id = 'q-1'), 2, 2, 2, '2026-10');
            INSERT INTO sighting (rid, cid, on_date) VALUES ((SELECT rid FROM question WHERE id = 'q-1'), 990002, '2026-09');
            INSERT INTO sighting (rid, cid, on_date) VALUES ((SELECT rid FROM question WHERE id = 'q-1'), 990002, '2026-10');
            INSERT INTO sighting (rid, cid, on_date) VALUES ((SELECT rid FROM question WHERE id = 'q-1'), 990002, '2026-10');
            """)
        db.close()
        let companies = try #require(repo.facts(for: "q-1")).companies
        #expect(companies.first { $0.id == "monthly-test" }?.months == ["2026-09": 1, "2026-10": 2])
        #expect(companies.first { $0.id == "no-split-test" }?.months == [:], "a company with no sightings has no split")
    }

    @Test func aStoryAndACardKnowTheirCompaniesAndACompanyListsThemByName() throws {
        let (repo, temp) = try Self.repo()
        let db = try SQLiteDatabase(path: temp.url.appending(path: "catalog.db").path)
        try db.executeScript("""
            INSERT INTO category VALUES ('behavioural', 'Behavioural', 'story', 5, 2);
            INSERT INTO category VALUES ('fundamentals', 'Fundamentals', 'card', 6, 1);
            INSERT INTO track VALUES ('past-work', 'behavioural', 'Past work', 1, 2);
            INSERT INTO track VALUES ('networks', 'fundamentals', 'Networks', 1, 1);
            INSERT INTO topic VALUES ('past-work/conflict', 'past-work', 'Conflict');
            INSERT INTO topic VALUES ('networks/tcp', 'networks', 'TCP');
            INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
              VALUES (900011, 'a-story', 'behavioural', 'past-work', 'past-work/conflict', 'A story', '', '', 2, 'story', 'verified', 1);
            INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
              VALUES (900012, 'a-card', 'fundamentals', 'networks', 'networks/tcp', 'A card', '', '', 2, 'card', 'verified', 1);
            INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
              VALUES (900013, 'a-quiet-story', 'behavioural', 'past-work', 'past-work/conflict', 'A quiet story', '', '', 2, 'story', 'verified', 1);
            INSERT INTO company (cid, id, name) VALUES (990010, 'asks-test', 'Asks Test');
            INSERT INTO qc (cid, rid, n_all, n_6mo, n_12mo, last_on) VALUES (990010, 900011, 2, 2, 2, '2026-10');
            INSERT INTO qc (cid, rid, n_all, tag) VALUES (990010, 900012, 0, 1);
            """)
        db.close()

        let story = try #require(repo.facts(for: "a-story")).companies
        #expect(story.map(\.id) == ["asks-test"] && story[0].total == 2 && story[0].lastOn == "2026-10")
        let card = try #require(repo.facts(for: "a-card")).companies
        #expect(card.map(\.id) == ["asks-test"] && card[0].total == 0 && card[0].tagged)
        #expect(try #require(repo.facts(for: "a-quiet-story")).companies.isEmpty, "no company has it, so there is nothing to show")

        let sections = WorkKind.sections(of: repo.categories(), counts: repo.companyQuestionCounts(company: "asks-test"))
        #expect(sections.map(\.name) == ["Behavioural", "Fundamentals"])
        #expect(sections.map(\.count) == [1, 1])
        #expect(repo.companyQuestions(company: "asks-test", category: "behavioural").rows.map(\.domain) == ["behavioural"])
        #expect(repo.companyQuestions(company: "asks-test", category: "fundamentals").rows.map(\.domain) == ["fundamentals"])
    }

    @Test func aFormerIDAnswersWithTheQuestionThatStayed() throws {
        let (repo, temp) = try Self.repo()
        withExtendedLifetime(temp) {}
        #expect(repo.canonicalID("old-two-sum") == "q-1")
        #expect(repo.canonicalID("q-2") == "q-2")
        #expect(repo.formerIDs() == ["old-two-sum": "q-1"])
    }

    @Test func aQuestionRemovedFromTheCatalogIsNotFoundAndItsProgressStays() throws {
        let (repo, temp) = try Self.repo()
        withExtendedLifetime(temp) {}
        #expect(repo.entry(id: "gone-question") == nil)
        #expect(repo.page(id: "gone-question") == nil)
        #expect(repo.facts(for: "gone-question") == nil)
        // A joined query still returns every question when user.db has nothing for it.
        #expect(repo.explore(.init()).count == 4_552)
    }

    @Test func aMissingUserDBLeavesTheRowsWithoutStatus() throws {
        let temp = TemporaryDirectory("opengrind-repo")
        let (built, _) = try ReadModelBudgetTests.build(scale: 1, in: temp.url)
        let alone = CatalogRepository(file: built.file, userDatabase: temp.url.appending(path: "no-such-user.db"))
        #expect(!alone.hasUser)
        var solved = CatalogRepository.ExploreQuery()
        solved.status = .notStarted
        #expect(alone.explore(solved).count == 4_551, "everything is unsolved when user.db can't be joined")
        #expect(alone.explore(.init()).allSatisfy { $0.status == .none })
    }

    @Test func aPageJoinsItsHiddenTestsAndReadsWithoutThem() throws {
        let page = Data(#"{"id":"x","tests":{"examples":[{"args":[1],"expected":1}]}}"#.utf8)
        let with = try CatalogRepository.joined(page: page, hiddenTests: Data(#"[{"args":[2],"expected":2}]"#.utf8))
        let without = try CatalogRepository.joined(page: page, hiddenTests: nil)
        let a = try #require(try JSONSerialization.jsonObject(with: with) as? [String: Any])
        let b = try #require(try JSONSerialization.jsonObject(with: without) as? [String: Any])
        #expect(((a["tests"] as? [String: Any])?["hidden"] as? [Any])?.count == 1)
        #expect(((b["tests"] as? [String: Any])?["hidden"] as? [Any])?.isEmpty == true)
    }
}
