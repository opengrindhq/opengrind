import Foundation

/// A drawing that didn't reach the board, typed: the cue, the refusal's code and hint, the page's fix when it
/// gave one, and the drawing it was refused in. Told once to each model that writes tags.
public struct DrawingProblem: Sendable, Hashable {
    public var cue: String
    public var code: String
    public var hint: String
    public var fix: BoardFix?
    public var seq: Int?

    public init(cue: String, code: String, hint: String, fix: BoardFix? = nil, seq: Int? = nil) {
        self.cue = cue; self.code = code; self.hint = hint; self.fix = fix; self.seq = seq
    }

    /// From a reason written "<code>: <hint>"; a reason with no code is all hint, under "not drawn".
    init(cue: String, reason: String, fix: BoardFix?, seq: Int?) {
        if let colon = reason.range(of: ": "), !reason[..<colon.lowerBound].contains(" ") {
            self.init(cue: cue, code: String(reason[..<colon.lowerBound]), hint: String(reason[colon.upperBound...]), fix: fix, seq: seq)
        } else {
            self.init(cue: cue, code: "not drawn", hint: reason.hasPrefix("not drawn: ") ? String(reason.dropFirst(11)) : reason, fix: fix, seq: seq)
        }
    }

    /// The line a model is told: the cue, why, and the cue that would have drawn.
    public var line: String {
        var text = "\(cue): \(code): \(hint)"
        if let fix { text += fix.sure ? " (this draws: \(fix.cue))" : " (this may draw: \(fix.cue))" }
        return text
    }
}

/// What the page's trial said of a kept tag before its sentence was spoken, and what is to be drawn for it.
struct Preflight: Sendable {
    enum State: Sendable {
        /// The trial is out; `through` is the page's last report's seq when it was asked.
        case asking(through: Int)
        /// Draw this when the word comes: the tag as read, its fix, its repair, or what is left of it (nil: nothing).
        case ready(CueTag?)
        /// A repair call is out until `until`; `fallback` is drawn if it brings nothing that passes.
        case repairing(until: TimeInterval, fallback: CueTag?, refused: [Refused])
    }

    struct Refused: Sendable {
        var cue: String
        var result: BoardResult
        /// Dropped by the cue reader (bad-format or too-long), not refused by the page: told as the reader's drops are.
        var reader = false
    }

    /// The tag as the reader kept it, which its drawing holds. It may hold no cue when the reader dropped every one and some of
    /// them are to be repaired.
    var asked: CueTag
    var sentence: String
    var state: State
    /// The figure-making cues the reader dropped from this tag, which go to its repair with the page's refusals.
    var readerDrops: [Refused] = []
}

/// The pre-flight: every kept tag is tried on the page before its sentence is spoken. Its drawing waits for the
/// answer, or a short deadline, when its word comes; the voice never does. A refused cue is drawn as the page's sure fix, or
/// repaired by one short call to the talker's model, or dropped and told on the next turn.
extension InterviewEngine {
    /// How long a drawing whose trial is still out waits after its word: the trial takes a fraction of a millisecond in the page.
    static let preflightHold: TimeInterval = 0.25
    /// How long a drawing waits for its repair call.
    static let repairWait: TimeInterval = 2.5
    static let repairsPerReply = 2
    static let repairsPerSession = 20
    /// A repair answers one tag: the reply stops at the tag's closing bracket, which is added back, with thinking off and a small
    /// cap. A tag never holds a bracket of its own (`formats/cues.json` tag), so the stop can't cut one short.
    static let repairMaxTokens = 200
    static let repairStop = "]"
    /// How many drawing problems each model keeps until told.
    static let drawingProblemsKept = 8
    /// The verbs whose cue puts a figure up: refused with no sure fix, the tag is repaired rather than trimmed.
    static let figureVerbs: Set<String> = ["put", "see", "show", "add", "note", "picture", "draw", "run"]
    /// The reader's drops a repair may mend: the cue was written wrong, not withheld by a right, a count or the room.
    static let repairableDrops: Set<Drop.Code> = [.badFormat, .tooLong]

