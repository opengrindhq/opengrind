import Foundation
import Synchronization
import Testing
@testable import OpenGrindCore

/// A board page for the drawer: a figure call is answered by `judge`, given the drawer's reply; a figure put up
/// is on the board from then on. A trial refuses a cue on a figure neither up nor among the trial's figures, as the page does.
final class DrawerPage: Sendable {
    private let calls = Mutex<[JSONValue]>([])
    private let up = Mutex<Set<String>>([])
    private let judge: @Sendable (JSONValue) -> [String: Any]
    private let effect: String

    /// `effect` is the kind a figure put up answers: made, or replaced as over a placeholder card.
    init(effect: String = "made", judge: @escaping @Sendable (JSONValue) -> [String: Any] = { _ in ["ok": true] }) {
        self.judge = judge; self.effect = effect
    }

    var ops: [JSONValue] { calls.withLock { $0 } }
    var figures: [JSONValue] { ops.filter { $0["op"]?.stringValue == "figure" } }
    var trials: [JSONValue] { ops.filter { $0["op"]?.stringValue == "trial" } }

    /// A drawer's reply the fake page puts up, or refuses with `code`.
    static func reply(_ what: String) -> String { #"Here it is: {"id": "x", "form": "network", "says": "\#(what)"}"# }

    var call: BoardPageCall {
        { [self] op in
            let json = try! JSONValue.parse(try! JSONEncoder().encode(BoardRequest(id: "t", op: op)))
            calls.withLock { $0.append(json) }
            switch json["op"]?.stringValue {
            case "figure":
                let cue = json["cue"]?.stringValue ?? ""
                var result = judge(json["figure"] ?? .null)
                result["cue"] = cue
                let named = json["named"]?.stringValue ?? "x"
                if result["ok"] as? Bool == true {
                    result["did"] = "drew \(named)"
                    result["effects"] = [["kind": effect, "figure": named, "parts": 1]]
                    if json["trial"]?.boolValue != true { up.withLock { _ = $0.insert(named) } }
                }
                var body: [String: Any] = ["v": 1, "id": "t", "ok": true, "drawn": result]
                if json["trial"]?.boolValue != true {
                    let figures = up.withLock { Array($0) }.sorted().map { ["id": $0, "form": "network", "title": $0, "made": "drawer", "marks": [] as [Any], "groups": [] as [Any]] as [String: Any] }
                    body["report"] = ["through": 0, "figures": figures, "text": "up: \(figures.count)"]
                }
                return try? JSONDecoder().decode(BoardResponse.self, from: JSONSerialization.data(withJSONObject: body))
            case "trial":
                let known = up.withLock { $0 }.union((json["figures"]?.arrayValue ?? []).compactMap { $0["named"]?.stringValue })
                func judged(_ tag: JSONValue) -> [[String: Any]] {
                    (tag["cues"]?.arrayValue ?? []).map { cue in
                        let text = cue["text"]?.stringValue ?? ""
                        let verb = String(text.prefix { $0 != " " })
                        let c = Cue(verb: verb, text: text, args: CueReader.args(verb: verb, cue: text))
                        if verb != "draw", let missing = CueFigures.addressed(c).first(where: { !known.contains($0) && $0 == "flow" }) {
                            return ["cue": text, "ok": false, "code": "bad-target", "hint": "no figure \(missing)"]
                        }
                        return ["cue": text, "ok": true, "did": "done", "effects": [] as [Any]]
                    }
                }
                let tried = (json["tags"]?.arrayValue ?? []).map(judged) + [judged(json["tag"] ?? .null)]
                let body: [String: Any] = ["v": 1, "id": "t", "ok": true, "tried": tried, "through": 0]
                return try? JSONDecoder().decode(BoardResponse.self, from: JSONSerialization.data(withJSONObject: body))
            default:
                return nil
            }
        }
    }
}

/// The drawer wired into the app: a draw cue's call, its retry, needs-run, the deadline, the budget, the
/// interview's guard, cues on the drawn figure, and the voice that never waits for it. A scripted drawer, no paid call.
@Suite(.serialized) struct DrawerTests {
    static let draw = #"draw "the parts of the service and how they link" named flow"#

