import Foundation
import OpenGrindCore
@testable import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// What the Accepted card says: only facts the app keeps, the first solve told from a faster one, and a list's count in its words.
@Suite("Solve moment")
struct SolveMomentTests {
    private static func run(passed: Int, of total: Int, at: TimeInterval) -> PracticeRunTally {
        let cases = (0..<total).map { CaseResult(testID: "t\($0)", passed: $0 < passed, visible: true, args: [], expected: .null, actual: .null) }
        return PracticeRunTally(RunResult(status: passed == total ? .passed : .failed, language: .python, cases: cases, wallTimeMs: 30), at: at)
    }

    private static func practice(minutes: Double, runs: [PracticeRunTally], hints: Int = 0, ended: Date = Date()) -> PracticeOutcome {
        var outcome = PracticeOutcome(
            endedAt: ended, timeTaken: minutes * 60, timerUsed: false, targetMinutes: 30, lastRun: runs.last, lastSubmit: nil, runs: runs.count,
            submits: 0, finalCode: "", hintsRevealed: (0..<hints).map { PracticeHint(level: $0 + 1, text: "hint", at: 30) }, solutionShown: false,
            solutionShownAt: nil, continuedFrom: nil)
        outcome.runLog = runs
        return outcome
    }

    private static func entry(_ id: String, question: String = "two-sum", kind: SessionKind = .practice, practice: PracticeOutcome?) -> SessionHistoryEntry {
        var record = SessionRecord(
            sessionID: UUID(), startedAt: Date(), problem: SessionProblem(id: question, title: question, difficulty: .easy),
            isRandom: false, language: .python, durationMinutes: 30, strictness: .standard, mode: .text, interviewerName: "Sam",
            candidateName: nil, settings: OpenGrindSettings(), voiceUsed: nil)
        record.kind = kind
        return SessionHistoryEntry(id: id, directory: URL(filePath: "/tmp/\(id)"), record: record, outcome: nil, practice: practice)
    }