    /// The reader's drops of `read` that go to a repair: a figure-making cue of a verb the room may use now, written wrong.
    func repairableReaderDrops(_ drops: [Drop], held: [String]) -> [Preflight.Refused] {
        let verbs = verbsNow(held: held)
        return drops.compactMap { drop in
            let verb = String(drop.cue.prefix { $0 != " " })
            guard Self.repairableDrops.contains(drop.code), Self.figureVerbs.contains(verb), verbs.contains(verb) else { return nil }
            return Preflight.Refused(cue: drop.cue, result: BoardResult(cue: drop.cue, ok: false, code: drop.code.rawValue, hint: drop.hint), reader: true)
        }
    }

    /// The tags sent or kept and not drawn yet, in the order they will be drawn, each with the seq it was published as (nil before).
    func tagsNotDrawn(excluding: CueTag? = nil) -> [(seq: Int?, tag: CueTag)] {
        let through = boardReportLatest?.through ?? 0
        var out: [(seq: Int?, tag: CueTag)] = interviewerDrawings.filter { $0.id > through && !cueSeqsFailed.contains($0.id) }.compactMap { d in
            if case .cues(let tag) = d.drawing { return (d.id, tag) }
            return nil
        }
        var waiting = heldDrawings.map(\.drawing)
        if let u = utterance { for chunk in u.chunks { waiting += chunk.drawings[chunk.drawingsShown...].map(\.drawing) } }
        waiting += run?.drawings.map(\.drawing) ?? []
        for case .cues(let tag) in waiting where !tag.cues.isEmpty { out.append((nil, tag)) }
        if let excluding { out.removeAll { $0.seq == nil && $0.tag == excluding } }
        return out
    }

    /// Asks the page what `tag` would do after every tag not drawn yet. Nothing is asked with no page, or around a try, whose run
    /// the page may not hold yet. `readerDrops` are cues the reader dropped from the tag that go to its repair; true when the
    /// pre-flight took them, so they are not told now. A tag of no cue is not tried: its dropped cues go straight to a repair.
    @discardableResult
    func startTrial(_ tag: CueTag, sentence: String, readerDrops: [Preflight.Refused] = []) -> Bool {
        guard let page = boardPage, config.usesCues, !tag.cues.contains(where: { $0.verb == "try" }) else { return false }
        // A cue on a sketch whose figure has not come is not tried: the page can't know it yet, and the cue waits for it.
        guard !reachesUnknownSketch(tag) else { return false }
        let pending = tagsNotDrawn()
        guard !pending.contains(where: { $0.tag.cues.contains { $0.verb == "try" } }) else { return false }
        var p = Preflight(asked: tag, sentence: sentence, state: .asking(through: boardReportLatest?.through ?? 0), readerDrops: readerDrops)
        guard !tag.cues.isEmpty else {
            guard !readerDrops.isEmpty else { return false }
            log(.boardTrial(tag: tag.text, verdict: "repair", ms: nil, refused: readerDrops.map { "\($0.cue): \($0.result.code ?? "dropped")" }))
            repairOrSettle(&p, fallback: nil, repair: readerDrops)
            return true
        }
        preflights[tag.text] = p
        let op = BoardRequest.Op.trial(tags: pending.map(\.tag), seqs: pending.map { $0.seq ?? 0 }, tag: tag, figures: drawerFiguresForTrial())
        Task { [weak self] in
            let started = ContinuousClock.now
            let response = await page(op)
            let ms = Self.milliseconds(since: started)
            await self?.trialLanded(tag, response, ms: ms)
        }
        return true
    }

    /// A repair of `repair` within the limits, with `fallback` drawn if it brings nothing; past the limits, the fallback now.
    func repairOrSettle(_ p: inout Preflight, fallback: CueTag?, repair: [Preflight.Refused]) {
        guard repairsInReply < Self.repairsPerReply, repairsInSession < Self.repairsPerSession else {
            logGuard("no repair for \(p.asked.text): \(repairsInReply) this reply, \(repairsInSession) this session")
            repairEnded(p, refused: repair, result: "skipped", answer: nil, into: fallback, ms: nil, usage: nil)
            p.state = .ready(fallback)
            preflights[p.asked.text] = p
            return
        }
        p.state = .repairing(until: now + Self.repairWait, fallback: fallback, refused: repair)
        preflights[p.asked.text] = p
        startRepair(p, refused: repair)
    }

