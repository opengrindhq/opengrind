import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindDossier

/// A walkthrough's outline on real catalog pages (`shared/fixtures/dossier/walkthrough/`, built pages with their hidden tests and
/// most of the board taken out): a three-approach ladder with recorded runs, a class question with no run, a SQL question, and two
/// Build questions (their chapters and figures taken out too), opened as a Learn session opens them.
/// What each reads is recorded (`walkthrough-decoded.json`, by `OPENGRIND_RECORD_WALK_DECODED=1 swift test --filter
/// WalkthroughPagesTests`), and the Windows app's twin of this test reads the same pages into the same record.
@Suite struct WalkthroughPagesTests {
    static let folder = URL(fileURLWithPath: #filePath).deletingLastPathComponent()
        .appending(path: "../../../shared/fixtures/dossier/walkthrough").standardized
    static let pages = ["arranging-coins", "design-a-leaderboard", "sql-active-businesses", "lld-parking-lot", "lld-vending-machine"]
    static let decoded = folder.appending(path: "../walkthrough-decoded.json").standardized

    /// A page's dossier and its board, as the room opens them.
    static func open(_ id: String) throws -> (ProblemDossier, BoardData?) {
        let data = try Data(contentsOf: folder.appending(path: "\(id).json"))
        let page = try CatalogQuestion.decode(data).dossier()
        // A Build question opens in Learn as its implementation round.
        let dossier = page.build != nil ? try #require(page.buildRound(format: .implementation)) : page
        let board = (try JSONValue.parse(data))["board"]?["facts"].map { BoardData(facts: $0) }
        return (dossier, board)
    }

    /// What a walkthrough reads from a page, as plain JSON: its outline, the best approach's languages and whether it has an editorial.
    static func summary(_ id: String) throws -> JSONValue {
        let (d, board) = try open(id)
        let outline = LessonOutline(dossier: d, board: board)
        let best = d.solutionLadder.last(where: \.optimal) ?? d.solutionLadder.last
        return [
            "id": .string(id),
            "titles": .array((outline?.steps ?? []).map { .string($0.title) }),
            "materials": .array((outline?.steps ?? []).map { $0.material.map(JSONValue.string) ?? .null }),
            "codeStep": outline?.codeStep.map { .int(Int64($0)) } ?? .null,
            "languages": .array((best?.referenceCode?.keys.sorted() ?? []).map(JSONValue.string)),
            "editorial": .bool(d.editorial != nil),
        ]
    }

    @Test func realPagesReadIntoTheirOutlines() throws {
        let got = JSONValue.array(try Self.pages.map(Self.summary))
        if ProcessInfo.processInfo.environment["OPENGRIND_RECORD_WALK_DECODED"] != nil {
            try CodebaseAppPageTests.record(got).write(to: Self.decoded)
        }
        #expect(got == (try JSONValue.parse(Data(contentsOf: Self.decoded))))
    }

    @Test func aThreeApproachLadderIsWatchedRunningAndAClassQuestionHasNoRun() throws {
        let (coins, coinsBoard) = try Self.open("arranging-coins")
        let titles = try #require(LessonOutline(dossier: coins, board: coinsBoard)).steps.map(\.title)
        #expect(titles.contains("Watch it run"), "the board holds a recorded run of the best approach")
        #expect(titles.first == "The idea on a small example" && titles.last == "Recap" && titles.contains("The code"))
        let wrong = try #require(LessonOutline(dossier: coins, board: coinsBoard)).steps.filter { $0.title.hasSuffix("wrong idea") }
        #expect(coins.wrongApproaches.map(\.test) == ["exact-fit-trap", "two-coins-trap"], "the page names the test each fails")
        #expect(wrong.count == 2 && wrong.allSatisfy { !$0.goal.contains("Recorded") && $0.material?.hasPrefix("the wrong approach [") == true },
                "the page keeps no hidden test and no run of them: the step has the counterexample's words alone")
        let (board, boardFacts) = try Self.open("design-a-leaderboard")
        let classTitles = try #require(LessonOutline(dossier: board, board: boardFacts)).steps.map(\.title)
        #expect(!classTitles.contains("Watch it run"), "a class question has no recorded run")
        let (sql, sqlBoard) = try Self.open("sql-active-businesses")
        let sqlOutline = try #require(LessonOutline(dossier: sql, board: sqlBoard))
        #expect(sqlOutline.steps.map(\.title).contains("The query") && sql.editorial == nil)
        #expect(LessonOutline.solution(sql, in: .sql) != nil && LessonOutline.solution(coins, in: .java) != nil)
    }

    @Test func aSavedDossierDropsTheCodeByLanguageAndTheEditorial() throws {
        let (coins, _) = try Self.open("arranging-coins")
        #expect(coins.editorial != nil && coins.solutionLadder.contains { $0.referenceCode != nil })
        let saved = coins.savedForHistory
        #expect(saved.editorial == nil && saved.solutionLadder.allSatisfy { $0.referenceCode == nil })
        // An older dossier, saved before these fields, still decodes.
        let old = try DossierJSON.encode(saved)
        #expect(try DossierJSON.decodeDossier(old).solutionLadder.count == coins.solutionLadder.count)
    }

    @Test func aBuildLessonIsTheBigPictureItsWrittenStepsThenTheProjectThenARecap() throws {
        for id in ["lld-parking-lot", "lld-vending-machine"] {
            let (d, board) = try Self.open(id)
            let outline = try #require(LessonOutline(dossier: d, board: board))
            let lesson = try #require(d.teaching?.lesson)
            #expect(outline.steps.count == lesson.count + 3 && (6...11).contains(lesson.count))
            #expect(outline.steps[0].title == "The big picture" && outline.steps[0].figures == ["classes-map:all"], "the classes' map first")
            // The steps' class diagrams, shown on the map; the recap on the map too.
            let onTheMap = { (name: String) in name == "classes" || name.hasPrefix("classes:") ? "classes-map" + name.dropFirst("classes".count) : name }
            #expect(outline.steps.dropFirst().prefix(lesson.count).map(\.figures) == lesson.map { ($0.figures ?? []).map(onTheMap) }, "the steps' class diagrams")
            #expect(outline.steps.last?.figures == ["classes-map"])
            #expect(outline.codeStep == lesson.count + 1 && outline.steps.suffix(2).map(\.title) == ["The code", "Recap"])
            // The reference project in both languages, each with the entry file the tests load.
            let python = try #require(LessonOutline.solutionProject(d, in: .python))
            let java = try #require(LessonOutline.solutionProject(d, in: .java))
            #expect(python.files.count > 1 && python.files[python.entry] != nil && java.files[java.entry] != nil)
            #expect(LessonOutline.solutionProject(d, in: .javascript)?.language == .python)
            // Every stage open from the start in a walkthrough.
            var config = InterviewConfig(dossier: d, language: .python, purpose: .learn, board: board)
            config.teachingStyle = .walkthrough
            #expect(config.openingBuildStage == d.build?.stages.last?.id)
        }
    }
}
