import Foundation
import Testing
@testable import OpenGrindCore

/// Running a solution on the board, the host's part: a scene's members count as on the board, a run's own
/// figures count the moment its cue is read, the run line gives the teacher's words their numbers and rides after the report text,
/// and a reply holds one plain step. The session is given the verbs a later engine adds, which this build's client.json lacks.
/// The engine is the one of CueTimingTests.swift, on a conformance sheet's facts with a run written for the test.
@Suite(.serialized) struct CueRunHostTests {
    static let runs: [JSONValue] = [
        ["solution": "walk", "test": "ex", "steps": 3, "by": "loop", "shows": ["xs", "total"]],
    ]

    static func scene(members: [String]?) -> BoardReport.Figure {
        BoardReport.Figure(id: "walk", form: "scene", title: "walk", made: "code", members: members)
    }

    private func lesson(runs: [JSONValue] = CueRunHostTests.runs) async throws -> CueHarness {
        let (base, _) = try workedLines(room: .lesson, needs: { $0.tests }, count: 1)
        guard case .object(var object) = base else { throw CancellationError() }
        object["figures"] = .array((object["figures"]?.arrayValue ?? []) + [["id": "f", "parts": ["a", "b"], "groups": []]])
        object["runs"] = .array(runs)
        let h = try CueHarness(facts: .object(object), purpose: .learn, mode: .text)
        var client = ClientInfo.current
        client.verbs += ["run", "step"]
        await h.engine.useBoardClient(client)
        try await h.startThroughIntro()
        return h
    }

    private func cues(_ h: CueHarness) async -> [String] {
        await h.drawn().flatMap { drawing -> [String] in
            if case .cues(let tag) = drawing { return tag.cues.map(\.text) }
            return []
        }
    }

    /// Appendix A item 6 of the plan. A scene on the board holds figures an address may name before its colon, and the page
    /// performs such a cue. The host used to count only the report's figure ids, so a cue on a member waited for a figure that
    /// was never to be shown, and was dropped not-shown when the reply ended. With the members in the report it goes.
    @Test func aCueOnASceneMemberGoesWhenTheReportListsIt() async throws {
        let h = try await lesson()
        await h.engine.boardReport(BoardReport(through: 0, figures: [Self.scene(members: ["xs", "total"])]))
        try await h.typed("Where?", replies: "Look at [BOARD point xs:0] the first one, and [BOARD point total:all] the total.")
        #expect(await cues(h) == ["point xs:0", "point total:all"])
        #expect(await h.engine.drawingProblems.isEmpty)
    }