    static func milliseconds(since start: ContinuousClock.Instant) -> Double {
        let d = ContinuousClock.now - start
        return Double(d.components.seconds) * 1000 + Double(d.components.attoseconds) / 1e15
    }

    /// Until when a held drawing waits for its pre-flight: nil when it waits for none.
    func preflightWait(_ tag: CueTag, reachedAt: TimeInterval) -> TimeInterval? {
        guard let p = preflights[tag.text], p.asked == tag else { return nil }
        switch p.state {
        case .asking: return reachedAt + Self.preflightHold
        case .repairing(let until, _, _): return until
        case .ready: return nil
        }
    }

    /// What goes to the page for a drawing whose word came: the tag its pre-flight settled on. A trial still out lets the tag go
    /// as read; a repair still out lets what is left of it go, and its refused cues are told.
    func settlePreflight(_ drawing: BoardDrawing) -> BoardDrawing? {
        guard case .cues(let tag) = drawing, let p = preflights[tag.text], p.asked == tag else {
            // A tag the reader left no cue in holds a place only for its repair.
            if case .cues(let tag) = drawing, tag.cues.isEmpty { return nil }
            return drawing
        }
        preflights[tag.text] = nil
        switch p.state {
        case .asking:
            log(.boardTrial(tag: tag.text, verdict: "late", ms: nil, refused: []))
            logGuard("the board's trial of \(tag.text) did not answer in time; drawn as read")
            return drawing
        case .ready(let settled):
            return settled.map { .cues($0) }
        case .repairing(_, let fallback, let refused):
            repairEnded(p, refused: refused, result: "timeout", answer: nil, into: nil, ms: nil, usage: nil)
            return fallback.map { .cues($0) }
        }
    }

