import Foundation
import OpenGrindData
import Testing
@testable import OpenGrindSession

/// Explore reads ids first and rows near the screen after: the two must agree with the one-shot read in every order.
@Suite("Explore ids and rows")
struct ExploreQueryTests {
    static func queries() -> [CatalogRepository.ExploreQuery] {
        var all: [CatalogRepository.ExploreQuery] = []
        for sort in [CatalogRepository.ExploreQuery.Sort.lastAsked, .timesAsked, .difficulty, .title, .relevance] {
            for reversed in [false, true] {
                var query = CatalogRepository.ExploreQuery()
                query.sort = sort
                query.reversed = reversed
                all.append(query)
            }
        }
        var company = CatalogRepository.ExploreQuery()
        company.company = "amazon"
        company.sort = .timesAsked
        all.append(company)
        var search = CatalogRepository.ExploreQuery()
        search.search = "question 12"
        search.sort = .relevance
        all.append(search)
        var hard = CatalogRepository.ExploreQuery()
        hard.difficulties = [.hard]
        hard.status = .notSolved
        all.append(hard)
        return all
    }

    @Test func idsAndRowsReadBackWhatTheWholeListWouldShow() throws {
        let (repo, temp) = try CatalogRepositoryTests.repo()
        withExtendedLifetime(temp) {}
        for query in Self.queries() {
            let whole = repo.explore(query)
            let ids = repo.exploreIDs(query)
            #expect(ids == whole.map(\.rid), "ids in the same order for \(query.sort), reversed \(query.reversed)")
            guard ids.count > 250 else { continue }
            let block = Array(ids[200..<300])
            #expect(repo.exploreRows(rids: block, for: query) == Array(whole[200..<300]))
        }
    }

    @Test func reversedTurnsTheFirstKeyAround() throws {
        let (repo, temp) = try CatalogRepositoryTests.repo()
        withExtendedLifetime(temp) {}
        var byTitle = CatalogRepository.ExploreQuery()
        byTitle.sort = .title
        let forward = repo.explore(byTitle).map(\.title)
        byTitle.reversed = true
        let back = repo.explore(byTitle).map(\.title)
        #expect(forward.first == back.last)
        #expect(forward == forward.sorted { $0.localizedCaseInsensitiveCompare($1) == .orderedAscending })
    }

    @Test func theBestMatchComesFirst() throws {
        let (repo, temp) = try CatalogRepositoryTests.repo()
        withExtendedLifetime(temp) {}
        var query = CatalogRepository.ExploreQuery()
        query.search = "longest sub"
        query.sort = .relevance
        #expect(repo.exploreRows(rids: repo.exploreIDs(query), for: query).first?.title == "Longest Increasing Subsequence")
    }

    /// Rows whose names and summaries try every way a search can go wrong, with how often each was asked.
    private func searchRepo() throws -> (CatalogRepository, TemporaryDirectory) {
        let (repo, temp) = try CatalogRepositoryTests.repo()
        let db = try SQLiteDatabase(path: temp.url.appending(path: "catalog.db").path)
        defer { db.close() }
        func row(_ rid: Int, _ title: String, summary: String, known: String = "", times: Int) -> String {
            """
            INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
              VALUES (\(rid), 'search-\(rid)', 'dsa', 'arrays', 'arrays/two-pointers', '\(title)', '\(summary)', '\(known)', 1, 'code', 'verified', 7);
            INSERT OR REPLACE INTO q_stats (rid, n_all, n_90d, n_6mo, n_12mo, score) VALUES (\(rid), \(times), \(times), \(times), \(times), \(times));

            """
        }
        try db.executeScript(
            row(910001, "Two Sum", summary: "Find a pair that adds to the target.", times: 500)
                + row(910002, "Two-Sided Marketplace and Networks", summary: "Matching buyers with sellers.", times: 4)
                + row(910003, "Pair Hunt", summary: "two", times: 9_000)
                + row(910004, "Twofold Counting", summary: "Count everything again.", times: 8_000)
                + row(910005, "Add Numbers", summary: "Adding up.", known: "Two Number Addition", times: 2)
                + "INSERT INTO question_fts(question_fts) VALUES ('rebuild');")
        return (repo, temp)
    }

    private func titles(_ repo: CatalogRepository, _ text: String) -> [String] {
        var query = CatalogRepository.ExploreQuery()
        query.search = text
        query.sort = .relevance
        return repo.exploreRows(rids: repo.exploreIDs(query), for: query).map(\.title)
    }

