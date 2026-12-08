import Foundation
import Synchronization
import Testing
@testable import OpenGrindCore

/// A board page for the pre-flight: each trial is answered by `judge`, given the tried tag's cues, after `gate`
/// when one is set. Every call is kept as JSON.
final class TrialPage: Sendable {
    private let calls = Mutex<[JSONValue]>([])
    private let gate: Gate?
    private let through: Int
    private let judge: @Sendable ([String]) -> [[String: Any]]?

    init(gate: Gate? = nil, through: Int = 0, judge: @escaping @Sendable ([String]) -> [[String: Any]]?) {
        self.gate = gate; self.through = through; self.judge = judge
    }

    var ops: [JSONValue] { calls.withLock { $0 } }
    var trials: [JSONValue] { ops.filter { $0["op"]?.stringValue == "trial" } }

    static func ok(_ cue: String) -> [String: Any] { ["cue": cue, "ok": true, "did": "shown", "effects": [] as [Any]] }
    static func refused(_ cue: String, _ code: String, _ hint: String, fix: String? = nil, sure: Bool = true) -> [String: Any] {
        var r: [String: Any] = ["cue": cue, "ok": false, "code": code, "hint": hint]
        if let fix { r["fix"] = ["cue": fix, "sure": sure] }
        return r
    }

    var call: BoardPageCall {
        { [self] op in
            let json = try! JSONValue.parse(try! JSONEncoder().encode(BoardRequest(id: "t", op: op)))
            calls.withLock { $0.append(json) }
            guard json["op"]?.stringValue == "trial" else { return nil }
            if let gate { await gate.wait() }
            let tags = (json["tags"]?.arrayValue ?? []).map { tag in (tag["cues"]?.arrayValue ?? []).compactMap { $0["text"]?.stringValue } }
            let last = (json["tag"]?["cues"]?.arrayValue ?? []).compactMap { $0["text"]?.stringValue }
            guard let results = judge(last) else { return nil }
            let tried: [[[String: Any]]] = tags.map { $0.map(TrialPage.ok) } + [results]
            let body: [String: Any] = ["v": 1, "id": "t", "ok": true, "tried": tried, "through": through]
            return try? JSONDecoder().decode(BoardResponse.self, from: JSONSerialization.data(withJSONObject: body))
        }
    }
}

/// The pre-flight, the sure-fix swap, the repair call and the typed effects, with a scripted page and talker.
@Suite(.serialized) struct PreflightTests {
    /// A lesson whose page is `page`, with an empty board reported.
    private func lesson(_ page: TrialPage, mode: IOMode = .text) async throws -> CueHarness {
        let (facts, _) = try workedLines(room: .lesson, count: 1)
        let h = try CueHarness(facts: facts, purpose: .learn, mode: mode)
        await h.engine.setBoardPage(page.call)
        try await h.startThroughIntro()
        await h.engine.boardReport(BoardReport(through: 0, figures: []))
        return h
    }

    private func cues(_ h: CueHarness) async -> [String] {
        await h.drawn().flatMap { drawing -> [String] in
            if case .cues(let tag) = drawing { return tag.cues.map(\.text) }
            return []
        }
    }

    private func events(_ h: CueHarness) -> [SessionEvent.Kind] { h.sink.events.map(\.kind) }

    private func verdicts(_ h: CueHarness) -> [String] {
        events(h).compactMap { if case .boardTrial(_, let verdict, _, _, _) = $0 { verdict } else { nil } }
    }

    private func repairs(_ h: CueHarness) -> [String] {
        events(h).compactMap { if case .boardRepair(_, let result, _, _, _, _, _) = $0 { result } else { nil } }
    }

    /// A reply with one tag, said in text mode, and the talker's next answer queued for a repair.
    private func reply(_ h: CueHarness, _ text: String, repair: ChatModelReplyBox? = nil) async throws {
        h.talker.enqueue(text)
        if let repair { h.talker.enqueue(repair.reply) }
        let before = h.talkerRequests.count
        await h.engine.candidateTyped("Show me.")
        try await eventually("the reply ends") {
            let run = await h.engine.run
            let line = await h.engine.utterance
            return h.talkerRequests.count > before && run == nil && line == nil
        }
    }

