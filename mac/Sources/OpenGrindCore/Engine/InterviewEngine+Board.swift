import Foundation

/// The whiteboard: drawing counts as working, and a settled picture goes to the
/// talker with its next request and to the thinker with its next run, each only if the board
/// changed since that model last saw it. A picture never starts a turn by itself: the interviewer
/// sees it when it next has a reason to speak.
extension InterviewEngine {
    /// What a model that can't see pictures is told, once, when the candidate first draws.
    static let boardUnseenNote = "[the candidate drew on the whiteboard; you can't see it]"
    /// Stands in for a picture already in history when the model in place now can't see
    /// pictures (the room switched to it mid-interview).
    static let pictureUnseen = "[a picture of the whiteboard, which you can't see]"

    /// The candidate is drawing (the page reports the first stroke at once, then at most one
    /// every 5 s). Like typing, it holds off the silence nudges.
    public func boardActivity() {
        guard started, !ended else { return }
        lastDrewAt = elapsed
    }

    /// The whiteboard has been still for a moment after a change, and `snapshot` is its picture.
    ///
    /// Nothing is said because of it: the picture waits for the talker's next request (the newest
    /// replacing an unsent one) and the thinker runs after the quiet a code change waits for. An
    /// empty board before anything was drawn tells nobody anything and is ignored; one after a
    /// drawing is said in words ("cleared"), with no picture.
    ///
    /// A picture whose only change is the interviewer's own drawing (`byCandidate` false) still goes
    /// to the talker, so it sees the board as the candidate does, but it isn't work: no nudge is
    /// held off, no note goes stale, no thinker run is due (the thinker sees it on its next run).
    public func boardChanged(_ snapshot: BoardSnapshot) {
        guard started, !ended else { return }
        if let board, board.png == snapshot.png, board.elementCount == snapshot.elementCount { return }
        if snapshot.isEmpty && (board?.isEmpty ?? true) { return }
        board = snapshot
        boardAt = elapsed
        boardRevision += 1
        log(.boardChanged(width: snapshot.width, height: snapshot.height, elementCount: snapshot.elementCount,
                          hash: snapshot.hash, byCandidate: snapshot.byCandidate))
        attachBoardForTalker()
        if snapshot.byCandidate {
            lastDrewAt = elapsed
            workRevision += 1
            dropStaleCutIn(because: "the whiteboard changed")
            scheduleWake(atElapsed: thinkerCadence.boardChanged(at: elapsed))
        }
        publish()
    }

    /// Puts the board as it is now at the end of the talker's next user turn, replacing a
    /// picture no committed request has carried.
    func attachBoardForTalker() {
        guard let board else { return }
        let clock = DossierRenderer.clock(boardAt)
        if talkerSeesImages {
            if board.isEmpty {
                // Cleared before the talker saw anything: there is nothing to take back.
                conversation.attach(conversation.hasImages
                    ? .init(id: boardRevision, content: [.text("[the candidate cleared the whiteboard, \(clock)]")])
                    : nil)
            } else {
                conversation.attach(.init(id: boardRevision, content: [
                    .text("[the whiteboard as it is now, \(clock)]"), .image(board.png, mediaType: "image/png"),
                ]))
            }
        } else if !board.isEmpty && !talkerToldBoardUnseen {
            talkerToldBoardUnseen = true
            conversation.attach(.init(id: boardRevision, content: [.text(Self.boardUnseenNote)]))
        }
    }

    var talkerSeesImages: Bool { deps.talker.acceptsImages(model: settings.talkerModel) }
    var thinkerSeesImages: Bool { deps.thinker.acceptsImages(model: settings.thinkerModel) }

    /// The whiteboard news for a thinker run, if the board changed since the thinker was last
    /// told; marks it told.
    func boardForThinker() -> ThinkerUpdate.Board? {
        guard let board, thinkerBoardRevision != boardRevision else { return nil }
        thinkerBoardRevision = boardRevision
        if thinkerSeesImages {
            return board.isEmpty ? .cleared(at: boardAt) : .picture(board, at: boardAt)
        }
        guard !board.isEmpty, !thinkerToldBoardUnseen else { return nil }
        thinkerToldBoardUnseen = true
        return .unseen(at: boardAt)
    }

    /// Learn's board lines for a live state: the page's report of what is on the board, then whether the candidate has drawn
    /// anything. The second line comes from the latest settled picture, so it is left out while they are drawing (it would be
    /// out of date, beside "they're drawing right now") and when the page doesn't count.
    func teachingBoardLine(forThinker: Bool = false) -> String {
        let drawings = cueBoardLine(forThinker: forThinker) ?? ""
        guard drawingAgo == nil, let marks = Self.learnerMarksLine(board?.candidateElements, forThinker: forThinker)
        else { return drawings }
        return drawings.isEmpty ? marks : drawings + " " + marks
    }

