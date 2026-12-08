import Foundation

/// A draw cue's call to the drawer, from its reading until its figure is up or given up.
struct PendingDraw: Sendable {
    enum State: Sendable, Equatable {
        /// A call to the drawer is out.
        case asking
        /// Its reply is with the page: tried before the cue's word, put up after.
        case trying
        /// Its reply passed the page's trial and waits for the draw cue to be drawn.
        case ready(JSONValue)
    }

    /// Cues read after the draw that reach its figure, by the tag each was read in: drawn once the figure is up.
    struct Waiting: Sendable {
        var tag: String
        var cues: [Cue]
    }

    var number: Int
    /// The draw cue's text as the reader kept it.
    var cue: String
    var request: String
    var named: String?
    var said: [String: Double]
    var system: String
    var state: State
    var deadline: TimeInterval
    var started: ContinuousClock.Instant
    var retried = false
    /// The drawer's last reply, for the one retry's conversation.
    var reply: String?
    var usage = Usage()
    var cost: Double? = 0
    var waiting: [Waiting] = []
    /// Its placeholder card went up at the cue's word (`formats/sheet.json` session.sketching): the figure takes its place, or
    /// it is taken off when none comes.
    var placeholder = false

    var isReady: Bool { if case .ready = state { true } else { false } }
}

/// The drawer (built as measured on 13 Nov): a draw cue the reader keeps starts one call to the drawer's model at
/// once, while its sentence is still to be spoken. Its reply is tried on the page before the cue's word and put up after it,
/// asked again once with the page's hint when refused. Nothing waits for it: the voice goes on, and so do the drawings on other
/// figures. Cues on its figure wait for it, up to its deadline. The teacher is told on its next turn that the sketch is up, or why
/// not. One draw at a time, a few a session, never in an interview.
extension InterviewEngine {
    // MARK: - Admitting a draw

    /// The draw cues of a tag's kept cues, held to the budget: one at a time, `DrawerSettings.perSession` a session, and only where
    /// the room may ask the drawer. Each admitted draw is asked at once; each over the budget is dropped.
    func admitDraws(_ cues: [Cue]) -> (kept: [Cue], drops: [Drop]) {
        guard cues.contains(where: { $0.verb == "draw" }) else { return (cues, []) }
        var kept: [Cue] = [], drops: [Drop] = []
        for var cue in cues {
            guard cue.verb == "draw" else { kept.append(cue); continue }
            // Rights already refuse a draw in an interview, and in help before the solution; the call is guarded all the same.
            guard boardRoom != .interview, config.drawingPolicy.isTeaching, verbsNow(held: []).contains("draw") else {
                drops.append(Drop(cue: cue.text, code: .noRight, hint: "the drawer is not asked here"))
                continue
            }
            if let busy = draws.first {
                drops.append(Drop(cue: cue.text, code: .tooMany, hint: "one sketch is drawn at a time, and \(busy.named ?? "the last one") is still on its way; ask again once it is up"))
                logDrawOver(cue.text)
                continue
            }
            guard drawsAsked < settings.drawer.perSession else {
                drops.append(Drop(cue: cue.text, code: .tooMany, hint: "this session has had its \(settings.drawer.perSession) sketches; show it with values, a view or a note"))
                logDrawOver(cue.text)
                continue
            }
            // A draw with no named takes a sketch id of the formats', so its placeholder and its figure share one id.
            if CueFigures.drawNamed(cue.text) == nil, let id = DrawPlaceholder.freeID(taken: figuresKnown()) {
                cue.text += " named \(id)"
            }
            guard startDraw(cue) else {
                drops.append(Drop(cue: cue.text, code: .noRight, hint: "the drawer can't be asked in this session"))
                continue
            }
            kept.append(cue)
        }
        return (kept, drops)
    }

    /// The ids on the board by the page's last report, the figures of tags not drawn yet, and the sketches on their way.
    func figuresKnown() -> Set<String> {
        var ids = Set((boardReportLatest?.figures ?? []).flatMap { [$0.id] + ($0.members ?? []) })
        for pending in tagsNotDrawn() { for cue in pending.tag.cues { if let id = CueFigures.made(cue) { ids.insert(id) } } }
        for draw in draws { if let id = draw.named { ids.insert(id) } }
        return ids
    }