    @Test func ordinalsReadAsSpoken() {
        #expect([1, 2, 3, 4, 11, 12, 13, 21, 22, 23, 101, 111].map(SolveMoment.ordinal)
            == ["1st", "2nd", "3rd", "4th", "11th", "12th", "13th", "21st", "22nd", "23rd", "101st", "111th"])
    }

    @Test func aFirstSolveSaysSo() {
        let facts = SolveMoment.facts(run: 3, seconds: 14 * 60, hints: 0, solutionShown: false, helped: false, past: [])
        #expect(facts.title == "Solved on your 3rd run · 14 min")
        #expect(facts.facts.map(\.text) == ["No hints", "Without the solution", "First time solving this"])
        #expect(facts.facts.last?.stands == true)
    }

    @Test func aFasterRepeatSaysBothTimes() {
        let past = [PastSolve(date: Date(timeIntervalSince1970: 100), seconds: 20 * 60), PastSolve(date: Date(timeIntervalSince1970: 200), seconds: 14 * 60)]
        let facts = SolveMoment.facts(run: 1, seconds: 6 * 60, hints: 0, solutionShown: false, helped: false, past: past)
        #expect(facts.facts.last == .init(mark: .faster, text: "Faster than your last solve (14 min → 6 min)"), "the newest earlier solve is the one compared")
    }

    @Test func noComparisonWhenItIsntTrueOrIsntKnown() {
        let slower = SolveMoment.facts(run: 1, seconds: 20 * 60, hints: 0, solutionShown: false, helped: false,
                                       past: [PastSolve(date: Date(), seconds: 14 * 60)])
        #expect(slower.facts.map(\.text) == ["No hints", "Without the solution"])
        let same = SolveMoment.comparison(seconds: 14 * 60 + 10, past: [PastSolve(date: Date(), seconds: 14 * 60 + 20)], first: "First")
        #expect(same == nil, "14 min → 14 min says nothing")
        let unknown = SolveMoment.comparison(seconds: 60, past: [PastSolve(date: Date(), seconds: nil)], first: "First")
        #expect(unknown == nil, "a solve whose time isn't kept is not the first, and not compared")
    }

    @Test func theDeltaIsSignedAgainstTheLastSolveOnly() {
        let day = Date(timeIntervalSince1970: 1_000_000)
        let past = [PastSolve(date: day, seconds: 10 * 60), PastSolve(date: day.addingTimeInterval(86_400), seconds: 20 * 60)]
        #expect(SolveMoment.delta(seconds: 13 * 60, past: past) == -420.0, "quicker than the last solve, not the first")
        #expect(SolveMoment.delta(seconds: 23 * 60, past: past) == 180.0)
        #expect(SolveMoment.delta(seconds: 60, past: []) == nil, "no earlier solve")
        #expect(SolveMoment.delta(seconds: 60, past: past + [PastSolve(date: day.addingTimeInterval(2 * 86_400), seconds: nil)]) == nil,
                "the last solve's time isn't known")
    }

    @Test func theHelpUsedIsSaid() {
        let facts = SolveMoment.facts(run: 2, seconds: 9 * 60, hints: 1, solutionShown: true, helped: true, past: [PastSolve(date: Date(), seconds: nil)])
        #expect(facts.facts.map(\.text) == ["1 hint", "Solution opened", "With Sam's help"])
        #expect(facts.facts.allSatisfy { $0.mark == .helped })
        #expect(SolveMoment.facts(run: 1, seconds: 60, hints: 2, solutionShown: false, helped: false, past: []).facts.first?.text == "2 hints")
    }

    @Test func pastSolvesAreThisQuestionsEarlierSolvesOnly() {
        let solved = Self.practice(minutes: 30, runs: [Self.run(passed: 1, of: 3, at: 300), Self.run(passed: 3, of: 3, at: 840)])
        let history = [
            Self.entry("now", practice: solved),
            Self.entry("old", practice: solved),
            Self.entry("tried", practice: Self.practice(minutes: 10, runs: [Self.run(passed: 1, of: 3, at: 300)])),
            Self.entry("help", kind: .help, practice: nil),
            Self.entry("other", question: "lru-cache", practice: solved),
        ]
        let past = SolveMoment.pastSolves(history, question: "two-sum", excluding: "now", mark: nil)
        #expect(past.map(\.seconds) == [840], "the first passing run's time, not the attempt's")
        let marked = SolveMoment.pastSolves([], question: "two-sum", excluding: nil, mark: .init(status: .solved, at: Date()))
        #expect(marked.count == 1 && marked[0].seconds == nil, "a hand mark is a solve with no time")
        #expect(SolveMoment.pastSolves([], question: "two-sum", excluding: nil, mark: .init(status: .attempted)).isEmpty)
    }

    @Test func anAttemptWithoutItsRunsUsesItsTime() {
        var outcome = Self.practice(minutes: 12, runs: [Self.run(passed: 3, of: 3, at: 400)])
        outcome.runLog = nil
        #expect(SolveMoment.solveSeconds(outcome) == 720)
    }

    @Test func aBuildAttemptsTimeIsntCompared() {
        // A stage run passes only its stage's tests, so the log can't say when the last stage passed.
        var outcome = Self.practice(minutes: 52, runs: [Self.run(passed: 16, of: 16, at: 300), Self.run(passed: 40, of: 40, at: 3000)])
        outcome.buildFormat = .implementation
        #expect(SolveMoment.solveSeconds(outcome) == nil)
        #expect(SolveMoment.comparison(seconds: 60, past: [PastSolve(date: Date(), seconds: SolveMoment.solveSeconds(outcome))], first: "First") == nil)
    }

    @Test func helpCountsOnlyWhenItCameBeforeTheSolve() {
        #expect(SolveMoment.helpedBefore(solveAt: 600, firstHelpAt: 120))
        #expect(SolveMoment.helpedBefore(solveAt: 600, firstHelpAt: 0), "help kept from before a resume")
        #expect(!SolveMoment.helpedBefore(solveAt: 600, firstHelpAt: 700), "help joined after the solve")
        #expect(!SolveMoment.helpedBefore(solveAt: 600, firstHelpAt: nil))
    }

    @Test func theCardPlaysOnceAndAStageLinePlaysPerStage() {
        #expect(SolveMoment.animates(card: true, solveCelebrated: false, celebratedRun: 0, runs: 1))
        // Solved on run 1, failed on run 2, passed on run 3: the card shows again, still.
        #expect(!SolveMoment.animates(card: true, solveCelebrated: true, celebratedRun: 1, runs: 3))
        #expect(SolveMoment.animates(card: false, solveCelebrated: false, celebratedRun: 1, runs: 2))
        #expect(!SolveMoment.animates(card: false, solveCelebrated: false, celebratedRun: 2, runs: 2))
        // The last Build stage's card plays after the stage lines did.
        #expect(SolveMoment.animates(card: true, solveCelebrated: false, celebratedRun: 2, runs: 3))
    }

    @Test func aListsCountIsInItsOwnWords() {
        var coding = WorkTally()
        coding.kinds = [KindTally(kind: .coding, done: 12, total: 75)]
        #expect(SolveMoment.listProgress(name: "Blind 75", tally: coding) == SolveListProgress(name: "Blind 75", done: 12, total: 75, word: "solved"))
        #expect(SolveMoment.listProgress(name: "Blind 75", tally: coding)?.line == "12 of 75 solved")
        var mixed = coding
        mixed.kinds.append(KindTally(kind: .behavioural, done: 1, total: 5))
        #expect(SolveMoment.listProgress(name: "Loop", tally: mixed)?.line == "13 of 80 done", "a story or a card is done, never solved")
        #expect(SolveMoment.listProgress(name: "Empty", tally: WorkTally()) == nil)
    }

    @Test func aProjectSaysItsTasksAndLeavesOutWhatItDoesntKeep() {
        let own = SolveMoment.projectFacts(tasks: 3, seconds: 72 * 60, runs: 9, helped: false, past: [])
        #expect(own.title == "All 3 tasks done in 1 h 12 min · 9 runs")
        #expect(own.facts.map(\.text) == ["No help asked", "First time through this project"])
        let withAI = SolveMoment.projectFacts(tasks: 1, seconds: 600, runs: 0, helped: nil, past: [PastSolve(date: Date(), seconds: nil)])
        #expect(withAI.title == "Task done in 10 min")
        #expect(withAI.facts.isEmpty, "With AI has its assistant by design, and the earlier time isn't known")
    }

    @Test func theTopicLineShowsAtMostTwo() {
        #expect(SolveMoment.topicLine(["Hashing", "Arrays", "Sorting"]) == "Hashing · Arrays")
        #expect(SolveMoment.topicLine([]) == nil)
    }

    // MARK: Rooms without Run

    @Test func aSetCountsEachCardOnceByItsLatestMark() {
        let count = CardSetCount(ids: ["a", "b", "b", "c"], marks: ["a": .knew, "b": .partly, "z": .knew])
        #expect(count == CardSetCount(known: 1, total: 3))
        #expect(count.line == "1 of 3 known in this set" && !count.isComplete)
        #expect(CardSetCount(ids: [], marks: [:]).isComplete == false)
    }

    @Test func aPassTellsASecondLookFromKnowingItFirstTime() {
        var pass = CardPass()
        pass.note(.not, card: "a")
        pass.note(.knew, card: "a")
        pass.note(.knew, card: "b")
        pass.note(.partly, card: "c")
        let marks: [String: CardMark] = ["a": .knew, "b": .knew, "c": .partly, "d": .knew]
        #expect(pass.secondLooks(among: ["a", "b", "c", "d"], marks: marks) == 1, "c isn't known yet; d wasn't marked in this pass")
        #expect(pass.firstTime(among: ["a", "b", "c", "d"]) == 1)
    }

    @Test func aSetEndsOnItsCardOnlyWhenEveryCardIsKnown() {
        var pass = CardPass()
        pass.note(.knew, card: "a")
        let partly = SolveMoment.cardSetEnd(ids: ["a", "b"], marks: ["a": .knew, "b": .not], pass: pass, name: "Networks", next: nil)
        #expect(partly == .partly(CardSetCount(known: 1, total: 2)))
        let done = SolveMoment.cardSetEnd(ids: ["a", "b"], marks: ["a": .knew, "b": .knew], pass: pass, name: "Networks", next: "Databases")
        #expect(done == .done(SetDone(name: "Networks", count: CardSetCount(known: 2, total: 2), secondLooks: 0, firstTime: 1, next: "Databases")))
        if case .done(let card) = done { #expect(card.facts == ["1 knew it first time"], "a count of 0 isn't said") }
    }

    @Test func aStorysPartsAreCountedInWordsAndNamedAsOnTheForm() {
        #expect(SolveMoment.words("  One two\nthree\tfour  ") == 4)
        #expect(SolveMoment.words(" \n ") == 0)
        let written = SolveMoment.storyWritten(question: "q", title: "", situation: "a b", action: "", result: "c", stories: 4, uses: 2)
        #expect(written.parts.map(\.name) == ["What was happening", "What came of it"])
        #expect(written.saved == "Your story is saved for this question.")
        #expect(written.storiesLine == "4 stories written" && written.usesLine == "Used on 2 questions")
    }

    @Test func aStorysPlaceIsInTheListItCameFrom() {
        let deck = QuestionDeck(["a", "b", "c"], current: "b", title: "Behavioural core")
        #expect(SolveMoment.storyPlace(deck, id: "b") == StoryPlace(place: 2, count: 3, list: "Behavioural core", next: "c"))
        #expect(SolveMoment.storyPlace(deck, id: "c")?.next == nil, "the list's last question has no Next prompt")
        #expect(SolveMoment.storyPlace(deck, id: "b")?.line == "Question 2 of 3 in Behavioural core")
        #expect(SolveMoment.storyPlace(QuestionDeck([], current: "a"), id: "a") == nil, "opened on its own, there is no list")
    }

    @Test func aFinishedDesignPracticeSaysItsTimeAndTheSolution() {
        let clean = SolveMoment.designFacts(DesignFinish(seconds: 24 * 60 + 10, solutionOpened: false))
        #expect(clean.title == "24 min on the board" && clean.facts == [.init(mark: .clean, text: "Without the solution")])
        #expect(SolveMoment.designFacts(DesignFinish(seconds: 40, solutionOpened: true)).facts == [.init(mark: .helped, text: "Solution opened")])
    }
}
