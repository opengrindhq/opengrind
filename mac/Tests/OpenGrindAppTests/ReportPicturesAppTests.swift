import Foundation
import OpenGrindCore
@testable import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// A report's pictures, built from sessions saved to disk and read back: the report-look tour's synthetic
/// samples, so nothing here is a real session.
@Suite("Report pictures in the app")
@MainActor
struct ReportPicturesAppTests {
    private func store() -> SessionStore {
        SessionStore(paths: OpenGrindPaths(root: TemporaryDirectory("opengrind-pictures").url))
    }

    @Test func anInterviewsTimelineHasItsPhasesLanesAndMoments() throws {
        let store = store()
        let ids = ReportLookTour.saveSamples(store)
        let timeline = SessionTimeline.interview(ReportDocument(saved: try store.load(id: ids.coding)))
        #expect(timeline.bands.map(\.title) == ["Intro", "Clarify", "Approach", "Coding", "Testing", "Follow-ups", "Wrap-up"])
        #expect(timeline.bands.first { $0.title == "Testing" }?.overFrom != nil, "testing ran past its plan")
        #expect(timeline.lanes.map(\.id) == ["talk", "code", "runs"], "no board was drawn, so no board lane")
        let talk = try #require(timeline.lanes.first)
        #expect(Set(talk.marks.map(\.tone)) == [.you, .other] && talk.marks.last?.tone == .you, "both sides on one strip, you drawn last")
        #expect(timeline.summary.contains(" · you said ") && timeline.summary.hasSuffix("% of the words"))
        #expect(timeline.lanes.first { $0.id == "runs" }?.marks.map(\.passed) == [2, 5, 6, 7])
        #expect(timeline.pins.map(\.number) == [1, 2, 3, 4] && timeline.pins.first?.at == 60)
        #expect(timeline.seconds == 45 * 60 && timeline.used == 2_610)

        let design = SessionTimeline.interview(ReportDocument(saved: try store.load(id: ids.design)))
        #expect(!design.lanes.contains { $0.id == "code" || $0.id == "runs" }, "a design interview has no code or tests")
    }

    @Test func aPracticeTimelineShowsEveryRunAndTheHint() throws {
        let store = store()
        let samples = Dictionary(uniqueKeysWithValues: ReportLookTour.saveAttemptSamples(store).map { ($0.name, $0.id) })
        let saved = try store.load(id: try #require(samples["practice"]))
        let practice = try #require(saved.entry.practice)
        let timeline = SessionTimeline.practice(practice, startedAt: saved.entry.record.startedAt, help: [])
        #expect(timeline.lanes.map(\.id) == ["runs", "hints"])
        #expect(timeline.lanes[0].title == "Runs" && timeline.lanes[0].marks.count == 4)
        #expect(timeline.bands.isEmpty && timeline.pins.isEmpty)

        // An attempt saved before every run was kept shows only its last.
        var old = practice
        old.runLog = nil
        let last = SessionTimeline.practice(old, startedAt: saved.entry.record.startedAt, help: [])
        #expect(last.lanes[0].title == "Last run" && last.lanes[0].marks.count == 1)
    }

    @Test func aCodebaseAttemptsChangesAndTimelineComeFromItsFolder() throws {
        let store = store()
        let samples = Dictionary(uniqueKeysWithValues: ReportLookTour.saveAttemptSamples(store).map { ($0.name, $0.id) })
        let saved = try store.load(id: try #require(samples["codebase"]))
        #expect(saved.entry.kind == .interview, "filed under Interview")
        let attempt = try #require(saved.directory.readCodebase())
        let report = try #require(saved.directory.readCodebaseReport())
        let timeline = SessionTimeline.codebase(log: attempt.log, seconds: attempt.seconds, phases: report.outcome.map { ($0.id, $0.title) },
                                                report: report, withAI: true, interview: true)
        #expect(timeline.bands.count == 3 && timeline.pins.count == 7)
        #expect(CodebaseBugChip.chips(report).map(\.state) == [.withAssistant, .byYou, .byFinish, .notFixed])

        // What the page runs: the attempt's own folder, as it reads it.
        let changes = try #require(ProjectChanges.attempt(
            start: saved.directory.readStartFiles(), project: saved.directory.readProjectFiles(), codebase: attempt, questionStart: nil))
        #expect(changes.files.map(\.path) == ["Box.java", "Registry.java", "Zone.java"] && changes.unchanged == 2)
        #expect(changes.files.first { $0.path == "Zone.java" }!.fromAssistant > 0)
        #expect(changes.files.first { $0.path == "Box.java" }!.fromAssistant == 0, "typed, not pasted")
    }