    /// The page's trial answered. A stale or missing answer leaves the tag as read; the page's apply stays the judge.
    func trialLanded(_ tag: CueTag, _ response: BoardResponse?, ms: Double) {
        guard !ended, var p = preflights[tag.text], p.asked == tag, case .asking(let through) = p.state else { return }
        defer { releaseHeldDrawings() }
        // The tag as read, unless the reader dropped a figure from it, which goes to a repair with the tag as its fallback.
        func asRead(_ verdict: String) {
            log(.boardTrial(tag: tag.text, verdict: p.readerDrops.isEmpty ? verdict : "repair", ms: ms,
                            refused: p.readerDrops.map { "\($0.cue): \($0.result.code ?? "dropped")" }))
            if p.readerDrops.isEmpty {
                p.state = .ready(tag)
                preflights[tag.text] = p
            } else {
                repairOrSettle(&p, fallback: tag, repair: p.readerDrops)
            }
        }
        guard let response, response.ok, let results = response.tried?.last, results.count == tag.cues.count else {
            asRead("none")
            return
        }
        if let answered = response.through, answered < through {
            logGuard("ignored a stale trial of \(tag.text): the page tried it through \(answered), its report was through \(through)")
            asRead("stale")
            return
        }
        let refused = zip(tag.cues, results).filter { !$0.1.ok }
        guard !refused.isEmpty else {
            asRead("ok")
            return
        }
        // Each refused cue: swapped for the page's sure fix, kept for a repair when it puts a figure up, or dropped. A remover held
        // because a maker would be refused (engine.atomic) stands or falls with the makers.
        var cues: [Cue] = [], held: [Cue] = [], dropped: [Preflight.Refused] = [], repair: [Preflight.Refused] = p.readerDrops
        var swaps: [(cue: Cue, result: BoardResult, into: [Cue])] = []
        for (cue, result) in zip(tag.cues, results) {
            if result.ok { cues.append(cue); continue }
            if result.code == "held" { held.append(cue); cues.append(cue); continue }
            if let fix = result.fix, fix.sure, let fixed = readFix(fix.cue, sentence: p.sentence) {
                cues += fixed
                swaps.append((cue, result, fixed))
                continue
            }
            let one = Preflight.Refused(cue: cue.text, result: result)
            if Self.figureVerbs.contains(cue.verb) { repair.append(one) } else { dropped.append(one) }
        }
        let verdict = !repair.isEmpty ? "repair" : !swaps.isEmpty ? "fixed" : "dropped"
        // Without a repair, every cue that was not refused stands, the held removers with the fixed makers.
        let standing = cues.filter { cue in !dropped.contains { $0.cue == cue.text } }
        let swapped = standing == tag.cues ? tag : CueTag(text: Self.tagText(standing), cues: standing)
        log(.boardTrial(tag: tag.text, verdict: verdict, ms: ms, refused: refused.map { "\($0.0.text): \($0.1.code ?? "refused")" },
                        into: repair.isEmpty && !standing.isEmpty && swapped != tag ? swapped.text : nil))
        for one in dropped { tellRefused(one) }
        for swap in swaps {
            let into = swap.into.map(\.text).joined(separator: "; ")
            log(.boardSwap(tag: tag.text, cue: swap.cue.text, fix: into, into: swapped.text))
            noteBoardNews("\(swap.cue.text) was refused (\(swap.result.code ?? "refused"): \(swap.result.hint ?? "")), so the board drew \(into) in its place; write it that way")
        }
        guard !repair.isEmpty else {
            if !standing.isEmpty, swapped != tag { log(.cuesRead(tag: swapped.text, kept: standing.map(\.text), drops: [])) }
            p.state = .ready(standing.isEmpty ? nil : swapped)
            preflights[tag.text] = p
            return
        }
        // What is left if the repair brings nothing: the cues that passed, less the removers held for the refused makers.
        let left = standing.filter { cue in !repair.contains { $0.cue == cue.text } && !held.contains(cue) }
        let fallback = left.isEmpty ? nil : CueTag(text: Self.tagText(left), cues: left)
        repairOrSettle(&p, fallback: fallback, repair: repair)
    }

    /// "[BOARD a; b]" for cues as a tag holds them.
    static func tagText(_ cues: [Cue]) -> String {
        "[BOARD " + cues.map(\.text).joined(separator: "; ") + "]"
    }

    /// A fix's cues read by the reader with the room's rights, as a tag of the sentence would be: nil when it drops any.
    func readFix(_ text: String, sentence: String) -> [Cue]? {
        let read = readCues("BOARD " + text, sentence: sentence, counts: CueCounts())
        guard read.drops.isEmpty, let cues = read.tag?.cues, !cues.isEmpty else {
            logGuard("the page's fix \(text) was not read: \(read.drops.map { "\($0.code.rawValue): \($0.hint)" }.joined(separator: "; "))")
            return nil
        }
        return cues
    }

    /// A refused cue that is not drawn, told on the next turn with the page's fix when it gave one.
    func tellRefused(_ one: Preflight.Refused) {
        let reason = one.result.failure ?? "refused"
        if one.reader {
            noteDrawingProblem(one.cue, reason)
            return
        }
        forgetPointNeverDrawn([one.cue])
        logGuard("the board's trial refused a drawing (\(reason)): \(one.cue)")
        noteDrawingProblem(one.cue, cueRefusal(one.cue, reason), fix: one.result.fix)
    }

    /// A line of what the board did with a tag beyond what it asked, told once to each model.
    func noteBoardNews(_ line: String) {
        guard config.usesCues else { return }
        boardNews = Array((boardNews + [line]).suffix(Self.drawingProblemsKept))
        thinkerBoardNews = Array((thinkerBoardNews + [line]).suffix(Self.drawingProblemsKept))
    }

    // MARK: - The repair call