    private func lesson(_ page: DrawerPage, drawer: ScriptedChatModel, purpose: SessionPurpose = .learn, mode: IOMode = .text,
                        dossier: ProblemDossier = Fixtures.dossier,
                        configure: (inout EngineSettings) -> Void = { _ in }) async throws -> CueHarness {
        let (facts, _) = try workedLines(room: purpose == .interview ? .interview : .lesson, count: 1)
        let h = try CueHarness(facts: facts, purpose: purpose, mode: mode, dossier: dossier, drawer: drawer, configure: configure)
        await h.engine.setBoardPage(page.call)
        try await h.startThroughIntro()
        await h.engine.boardReport(BoardReport(through: 0, figures: []))
        return h
    }

    private func reply(_ h: CueHarness, _ text: String) async throws {
        h.talker.enqueue(text)
        let before = h.talkerRequests.count
        await h.engine.candidateTyped("Can I see how it fits together?")
        try await eventually("the reply ends") {
            let run = await h.engine.run
            let line = await h.engine.utterance
            return h.talkerRequests.count > before && run == nil && line == nil
        }
    }

    private func draws(_ h: CueHarness) -> [(result: String, retried: Bool, figure: String?)] {
        h.sink.events.compactMap {
            if case .boardDraw(_, let result, _, _, _, _, let retried, let figure) = $0.kind { (result, retried, figure) } else { nil }
        }
    }

    private func cues(_ h: CueHarness) async -> [String] {
        await h.drawn().flatMap { drawing -> [String] in
            if case .cues(let tag) = drawing { return tag.cues.map(\.text) }
            return []
        }
    }

    @Test func aValidFigureGoesUpAndTheTeacherIsTold() async throws {
        let drawer = ScriptedChatModel()
        drawer.enqueue(DrawerPage.reply("fine"))
        let page = DrawerPage()
        let h = try await lesson(page, drawer: drawer)
        try await reply(h, "I'm sketching it. [BOARD \(Self.draw)] Here it comes.")
        try await eventually { draws(h).count == 1 }
        #expect(draws(h).first?.result == "drawn")
        #expect(draws(h).first?.figure == "flow")
        #expect(draws(h).first?.retried == false)
        let request = try #require(drawer.requests.first)
        #expect(request.purpose == .drawer)
        #expect(request.maxTokens == EngineSettings().drawer.maxTokens)
        #expect(request.system.first?.text.contains("REQUEST: the parts of the service and how they link") == true)
        #expect(request.messages.map(\.text) == ["Draw: the parts of the service and how they link"])
        let up = try #require(page.figures.last)
        #expect(up["trial"] == nil, "the last figure call puts it up")
        #expect(up["named"]?.stringValue == "flow")
        #expect(up["figure"]?["says"]?.stringValue == "fine", "the first JSON object of the reply, as it came")
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("is up now, as flow"), "\(h.state(2))")
        #expect(h.sink.events.contains { if case .modelCall(.drawer, _, _, _, _, _) = $0.kind { true } else { false } })
    }

    @Test func aRefusedFigureIsAskedAgainOnceWithTheHint() async throws {
        let drawer = ScriptedChatModel()
        drawer.enqueue(DrawerPage.reply("bad"), DrawerPage.reply("fine"))
        let page = DrawerPage { figure in
            figure["says"]?.stringValue == "bad" ? ["ok": false, "code": "bad-id", "at": "network.edges[0].to", "hint": "no part is named db"] : ["ok": true]
        }
        let h = try await lesson(page, drawer: drawer)
        try await reply(h, "I'm sketching it. [BOARD \(Self.draw)] Here it comes.")
        try await eventually { draws(h).count == 1 }
        #expect(draws(h).first?.result == "drawn")
        #expect(draws(h).first?.retried == true)
        #expect(drawer.requestCount == 2)
        let retry = drawer.requests[1].messages
        #expect(retry.count == 3)
        #expect(retry[1].role == .assistant && retry[1].text.contains("\"bad\""))
        let refusal = try JSONValue.parse(retry[2].text)
        #expect(refusal["code"]?.stringValue == "bad-id" && refusal["hint"]?.stringValue == "no part is named db")
    }