    private func logDrawOver(_ cue: String) {
        log(.boardDraw(asked: cue, result: "over", ms: 0, inputTokens: 0, outputTokens: 0, costUSD: 0, retried: false, figure: nil))
    }

    /// The learner's numbers in a draw's request (`formats/figure.json` numbers.said): each number written in the request that the
    /// learner said, by a name of its own, which the drawer binds as a given value.
    func drawSaid(_ request: String) -> [String: Double] {
        let given = CueReader.givenValues(learnerTexts())
        var out: [String: Double] = [:]
        var values: [Double] = []
        for number in CueReader.numberValues(request) {
            let said = number.values.first { v in given.values.contains { CueReader.same(v, $0) } }
                ?? (given.literals.contains(number.literal.replacingOccurrences(of: ",", with: "")) ? number.base : nil)
            guard let said, !values.contains(where: { CueReader.same($0, said) }) else { continue }
            values.append(said)
            out["said_\(values.count)"] = said
        }
        return out
    }

    /// The SAID line of the drawer's prompt: each name with its number, or none.
    static func saidLine(_ said: [String: Double]) -> String {
        guard !said.isEmpty else { return "none" }
        return said.sorted { $0.key.localizedStandardCompare($1.key) == .orderedAscending }.map { name, value in
            let whole = value.rounded() == value && abs(value) < 1e15
            return "\(name) = \(whole ? String(Int(value)) : String(value))"
        }.joined(separator: ", ")
    }

    /// Asks the drawer for a draw cue's figure; false when its prompt can't be made.
    func startDraw(_ cue: Cue) -> Bool {
        guard let board = config.board else { return false }
        let request = CueFigures.drawRequest(cue.text)
        let said = drawSaid(request)
        let system: String
        do {
            system = try DrawerPrompt.text(facts: SheetFacts(json: board.facts), room: boardRoom, request: request, said: Self.saidLine(said))
        } catch {
            logGuard("no drawer prompt for \(cue.text): \(error)")
            return false
        }
        drawsAsked += 1
        drawNumber += 1
        let draw = PendingDraw(number: drawNumber, cue: cue.text, request: request, named: CueFigures.drawNamed(cue.text), said: said,
                               system: system, state: .asking, deadline: now + settings.drawer.deadline, started: ContinuousClock.now)
        draws.append(draw)
        logGuard("asked the drawer for \(cue.text)")
        callDrawer(draw, messages: [.user("Draw: \(request)")])
        let clock = deps.clock, number = draw.number, deadline = draw.deadline
        Task { [weak self] in
            try? await clock.sleep(until: deadline)
            await self?.drawDeadline(number)
        }
        return true
    }

    /// One call to the drawer's model: plain output, the prompt as a cached system block, low effort, thinking off (13 Nov).
    private func callDrawer(_ draw: PendingDraw, messages: [ChatMessage]) {
        let request = ChatRequest(model: settings.drawerModelInUse, system: [SystemBlock(draw.system, cache: true)], messages: messages,
                                  maxTokens: settings.drawer.maxTokens, thinking: .disabled, effort: settings.drawerEffort ?? .low,
                                  purpose: .drawer)
        let model = deps.drawer ?? deps.thinker
        let number = draw.number
        Task { [weak self] in
            let result: Result<ChatCompletion, Error>
            do { result = .success(try await model.complete(request)) } catch { result = .failure(error) }
            await self?.drawerReplied(number, result)
        }
    }

    func drawIndex(_ number: Int) -> Int? { draws.firstIndex { $0.number == number } }

    // MARK: - The drawer's reply