    @Test func aBuildInterviewComparesItsFilesWithTheEntryFilesStarter() {
        let dossier = ReportLookTour.codingDossier
        let entry = BuildProject.entryFile(for: .python, signature: dossier.signature)
        let starter = ProblemCatalog.starterCode(for: dossier, language: .python)
        let final = starter.trimmingCharacters(in: .whitespacesAndNewlines) + "\n# mine\n=== store.py ===\nclass Store:\n    pass\n"
        let changes = ReportDocument.buildChanges(finalCode: final, dossier: dossier, language: .python)
        #expect(changes.files.map(\.path) == [entry, "store.py"], "the entry file first, then the new file")
        #expect(changes.files[0].status == .changed && changes.files[0].added == 1 && changes.files[0].removed == 0,
                "the entry file is compared with its starter")
        #expect(changes.files[1].status == .added && changes.unchanged == 0)
    }

    @Test func aBuildRoundsStarterIsReadAsProjectTextSoItsHeaderIsNoDeletedLine() {
        var dossier = ReportLookTour.codingDossier
        dossier.buildRound = BuildRoundNotes(format: .implementation)
        let entry = BuildProject.entryFile(for: .python, signature: dossier.signature)
        let starter = ProblemCatalog.starterCode(for: dossier, language: .python)
        #expect(starter.hasPrefix("=== \(entry) ==="), "the starter is project text")
        let changes = ReportDocument.buildChanges(finalCode: starter, dossier: dossier, language: .python)
        #expect(changes.files.isEmpty && changes.unchanged == 1, "the untouched starter is no change, not a deleted header")
    }

    @Test func anAttemptsHeaderSaysOnlyWhatIsTrueOfIt() throws {
        let store = store()
        let samples = Dictionary(uniqueKeysWithValues: (ReportLookTour.saveAttemptSamples(store) + ReportLookTour.saveMoreSamples(store))
            .map { ($0.name, $0.id) })
        func facts(_ name: String, reviewed: Bool = false) throws -> [String] {
            let entry = try store.load(id: try #require(samples[name])).entry
            return PracticeAttemptView.facts(entry.record, practice: try #require(entry.practice), language: entry.languageLabel, reviewed: reviewed)
        }
        #expect(try facts("practice").last == "Python 3", "a plain practice says nothing about what it lacked")
        #expect(try facts("practice-help").last == "with help")
        #expect(try facts("codebase").last == "with an interviewer")
        #expect(try facts("codebase-review").last == "not reviewed yet")
        #expect(try facts("codebase-review", reviewed: true).last == "reviewed")
        #expect(try facts("codebase-own").first == "On your own" && facts("codebase-own").count == 2, "the format already says it")
        for name in ["practice", "build-practice", "practice-help", "codebase", "codebase-review", "codebase-own"] {
            #expect(try !facts(name).joined().contains("no "), "\(name) says what it had, not what it lacked")
        }
    }

    @Test func eachThingIsSaidOnce() {
        let headline = "Fixed both bugs. Ran out of time on the last phase."
        #expect(CodebaseAttemptReview.firstSentence(headline) == "Fixed both bugs.")
        #expect(CodebaseAttemptReview.afterFirstSentence(headline) == "Ran out of time on the last phase.", "the rest, not the whole again")
        #expect(CodebaseAttemptReview.afterFirstSentence("One sentence only.") == nil)
        #expect(CodebaseAttemptReview.firstSentence("Solid on data structures, e.g. hash maps, but weak on testing. Then more.")
                == "Solid on data structures, e.g. hash maps, but weak on testing.", "an abbreviation ends no sentence")
        #expect(CodebaseAttemptReview.firstSentence("Chose a heap vs. a sorted list well. Then more.") == "Chose a heap vs. a sorted list well.")
        #expect(CodebaseAttemptReview.firstSentence("Spent 3.5 minutes on the edge case. Then more.") == "Spent 3.5 minutes on the edge case.")
        #expect(CodebaseAttemptReview.firstSentence("Used approx. ten minutes. Then more.") == "Used approx. ten minutes.")
        #expect(CodebaseAttemptReview.firstSentence("Used a stack. then a queue.") == "Used a stack. then a queue.", "a lowercase word after a stop goes on")
        #expect(CodebaseAttemptReview.firstSentence("No full stop at all") == "No full stop at all")
        #expect(CodebaseAttemptReview.afterFirstSentence("No full stop at all") == nil)
        #expect(CodebaseAttemptReview.firstSentence("Did it pass? Yes.") == "Did it pass?")

        var practice = PracticeOutcome(
            endedAt: Date(), timeTaken: 600, timerUsed: true, targetMinutes: 30, lastRun: nil, lastSubmit: nil, runs: 0, submits: 0,
            finalCode: "", hintsRevealed: [], solutionShown: false, solutionShownAt: nil, continuedFrom: nil)
        #expect(PracticeFacts.testsDetail(practice) == "never run")
        practice.lastSubmit = ReportLookTour.tally(3, 3, at: 300)
        #expect(PracticeFacts.testsDetail(practice) == "examples 3/3", "no \"hidden 0/0\" for a question with no hidden tests")
        practice.lastSubmit = ReportLookTour.tally(22, 22, hidden: 19, at: 300)
        #expect(PracticeFacts.testsDetail(practice) == "examples 3/3 · hidden 19/19")
        practice.lastSubmit = nil
        #expect(SessionTimeline.practice(practice, startedAt: Date(), help: []).summary.hasPrefix("10:00 of 30 min"), "the target is in the line")
        practice.timerUsed = false
        #expect(SessionTimeline.practice(practice, startedAt: Date(), help: []).summary.hasPrefix("10:00 ·"))
    }

    @Test func aScoredTopShowsThreePlacesToFocusAndTheRestGoBelow() {
        var report = ReportLookTour.codingReport(scores: [4, 5, 2, 3, 4], overall: .leanHire)
        let focus = report.focusAreas
        report.focusAreas = focus + focus + focus
        #expect(ScoredTop.shownFocus(report).focus == 3 && !ScoredTop.shownFocus(report).strengths)
        report.focusAreas = []
        #expect(ScoredTop.shownFocus(report) == (0, true), "nothing to focus on: the strengths take its place")
        report.strengths = []
        #expect(ScoredTop.shownFocus(report) == (0, true) && report.strengths.isEmpty, "neither: the top draws no list, only the radar")
    }

    @Test func theRadarsEarlierOutlineNeedsEverySkillAndComesFromTheLastAttemptOfTheSameKind() throws {
        let skills = [SkillScore(id: "a", name: "A", score: 3), SkillScore(id: "b", name: "B", score: 2), SkillScore(id: "c", name: "C", score: 4)]
        #expect(SkillRadar.earlierScores(skills, ["a": 2, "b": 2, "c": 3]) == [2, 2, 3])
        #expect(SkillRadar.earlierScores(skills, ["a": 2, "b": 2]) == nil, "a missing skill would draw a zero that wasn't given")
        #expect(SkillRadar.earlierScores(skills, nil) == nil)

        let store = store()
        let ids = ReportLookTour.saveSamples(store)
        let attempts = Dictionary(uniqueKeysWithValues: ReportLookTour.saveAttemptSamples(store).map { ($0.name, $0.id) })
        let history = store.history()
        let coding = try #require(history.first { $0.id == ids.coding })
        let earlier = try #require(EarlierScores.interview(before: ids.coding, date: coding.date, problemID: coding.problem.id, in: history, store: store))
        #expect(earlier.scores[RubricDimension.problemSolving.rawValue] == 3, "the latest of the three earlier reports")
        #expect(earlier.date < coding.date)
        // As an interview ends its report shows before History lists the session: found by its own date all the same.
        let withoutIt = history.filter { $0.id != ids.coding }
        #expect(EarlierScores.interview(before: ids.coding, date: coding.date, problemID: coding.problem.id, in: withoutIt, store: store) == earlier)

        let reviewID = try #require(attempts["codebase-review"]), interviewID = try #require(attempts["codebase"])
        let review = try #require(EarlierScores.codebase(before: reviewID, interview: false, in: history))
        #expect(review.scores[CodebaseDimension.checkingItsWork.rawValue] == 1)
        #expect(EarlierScores.codebase(before: interviewID, interview: true, in: history) == nil, "no earlier interview")
    }

    @Test func aTestChipsFootIsItsPassShare() {
        #expect(TestLabels.share(SessionLanes.Run(at: 0, passed: 14, total: 22, clean: false, label: nil)) == 14.0 / 22)
        #expect(TestLabels.share(SessionLanes.Run(at: 0, passed: 0, total: 0, clean: false, label: "didn't compile")) == nil)
    }

    @Test func aRunThatNeverReachedItsTestsSaysSoAndMomentsStayInTheSession() throws {
        let compileError = PracticeRunTally(RunResult(status: .compileError, language: .python, cases: [], wallTimeMs: 1), at: 30)
        var practice = PracticeOutcome(
            endedAt: Date(), timeTaken: 600, timerUsed: false, targetMinutes: 30, lastRun: compileError, lastSubmit: nil, runs: 1, submits: 0,
            finalCode: "", hintsRevealed: [], solutionShown: false, solutionShownAt: nil, continuedFrom: nil)
        practice.runLog = [compileError]
        let chip = try #require(SessionTimeline.practice(practice, startedAt: Date(), help: []).lanes.first?.marks.first)
        #expect(chip.label == "didn't compile" && chip.tone == .fail, "not a 0/0")
        #expect(TestLabels.text(SessionLanes.Run(at: 0, passed: 0, total: 0, clean: false, label: chip.label)) == "didn't compile")

        let store = store()
        var document = ReportDocument(saved: try store.load(id: ReportLookTour.saveSamples(store).coding))
        document.report?.timeline.append(.init(minute: 90, phase: .wrapUp, event: "Past the end"))
        let pins = SessionTimeline.interview(document).pins
        #expect(pins.last?.text == "Past the end" && pins.last?.at == 2_610, "a moment placed after the end sits at the end")
    }

    @Test func pinsThatWouldOverlapAreSetApartAndStayInside() {
        let g = TimelineGeometry(width: 600, seconds: 600, hasBands: true, hasPins: true, lanes: [.spans, .chips])
        let pins = [10.0, 12, 14, 598, 599].enumerated().map { SessionTimeline.Pin(id: "\($0.offset)", number: $0.offset + 1, at: $0.element, text: "") }
        let xs = g.pinXs(pins)
        for (a, b) in zip(xs, xs.dropFirst()) { #expect(b - a >= TimelineGeometry.pinSize) }
        #expect(xs.last! <= 600 - TimelineGeometry.pinSize / 2 + 0.001 && xs.first! >= TimelineGeometry.labelWidth)
        #expect(TimelineGeometry.step(minutes: 45) == 10 && TimelineGeometry.step(minutes: 10) == 2 && TimelineGeometry.step(minutes: 60) == 10)
        #expect(g.row(at: 0) == .axis && g.rows.count == 5)
    }

    @Test func aMomentsLabelIsItsFirstClauseAndOnlyWhereThereIsRoom() {
        #expect(TimelineGeometry.momentLabel("Fixed the scale. Then moved on") == "Fixed the scale")
        #expect(TimelineGeometry.momentLabel("Cache miss path left open, never came back to it") == "Cache miss path left open")
        #expect(TimelineGeometry.momentLabel("Walked through every single case one at a time") == "Walked through every single case…")
        #expect(TimelineGeometry.momentLabel("  Solved.  ") == "Solved")
        #expect(TimelineGeometry.momentLabel("Sample: opened the zone code first") == "Sample: opened the zone code…",
                "a colon after one or two words doesn't end the label")
        #expect(TimelineGeometry.momentLabel("Named the three hot paths: reads, writes") == "Named the three hot paths")
        #expect(TimelineGeometry.momentLabel("Asked about duplicates and the empty case") == "Asked about duplicates…", "no dangling 'and the'")

        // Where your talk overlaps theirs, the pointer reads yours: it is drawn on top.
        let lane = SessionTimeline.talk(you: [(100, 200)], them: [(50, 300)], other: "Sam", name: "Sam")
        let strip = TimelineGeometry(width: 600, seconds: 600, hasBands: false, hasPins: false, lanes: [.spans])
        #expect(strip.mark(in: lane.marks, atX: strip.x(150))?.tone == .you)

        let g = TimelineGeometry(width: 600, seconds: 600, hasBands: false, hasPins: true, lanes: [])
        let widths = g.labelWidths([120, 132, 400])
        #expect(widths[0] == 0, "a pin right before the next has no label")
        #expect(widths[1] > 200 && widths[1] < 400 - 132, "up to the next pin")
        #expect(abs(widths[2] - (600 - 400 - TimelineGeometry.pinSize / 2 - TimelineGeometry.labelGap)) < 0.001, "the last runs to the end")
    }

    @Test func aFilesChangeBarIsSplitInProportion() {
        let half = ChangeBar.shares(added: 10, removed: 10, fromAssistant: 5)
        #expect(half.assistant == 0.25 && half.added == 0.25 && half.removed == 0.5)
        let sliver = ChangeBar.shares(added: 1_000, removed: 1, fromAssistant: 0)
        #expect(sliver.removed == 0.06, "one removed line still shows")
        #expect(ChangeBar.shares(added: 4, removed: 0, fromAssistant: 0) == (0, 1, 0))
        let none = ChangeBar.shares(added: 0, removed: 0, fromAssistant: 0)
        #expect(none.assistant + none.added + none.removed == 0)
    }

    @Test func codeIsColouredAsTheEditorColoursIt() {
        let text = CodeColours.attributed("def f(x):\n    return x < 2 and \"a&b\"", language: "python")
        #expect(String(text.characters) == "def f(x):\n    return x < 2 and \"a&b\"", "entities come back as the characters they stand for")
        #expect(text.runs.contains { $0.foregroundColor != nil })
        let lines = CodeColours.lines(["x = 1  \"\"\"a doc", "still the doc", "\"\"\""], language: "python")
        #expect(lines.count == 3 && lines[1].runs.allSatisfy { $0.foregroundColor != nil }, "a docstring's middle line is coloured as one")
        #expect(String(CodeColours.attributed("x <- y", language: "r").characters) == "x <- y", "a language it doesn't know stays plain")
    }
}