    @Test func aFigureRefusedTwiceIsTold() async throws {
        let drawer = ScriptedChatModel()
        drawer.enqueue(DrawerPage.reply("bad"), DrawerPage.reply("bad"))
        let page = DrawerPage { _ in ["ok": false, "code": "bad-body", "at": "form", "hint": "a network holds nodes"] }
        let h = try await lesson(page, drawer: drawer)
        try await reply(h, "I'm sketching it. [BOARD \(Self.draw)] Here it comes.")
        try await eventually { draws(h).count == 1 }
        #expect(draws(h).first?.result == "refused")
        #expect(drawer.requestCount == 2, "one retry, no more")
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("did NOT reach") && h.state(2).contains("bad-body"), "\(h.state(2))")
    }

    @Test func needsRunIsToldAndNeverRetried() async throws {
        let drawer = ScriptedChatModel()
        drawer.enqueue(DrawerPage.reply("run"))
        let page = DrawerPage { _ in ["ok": false, "code": "needs-run", "at": "", "hint": "code works it out"] }
        // A lesson with no outline: a stepped one carries on in stretches and repairs quietly (the test below).
        let h = try await lesson(page, drawer: drawer, dossier: Fixtures.socraticDossier)
        try await reply(h, "I'm sketching it. [BOARD \(Self.draw)] Here it comes.")
        try await eventually { draws(h).count == 1 }
        #expect(draws(h).first?.result == "needs-run")
        #expect(drawer.requestCount == 1)
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("needs-run: the drawer says this follows from other parts"), "\(h.state(2))")
        // The teacher had said it was sketching: it is told to say the sketch didn't come, not to move on in silence (20 Nov).
        #expect(h.state(2).contains("first say in a few words that it didn't come"), "\(h.state(2))")
    }

    @Test func aSteppedLessonRedrawsInItsNextStretch() async throws {
        let drawer = ScriptedChatModel()
        drawer.enqueue(DrawerPage.reply("run"))
        let page = DrawerPage { _ in ["ok": false, "code": "needs-run", "at": "", "hint": "code works it out"] }
        let h = try await lesson(page, drawer: drawer)
        try await reply(h, "I'm sketching it. [BOARD \(Self.draw)] Here it comes.")
        try await eventually { draws(h).count == 1 }
        try await h.typed("Okay.", replies: "Go on.")
        // It carries on by itself, so a spoken repair would cost a stretch: it draws again inside the next one, and says
        // the sketch didn't come when they ask.
        #expect(h.state(2).contains("needs-run: the drawer says this follows from other parts"), "\(h.state(2))")
        #expect(h.state(2).contains("inside your next stretch") && h.state(2).contains("unless they ask where it is"), "\(h.state(2))")
    }

    @Test func aReplyWithNoJSONIsAskedAgain() async throws {
        let drawer = ScriptedChatModel()
        drawer.enqueue("I can't draw that.", DrawerPage.reply("fine"))
        let h = try await lesson(DrawerPage(), drawer: drawer)
        try await reply(h, "I'm sketching it. [BOARD \(Self.draw)] Here it comes.")
        try await eventually { draws(h).count == 1 }
        #expect(draws(h).first?.result == "drawn")
        #expect(draws(h).first?.retried == true)
    }

    @Test func aDrawerPastItsDeadlineIsGivenUpAndItsWaitingCuesWithIt() async throws {
        let gate = Gate()
        let drawer = ScriptedChatModel()
        drawer.enqueue(.text(DrawerPage.reply("fine"), gate: gate))
        let page = DrawerPage()
        let h = try await lesson(page, drawer: drawer)
        try await reply(h, "I'm sketching it. [BOARD \(Self.draw)] Then look here. [BOARD point flow:db] This part.")
        #expect(!(await cues(h)).contains("point flow:db"), "the point waits for the sketch")
        try await h.advance(by: EngineSettings().drawer.deadline + 0.5)
        try await eventually { draws(h).count == 1 }
        #expect(draws(h).first?.result == "timeout")
        gate.open()
        try await Task.sleep(for: .milliseconds(50))  // quiet: a late reply puts nothing up
        #expect(page.figures.isEmpty, "a late reply puts nothing up")
        #expect(!(await cues(h)).contains("point flow:db"))
        #expect(await cues(h).contains("clear flow"), "its placeholder card comes off")
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("did not come in time") && h.state(2).contains("they saw its sketching card, which has come off"), "\(h.state(2))")
        #expect(h.state(2).contains("point flow:db: not-shown"), "\(h.state(2))")
    }

    @Test func aPlaceholderStandsUnderTheSketchsIdUntilItsFigureTakesItsPlace() async throws {
        let gate = Gate()
        let drawer = ScriptedChatModel()
        drawer.enqueue(.text(DrawerPage.reply("fine"), gate: gate))
        let page = DrawerPage(effect: "replaced")
        let h = try await lesson(page, drawer: drawer)
        try await reply(h, "I'm sketching it. [BOARD \(Self.draw)] Here it comes.")
        let card = DrawPlaceholder.note(request: "the parts of the service and how they link", named: "flow")
        #expect(card.args["named"]?.stringValue == "flow")
        #expect(card.args["words"]?.stringValue?.hasPrefix("the parts of the service and how they link\n") == true, "\(card.text)")
        try await eventually { await cues(h).contains(card.text) }
        let order = await cues(h)
        #expect(order.firstIndex(of: card.text)! < order.firstIndex(of: Self.draw)!, "the card goes up at the draw's word, before it")
        gate.open()
        try await eventually { draws(h).first?.result == "drawn" }
        #expect(page.figures.last?["named"]?.stringValue == "flow", "the figure goes up under the card's id")
        #expect(!(await cues(h)).contains("clear flow"))
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("is up now, as flow"), "\(h.state(2))")
        #expect(!h.state(2).contains("was drawn again"), "taking the card's place is not told as a replacement: \(h.state(2))")
    }

    @Test func aDrawWithNoNameTakesASketchIDForItsCardAndItsFigure() async throws {
        let gate = Gate()
        let drawer = ScriptedChatModel()
        drawer.enqueue(.text(DrawerPage.reply("fine"), gate: gate))
        let page = DrawerPage()
        let h = try await lesson(page, drawer: drawer)
        try await reply(h, #"I'm sketching it. [BOARD draw "the parts and their links"] Here it comes."#)
        try await eventually { await cues(h).contains(#"draw "the parts and their links" named sketch"#) }
        #expect(await cues(h).contains(DrawPlaceholder.note(request: "the parts and their links", named: "sketch").text))
        gate.open()
        try await eventually { draws(h).first?.result == "drawn" }
        #expect(page.figures.last?["named"]?.stringValue == "sketch")
    }

    @Test func thePlaceholderShowsTheRequestWithoutDigitsCutAtASpace() {
        #expect(DrawPlaceholder.shown("a box of 3 parts at level 0") == "", "a number left out beside words leaves no request words")
        #expect(DrawPlaceholder.shown("a 4 by 4 grid, row 2 with a mark") == "")
        #expect(DrawPlaceholder.shown("a grid with a mark in each row") == "a grid with a mark in each row")
        let bare = DrawPlaceholder.note(request: "a grid of 3 rows", named: "sketch")
        #expect(bare.text == "note \"\u{270E} \u{2026}\" named sketch", "only the sketching line: \(bare.text)")
        #expect(DrawPlaceholder.shown(#"the "front" door"#) == #"the \x22front\x22 door"#)
        let shown = DrawPlaceholder.shown(String(repeating: "word ", count: 40))
        #expect(shown.hasSuffix(" \u{2026}") && shown.count < 90, "\(shown)")
        #expect(DrawPlaceholder.freeID(taken: ["sketch"]) == "sketch-a")
        let card = DrawPlaceholder.note(request: "boxes", named: "sketch")
        #expect((card.args["words"]?.stringValue ?? "").split(separator: "\n").count == 2, "the request, then the mark: \(card.text)")
    }

    @Test func theBudgetHoldsOneAtATimeAndAFewASession() async throws {
        let gate = Gate()
        let drawer = ScriptedChatModel()
        drawer.enqueue(.text(DrawerPage.reply("fine"), gate: gate))
        let h = try await lesson(DrawerPage(), drawer: drawer) { $0.drawer.perSession = 1 }
        let second = #"draw "the states and the moves between them" named states"#
        try await reply(h, "I'm sketching two. [BOARD \(Self.draw)] And [BOARD \(second)] that one.")
        // The drawer is asked from a task of its own, so its request can land a moment after the reply.
        try await eventually("one in flight") { drawer.requestCount == 1 }
        await settle()  // quiet: no second drawing is asked for
        #expect(drawer.requestCount == 1, "only one")
        gate.open()
        try await eventually { draws(h).contains { $0.result == "drawn" } }
        try await reply(h, "One more sketch. [BOARD \(second)] Here.")
        #expect(drawer.requestCount == 1, "the session's one is used")
        #expect(draws(h).map(\.result) == ["over", "drawn", "over"])
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(3).contains("too-many: this session has had its 1 sketches"), "\(h.state(3))")
    }

    @Test func anInterviewNeverCallsTheDrawer() async throws {
        let drawer = ScriptedChatModel()
        drawer.enqueue(DrawerPage.reply("fine"))
        let page = DrawerPage()
        let h = try await lesson(page, drawer: drawer, purpose: .interview)
        try await reply(h, "Let me sketch it. [BOARD \(Self.draw)] There.")
        try await Task.sleep(for: .milliseconds(50))  // quiet: nothing more happens
        #expect(drawer.requestCount == 0)
        #expect(page.figures.isEmpty)
        #expect(draws(h).isEmpty)
    }

    @Test func cuesOnTheSketchWaitForItAndOthersGoAtOnce() async throws {
        let gate = Gate()
        let drawer = ScriptedChatModel()
        drawer.enqueue(.text(DrawerPage.reply("fine"), gate: gate))
        let page = DrawerPage()
        let h = try await lesson(page, drawer: drawer)
        try await reply(h, "I'm sketching it. [BOARD \(Self.draw)] Meanwhile [BOARD note \"the requests come in here\"] see this, and [BOARD point flow:db] this part.")
        // Before it lands: the draw and the note are drawn, the point waits, untried.
        try await eventually { await cues(h).contains("note \"the requests come in here\"") }
        #expect(await cues(h).contains(Self.draw))
        #expect(!(await cues(h)).contains("point flow:db"))
        #expect(!page.trials.contains { $0["tag"]?["text"]?.stringValue?.contains("point flow:db") == true }, "not tried before its figure is known")
        let held = await h.engine.heldDrawings.count
        #expect(held == 0, "nothing else waits behind it")
        gate.open()
        try await eventually { await cues(h).contains("point flow:db") }
        #expect(draws(h).first?.result == "drawn")
        let order = await cues(h)
        #expect(order.firstIndex(of: "note \"the requests come in here\"")! < order.firstIndex(of: "point flow:db")!)
        // After it lands, a cue on it is tried and drawn like any other.
        try await reply(h, "Now [BOARD highlight flow:db] this part.")
        try await eventually { await cues(h).contains("highlight flow:db") }
        let last = try #require(page.trials.last)
        #expect(last["tag"]?["text"]?.stringValue == "[BOARD highlight flow:db]")
        #expect(h.sink.events.contains { if case .boardTrial("[BOARD highlight flow:db]", "ok", _, _, _) = $0.kind { true } else { false } })
    }

    @Test func aFigureThatCameBeforeItsWordIsTriedFirst() async throws {
        // The reply is spoken: the drawer answers before the voice reaches the draw cue, so its figure is tried first and put up
        // once the cue is drawn.
        let drawer = ScriptedChatModel()
        drawer.enqueue(DrawerPage.reply("fine"))
        let page = DrawerPage()
        let h = try await lesson(page, drawer: drawer, mode: .textInVoiceOut)
        let output = try #require(h.output)
        h.talker.enqueue("First a word. Then I'm sketching it. [BOARD \(Self.draw)] Here it is.")
        await h.engine.candidateTyped("Can I see it?")
        try await eventually { page.figures.count >= 1 }
        #expect(page.figures.count == 1, "\(page.ops)")
        #expect(page.figures[0]["trial"]?.boolValue == true, "tried while its word is still to come")
        #expect(!(await cues(h)).contains(Self.draw))
        // A trial meanwhile carries the figure that came, so a cue on it is tried on it.
        try await eventually { await h.engine.drawerFiguresForTrial().count == 1 }
        let point = Cue(verb: "point", text: "point flow:db", args: CueReader.args(verb: "point", cue: "point flow:db"))
        await h.engine.startTrial(CueTag(text: "[BOARD point flow:db]", cues: [point]), sentence: "")
        try await eventually { page.trials.contains { $0["tag"]?["text"]?.stringValue == "[BOARD point flow:db]" } }
        let trial = try #require(page.trials.last { $0["tag"]?["text"]?.stringValue == "[BOARD point flow:db]" })
        #expect(trial["figures"]?.arrayValue?.first?["named"]?.stringValue == "flow")
        #expect(trial["figures"]?.arrayValue?.first?["trial"] == nil)
        try await eventually { h.sink.events.contains { if case .boardTrial("[BOARD point flow:db]", "ok", _, _, _) = $0.kind { true } else { false } } }
        // The voice goes on to the end of the line; the cue is drawn there, and its figure goes up after it.
        try await eventually { output.lines.last?.feedFinished == true }
        output.complete(try #require(output.lines.last).id)
        try await eventually { draws(h).first?.result == "drawn" }
        #expect(page.figures.last?["trial"] == nil, "put up once its cue was drawn")
        #expect(!(await cues(h)).contains { $0.hasPrefix("note ") }, "a figure that came before its word needs no placeholder")
    }

    @Test func theVoiceNeverWaitsForTheDrawer() async throws {
        let gate = Gate()
        let drawer = ScriptedChatModel()
        drawer.enqueue(.text(DrawerPage.reply("fine"), gate: gate))
        let h = try await lesson(DrawerPage(), drawer: drawer, mode: .textInVoiceOut)
        try await h.typed("Show me the design.", replies: "I'm sketching it. [BOARD \(Self.draw)] It shows each part. Then we walk it.")
        // The line was spoken to its end while the drawer has not answered.
        #expect(draws(h).isEmpty)
        #expect(drawer.requestCount == 1)
        try await h.typed("Okay.", replies: "Good.")
        gate.open()
        try await eventually { draws(h).first?.result == "drawn" }
    }

    @Test func theSaidNumbersAreTheLearnersNumbersInTheRequest() async throws {
        let h = try await lesson(DrawerPage(), drawer: ScriptedChatModel())
        try await h.typed("Say we take 40 requests a second and 3 servers.", replies: "Good.")
        let said = await h.engine.drawSaid("forty is 40 a second over 3 servers, and 7 more")
        #expect(said == ["said_1": 40, "said_2": 3])
        #expect(InterviewEngine.saidLine(said) == "said_1 = 40, said_2 = 3")
        #expect(InterviewEngine.saidLine([:]) == "none")
    }

    @Test func theFirstJSONObjectIsRead() {
        #expect(InterviewEngine.firstJSONObject(#"Sure. {"a": "}{", "b": {"c": 1}} and {"d": 2}"#) == .object(["a": .string("}{"), "b": .object(["c": .int(1)])]))
        #expect(InterviewEngine.firstJSONObject("no object here") == nil)
        #expect(InterviewEngine.firstJSONObject(#"{broken {"ok": true}"#) == .object(["ok": .bool(true)]))
    }
}