    @Test func aWordInTheNameBeatsAWordInAShortSummary() throws {
        let (repo, temp) = try searchRepo()
        withExtendedLifetime(temp) {}
        let found = titles(repo, "two")
        #expect(Array(found.prefix(3)) == ["Two Sum", "Two-Sided Marketplace and Networks", "Add Numbers"], "whole words in a name, the most asked first")
        #expect(found.firstIndex(of: "Twofold Counting") == 3, "a word start comes after whole words, however often it was asked")
        #expect(found.firstIndex(of: "Pair Hunt") == 4, "a word only in the summary comes after every name, however often it was asked")
    }

    @Test func theExactNameComesFirstAndEveryWordCounts() throws {
        let (repo, temp) = try searchRepo()
        withExtendedLifetime(temp) {}
        #expect(titles(repo, "two-sided marketplace and networks").first == "Two-Sided Marketplace and Networks")
        #expect(titles(repo, "tw su").first == "Two Sum", "word starts, two of them")
        #expect(titles(repo, "two sum").first == "Two Sum")
    }

    @Test func aSearchSortedByBestMatchStillAnswersWhichRoomsItHas() throws {
        let (repo, temp) = try searchRepo()
        withExtendedLifetime(temp) {}
        var query = CatalogRepository.ExploreQuery()
        query.search = "two"
        query.sort = .relevance
        #expect(!repo.exploreModes(query).isEmpty, "the name-match joins bring their own arguments")
    }

    @Test func rowsComeInTheOrderAskedAndUnknownIDsAreLeftOut() throws {
        let (repo, temp) = try CatalogRepositoryTests.repo()
        withExtendedLifetime(temp) {}
        let query = CatalogRepository.ExploreQuery()
        let rows = repo.exploreRows(rids: [30, 999_999_999, 4, 12], for: query)
        #expect(rows.map(\.rid) == [30, 4, 12])
        #expect(rows.allSatisfy { (1...4).contains($0.level) })
        #expect(repo.exploreRows(rids: [], for: query).isEmpty)
    }

    @Test func anEmptyRestrictionMatchesNothing() throws {
        let (repo, temp) = try CatalogRepositoryTests.repo()
        withExtendedLifetime(temp) {}
        var query = CatalogRepository.ExploreQuery()
        query.restrictTo = []
        #expect(repo.exploreIDs(query).isEmpty)
        #expect(repo.explore(query).isEmpty)
    }

    /// The timings that matter: the whole list's ids, and 100 rows near the screen. Bounds are loose so a busy Mac passes.
    @Test func idsAndAHundredRowsAreFast() throws {
        let (repo, temp) = try CatalogRepositoryTests.repo()
        withExtendedLifetime(temp) {}
        var query = CatalogRepository.ExploreQuery()
        query.sort = .timesAsked
        func median(_ runs: Int, _ body: () -> Void) -> Double {
            (0..<runs).map { _ -> Double in
                let start = ContinuousClock.now
                body()
                let elapsed = ContinuousClock.now - start
                return Double(elapsed.components.attoseconds) / 1e15 + Double(elapsed.components.seconds) * 1000
            }.sorted()[runs / 2]
        }
        var ids: [Int] = []
        let idsMS = median(21) { ids = repo.exploreIDs(query) }
        let block = Array(ids[1_000..<1_100])
        let rowsMS = median(51) { _ = repo.exploreRows(rids: block, for: query) }
        var search = query
        search.search = "longest sub"
        search.sort = .relevance
        let searchMS = median(51) { _ = repo.exploreIDs(search) }
        print("Explore timings: ids of \(ids.count) \(idsMS) ms, 100 rows \(rowsMS) ms, search \(searchMS) ms")
        withinBudget(idsMS < 60, "ids \(idsMS) ms")
        withinBudget(rowsMS < 15, "rows \(rowsMS) ms")
        withinBudget(searchMS < 15, "search \(searchMS) ms")
    }