    // MARK: - Verdicts

    @Test func aTagThePagePassesDrawsAsRead() async throws {
        let page = TrialPage { cues in cues.map(TrialPage.ok) }
        let h = try await lesson(page)
        try await reply(h, "Here is the idea. [BOARD note \"first try\"] Look.")
        try await eventually { await cues(h) == ["note \"first try\""] }
        #expect(verdicts(h) == ["ok"])
        #expect(page.trials.count == 1)
        #expect(page.trials[0]["tags"] == .array([]), "nothing was waiting")
    }

    @Test func aSureFixIsDrawnInPlaceAndTheTeacherIsToldTheForm() async throws {
        let page = TrialPage { cues in
            cues.map { $0 == "note \"first try\"" ? TrialPage.refused($0, "bad-body", "made up for the test", fix: "note \"kept both\"") : TrialPage.ok($0) }
        }
        let h = try await lesson(page)
        try await reply(h, "Here is the idea. [BOARD note \"first try\"] Look.")
        try await eventually { await cues(h) == ["note \"kept both\""] }
        #expect(verdicts(h) == ["fixed"])
        #expect(events(h).contains { if case .boardSwap(_, "note \"first try\"", "note \"kept both\"", _) = $0 { true } else { false } })
        #expect(repairs(h).isEmpty, "a sure fix costs no call")
        try await h.typed("Okay.", replies: "Go on.")
        let state = h.state(2)
        #expect(state.contains("note \"first try\" was refused (bad-body: made up for the test), so the board drew note \"kept both\" in its place"), "\(state)")
        #expect(!state.contains("did NOT reach"))
    }