    /// The drawer answered: its first JSON object goes to the page, tried while the cue's word is still to come.
    func drawerReplied(_ number: Int, _ result: Result<ChatCompletion, Error>) {
        if case .success(let completion) = result {
            usage.record(completion.usage, model: completion.model, purpose: .drawer)
            log(.modelCall(purpose: .drawer, model: completion.model, usage: completion.usage, stopReason: completion.stopReason,
                           timeToFirstToken: completion.timeToFirstToken, totalTime: completion.totalTime))
        }
        guard !ended, let i = drawIndex(number), draws[i].state == .asking else { return }
        let completion: ChatCompletion
        switch result {
        case .failure(let error):
            finishDraw(i, "error", tell: "not drawn: the drawer's call failed (\(error.localizedDescription))")
            return
        case .success(let c):
            completion = c
        }
        draws[i].usage = draws[i].usage + completion.usage
        if let cost = Pricing.cost(of: completion.usage, model: completion.model), let sum = draws[i].cost { draws[i].cost = sum + cost } else { draws[i].cost = nil }
        draws[i].reply = completion.text
        guard let figure = Self.firstJSONObject(completion.text) else {
            refused(i, BoardResult(cue: draws[i].cue, ok: false, code: "bad-format", at: "",
                                   hint: "the reply held no JSON object: answer with one JSON object and nothing else"))
            return
        }
        putDrawn(i, figure)
    }

    /// Whether a draw's cue has been drawn, or will never be: it is no longer among the tags waiting for their word.
    func drawCueGone(_ draw: PendingDraw) -> Bool {
        !tagsNotDrawn().contains { $0.seq == nil && $0.tag.cues.contains { $0.text == draw.cue } }
    }

    /// The drawer's figure to the page: tried while its cue's word is still to come, put up once it has been drawn.
    private func putDrawn(_ i: Int, _ figure: JSONValue) {
        guard let page = boardPage else {
            finishDraw(i, "error", tell: "not drawn: the board can't take a sketch now")
            return
        }
        let draw = draws[i]
        let trial = !drawCueGone(draw)
        draws[i].state = .trying
        let call = DrawerFigure(cue: draw.cue, named: draw.named, figure: figure, said: draw.said, trial: trial)
        Task { [weak self] in
            let response = await page(.figure(call))
            await self?.figureAnswered(draw.number, figure, trial: trial, response)
        }
    }

    /// The page's answer to a figure call.
    func figureAnswered(_ number: Int, _ figure: JSONValue, trial: Bool, _ response: BoardResponse?) {
        guard !ended, let i = drawIndex(number), draws[i].state == .trying else { return }
        guard let drawn = response?.drawn else {
            finishDraw(i, "error", tell: "not drawn: the board did not answer for the sketch")
            return
        }
        guard drawn.ok else { refused(i, drawn); return }
        if trial {
            draws[i].state = .ready(figure)
            sendReadyDraws()
            return
        }
        landed(i, drawn, report: response?.report)
    }

    /// A refused figure: needs-run is the drawer's own answer, told and never retried; any other refusal is asked again once with
    /// the page's refusal appended, as measured; a second refusal is told.
    private func refused(_ i: Int, _ result: BoardResult) {
        let code = result.code ?? "refused"
        if code == "needs-run" {
            let ways = ["run", "step", "try"].filter { verbsNow(held: []).contains($0) }
            let how = ways.isEmpty ? "say it in words, or put the values you have" : "show it by code: \(ways.joined(separator: ", "))"
            finishDraw(i, "needs-run", tell: "needs-run: the drawer says this follows from other parts, which code works out; \(how)")
            return
        }
        guard !draws[i].retried, let reply = draws[i].reply else {
            finishDraw(i, draws[i].retried ? "refused" : "unreadable", tell: "\(code): the sketch was refused twice (\(result.hint ?? "")); draw it with values, a view or a note")
            return
        }
        draws[i].retried = true
        draws[i].state = .asking
        var refusal: [String: JSONValue] = ["code": .string(code), "at": .string(result.at ?? ""), "hint": .string(result.hint ?? "")]
        if refusal["hint"] == .string("") { refusal["hint"] = nil }
        logGuard("asked the drawer again for \(draws[i].cue): \(code) at \(result.at ?? ""): \(result.hint ?? "")")
        callDrawer(draws[i], messages: [.user("Draw: \(draws[i].request)"), .assistant(reply), .user(JSONValue.object(refusal).compactText)])
    }