    /// One short call to the talker's model, with its own frozen system prompt so the cache holds: the sentence, the tag, the
    /// refusals and the board as it is, asking for one corrected tag for that sentence or none.
    func startRepair(_ p: Preflight, refused: [Preflight.Refused]) {
        repairsInReply += 1
        repairsInSession += 1
        let refusals = refused.map { one in
            var line = "\(one.cue): \(one.result.code ?? "refused"): \(one.result.hint ?? "")"
            if let fix = one.result.fix { line += " (it may draw as: \(fix.cue))" }
            return line
        }.joined(separator: "\n")
        let report = boardReportLatest.map { [$0.text] + ($0.run.map { [Self.clamped($0.text, to: Self.runMost)] } ?? []) }?.joined(separator: "\n") ?? Self.reportUnchanged
        guard let message = try? PromptLibrary.part("board-repair", values: [
            "SENTENCE": p.sentence.isEmpty ? "(the end of your reply)" : p.sentence, "TAG": p.asked.text, "REFUSED": refusals, "BOARD": report,
        ]) else {
            repairLanded(p.asked, .failure(ChatModelError.noCompletion), ms: 0)
            return
        }
        // A repair is one short tag; a talker that reasons anyway would spend that small cap thinking.
        let cap = settings.repairMaxTokens ?? Self.repairMaxTokens
        let system = talkerPrompt.request(messages: [], model: settings.talkerModel, maxTokens: cap,
                                          effort: settings.talkerEffort, thinking: settings.talkerThinking).system
        let request = ChatRequest(model: settings.talkerModel, system: system, messages: [.user(message)], maxTokens: cap,
                                  thinking: .disabled, effort: settings.talkerEffort, stopSequences: [Self.repairStop], purpose: .boardRepair)
        let model = deps.talker
        let asked = p.asked
        logGuard("asked for a repair of \(asked.text)")
        Task { [weak self] in
            let started = ContinuousClock.now
            let result: Result<ChatCompletion, Error>
            do { result = .success(try await model.complete(request)) } catch { result = .failure(error) }
            await self?.repairLanded(asked, result, ms: Self.milliseconds(since: started))
        }
    }

    /// The repair answered: its tag is read with the room's rights and tried on the page; it is drawn only when every cue passes.
    func repairLanded(_ asked: CueTag, _ result: Result<ChatCompletion, Error>, ms: Double) {
        guard !ended else { return }
        var usage: Usage?
        if case .success(let completion) = result {
            usage = completion.usage
            self.usage.record(completion.usage, model: completion.model, purpose: .boardRepair)
            log(.modelCall(purpose: .boardRepair, model: completion.model, usage: completion.usage, stopReason: completion.stopReason,
                           timeToFirstToken: completion.timeToFirstToken, totalTime: completion.totalTime))
        }
        guard var p = preflights[asked.text], p.asked == asked, case .repairing(_, let fallback, let refused) = p.state else {
            log(.boardRepair(tag: asked.text, result: "late", answer: (try? result.get())?.text, into: nil, ms: ms,
                             inputTokens: usage?.inputTokens ?? 0, outputTokens: usage?.outputTokens ?? 0))
            return
        }
        func give(_ outcome: String, answer: String?) {
            repairEnded(p, refused: refused, result: outcome, answer: answer, into: fallback, ms: ms, usage: usage)
            p.state = .ready(fallback)
            preflights[asked.text] = p
            releaseHeldDrawings()
        }
        guard case .success(let completion) = result else { give("error", answer: nil); return }
        let answer = Self.closedTag(completion.text.trimmingCharacters(in: .whitespacesAndNewlines))
        guard let inner = Self.repairedTag(in: answer) else { give(answer.contains("[NONE]") ? "none" : "unreadable", answer: answer); return }
        let read = readCues(inner, sentence: p.sentence, counts: CueCounts())
        guard read.drops.isEmpty, let tag = read.tag else {
            give("dropped by the reader: " + read.drops.map { "\($0.code.rawValue)" }.joined(separator: ", "), answer: answer)
            return
        }
        guard let page = boardPage else { give("no page", answer: answer); return }
        let pending = tagsNotDrawn(excluding: asked)
        let op = BoardRequest.Op.trial(tags: pending.map(\.tag), seqs: pending.map { $0.seq ?? 0 }, tag: tag, figures: drawerFiguresForTrial())
        Task { [weak self] in
            let response = await page(op)
            await self?.repairTried(asked, tag, response, answer: answer, ms: ms, usage: usage)
        }
    }