    /// The same cue against a report with no members, which is what the page sent before: dropped, as the fault was.
    @Test func withNoMembersInTheReportAMemberIsNotOnTheBoard() async throws {
        let h = try await lesson()
        await h.engine.boardReport(BoardReport(through: 0, figures: [Self.scene(members: nil)]))
        try await h.typed("Where?", replies: "Look at [BOARD point xs:0] the first one.")
        #expect(await cues(h).isEmpty)
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("not-shown: xs is not on the board"), "\(h.state(2))")
    }

    /// Members leave with their scene: a clear of the scene takes them off the board for the rest of the reply.
    @Test func clearingASceneTakesItsMembersOff() async throws {
        let h = try await lesson()
        await h.engine.boardReport(BoardReport(through: 0, figures: [Self.scene(members: ["xs"])]))
        try await h.typed("Next.", replies: "[BOARD clear walk] Gone. Look at [BOARD point xs:0] it.")
        #expect(await cues(h) == ["clear walk"])
    }

    /// A run cue puts up its scene and the figures facts.runs lists it showing, so a cue of the same reply may address one
    /// before the page has reported; a run the facts do not list puts up nothing the host can name, and the cue on it is told.
    @Test func aRunPutsUpItsFiguresForTheRestOfTheReply() async throws {
        let h = try await lesson()
        await h.engine.boardReport(BoardReport(through: 0, figures: []))
        try await h.typed("Show me.", replies: "[BOARD run walk on ex] Here it runs. Look at [BOARD point xs:0] this list.")
        #expect(await cues(h) == ["run walk on ex", "point xs:0"])
        // The host still holds the first run's figures, so another point at them goes; a run the facts don't list names none.
        try await h.typed("And?", replies: "[BOARD run other on ex] Here it runs. Look at [BOARD point total:all] this one.")
        #expect(await cues(h) == ["run walk on ex", "point xs:0", "run other on ex", "point total:all"])
    }

    @Test func aRunTheFactsDoNotListNamesNoFigure() async throws {
        let h = try await lesson()
        await h.engine.boardReport(BoardReport(through: 0, figures: []))
        try await h.typed("Show me.", replies: "[BOARD run other on ex] Here it runs. Look at [BOARD point xs:0] this list.")
        #expect(await cues(h) == ["run other on ex"], "the page will refuse the run; the point is told")
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("not-shown: xs is not on the board"), "\(h.state(2))")
    }

    /// One plain step a reply: the second, in the same tag or another of the reply, is dropped and told; the next reply may step
    /// again, and a numbered step never counts.
    @Test func aReplyHoldsOnePlainStep() async throws {
        let h = try await lesson()
        try await h.typed("Go.", replies: "[BOARD step] One. [BOARD step] Two. [BOARD step 1] Back to the first.")
        #expect(await cues(h) == ["step", "step 1"])
        try await h.typed("Again.", replies: "[BOARD step] Next one.")
        #expect(await cues(h) == ["step", "step 1", "step"], "the count is a reply's")
        try await h.typed("Okay.", replies: "Go on.")
        let told = h.guardNotes()
        #expect(told.count == 1 && told[0].contains("too-many") && told[0].contains("one step a reply"), "\(told)")
        #expect(h.state(2).contains("too-many: one step a reply"), "told on the turn after the reply: \(h.state(2))")
    }

    /// The run line is given: a number the page's last run line holds, now or next, may stand in a callout's words; one it does
    /// not hold is refused as any other.
    @Test func theRunLineGivesTheTeachersWordsTheirNumbers() async throws {
        let h = try await lesson()
        let run = BoardReport.Run(solution: "walk", test: "ex", step: 1, last: 3,
                                  text: "Run walk on ex: step 1 of 3, a pass of a loop each. Now: i 0. This step: i 0. Next: i 1, total 49.")
        await h.engine.boardReport(BoardReport(through: 1, figures: [BoardReport.Figure(id: "f", form: "row", title: "f", made: "menu")], run: run))
        try await h.typed("What next?", replies: "[BOARD callout f:a \"adds 49 here\"] That adds it. [BOARD callout f:b \"adds 58 here\"] And this.")
        #expect(await cues(h) == ["callout f:a \"adds 49 here\""])
        #expect(h.guardNotes().contains { $0.contains("typed-number") && $0.contains("58") })
    }

    /// The run line goes to the model after the report's text, on a line of its own, whenever it gets the report, and not again
    /// while the report is as it was; a step that changes only the run line is a changed report.
    @Test func theRunLineFollowsTheReportText() async throws {
        let h = try await lesson()
        func run(_ step: Int) -> BoardReport.Run {
            BoardReport.Run(solution: "walk", test: "ex", step: step, last: 3, text: "Run walk on ex: step \(step) of 3.")
        }
        await h.engine.boardReport(BoardReport(through: 1, text: "On the board, oldest first:", run: run(1)))
        try await h.typed("One.", replies: "Okay.")
        #expect(h.state(1).contains("On the board, oldest first:\nRun walk on ex: step 1 of 3."), "\(h.state(1))")
        try await h.typed("Two.", replies: "Okay.")
        #expect(h.state(2).contains(InterviewEngine.reportUnchanged) && !h.state(2).contains("Run walk on ex"), "\(h.state(2))")
        await h.engine.boardReport(BoardReport(through: 1, text: "On the board, oldest first:", run: run(2)))
        try await h.typed("Three.", replies: "Okay.")
        #expect(h.state(3).contains("Run walk on ex: step 2 of 3.") && !h.state(3).contains("step 1 of 3"), "\(h.state(3))")
    }

    /// A run line longer than report.runMost, from a page that did not cut it, is cut to it and ends in an ellipsis.
    @Test func aLongRunLineIsHeldToItsSize() {
        let long = String(repeating: "x", count: 500)
        let cut = InterviewEngine.clamped(long, to: InterviewEngine.runMost)
        #expect(InterviewEngine.runMost == 320 && cut.unicodeScalars.count == 320 && cut.hasSuffix("x…"))
        #expect(InterviewEngine.clamped("short", to: 320) == "short")
    }
}