    @Test func aRefusedMarkIsDroppedBeforeItsWordAndTold() async throws {
        let page = TrialPage { cues in
            cues.map { $0.hasPrefix("point") ? TrialPage.refused($0, "bad-target", "no part zz", fix: "point a:0", sure: false) : TrialPage.ok($0) }
        }
        let h = try await lesson(page)
        try await reply(h, "Here. [BOARD note \"first try\"; point zz] Look.")
        try await eventually { await cues(h) == ["note \"first try\""] }
        #expect(verdicts(h) == ["dropped"])
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("point zz: bad-target: no part zz (this may draw: point a:0)"), "\(h.state(2))")
        #expect(!events(h).contains { if case .boardRefused = $0 { true } else { false } }, "nothing is refused after its word")
        let entries = CueLog.entries(events: h.sink.events, drawings: await h.engine.currentSnapshot().boardDrawings)
        #expect(entries.contains { $0.cue == "note \"first try\"" && $0.from == "left of [BOARD note \"first try\"; point zz]" && $0.seq != nil })
    }

    @Test func aStaleAnswerIsIgnoredAndTheTagDrawsAsRead() async throws {
        // The page tried it on a board older than the report the session holds.
        let page = TrialPage(through: 0) { cues in cues.map { TrialPage.refused($0, "bad-body", "old board", fix: "note \"other\"") } }
        let h = try await lesson(page)
        await h.engine.boardReport(BoardReport(through: 3, figures: []))
        try await reply(h, "Here is the idea. [BOARD note \"first try\"] Look.")
        try await eventually { await cues(h) == ["note \"first try\""] }
        #expect(verdicts(h) == ["stale"])
    }

    @Test func noAnswerLetsTheTagGoAsRead() async throws {
        let page = TrialPage { _ in nil }
        let h = try await lesson(page)
        try await reply(h, "Here is the idea. [BOARD note \"first try\"] Look.")
        try await eventually { await cues(h) == ["note \"first try\""] }
        #expect(verdicts(h) == ["none"])
    }

    // MARK: - The repair call

    @Test func aFigureRefusedWithNoSureFixIsRepairedByOneShortCall() async throws {
        let page = TrialPage { cues in
            cues.map { $0 == "note \"first try\"" ? TrialPage.refused($0, "bad-body", "made up for the test") : TrialPage.ok($0) }
        }
        let h = try await lesson(page)
        try await reply(h, "Here is the idea. [BOARD note \"first try\"] Look.", repair: .init("[BOARD note \"mended\"]"))
        try await eventually { await cues(h) == ["note \"mended\""] }
        #expect(repairs(h) == ["drawn"])
        let call = try #require(h.talker.requests.first { $0.purpose == .boardRepair })
        #expect(call.system == h.talkerRequests[0].system, "the talker's own frozen system prompt, so the cache holds")
        #expect(call.messages.count == 1 && call.maxTokens == InterviewEngine.repairMaxTokens)
        let asked = call.messages[0].text
        #expect(asked.contains("The tag: [BOARD note \"first try\"]") && asked.contains("note \"first try\": bad-body: made up for the test"), "\(asked)")
        #expect(asked.contains("The sentence: Look."), "the sentence the tag opens: \(asked)")
        #expect(page.trials.count == 2, "the repaired tag is tried too")
        #expect(events(h).contains { if case .modelCall(.boardRepair, _, _, _, _, _) = $0 { true } else { false } }, "its cost is logged")
        let entries = CueLog.entries(events: h.sink.events, drawings: await h.engine.currentSnapshot().boardDrawings)
        #expect(entries.contains { $0.cue == "note \"mended\"" && $0.from == "repair of [BOARD note \"first try\"]" && $0.seq != nil })
        #expect(entries.contains { $0.cue == "note \"first try\"" && $0.preflight == "refused bad-body, repair: drawn" })
    }

    @Test func aRepairIsBoundedToOneTagAndItsStopIsMended() async throws {
        // The provider stops at the tag's closing bracket and leaves it out: the engine puts it back.
        let page = TrialPage { cues in
            cues.map { $0 == "note \"first try\"" ? TrialPage.refused($0, "bad-body", "made up for the test") : TrialPage.ok($0) }
        }
        let h = try await lesson(page)
        try await reply(h, "Here is the idea. [BOARD note \"first try\"] Look.", repair: .init("[BOARD note \"mended\""))
        try await eventually { await cues(h) == ["note \"mended\""] }
        let call = try #require(h.talker.requests.first { $0.purpose == .boardRepair })
        #expect(call.stopSequences == ["]"])
        #expect(call.thinking == .disabled)
        #expect(call.maxTokens <= 200)
        #expect(InterviewEngine.closedTag("[NONE") == "[NONE]")
        #expect(InterviewEngine.closedTag("[BOARD point a:b]") == "[BOARD point a:b]")
    }

    @Test func aRepairThePageRefusesTooDrawsNothingAndIsTold() async throws {
        let page = TrialPage { cues in cues.map { TrialPage.refused($0, "bad-body", "still wrong") } }
        let h = try await lesson(page)
        try await reply(h, "Here is the idea. [BOARD note \"first try\"] Look.", repair: .init("[BOARD note \"mended\"]"))
        try await eventually { repairs(h).count == 1 }
        #expect(repairs(h) == ["refused by the board: bad-body"])
        try await Task.sleep(for: .milliseconds(30))  // quiet: nothing more happens
        #expect(await cues(h).isEmpty)
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("note \"first try\": bad-body: still wrong"), "\(h.state(2))")
    }

    /// The page refuses a note whose numbers it can check (bad-number: a wrong sum, a working that corrects itself, a variable of the
    /// run given another value): the note is a figure, so its refusal is repaired, and the repair is told the page's reason.
    private static let wrongNumber = "the run has best at 3 at step 2 of 4 of the run, and the note says 10: write the value the run line gives"

    @Test func aNoteWithAWrongNumberIsRepairedWithTheBoardsReason() async throws {
        let page = TrialPage { cues in
            cues.map { $0 == "note \"best so far is ten\"" ? TrialPage.refused($0, "bad-number", Self.wrongNumber) : TrialPage.ok($0) }
        }
        let h = try await lesson(page)
        try await reply(h, "Here is the idea. [BOARD note \"best so far is ten\"] Look.", repair: .init("[BOARD note \"best so far is three\"]"))
        try await eventually { await cues(h) == ["note \"best so far is three\""] }
        #expect(repairs(h) == ["drawn"])
        let call = try #require(h.talker.requests.first { $0.purpose == .boardRepair })
        #expect(call.messages[0].text.contains("bad-number: \(Self.wrongNumber)"), "\(call.messages[0].text)")
    }

    @Test func aNoteThatStaysWrongIsToldWithTheBoardsReason() async throws {
        let page = TrialPage { cues in cues.map { TrialPage.refused($0, "bad-number", Self.wrongNumber) } }
        let h = try await lesson(page)
        try await reply(h, "Here is the idea. [BOARD note \"best is ten\"] Look.", repair: .init("[BOARD note \"best is eleven\"]"))
        try await eventually { repairs(h).count == 1 }
        #expect(repairs(h) == ["refused by the board: bad-number"])
        #expect(await cues(h).isEmpty)
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("note \"best is ten\": bad-number: \(Self.wrongNumber)"), "\(h.state(2))")
    }

    @Test func aRepairThatAnswersNoneDrawsNothing() async throws {
        let page = TrialPage { cues in cues.map { TrialPage.refused($0, "bad-body", "no way") } }
        let h = try await lesson(page)
        try await reply(h, "Here is the idea. [BOARD note \"first try\"] Look.", repair: .init("[NONE]"))
        try await eventually { repairs(h) == ["none"] }
        #expect(await cues(h).isEmpty)
    }

    @Test func aRepairTheReaderDropsDrawsNothing() async throws {
        let page = TrialPage { cues in cues.map { TrialPage.refused($0, "bad-body", "no way") } }
        let h = try await lesson(page)
        try await reply(h, "Here is the idea. [BOARD note \"first try\"] Look.", repair: .init("[BOARD frobnicate everything]"))
        try await eventually { repairs(h).count == 1 }
        #expect(repairs(h)[0].hasPrefix("dropped by the reader"), "\(repairs(h))")
        #expect(await cues(h).isEmpty)
    }

    @Test func aRepairThatTimesOutLetsWhatPassedGo() async throws {
        let gate = Gate()
        let page = TrialPage { cues in
            cues.map { $0 == "note \"first try\"" ? TrialPage.refused($0, "bad-body", "slow") : TrialPage.ok($0) }
        }
        let h = try await lesson(page)
        let mark = "note \"other words\""
        try await reply(h, "Here is the idea. [BOARD note \"first try\"; \(mark)] Look.", repair: .init(.text("[BOARD note \"late\"]", gate: gate)))
        try await eventually { h.talker.requests.contains { $0.purpose == .boardRepair } }
        try await Task.sleep(for: .milliseconds(30))  // quiet: it waits for the repair
        #expect(await cues(h).isEmpty, "it waits for the repair")
        try await h.advance(by: InterviewEngine.repairWait + 0.25)
        try await eventually { await cues(h) == [mark] }
        #expect(repairs(h) == ["timeout"])
        gate.open()
        try await eventually { repairs(h) == ["timeout", "late"] }
        #expect(await cues(h) == [mark], "a late repair draws nothing")
    }

    @Test func aHeldClearFallsWithItsRefusedFigure() async throws {
        let page = TrialPage { cues in
            cues.map { $0 == "clear" ? TrialPage.refused($0, "held", "note \"first try\" would be refused") : $0.hasPrefix("note") ? TrialPage.refused($0, "bad-body", "no way") : TrialPage.ok($0) }
        }
        let h = try await lesson(page)
        await h.engine.boardReport(BoardReport(through: 0, figures: [BoardReport.Figure(id: "g", form: "row", title: "g", made: "cue")]))
        try await reply(h, "Start again. [BOARD clear; note \"first try\"] Look.", repair: .init("[NONE]"))
        try await eventually { repairs(h) == ["none"] }
        try await Task.sleep(for: .milliseconds(30))  // quiet: the board keeps what it had
        #expect(await cues(h).isEmpty, "the board keeps what it had")
    }

    @Test func atMostTwoRepairsAReply() async throws {
        let page = TrialPage { cues in cues.map { TrialPage.refused($0, "bad-body", "no way") } }
        let h = try await lesson(page)
        h.talker.enqueue("One. [BOARD note \"aa\"] Two. [BOARD note \"bb\"] Three. [BOARD note \"cc\"] Done.")
        h.talker.enqueue("[NONE]", "[NONE]", "[NONE]")
        await h.engine.candidateTyped("Show me.")
        try await eventually { repairs(h).count == 3 }
        #expect(repairs(h).sorted() == ["none", "none", "skipped"])
        #expect(h.talker.requests.filter { $0.purpose == .boardRepair }.count == 2)
    }

    // MARK: - The reader's drops go to the repair too

    @Test func aFigureTheReaderDropsAloneIsRepairedBeforeItsWord() async throws {
        let page = TrialPage { cues in cues.map(TrialPage.ok) }
        let h = try await lesson(page)
        try await reply(h, "Here is the idea. [BOARD put a 1 2 3] Look.", repair: .init("[BOARD put a = 1 2 3]"))
        try await eventually { await cues(h) == ["put a = 1 2 3"] }
        #expect(repairs(h) == ["drawn"])
        #expect(verdicts(h) == ["repair"])
        let asked = try #require(h.talker.requests.first { $0.purpose == .boardRepair }).messages[0].text
        #expect(asked.contains("The tag: [BOARD put a 1 2 3]") && asked.contains("put a 1 2 3: bad-format: put stops fitting its form"), "the reader's hint: \(asked)")
        #expect(page.trials.count == 1, "only the repaired tag is tried: the page had nothing to try before")
        try await h.typed("Okay.", replies: "Go on.")
        #expect(!h.state(2).contains("put a 1 2 3: bad-format"), "a mended cue is not told as dropped: \(h.state(2))")
    }

    @Test func aTooLongNoteIsRepairedAndWhatPassedWaitsWithIt() async throws {
        let page = TrialPage { cues in cues.map(TrialPage.ok) }
        let h = try await lesson(page)
        let long = "note \"" + String(repeating: "w", count: CueGrammar.shared.wordsMost + 10) + "\""
        try await reply(h, "Here is the idea. [BOARD note \"kept\"; \(long)] Look.", repair: .init("[BOARD note \"kept\"; note \"short\"]"))
        try await eventually { await cues(h) == ["note \"kept\"", "note \"short\""] }
        #expect(repairs(h) == ["drawn"])
        #expect(page.trials.count == 2, "the tag as read is tried, then the repair")
    }

    @Test func aReaderDropTheRepairCantMendIsToldAsBefore() async throws {
        let page = TrialPage { cues in cues.map(TrialPage.ok) }
        let h = try await lesson(page)
        try await reply(h, "Here is the idea. [BOARD note \"kept\"; put a 1 2 3] Look.", repair: .init("[NONE]"))
        try await eventually { repairs(h) == ["none"] }
        try await eventually { await cues(h) == ["note \"kept\""] }
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("put a 1 2 3: bad-format"), "\(h.state(2))")
    }

    @Test func aMarkTheReaderDropsIsToldWithNoRepair() async throws {
        let page = TrialPage { cues in cues.map(TrialPage.ok) }
        let h = try await lesson(page)
        try await reply(h, "Here is the idea. [BOARD note \"kept\"; pointer] Look.")
        try await eventually { await cues(h) == ["note \"kept\""] }
        #expect(repairs(h).isEmpty)
        #expect(!h.talker.requests.contains { $0.purpose == .boardRepair })
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("pointer: bad-format"), "\(h.state(2))")
    }

    @Test func readerDropsShareTheReplysRepairLimit() async throws {
        let page = TrialPage { cues in cues.map(TrialPage.ok) }
        let h = try await lesson(page)
        h.talker.enqueue("One. [BOARD put a 1] Two. [BOARD put b 2] Three. [BOARD put c 3] Done.")
        h.talker.enqueue("[NONE]", "[NONE]", "[NONE]")
        await h.engine.candidateTyped("Show me.")
        try await eventually { repairs(h).count == 3 }
        #expect(repairs(h).sorted() == ["none", "none", "skipped"])
        #expect(h.talker.requests.filter { $0.purpose == .boardRepair }.count == 2)
    }

    // MARK: - Timing

    /// The voice is never held for a trial: the sentence goes to speech while the trial is out; the drawing waits after its word
    /// for the trial, and never past its deadline.
    @Test func theVoiceIsNeverHeldAndADrawingWaitsOnlyUntilItsDeadline() async throws {
        let gate = Gate()
        let page = TrialPage(gate: gate) { cues in cues.map(TrialPage.ok) }
        let h = try await lesson(page, mode: .textInVoiceOut)
        let output = try #require(h.output)
        h.talker.enqueue("Here is the idea. [BOARD note \"first try\"] Look at it.")
        await h.engine.candidateTyped("Show me.")
        try await eventually("the sentence is spoken while the trial is out") { output.lines.count == 2 && output.lines[1].feedFinished }
        // The trial goes to the page from a task of its own, so it can land a moment after the sentence.
        try await eventually("one trial") { page.trials.count == 1 }
        output.progress(output.lines[1].id, heard: "Here is the idea. Look")
        try await eventually { await h.engine.heldDrawings.count == 1 }
        try await Task.sleep(for: .milliseconds(30))  // quiet: its word came; it waits for the trial
        #expect(await cues(h).isEmpty, "its word came; it waits for the trial")
        try await h.advance(by: InterviewEngine.preflightHold + 0.05)
        try await eventually { await cues(h) == ["note \"first try\""] }
        #expect(verdicts(h) == ["late"])
        gate.open()
        output.complete(output.lines[1].id)
    }

    @Test func aDrawingWhoseTrialAnswersInTimeGoesOnItsWord() async throws {
        let gate = Gate()
        let page = TrialPage(gate: gate) { cues in cues.map(TrialPage.ok) }
        let h = try await lesson(page, mode: .textInVoiceOut)
        let output = try #require(h.output)
        h.talker.enqueue("Here is the idea. [BOARD note \"first try\"] Look at it.")
        await h.engine.candidateTyped("Show me.")
        try await eventually { output.lines.count == 2 && output.lines[1].feedFinished }
        output.progress(output.lines[1].id, heard: "Here is the idea. Look")
        try await eventually { await h.engine.heldDrawings.count == 1 }
        gate.open()
        try await eventually { await cues(h) == ["note \"first try\""] }
        #expect(verdicts(h) == ["ok"])
        output.complete(output.lines[1].id)
    }

    /// A repair lands after its word: the word is heard, the repair is still out, and the repaired tag goes when it answers.
    @Test func aRepairedDrawingLandsAfterItsWord() async throws {
        let gate = Gate()
        let page = TrialPage { cues in
            cues.map { $0 == "note \"first try\"" ? TrialPage.refused($0, "bad-body", "made up for the test") : TrialPage.ok($0) }
        }
        let h = try await lesson(page, mode: .textInVoiceOut)
        let output = try #require(h.output)
        h.talker.enqueue("Here is the idea. [BOARD note \"first try\"] Look at it.")
        h.talker.enqueue(.text("[BOARD note \"mended\"]", gate: gate))
        await h.engine.candidateTyped("Show me.")
        try await eventually { output.lines.count == 2 && output.lines[1].feedFinished }
        output.complete(output.lines[1].id)
        try await eventually { await h.engine.utterance == nil }
        try await Task.sleep(for: .milliseconds(30))  // quiet: its word has passed; the repair is out
        #expect(await cues(h).isEmpty, "its word has passed; the repair is out")
        gate.open()
        try await eventually { await cues(h) == ["note \"mended\""] }
        let drew = try #require(await h.engine.currentSnapshot().boardDrawings.last)
        let said = try #require(await h.engine.transcript.last { $0.speaker == .interviewer })
        #expect(drew.at >= said.start, "drawn after the line began")
    }

    // MARK: - The trial request

    @Test func aTrialListsWhatIsNotDrawnYetWithTheSeqsSent() async throws {
        let page = TrialPage { cues in cues.map(TrialPage.ok) }
        let h = try await lesson(page)
        try await reply(h, "First. [BOARD note \"aa\"] Then.")
        try await eventually { await cues(h) == ["note \"aa\""] }
        // Drawn as seq 1 and not yet reported by the page: the next trial lists it with its seq.
        try await reply(h, "Second. [BOARD note \"bb\"] Then.")
        try await eventually { page.trials.count == 2 }
        let second = page.trials[1]
        #expect(second["seqs"] == .array([1]), "\(second)")
        #expect(second["tags"]?.arrayValue?.count == 1)
    }

    // MARK: - Typed effects

    @Test func aReplacedFigureIsToldWithTheCueThatKeepsBoth() async throws {
        let (facts, _) = try workedLines(room: .lesson, count: 1)
        let h = try CueHarness(facts: facts, purpose: .learn, mode: .text)
        try await h.startThroughIntro()
        let replaced = BoardEffect(kind: "replaced", figure: "nums", parts: 4, fix: BoardFix(cue: "put nums = 6 5 named nums-2", sure: false))
        let aged = BoardEffect(kind: "took-off", figure: "nums", id: "p1", reason: "aged")
        let answer = BoardResponse(v: 1, id: "t", ok: true, results: [
            BoardResult(cue: "put nums = 6 5", ok: true, did: "replaced nums", effects: [BoardEffect(kind: "made", figure: "nums"), replaced]),
        ])
        await BoardPageAnswer.applied(answer, seq: 1, tag: CueTag(text: "[BOARD put nums = 6 5]", cues: [Cue(verb: "put", text: "put nums = 6 5")]), feedback: h.engine)
        await BoardPageAnswer.replied(BoardResponse(v: 1, id: "t", ok: true, effects: [aged]), feedback: h.engine)
        try await h.typed("Okay.", replies: "Go on.")
        let state = h.state(1)
        #expect(state.contains("put nums = 6 5: nums was drawn again in place of the figure of that id; the 4 values it held are off the board; to keep both, write put nums = 6 5 named nums-2"), "\(state)")
        #expect(state.contains("p1 on nums went off the board: no cue had touched it for a few replies"), "\(state)")
    }

    @Test func anInterviewIsToldOnlyOfAReplacedInput() {
        let gone = BoardEffect(kind: "took-off", figure: "nums", id: "p1", reason: "most")
        #expect(InterviewEngine.effectLine(cue: "point nums:1", gone, interview: true) == nil)
        #expect(InterviewEngine.effectLine(cue: "point nums:1", gone, interview: false) == "point nums:1: p1 on nums went off the board: a figure holds only so many marks, and a newer one came")
        let replaced = BoardEffect(kind: "replaced", figure: "nums", parts: 1)
        #expect(InterviewEngine.effectLine(cue: "see nums", replaced, interview: true) == "see nums: nums was drawn again in place of the figure of that id; the 1 value it held are off the board")
    }

    @Test func aPageRefusalAfterItsWordIsCountedAndToldWithItsFix() async throws {
        let (facts, _) = try workedLines(room: .lesson, count: 1)
        let h = try CueHarness(facts: facts, purpose: .learn, mode: .text)
        try await h.startThroughIntro()
        let refused = BoardResult(cue: "point zz", ok: false, code: "bad-target", hint: "no zz", fix: BoardFix(cue: "point a", sure: true))
        await BoardPageAnswer.applied(BoardResponse(v: 1, id: "t", ok: true, results: [refused]), seq: 4,
                                      tag: CueTag(text: "[BOARD point zz]", cues: [Cue(verb: "point", text: "point zz")]), feedback: h.engine)
        #expect(await h.engine.drawingTrouble.last == DrawingProblem(cue: "point zz", code: "bad-target", hint: "no zz", fix: BoardFix(cue: "point a", sure: true), seq: 4))
        #expect(await h.engine.drawingProblems.last == "point zz: bad-target: no zz (this draws: point a)")
        #expect(events(h).contains { if case .boardRefused("point zz", "bad-target: no zz") = $0 { true } else { false } })
    }

    @Test func eachModelKeepsEightProblems() async throws {
        let (facts, _) = try workedLines(room: .lesson, count: 1)
        let h = try CueHarness(facts: facts, purpose: .learn, mode: .text)
        try await h.startThroughIntro()
        for i in 0..<10 { await h.engine.drawingFailed(tag: "point x\(i)", reason: "bad-target: no x\(i)") }
        #expect(await h.engine.drawingTrouble.count == 8)
        #expect(await h.engine.thinkerTrouble.count == 8)
        #expect(await h.engine.drawingProblems.first == "point x2: bad-target: no x2")
    }
}

/// A scripted talker answer for a repair: a text, or a reply with a gate.
struct ChatModelReplyBox {
    let reply: ScriptedChatModel.Reply
    init(_ text: String) { reply = .text(text) }
    init(_ reply: ScriptedChatModel.Reply) { self.reply = reply }
}