    @Test func theShareSearchReachesStoriesAndCards() throws {
        let (repo, temp) = try CatalogRepositoryTests.repo()
        withExtendedLifetime(temp) {}
        let db = try SQLiteDatabase(path: temp.url.appending(path: "catalog.db").path)
        try db.executeScript("""
            INSERT INTO category VALUES ('behavioural', 'Behavioural', 'story', 4, 1);
            INSERT INTO track VALUES ('stories', 'behavioural', 'Stories', 1, 1);
            INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
              VALUES (900002, 'beh-conflict', 'behavioural', 'stories', 'stories/conflict', 'A conflict with a teammate', 'A story', '', 2, 'story', 'verified', 1);
            INSERT INTO question_fts(question_fts) VALUES ('rebuild');
            """)
        db.close()
        var query = CatalogRepository.ExploreQuery()
        query.search = "conflict teammate"
        query.sort = .relevance
        #expect(repo.explore(query).isEmpty, "a coding list never offers a story")
        query.everyCategory = true
        #expect(repo.explore(query).map(\.id) == ["beh-conflict"])
    }

    /// Behavioural and Fundamentals rows say whether a story answers them and how well each card was known, with the
    /// topic's name, and filter on both; reading rows near the screen agrees with reading the whole list.
    @Test func storiesAndCardsCarryTheirStatus() throws {
        let (repo, temp) = try CatalogRepositoryTests.repo()
        withExtendedLifetime(temp) {}
        let db = try SQLiteDatabase(path: temp.url.appending(path: "catalog.db").path)
        try db.executeScript("""
            INSERT INTO category VALUES ('behavioural', 'Behavioural', 'story', 4, 2);
            INSERT INTO category VALUES ('fundamentals', 'Fundamentals', 'card', 5, 2);
            INSERT INTO track VALUES ('past-work', 'behavioural', 'Stories from your work', 1, 2);
            INSERT INTO track VALUES ('os', 'fundamentals', 'Operating Systems', 1, 2);
            INSERT INTO topic VALUES ('past-work/conflict', 'past-work', 'Conflict with a colleague');
            INSERT INTO topic VALUES ('os/memory', 'os', 'Memory');
            INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes) VALUES
              (900010, 'beh-one', 'behavioural', 'past-work', 'past-work/conflict', 'A disagreement', 's', '', 2, 'story', 'verified', 1),
              (900011, 'beh-two', 'behavioural', 'past-work', 'past-work/conflict', 'Another disagreement', 's', '', 2, 'story', 'verified', 1),
              (900020, 'card-one', 'fundamentals', 'os', 'os/memory', 'Paging', 's', '', 1, 'card', 'verified', 1),
              (900021, 'card-two', 'fundamentals', 'os', 'os/memory', 'Segments', 's', '', 1, 'card', 'verified', 1);
            """)
        db.close()
        let user = try SQLiteDatabase(path: temp.url.appending(path: "user.db").path)
        try user.executeScript("""
            INSERT INTO story VALUES ('s1', 'The review fight', 'a', 'b', 'c', '2026-11-01T10:00:00Z', '2026-11-01T10:00:00Z');
            INSERT INTO story_use VALUES ('s1', 'beh-one', '2026-11-01T10:00:00Z');
            INSERT INTO card_mark VALUES ('card-one', 'partly', 2, '2026-11-01T10:00:00Z');
            """)
        user.close()

        func ids(_ category: String, _ status: CatalogRepository.ExploreQuery.Status) -> [String] {
            var query = CatalogRepository.ExploreQuery()
            query.category = category
            query.status = status
            query.sort = .title
            return repo.explore(query).map(\.id)
        }
        #expect(ids("behavioural", .storyWritten) == ["beh-one"])
        #expect(ids("behavioural", .noStory) == ["beh-two"])
        #expect(ids("fundamentals", .marked(.partly)) == ["card-one"])
        #expect(ids("fundamentals", .marked(.knew)).isEmpty)
        #expect(ids("fundamentals", .unmarked) == ["card-two"])

        var cards = CatalogRepository.ExploreQuery()
        cards.category = "fundamentals"
        cards.sort = .title
        let whole = repo.explore(cards)
        #expect(whole.map(\.cardMark) == [.partly, nil])
        #expect(whole.allSatisfy { $0.topicName == "Memory" && !$0.hasStory })
        #expect(repo.exploreRows(rids: repo.exploreIDs(cards), for: cards) == whole)
        var stories = CatalogRepository.ExploreQuery()
        stories.category = "behavioural"
        stories.sort = .title
        #expect(repo.explore(stories).map(\.hasStory) == [true, false])

        #expect(repo.questionIDs(rids: [900021, 123_456_789, 900010]) == ["card-two", "beh-one"], "in the order asked, unknown ones left out")
        #expect(repo.questionIDs(rids: []).isEmpty)
    }
}