    /// Whether the learner has drawn anything, from the page's count of marks that aren't the interviewer's: "Their own marks
    /// on the board: none …" for the talker, or from the second mentor's side with `forThinker`. Without it both models guessed
    /// whose a drawing was when the learner spoke of "the diagram" (seen 2 Nov). The learner's pen is the accent and the teacher's
    /// the plain pen, so the indigo is theirs. Nil when the page doesn't count.
    public static func learnerMarksLine(_ count: Int?, forThinker: Bool = false) -> String? {
        guard let count else { return nil }
        let who = forThinker ? "The learner's" : "Their"
        let mine = forThinker ? "the mentor's" : "yours"
        if count == 0 { return "\(who) own marks on the board: none, so everything on it is \(mine)." }
        let apart = forThinker ? "the mentor's are in the plain pen, apart from its highlights and pointers" : "yours are in the plain pen, apart from your highlights and pointers"
        return "\(who) own marks on the board: some (the picture shows them in indigo; \(apart))."
    }

    // MARK: - The new board's report

    /// The page's report after it applied a tag of cues, or after it opened: what is on the board. The newest is kept for the
    /// models' board line.
    public func boardReport(_ report: BoardReport) {
        guard !ended else { return }
        boardReportLatest = report
        noteYoursShown(report)
        figuresReported.formUnion(report.figures.map(\.id))
        for figure in report.figures where figure.gone != true { refusedFigures[figure.id] = nil }
    }

    /// Gives the session another client than the bundled one: for a test of a verb this build does not perform yet.
    func useBoardClient(_ client: ClientInfo) { boardClient = client }

    /// The board line when the session uses cues (3.8 of the plan, R20): the report's text if it changed (`BoardReport.told`) since this
    /// model last got it, else `formats/sheet.json` report.unchanged; then the cues accepted but not drawn yet, if any. Nil before
    /// the page has reported and with nothing waiting. The talker's is counted as told only once a reply carrying it is heard
    /// (`talkerReportOffered`), as its state message is kept in history only then.
    func cueBoardLine(forThinker: Bool) -> String? {
        guard config.usesCues else { return nil }
        var lines: [String] = []
        if let report = boardReportLatest {
            let told = forThinker ? thinkerReportThrough : talkerReportThrough
            if told == report.told {
                lines.append(Self.reportUnchanged)
            } else {
                // The run line follows the text on a line of its own, whenever the model gets the report: it is how the teacher
                // learns what the step did and what the next one will do, so it can say true values.
                lines.append(report.text)
                if let run = report.run { lines.append(Self.clamped(run.text, to: Self.runMost)) }
            }
            if forThinker { thinkerReportThrough = report.told } else { talkerReportOffered = report.told }
        }
        let waiting = cuesNotDrawn()
        if !waiting.isEmpty { lines.append(Self.reportWaiting.replacingOccurrences(of: "{cues}", with: waiting.joined(separator: "; "))) }
        return lines.isEmpty ? nil : lines.joined(separator: "\n")
    }

    /// The texts of cues accepted but not drawn yet: published to the room after the report's last seq, or still waiting for
    /// their word.
    func cuesNotDrawn() -> [String] {
        let through = boardReportLatest?.through ?? 0
        var drawings = interviewerDrawings.filter { $0.id > through && !cueSeqsFailed.contains($0.id) }.map(\.drawing)
            + heldDrawings.map(\.drawing)
        if let u = utterance { for chunk in u.chunks { drawings += chunk.drawings[chunk.drawingsShown...].map(\.drawing) } }
        drawings += run?.drawings.map(\.drawing) ?? []
        var texts = drawings.flatMap { $0.cues.map(\.text) }
        // A sketch being drawn, and the cues waiting for it.
        for draw in draws { texts += ([draw.cue] + draw.waiting.flatMap { $0.cues.map(\.text) }).filter { !texts.contains($0) } }
        return texts
    }

    /// A published tag of cues the page never performed: its call failed, or the page refused it whole (not open, a newer
    /// format, a bad request). Each cue is told as a refused drawing is, and the tag no longer counts as waiting to be drawn.
    public func boardCuesFailed(seq: Int, cues: [String], reason: String) {
        guard started, !ended else { return }
        cueSeqsFailed.insert(seq)
        forgetPointNeverDrawn(cues)
        for cue in cues {
            logGuard("the board refused a drawing (\(reason)): \(cue)")
            noteDrawingProblem(cue, reason)
        }
        publish()
    }

