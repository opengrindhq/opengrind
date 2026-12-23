import Foundation
import OpenGrindData
import OpenGrindDossier
import Testing
@testable import OpenGrindSession

/// What Home and Lists make of `shared/home.json`. The Windows app's `HomeRoundsTests` holds the same cases.
@Suite("Home rounds")
struct HomeRoundsTests {
    static let file = HomeFile.shared
    static func preparing(_ choices: [String], _ years: String = "3-5") -> Preparing { Preparing(choices: choices, years: years) }
    static func tabs(_ choices: [String], _ years: String = "3-5") -> [String] { file.tabs(for: preparing(choices, years)).map(\.id) }

    @Test("Every id the file names is one it has")
    func theFileAgreesWithItself() {
        let rounds = Set(Self.file.rounds.map(\.id)), choices = Set(Self.file.choices.map(\.id))
        #expect(Set(Self.file.everyone + Self.file.alsoHere + Self.file.plan.flatMap(\.tabs) + (Self.file.groups + Self.file.folded).flatMap(\.rounds)
            + Self.file.years.flatMap { $0.without ?? [] }).isSubset(of: rounds))
        #expect(Set(Self.file.undecided + Self.file.plan.flatMap(\.choices)).isSubset(of: choices))
        #expect(rounds.isSubset(of: Set((Self.file.groups + Self.file.folded).flatMap(\.rounds))), "every round has its group on Lists")
        #expect(Set(Self.file.rounds.flatMap(\.lists)).isSubset(of: Set((Self.file.groups + Self.file.folded).flatMap(\.lists))))
        for round in Self.file.rounds {
            #expect((round.shows == .picks) == (round.picks?.count == 10), "\(round.id) has ten picks, or none")
            #expect(Self.file.names.contains { $0.category == round.category })
        }
    }

    @Test("Each choice brings its rounds after Coding, once, and System design waits for three years")
    func theTabs() {
        #expect(Self.tabs(["swe"]) == ["coding", "system-design", "low-level-design"])
        #expect(Self.tabs(["swe"], "0-2") == ["coding", "low-level-design"])
        #expect(Self.tabs(["frontend"]) == ["coding", "frontend-design", "system-design"])
        #expect(Self.tabs(["mobile"], "0-2") == ["coding", "mobile-design"])
        #expect(Self.tabs(["mobile", "frontend"]) == ["coding", "frontend-design", "mobile-design", "system-design"])
        #expect(Self.tabs(["frontend", "swe"]) == ["coding", "system-design", "low-level-design", "frontend-design"])
        #expect(Self.tabs(["data"]) == ["coding", "sql", "data-design"])
        #expect(Self.tabs(["ml"]) == ["coding", "ml-design", "ml-theory"])
        #expect(Self.tabs(["genai"]) == ["coding", "genai-design", "ai-infrastructure"])
        #expect(Self.tabs(Self.file.choices.map(\.id)) == ["coding", "system-design", "low-level-design", "frontend-design", "mobile-design", "sql", "data-design",
                                                          "ml-design", "ml-theory", "genai-design", "ai-infrastructure"])
        #expect(Self.tabs([], "") == ["coding", "system-design", "low-level-design"], "just looking around")
        #expect(Self.tabs(["embedded"]) == ["coding", "system-design", "low-level-design"], "a choice the file no longer has is none")
    }

    @Test("The line says who Home is for")
    func theLine() {
        #expect(Self.file.line(for: Self.preparing(["swe"])) == "Software engineering, 3–5 years")
        #expect(Self.file.line(for: Self.preparing(["mobile", "frontend"], "10")) == "Frontend and mobile, 10+ years")
        #expect(Self.file.line(for: Self.preparing(["ml", "genai", "data"])) == "Data engineering, machine learning and GenAI, 3–5 years")
        #expect(Self.file.line(for: Self.preparing(["swe", "frontend", "mobile", "data"])) == "Software engineering, frontend and 2 more, 3–5 years")
        #expect(Self.file.line(for: Self.preparing(Self.file.choices.map(\.id), "6-9")) == "All six, 6–9 years")
        #expect(Self.file.line(for: Self.preparing(["frontend"], "")) == "Frontend")
        #expect(Self.file.line(for: Preparing()) == nil)
    }

    @Test("Names in a sentence keep the capitals that are part of them")
    func names() {
        #expect(HomeFile.joined(["Coding", "System design", "SQL"]) == "Coding, system design and SQL")
        #expect(HomeFile.joined(["ML design", "GenAI design", "AI-assisted rounds", "CS basics"]) == "ML design, GenAI design, AI-assisted rounds and CS basics")
        #expect(HomeFile.joined(["Coding"]) == "Coding" && HomeFile.joined([]) == "")
        #expect(Self.file.presentName("DSA") == "Coding" && Self.file.presentName("Arrays") == "Arrays")
        #expect(Self.file.name(ofCategory: "new", catalogName: "New") == "New")
    }

    @Test("A company opens at the roles chosen, in their order, and at the years' level")
    func companyStart() {
        let start = Self.file.companyStart(for: Self.preparing(["genai", "ml", "frontend"], "6-9"))
        #expect(start.families == ["frontend", "ml"] && start.band == "senior")
        #expect(Self.file.companyStart(for: Preparing()).families.isEmpty)
        // A company without the level opens at the nearest it has, and with no years chosen at mid.
        #expect(HomeFile.level(near: "staff", of: ["intern", "entry", "senior"]) == "senior")
        #expect(HomeFile.level(near: "entry", of: ["mid", "senior"]) == "mid")
        #expect(HomeFile.level(near: nil, of: ["entry", "mid", "senior"]) == "mid")
        #expect(HomeFile.level(near: "staff", of: []) == nil)
    }

    @Test("Home's last line leads to the rounds with no tab")
    func alsoHere() {
        #expect(Self.file.alsoHere(besides: Self.file.tabs(for: Self.preparing(["swe"]))).map(\.id) == ["sql", "ai-assisted", "behavioural", "cs-basics"])
        #expect(Self.file.alsoHere(besides: Self.file.tabs(for: Self.preparing(["data"]))).map(\.id)
            == ["system-design", "low-level-design", "ai-assisted", "behavioural", "cs-basics"])
    }

    @Test("Tabs that don't fit go under More")
    func tabsThatFit() {
        #expect(HomeFile.tabsThatFit([50, 50, 50], gap: 10, more: 40, in: 170) == 3)
        #expect(HomeFile.tabsThatFit([50, 50, 50], gap: 10, more: 40, in: 169) == 2)
        #expect(HomeFile.tabsThatFit([50, 50, 50], gap: 10, more: 40, in: 150) == 1)
        #expect(HomeFile.tabsThatFit([50, 50], gap: 10, more: 40, in: 60) == 1 && HomeFile.tabsThatFit([], gap: 10, more: 40, in: 60) == 0)
    }

    @Test("A question finished today keeps its place; one from before makes room")
    func theTen() throws {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = try #require(TimeZone(identifier: "UTC"))
        let now = Date(timeIntervalSince1970: 1_798_000_000), before = now.addingTimeInterval(-86_400 * 2)
        let lead = (1...6).map { "q\($0)" }
        func shown(_ done: [String: Date], count: Int = 4, rest: [String] = []) -> [String] {
            HomeFile.shown(lead: lead, rest: { rest }, done: done, now: now, calendar: calendar, count: count)
        }
        #expect(shown([:]) == ["q1", "q2", "q3", "q4"])
        #expect(shown(["q2": now, "q3": before]) == ["q1", "q2", "q4", "q5"])
        #expect(shown(["q1": before], count: 7, rest: ["q2", "r1", "q1", "r2"]) == ["q2", "q3", "q4", "q5", "q6", "r1", "r2"], "the rest of the round fills it")
        #expect(shown(["q1": before, "r1": before], count: 7, rest: ["r1"]) == ["q2", "q3", "q4", "q5", "q6", "q1", "r1"], "finished ones only when nothing else is left")
        #expect(shown(["q1": .distantPast])[0] == "q2", "done at an unknown time is done before today")
    }

    @Test("Random takes one you haven't done and not the one on screen")
    func random() {
        for _ in 0..<20 {
            #expect(HomeFile.random(from: ["a", "b", "c"], done: { $0 == "a" }, current: "b") == "c")
            #expect(HomeFile.random(from: ["a", "b"], done: { _ in true }, current: "a") == "b", "all done: any other")
        }
        #expect(HomeFile.random(from: ["a"], done: { _ in false }, current: "a") == "a" && HomeFile.random(from: [], done: { _ in false }, current: nil) == nil)
    }

    @Test("Your goal comes first on Lists, then pinned lists, then yours, and our picks fill the first row")
    func theShelf() {
        let picks = HomeFile.shared.picks(for: Self.file.tabs(for: Self.preparing(["swe"])))
        #expect(picks == ["blind-75", "system-design-hld-core", "build-core"])
        func shelf(_ goal: String?, _ pinned: [String], _ mine: [String]) -> [String] {
            HomeFile.shelf(goal: goal, pinned: pinned, mine: mine, picks: picks).map { "\($0.kind.rawValue) \($0.id)" }
        }
        #expect(shelf(nil, [], []) == ["pick blind-75", "pick system-design-hld-core", "pick build-core"])
        #expect(shelf("g", ["blind-75", "g"], ["old", "g", "new"]) == ["goal g", "pinned blind-75", "mine new", "mine old"])
        #expect(shelf(nil, ["blind-75"], []) == ["pinned blind-75", "pick system-design-hld-core", "pick build-core"])
        #expect(shelf(nil, [], ["old"]) == ["mine old", "pick blind-75", "pick system-design-hld-core"])
        #expect(Self.file.picks(for: Self.file.tabs(for: Self.preparing(Self.file.choices.map(\.id)))).count == 6)
    }

    @Test("Your rounds' groups come first, and a list the file doesn't name still has a place")
    func theGroups() {
        let lists: [(id: String, category: String?)] = [
            ("blind-75", "dsa"), ("sql-complete", "sql"), ("system-design-data", "system-design"), ("cs-core", "fundamentals"), ("fundamentals-ml-theory", "fundamentals"),
            ("fundamentals-os", "fundamentals"), ("codebase-core", "debug-review"), ("codebase-complete", "debug-review"), ("dsa-new", "dsa"),
        ]
        let made = Self.file.groups(of: lists, for: Self.file.tabs(for: Self.preparing(["data"]))) { a, b in a == "codebase-complete" && b == "codebase-core" }
        #expect(made.open.map(\.name) == ["Coding", "SQL and data", "ML and GenAI", "AI-assisted"], "groups with no list are left out")
        #expect(made.open[0].lists == ["blind-75", "dsa-new"] && made.open[1].lists == ["sql-complete", "system-design-data"])
        #expect(made.open[3].lists == ["codebase-core"], "a list with the same questions isn't said twice")
        #expect(made.folded.map(\.lists) == [["cs-core", "fundamentals-os"]])
    }

    @Test("A list's questions are counted by round, in the tabs' order")
    func tallies() {
        let rounds = ["a": "coding", "b": "coding", "d": "system-design", "s": "sql"]
        let tallies = RoundTally.of(["s", "a", "d", "a", "b", "gone"], roundOf: { rounds[$0] }, isDone: { $0 == "b" })
        #expect(tallies.map(\.round) == ["coding", "system-design", "sql"])
        #expect(tallies[0].questions == ["a", "b"] && tallies[0].done == 1 && tallies[1].total == 1)
    }

    @Test("A question belongs to its track's round, else to its category's")
    func rounds() {
        #expect(Self.file.round(category: "dsa", track: "arrays")?.id == "coding")
        #expect(Self.file.round(category: "system-design", track: "genai")?.id == "genai-design")
        #expect(Self.file.round(category: "system-design", track: "new")?.id == "system-design")
        #expect(Self.file.round(category: "fundamentals", track: "ml-theory")?.id == "ml-theory")
        #expect(Self.file.round(category: "fundamentals", track: "os")?.id == "cs-basics")
        #expect(Self.file.round(category: "nothing", track: "") == nil)
    }

    @Test("The catalog's rows for a round are the most asked lately, and its categories are named and ordered by the file")
    func reads() throws {
        let (repo, temp) = try CatalogRepositoryTests.repo()
        withExtendedLifetime(temp) {}
        let coding = try #require(Self.file.round("coding")), lld = try #require(Self.file.round("low-level-design"))
        let lead = repo.leadIDs(of: coding)
        #expect(!lead.isEmpty && Set(lead).isSubset(of: Set(repo.allIDs(of: coding))))
        #expect(repo.homeRows(of: coding, done: [:]).map(\.id) == Array(lead.prefix(10)))
        #expect(repo.homeRows(of: coding, done: [lead[0]: .distantPast]).first?.id == lead[1])
        #expect(repo.homeRows(of: lld, done: [:]).map(\.id) == ["design-a-parking-lot"], "with nothing asked lately, the round's own")
        #expect(repo.randomPool(of: lld) == ["design-a-parking-lot"] && repo.questionCount(of: lld) == 1)
        #expect(repo.questionRounds()["design-a-parking-lot"] == "low-level-design" && repo.questionRounds()["q-1"] == "coding")
        #expect(repo.categories().map(\.name) == ["Coding", "Low-level design"])
        #expect(repo.tracks().first { $0.id == "lld" }?.name == "Low-level design")
    }

    @Test("What you prepare for is kept in the settings")
    func kept() throws {
        var settings = OpenGrindSettings()
        #expect(!settings.preparing.isComplete)
        settings.preparing = Self.preparing(["ml", "swe"], "6-9")
        #expect(try JSONDecoder().decode(OpenGrindSettings.self, from: JSONEncoder().encode(settings)).preparing == settings.preparing)
    }
}