    /// Draws whose figure passed the trial go up once their cue has been drawn. Asked whenever a drawing goes and a reply starts.
    func sendReadyDraws() {
        for draw in draws {
            guard case .ready(let figure) = draw.state, drawCueGone(draw), let i = drawIndex(draw.number) else { continue }
            putDrawn(i, figure)
        }
    }

    /// The figure is up: the page's report and effects are taken, the teacher is told, and the cues that waited for it follow.
    private func landed(_ i: Int, _ drawn: BoardResult, report: BoardReport?) {
        let draw = draws[i]
        let id = drawn.effects?.first { ["made", "replaced", "shown"].contains($0.kind) }?.figure ?? draw.named ?? "the sketch"
        if let report { boardReport(report) }
        // The placeholder card it took the place of is no figure the teacher drew: its replacement is not told.
        if let effects = drawn.effects?.filter({ !(draw.placeholder && $0.kind == "replaced" && $0.figure == draw.named) }) {
            boardEffects(cue: draw.cue, effects: effects)
        }
        noteBoardNews("the sketch you asked for with \(draw.cue) is up now, as \(id); name it as \(id) to mark or point at it")
        for w in draw.waiting {
            let tag = CueTag(text: w.tag, cues: w.cues)
            log(.cuesRead(tag: w.tag, kept: w.cues.map(\.text), drops: []))
            interviewerDrawings.append(InterviewerDrawing(id: interviewerDrawings.count + 1, at: elapsed, drawing: .cues(tag)))
            log(.interviewerDrew(tag: tag.text))
        }
        draws[i].waiting = []
        finishDraw(i, "drawn", tell: nil, figure: id)
    }

    /// The deadline passed: a draw not up yet is given up, unless the page is putting it up now.
    func drawDeadline(_ number: Int) {
        guard !ended, let i = drawIndex(number) else { return }
        if draws[i].state == .trying, drawCueGone(draws[i]) { return }
        finishDraw(i, "timeout", tell: "not drawn: the sketch did not come in time; draw it with values, a view or a note")
    }

    /// A draw ends: logged with its cost, told when it drew nothing, and the cues that waited for it dropped and told.
    private func finishDraw(_ i: Int, _ result: String, tell: String?, figure: String? = nil) {
        let draw = draws.remove(at: i)
        let ms = Self.milliseconds(since: draw.started)
        log(.boardDraw(asked: draw.cue, result: result, ms: ms, inputTokens: draw.usage.inputTokens + draw.usage.cacheReadTokens + draw.usage.cacheWriteTokens,
                       outputTokens: draw.usage.outputTokens, costUSD: draw.cost, retried: draw.retried, figure: figure))
        if let tell {
            logGuard("the drawer drew nothing for \(draw.cue) (\(result))")
            // They saw the sketching card go up and come off: the teacher is told so, as it is told what else the board did.
            noteDrawingProblem(draw.cue, draw.placeholder ? "\(tell); they saw its sketching card, which has come off" : tell)
            if draw.placeholder, let named = draw.named { takeOffPlaceholder(named) }
            for w in draw.waiting {
                let drops = w.cues.map { Drop(cue: $0.text, code: .notShown, hint: "it waited for the sketch \(draw.named ?? ""), which never went up") }
                for drop in drops {
                    logGuard("dropped a cue (\(drop.code.rawValue): \(drop.hint)): \(drop.cue)")
                    noteDrawingProblem(drop.cue, "\(drop.code.rawValue): \(drop.hint)")
                }
                log(.cuesRead(tag: w.tag, kept: [], drops: drops))
            }
        }
        publish()
    }

    /// A placeholder whose figure never came is taken off the board by a clear of its id, as a drawing of its own.
    private func takeOffPlaceholder(_ id: String) {
        let text = "clear \(id)"
        let cue = Cue(verb: "clear", text: text, args: CueReader.args(verb: "clear", cue: text))
        let tag = CueTag(text: Self.tagText([cue]), cues: [cue])
        logGuard("the placeholder \(id) comes off: its sketch never came")
        log(.cuesRead(tag: tag.text, kept: [text], drops: []))
        interviewerDrawings.append(InterviewerDrawing(id: interviewerDrawings.count + 1, at: elapsed, drawing: .cues(tag)))
        log(.interviewerDrew(tag: tag.text))
    }