    /// A cue an older page performed by taking an older mark off to make room (its answer says "took off"): told on the teacher's
    /// next turn, so it doesn't talk about a mark that is gone. Interviews draw inputs only, so nothing is said there.
    public func boardTookOff(cue: String, did: String) {
        guard started, !ended, config.drawingPolicy.isTeaching else { return }
        let what = did.range(of: "took off").map { String(did[$0.lowerBound...]) } ?? did
        logGuard("the board \(what), for \(cue)")
        noteBoardNews("\(cue): \(what)")
        publish()
    }

    /// What a cue did beyond what it asked, typed (`formats/figure.json` engine.effects): told to both models on their next turn
    /// in plain words, a replaced figure with the cue that would have kept both. An interview is told only a replaced figure, which
    /// is what matters to an interviewer: an input it showed is no longer what the candidate sees.
    public func boardEffects(cue: String, effects: [BoardEffect]) {
        guard started, !ended, config.usesCues else { return }
        let interview = !config.drawingPolicy.isTeaching
        var told = false
        for effect in effects {
            guard let line = Self.effectLine(cue: cue, effect, interview: interview) else { continue }
            logGuard("the board: \(line)")
            noteBoardNews(line)
            told = true
        }
        if told { publish() }
    }

    /// One effect in words, or nil when it is not told.
    static func effectLine(cue: String, _ effect: BoardEffect, interview: Bool) -> String? {
        let what = effect.id.map { "\($0) on \(effect.figure)" } ?? effect.figure
        let by = cue.isEmpty ? "" : "\(cue): "
        switch effect.kind {
        case "replaced":
            let held = effect.parts.map { $0 == 1 ? "the 1 value it held" : "the \($0) values it held" } ?? "what it held"
            var line = "\(by)\(effect.figure) was drawn again in place of the figure of that id; \(held) are off the board"
            if let fix = effect.fix { line += "; to keep both, write \(fix.cue)" }
            return line
        case "took-off" where !interview:
            let why: String
            switch effect.reason {
            case "example": why = "another example took the place of the question's"
            case "data-changed": why = "its figure was drawn again from other values"
            case "keeps": why = "a figure keeps only so many marks of that kind, and a newer one came"
            case "most": why = "a figure holds only so many marks, and a newer one came"
            case "run": why = "the run put up in its place what it shows"
            case "aged": why = "no cue had touched it for a few replies"
            default: why = "the board made room"
            }
            return "\(by)\(what) went off the board: \(why)"
        case "fallback":
            // A callout or an arrow with no room near its target, drawn otherwise (`formats/figure.json` marks.fallback).
            switch effect.became {
            case "pointer": return "\(by)no room for it there, so it is a pointer, \(what), its words cut short"
            case "line": return "\(by)no room for its curve, so it is a straight arrow, \(what)"
            default: return "\(by)no room for it on \(effect.figure), so the laser pointed there and nothing was left"
            }
        default:
            return nil
        }
    }

    /// `formats/sheet.json` report.unchanged, from the bundled copy.
    static let reportUnchanged: String = reportWords["unchanged"] ?? { fatalError("the bundled Formats/sheet.json has no report.unchanged") }()

    /// `formats/sheet.json` report.waiting, the line that lists cues not drawn yet in place of {cues}, from the bundled copy.
    static let reportWaiting: String = reportWords["waiting"] ?? { fatalError("the bundled Formats/sheet.json has no report.waiting") }()

    /// `formats/sheet.json` report.runMost: the most code points of a run line. The page builds it within that, cutting its items;
    /// this only holds a line from a page that did not, so a long line never eats the model's room.
    static let runMost: Int = {
        guard let data = try? BoardFormats.data("sheet"),
              let sheet = try? JSONSerialization.jsonObject(with: data) as? [String: Any],
              let most = (sheet["report"] as? [String: Any])?["runMost"] as? Int
        else { fatalError("the bundled Formats/sheet.json has no report.runMost") }
        return most
    }()

    /// A text of at most `most` code points, cut with an ellipsis as formats/sheet.json report.run.longest cuts a word.
    static func clamped(_ text: String, to most: Int) -> String {
        let scalars = text.unicodeScalars
        guard scalars.count > most else { return text }
        return String(String.UnicodeScalarView(scalars.prefix(most - 1))) + "…"
    }

    private static let reportWords: [String: String] = {
        guard let data = try? BoardFormats.data("sheet"),
              let sheet = try? JSONSerialization.jsonObject(with: data) as? [String: Any],
              let report = sheet["report"] as? [String: Any]
        else { fatalError("the bundled Formats/sheet.json has no report") }
        return report.compactMapValues { $0 as? String }
    }()

    /// The candidate drew after the latest picture, a moment ago: a drawing still in progress,
    /// which the talker's live state says not to comment on.
    var drawingAgo: TimeInterval? {
        guard let drew = lastDrewAt, board == nil || drew > boardAt else { return nil }
        let ago = elapsed - drew
        return ago <= 10 ? ago : nil
    }
}