    /// The repaired tag's trial: drawn when every cue passes, else what was left of the first tag.
    func repairTried(_ asked: CueTag, _ tag: CueTag, _ response: BoardResponse?, answer: String, ms: Double, usage: Usage?) {
        guard !ended, var p = preflights[asked.text], p.asked == asked, case .repairing(_, let fallback, let refused) = p.state else {
            log(.boardRepair(tag: asked.text, result: "late", answer: answer, into: tag.text, ms: ms,
                             inputTokens: usage?.inputTokens ?? 0, outputTokens: usage?.outputTokens ?? 0))
            return
        }
        defer { releaseHeldDrawings() }
        guard let results = response?.tried?.last, results.count == tag.cues.count, results.allSatisfy(\.ok) else {
            let codes = (response?.tried?.last ?? []).filter { !$0.ok }.compactMap(\.code)
            repairEnded(p, refused: refused, result: "refused by the board" + (codes.isEmpty ? "" : ": " + codes.joined(separator: ", ")),
                        answer: answer, into: fallback, ms: ms, usage: usage)
            p.state = .ready(fallback)
            preflights[asked.text] = p
            return
        }
        // The repaired tag holds what passed of the first one too, as the model wrote it whole.
        log(.boardRepair(tag: asked.text, result: "drawn", answer: answer, into: tag.text, ms: ms,
                         inputTokens: usage?.inputTokens ?? 0, outputTokens: usage?.outputTokens ?? 0))
        log(.cuesRead(tag: tag.text, kept: tag.cues.map(\.text), drops: []))
        logGuard("repaired \(asked.text) as \(tag.text)")
        let first = refused.first
        noteBoardNews("\(asked.text) was refused (\(first?.result.code ?? "refused"): \(first?.result.hint ?? "")), so the board drew \(tag.text) in its place, after its words; write it that way")
        p.state = .ready(tag)
        preflights[asked.text] = p
    }

    /// A repair that drew nothing: its refused cues are told, and the outcome logged.
    func repairEnded(_ p: Preflight, refused: [Preflight.Refused], result: String, answer: String?, into: CueTag?, ms: Double?, usage: Usage?) {
        log(.boardRepair(tag: p.asked.text, result: result, answer: answer, into: into?.text, ms: ms ?? 0,
                         inputTokens: usage?.inputTokens ?? 0, outputTokens: usage?.outputTokens ?? 0))
        if let into, into != p.asked { log(.cuesRead(tag: into.text, kept: into.cues.map(\.text), drops: [])) }
        for one in refused { tellRefused(one) }
    }

    /// The inner text of the first `[BOARD …]` tag of a repair's answer.
    /// A repair's answer with the closing bracket its stop sequence took off put back: added when the last `[` has none after it.
    static func closedTag(_ answer: String) -> String {
        guard let open = answer.lastIndex(of: "["), !answer[open...].contains("]") else { return answer }
        return answer + Self.repairStop
    }

    static func repairedTag(in answer: String) -> String? {
        guard let open = answer.range(of: "[BOARD "), let close = answer[open.upperBound...].firstIndex(of: "]") else { return nil }
        let inner = answer[answer.index(after: open.lowerBound)..<close]
        return inner.contains("[") ? nil : String(inner)
    }

    /// At the start of a reply: pre-flights of drawings that never went (their line was cut) are forgotten, and the reply's
    /// repair count starts again.
    func forgetPreflightsNotHeld() {
        repairsInReply = 0
        sendReadyDraws()
        let waiting = Set(tagsNotDrawn().map(\.tag.text))
        preflights = preflights.filter { waiting.contains($0.key) }
    }
}