    // MARK: - Cues on a figure still being drawn

    /// The drawings whose cues reach the figure of a draw not up yet: those cues wait for it, apart, and the rest go on. A draw
    /// whose figure has not come by its word goes with its placeholder card before it (`formats/sheet.json` session.sketching).
    /// Nil when nothing is left to go now.
    func holdForDraws(_ drawing: BoardDrawing) -> BoardDrawing? {
        guard case .cues(let tag) = drawing, !draws.isEmpty else { return drawing }
        var rest: [Cue] = []
        var placed = false
        for cue in tag.cues {
            if cue.verb == "draw", let i = draws.firstIndex(where: { $0.cue == cue.text }), let named = draws[i].named, !draws[i].isReady {
                rest.append(DrawPlaceholder.note(request: draws[i].request, named: named))
                draws[i].placeholder = true
                placed = true
                logGuard("the placeholder for \(cue.text) goes up as \(named)")
            }
            if cue.verb != "draw", let i = draws.firstIndex(where: { d in d.named.map { CueFigures.addressed(cue).contains($0) } ?? false }) {
                if let w = draws[i].waiting.firstIndex(where: { $0.tag == tag.text }) { draws[i].waiting[w].cues.append(cue) } else {
                    draws[i].waiting.append(PendingDraw.Waiting(tag: tag.text, cues: [cue]))
                }
                logGuard("\(cue.text) waits for the sketch \(draws[i].named ?? "")")
                continue
            }
            rest.append(cue)
        }
        guard rest.count != tag.cues.count || placed else { return drawing }
        guard !rest.isEmpty else { return nil }
        let left = CueTag(text: Self.tagText(rest), cues: rest)
        log(.cuesRead(tag: left.text, kept: rest.map(\.text), drops: []))
        return .cues(left)
    }

    /// Whether a tag reaches the figure of a draw whose figure has not passed the page's trial yet: it is not tried before then,
    /// since the page can't know the figure.
    func reachesUnknownSketch(_ tag: CueTag) -> Bool {
        draws.contains { d in
            guard let named = d.named else { return false }
            if case .ready = d.state { return false }
            return tag.cues.contains { $0.verb != "draw" && CueFigures.addressed($0).contains(named) }
        }
    }

    /// The drawer's figures that passed and are not up yet, for a trial: the page puts them up on its copy first.
    func drawerFiguresForTrial() -> [DrawerFigure] {
        draws.compactMap { d in
            guard case .ready(let figure) = d.state else { return nil }
            return DrawerFigure(cue: d.cue, named: d.named, figure: figure, said: d.said)
        }
    }

    // MARK: - Reading the reply

    /// The first JSON object in a text: from its first `{` to the brace that closes it, strings read whole.
    static func firstJSONObject(_ text: String) -> JSONValue? {
        let scalars = Array(text.unicodeScalars)
        var start = scalars.firstIndex(of: "{")
        while let s = start {
            var depth = 0, inString = false, escaped = false
            var end: Int?
            for k in s..<scalars.count {
                let c = scalars[k]
                if inString {
                    if escaped { escaped = false } else if c == "\\" { escaped = true } else if c == "\"" { inString = false }
                    continue
                }
                if c == "\"" { inString = true } else if c == "{" { depth += 1 } else if c == "}" {
                    depth -= 1
                    if depth == 0 { end = k; break }
                }
            }
            guard let e = end else {
                start = scalars[(s + 1)...].firstIndex(of: "{")
                continue
            }
            var view = String.UnicodeScalarView()
            view.append(contentsOf: scalars[s...e])
            if let value = try? JSONValue.parse(String(view)), case .object = value { return value }
            start = scalars[(s + 1)...].firstIndex(of: "{")
        }
        return nil
    }
}
