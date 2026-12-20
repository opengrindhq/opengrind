import Foundation

/// The interviewer draws on the whiteboard: a `[BOARD …]` tag of cues in the talker's reply is read
/// here, travels with the sentence it sits in, and is shown as the voice reaches the word after it (in text mode, when the
/// sentence is shown). The room hands it to the board page's engine. A session whose question has no board data puts nothing up.
extension InterviewEngine {
    /// A board tag from the reply being read, with how many of its sentence's words come before it. Without board data the
    /// session draws nothing: the tag is logged and dropped. It is never spoken.
    func acceptDrawing(_ raw: String, at words: Int = 0, sentence: String = "") {
        guard run != nil else { return }
        if CodeLines.isTag(raw) { return acceptCodeLines(raw, at: words) }
        guard config.usesCues else {
            logGuard("dropped a board tag (the question has no board data): [\(raw.prefix(120))]")
            return
        }
        acceptCues(raw, at: words, sentence: sentence)
    }

    /// The tags waiting for the sentence they sit in, read now with it: `sentence` is empty for tags after the last sentence.
    func acceptWaitingBoards(sentence: String) {
        guard let waiting = run?.waitingBoards, !waiting.isEmpty else { return }
        run?.waitingBoards = []
        for (raw, at) in waiting { acceptDrawing(raw, at: at, sentence: sentence) }
    }

    /// A `[CODE …]` tag: in a walkthrough it travels the drawings' queue, so the room marks the lines as the voice reaches them
    /// (the room acts on it only while the code is on screen). Anywhere else, or unreadable, it is logged and dropped.
    func acceptCodeLines(_ raw: String, at words: Int) {
        guard walk != nil, let lines = CodeLines(tag: raw) else {
            logGuard("dropped a code tag (\(walk == nil ? "no walkthrough" : "names no file or lines")): [\(raw.prefix(120))]")
            return
        }
        run?.drawings.append(PlacedDrawing(drawing: .code(lines), at: max(0, words)))
    }

    /// A tag on the new board: read by the cue reader with the session's rights, its policy's hold for this turn
    /// and the reply's counts so far. Each dropped cue is logged and told on the next turn, in a lesson and in an interview. In
    /// an interview a cue whose quoted words name what the candidate hasn't reached is dropped too. What is kept travels the
    /// same queue as any drawing, so word timing, held sentences, the length cap and history treat it alike. A cue's words
    /// may hold the values the learner said, the question states and the tag's own sentence says, in any written form.
    func acceptCues(_ raw: String, at words: Int, sentence: String = "") {
        releaseMapLight(beforeTag: raw)
        guard let r = run, config.board != nil else { return }
        let read = readCues(raw, sentence: sentence, counts: CueCounts(cues: r.drawingCount, points: r.pointCount, steps: r.stepCount))
        let held = CueRights.held(policy: config.drawingPolicy, verbs: boardClient.verbs)
        let tagText = "[" + raw + "]"
        let shows = resolveShows(read.tag?.cues ?? [], held: held)
        let same = dropSamePuts(shows.kept)
        let (placed, released, gone) = placeOnFigures(same.kept, tag: tagText, held: held)
        let (repeated, again) = dropRepeatedPoints(placed)
        // A draw is asked of the drawer now, while its sentence is still to come, within the budget.
        let (kept, over) = admitDraws(repeated)
        let drops = read.drops + shows.drops + same.drops + gone + again + over
        let quiet = shows.quiet + same.quiet
        // A figure-making cue the reader dropped as written wrong goes to the tag's repair with the page's refusals, before its
        // sentence is spoken; told on the next turn only if the repair draws nothing.
        let tag = CueTag(text: tagText, cues: kept)
        let mend = repairableReaderDrops(read.drops, held: held)
        let mending = !mend.isEmpty && startTrial(tag, sentence: sentence, readerDrops: mend)
        for drop in drops {
            let what = drop.cue.isEmpty ? "[\(raw.prefix(160))]" : drop.cue
            logGuard("dropped a cue (\(drop.code.rawValue): \(drop.hint)): \(what)")
            if mending, mend.contains(where: { $0.cue == drop.cue }) { continue }
            noteDrawingProblem(what, "\(drop.code.rawValue): \(drop.hint)")
        }
        for drop in quiet { logGuard("dropped a cue (\(drop.code.rawValue), told once before): \(drop.cue)") }
        noteAimed(drops + quiet)
        log(.cuesRead(tag: tagText, kept: kept.map(\.text), drops: drops + quiet))
        run?.drawingCount = read.counts.cues
        run?.pointCount = read.counts.points
        run?.stepCount = read.counts.steps
        // A try's run is asked for and recorded while the reply is spoken (reading.notRun).
        for cue in kept where cue.verb == "try" { startTry(cue.text) }
        if !kept.isEmpty || mending {
            // The page is asked what the tag would do before its sentence is spoken. A tag the reader left no cue
            // in holds its place in the queue for its repair.
            if !mending { startTrial(tag, sentence: sentence) }
            run?.drawings.append(PlacedDrawing(drawing: .cues(tag), at: max(0, words)))
        }
        // A cue that waited for a figure this tag shows follows it, as a tag of its own, so the log keeps the tag it was read in.
        for (tag, cues) in released {
            log(.cuesRead(tag: tag, kept: cues.map(\.text), drops: []))
            run?.drawings.append(PlacedDrawing(drawing: .cues(CueTag(text: tag, cues: cues)), at: max(0, words)))
        }
    }

    /// One tag read by the cue reader with the session's rights, its policy's hold for this turn, `counts` and the texts a cue's
    /// words may hold. In an interview a cue whose quoted words name what the candidate hasn't reached is withheld.
    /// `alsoSaid`: texts whose numbers are given too, beyond those (the stretch a fallback note sums up).
    func readCues(_ raw: String, sentence: String, counts: CueCounts, alsoSaid: [String] = []) -> CueRead {
        guard let board = config.board else { return CueRead(tag: nil, drops: [], counts: counts) }
        let policy = config.drawingPolicy
        let client = boardClient
        let said = learnerTexts() + questionTexts() + runLineTexts() + taughtTexts() + alsoSaid
        let now = CueNow(
            room: boardRoom, has: CueRights.has(facts: board.facts), can: client.verbs,
            held: CueRights.held(policy: policy, verbs: client.verbs),
            said: said, sentence: sentence.isEmpty ? nil : sentence,
            counts: counts, inputs: CueRights.inputs(facts: board.facts),
            turn: lastLearnerTurn())
        // What the voice may not say yet, the board may not show (the output filter's locked phrases): in an interview such a
        // cue is withheld inside the reader, before it is counted, so it takes no place from a later cue. A try in a session that
        // records nothing is withheld too: its run could not be recorded.
        let filter = run?.filter.context ?? filterContext(directives: [])
        let interview = boardRoom == .interview
        let records = recordsRuns
        return CueReader.read(raw, now: now) { cue in
            if !records, cue.hasPrefix("try ") {
                return "try runs only in a lesson on a function question, on a Mac with Python 3; this session records no run"
            }
            if let held = self.helpWithholds(cue) { return held }
            guard interview || self.helpHoldsBack, BoardDrawing.quotedWords(cue).contains(where: { self.outputFilter.leaks($0, context: filter) }) else { return nil }
            return "it names what the candidate hasn't reached"
        }
    }

    /// The question's inputs a see draws, by name and figure id, and the ids of its menu figures.
    func inputFigures() -> (inputs: [(name: String, figure: String)], menu: Set<String>) {
        let facts = config.board?.facts
        let menu = Set((facts?["figures"]?.arrayValue ?? []).compactMap { $0["id"]?.stringValue })
        let inputs: [(name: String, figure: String)] = ((facts?["params"]?.arrayValue ?? []).filter { $0["passed"]?.boolValue == true }
            + (facts?["tables"]?.arrayValue ?? [])).compactMap { input in
                guard let name = input["name"]?.stringValue else { return nil }
                return (name, input["figure"]?.stringValue ?? CueFigures.idFromName(name))
            }
        return (inputs, menu)
    }

    /// The verbs this room may use now: its rights, less what its policy holds.
    func verbsNow(held: [String]) -> Set<String> {
        let facts = config.board?.facts
        return Set(CueRights.verbs(room: boardRoom, has: CueRights.has(facts: facts ?? .null), policy: config.drawingPolicy, client: boardClient,
                                   records: recordsRuns)).subtracting(held)
    }

    /// `formats/cues.json` reading.shown: the cue that puts a figure up before a cue on it, as the page's sure fix would
    /// (`formats/figure.json` refusal.fixes see): see of the input whose figure it is, or show of a menu figure. Nil for any other.
    func putUpFirst(_ figure: String, held: [String]) -> Cue? {
        let (inputs, menu) = inputFigures()
        let verbs = verbsNow(held: held)
        let text: String
        if verbs.contains("see"), let input = inputs.first(where: { $0.figure == figure || CueFigures.idFromName($0.name) == figure }) {
            text = "see \(input.name)"
        } else if verbs.contains("show"), menu.contains(figure) {
            text = "show \(figure)"
        } else {
            return nil
        }
        let verb = String(text.prefix { $0 != " " })
        return Cue(verb: verb, text: text, args: CueReader.args(verb: verb, cue: text))
    }

    /// `formats/cues.json` reading.stored and reading.idle, for one tag's kept cues in order (round three, R5 and R6). A show or
    /// an add of a figure that is neither on the menu nor made in this session is no stored figure: when it names an input of
    /// the question and see is a verb here, it is read as see of that input; otherwise it is dropped with not-shown, and the hint
    /// names the cue that would work. A show of the figure in focus, on the board and showing all the cue asks, with nothing
    /// sent since the page's last report and no cue before it in this reply, changes nothing: it is dropped with again, told
    /// the first time and only logged after (`quiet`).
    func resolveShows(_ cues: [Cue], held: [String]) -> (kept: [Cue], drops: [Drop], quiet: [Drop]) {
        let (inputs, menu) = inputFigures()
        let verbs = verbsNow(held: held)
        let upFirst = run?.putUpFirst ?? []
        var made = figuresReported
        for drawing in interviewerDrawings.map(\.drawing) + (run?.drawings.map(\.drawing) ?? []) {
            if case .cues(let tag) = drawing { for cue in tag.cues { if let id = CueFigures.made(cue) { made.insert(id) } } }
        }
        if let u = utterance {
            for chunk in u.chunks { for case .cues(let tag) in chunk.drawings.map(\.drawing) { for cue in tag.cues { if let id = CueFigures.made(cue) { made.insert(id) } } } }
        }
        var kept: [Cue] = [], drops: [Drop] = [], quiet: [Drop] = []
        func keep(_ cue: Cue) {
            kept.append(cue)
            if let id = CueFigures.made(cue) { made.insert(id) }
        }
        for cue in cues {
            // A plain see or show of what this reply already put up before a cue on it changes nothing (reading.shown).
            if (cue.verb == "show" && cue.args["upto"] == nil) || (cue.verb == "see" && cue.args["named"] == nil && cue.args["view"] == nil),
               let id = CueFigures.made(cue), upFirst.contains(id) {
                quiet.append(Drop(cue: cue.text, code: .again, hint: "\(id) went up before the cue on it earlier in this reply"))
                continue
            }
            guard ["show", "add"].contains(cue.verb), let figure = cue.args["figure"]?.stringValue else { keep(cue); continue }
            if !menu.contains(figure) && !made.contains(figure) {
                if let input = inputs.first(where: { $0.figure == figure || CueFigures.idFromName($0.name) == figure }), verbs.contains("see") {
                    let text = "see \(input.name)"
                    logGuard("read \(cue.text) as \(text): \(figure) is an input, not a stored figure")
                    keep(Cue(verb: "see", text: text, args: CueReader.args(verb: "see", cue: text)))
                    continue
                }
                let names = inputs.map(\.name)
                var ways: [String] = []
                if verbs.contains("put"), let first = names.first { ways.append("put \(first) = values") }
                if verbs.contains("see"), let first = names.first { ways.append("see \(first)") }
                if verbs.contains("note") { ways.append("note \"words\"") }
                let hint = (menu.isEmpty ? "\(figure) is no stored figure, and this question's menu is empty" : "\(figure) is not on the menu and was not made in this session")
                    + (ways.isEmpty ? "" : "; to put something up, write \(ways.joined(separator: " or "))")
                drops.append(Drop(cue: cue.text, code: .notShown, hint: hint))
                continue
            }
            // Outside an interview a show of what is up goes to the page, which lights it again or does nothing (figure.json
            // engine.map, engine.showAdd): never a drop the teacher is told of.
            if cue.verb == "show", kept.isEmpty, boardRoom == .interview, idle(show: cue, figure: figure) {
                let drop = Drop(cue: cue.text, code: .again, hint: "\(figure) is already in view and nothing has changed; name a figure only "
                    + "before a colon, when you mark or point at a part of it")
                if toldShowIdle { quiet.append(drop) } else { drops.append(drop); toldShowIdle = true }
                continue
            }
            keep(cue)
        }
        return (kept, drops, quiet)
    }

    /// `formats/cues.json` reading.same, for one tag's kept cues in order (round four, C3): a put whose figure is on the board,
    /// made by a put of the same values and view and not cleared or replaced since, changes nothing; nor does a clear of that
    /// figure followed in this tag by such a put. Each is dropped with again, the pair as one drop, told the first time and only
    /// logged after (`quiet`). Before the page's first report what is on the board is unknown, and every put goes.
    func dropSamePuts(_ cues: [Cue]) -> (kept: [Cue], drops: [Drop], quiet: [Drop]) {
        guard let on = figuresOnBoard() else { return (cues, [], []) }
        var data = putValuesOnBoard()
        var kept: [Cue] = [], drops: [Drop] = [], quiet: [Drop] = []
        func drop(_ cue: Cue, _ hint: String) {
            let d = Drop(cue: cue.text, code: .again, hint: hint)
            if toldSamePut { quiet.append(d) } else { drops.append(d); toldSamePut = true }
        }
        var skip = Set<Int>()
        for (i, cue) in cues.enumerated() where !skip.contains(i) {
            if case .one(let id)? = CueFigures.cleared(cue), on.contains(id), let values = data[id],
               let j = cues.indices.dropFirst(i + 1).first(where: { CueFigures.made(cues[$0]) == id || CueFigures.cleared(cues[$0]) != nil }),
               cues[j].verb == "put", Self.putValues(cues[j]) == values {
                skip.insert(j)
                drop(cues[j], "\(cue.text) then \(cues[j].text) changes nothing: \(id) already shows these values; point at it, or put other values")
                continue
            }
            if cue.verb == "put", let id = CueFigures.made(cue), on.contains(id), let values = data[id], Self.putValues(cue) == values {
                drop(cue, "\(id) already shows these values; point at it, or put other values")
                continue
            }
            kept.append(cue)
            switch CueFigures.cleared(cue) {
            case .all?: data = [:]
            case .one(let id)?: data[id] = nil
            case nil: if let id = CueFigures.made(cue) { data[id] = cue.verb == "put" ? Self.putValues(cue) : nil }
            }
        }
        return (kept, drops, quiet)
    }

    /// A put's values and view as one comparable text.
    static func putValues(_ cue: Cue) -> String {
        let encoder = JSONEncoder()
        encoder.outputFormatting = .sortedKeys
        let data = (try? encoder.encode(JSONValue.object(["sets": cue.args["sets"] ?? .null, "view": cue.args["view"] ?? .null]))) ?? Data()
        return String(decoding: data, as: UTF8.self)
    }

    /// The figures a put made, with its values, as the board will hold them once every cue sent or waiting is drawn: the session's
    /// tags in order, less tags the page never performed and figures whose put it refused; a clear or a figure made otherwise
    /// forgets them.
    func putValuesOnBoard() -> [String: String] {
        var drawings = interviewerDrawings.filter { !cueSeqsFailed.contains($0.id) }.map(\.drawing) + heldDrawings.map(\.drawing)
        if let u = utterance { for chunk in u.chunks { drawings += chunk.drawings[chunk.drawingsShown...].map(\.drawing) } }
        drawings += run?.drawings.map(\.drawing) ?? []
        var data: [String: String] = [:]
        for case .cues(let tag) in drawings {
            for cue in tag.cues {
                switch CueFigures.cleared(cue) {
                case .all?: data = [:]
                case .one(let id)?: data[id] = nil
                case nil: if let id = CueFigures.made(cue) { data[id] = cue.verb == "put" ? Self.putValues(cue) : nil }
                }
            }
        }
        for id in refusedFigures.keys { data[id] = nil }
        return data
    }

    /// Whether a show changes nothing: its figure is in focus on the page's last report, not erased, showing every group the cue
    /// asks for, and nothing has been sent since that report.
    private func idle(show cue: Cue, figure: String) -> Bool {
        guard let report = boardReportLatest, report.focus == figure, cuesNotDrawn().isEmpty,
              let shown = report.figures.first(where: { $0.id == figure && $0.gone != true }) else { return false }
        let groups = shown.groups
        switch cue.args["upto"]?.stringValue {
        case nil: return groups.first?.shown ?? true
        case "all"?: return groups.allSatisfy(\.shown)
        case let g?:
            guard let at = groups.firstIndex(where: { $0.id == g }) else { return false }
            return groups[...at].allSatisfy(\.shown)
        }
    }

    /// `formats/cues.json` reading.shown, for one tag's kept cues in order: a cue on a figure named before a colon that is not on
    /// the board waits for a cue of this reply that shows it; a cue on a figure this reply cleared is dropped. Returns the cues
    /// that go now, the waiting cues this tag released (by the tag each was read in), and the drops. With no report from the
    /// page yet, what is on the board is unknown and every cue goes.
    func placeOnFigures(_ cues: [Cue], tag: String, held: [String] = []) -> (kept: [Cue], released: [(String, [Cue])], gone: [Drop]) {
        guard var on = figuresOnBoard() else { return (cues, [], []) }
        var kept: [Cue] = [], released: [(String, [Cue])] = [], gone: [Drop] = []
        /// The cues that waited for a figure now up follow it, by the tag each was read in.
        func release(_ made: String) {
            run?.clearedFigures.remove(made)
            let waiting = run?.waitingForFigure ?? []
            run?.waitingForFigure = waiting.filter { $0.figure != made }
            for w in waiting where w.figure == made {
                if let i = released.firstIndex(where: { $0.0 == w.tag }) { released[i].1.append(w.cue) } else { released.append((w.tag, [w.cue])) }
            }
        }
        for cue in cues {
            if let missing = CueFigures.named(cue).first(where: { !on.contains($0) }) {
                if run?.clearedFigures.contains(missing) == true {
                    gone.append(Drop(cue: cue.text, code: .notShown, hint: "\(missing) was cleared earlier in this reply; show it again before marking it"))
                    continue
                }
                // An input or a menu figure goes up just before the cue on it, as the page's sure fix would put it.
                guard let first = putUpFirst(missing, held: held) else {
                    run?.waitingForFigure.append((missing, cue, tag))
                    continue
                }
                logGuard("put \(missing) up first, with \(first.text), for \(cue.text)")
                kept.append(first)
                on.insert(missing)
                run?.putUpFirst.insert(missing)
                release(missing)
                if let still = CueFigures.named(cue).first(where: { !on.contains($0) }) {
                    run?.waitingForFigure.append((still, cue, tag))
                    continue
                }
            }
            switch CueFigures.cleared(cue) {
            case .all? where on.isEmpty:
                gone.append(Drop(cue: cue.text, code: .notShown, hint: "the board is already clear"))
                continue
            case .one(let id)? where !on.contains(id):
                gone.append(Drop(cue: cue.text, code: .notShown, hint: "\(id) is not on the board"))
                continue
            default:
                break
            }
            kept.append(cue)
            switch CueFigures.cleared(cue) {
            case .all?:
                run?.clearedFigures.formUnion(on)
                on = []
            case .one(let id)?:
                run?.clearedFigures.insert(id)
                on.remove(id)
                on.subtract(membersReported(of: id))
            case nil:
                break
            }
            for made in madeFigures(cue) {
                on.insert(made)
                release(made)
            }
        }
        return (kept, released, gone)
    }

    /// `formats/cues.json` reading.again: a point at the targets of the last point kept is dropped when no other cue was kept
    /// since, that point was in this reply, and the work (code, a run, the learner's board) has not changed: the laser was just
    /// there and its soft mark still is. The line's end fades the mark, so a point in a later reply goes; so does one after a
    /// change of the work (R4).
    func dropRepeatedPoints(_ cues: [Cue]) -> (kept: [Cue], drops: [Drop]) {
        var kept: [Cue] = [], drops: [Drop] = []
        let reply = teacherRepliesHeard
        for cue in cues {
            guard cue.verb == "point" else {
                kept.append(cue)
                lastPoint = nil
                continue
            }
            let targets = (cue.args["where"]?.arrayValue ?? []).compactMap(\.stringValue)
            if let last = lastPoint, last.targets == targets, last.reply == reply, last.work == workRevision {
                drops.append(Drop(cue: cue.text, code: .again, hint: "the laser was just there and nothing has changed since"))
            } else {
                kept.append(cue)
                lastPoint = (targets, reply, workRevision)
            }
        }
        return (kept, drops)
    }

    /// `formats/cues.json` reading.again, round four (C1): a point the page refused, or one of a tag the page never performed, put
    /// no laser anywhere, so the memory of it goes and the next point at those targets is drawn.
    func forgetPointNeverDrawn(_ cues: [String]) {
        guard let last = lastPoint else { return }
        for text in cues where text.hasPrefix("point ") {
            let targets = (CueReader.args(verb: "point", cue: text)["where"]?.arrayValue ?? []).compactMap(\.stringValue)
            if targets == last.targets { lastPoint = nil; return }
        }
    }

    /// At the end of a reply, the cues still waiting for a figure it never showed: dropped with not-shown, logged and told.
    func dropCuesWaitingForFigures() {
        guard let waiting = run?.waitingForFigure, !waiting.isEmpty else { return }
        run?.waitingForFigure = []
        for w in waiting {
            let drop = Drop(cue: w.cue.text, code: .notShown, hint: "\(w.figure) is not on the board; show it first, then mark it")
            logGuard("dropped a cue (\(drop.code.rawValue): \(drop.hint)): \(drop.cue)")
            noteDrawingProblem(drop.cue, "\(drop.code.rawValue): \(drop.hint)")
            noteAimed([drop])
            log(.cuesRead(tag: w.tag, kept: [], drops: [drop]))
        }
    }

    /// The addresses of the dropped cues that were read to their addresses and dropped after: kept for the reply they belong to, so
    /// the page counts a mark they reach as touched (`formats/figure.json` marks.ageing). A cue that was no cue, or not this room's to
    /// make, was never aimed at anything.
    func noteAimed(_ drops: [Drop]) {
        var addresses: [String] = []
        for drop in drops where drop.aimedAfterReading {
            addresses += CueReader.addresses(ofCue: drop.cue)
            // A show dropped as idle would have touched a note it names (`formats/figure.json` engine.note): the figure's own id
            // reaches the figure whole, and touches no mark of a figure that is no note.
            if drop.code == .again, drop.cue.hasPrefix("show "), let figure = CueReader.args(verb: "show", cue: drop.cue)["figure"]?.stringValue {
                addresses.append(figure)
            }
        }
        guard !addresses.isEmpty else { return }
        teacherAimed[teacherRepliesHeard + 1, default: []].append(contentsOf: addresses)
    }

    /// The figures on the board as they will be once every cue sent or waiting is drawn: the page's latest report, then the cues
    /// published after it (less tags the page never performed), waiting for their word, and this reply's so far. Nil before
    /// the page's first report.
    func figuresOnBoard() -> Set<String>? {
        guard let report = boardReportLatest else { return nil }
        // A scene's members are on the board with it: an address may name one before its colon (`formats/cues.json` reading.shown).
        var on = Set(report.figures.filter { $0.gone != true }.flatMap { [$0.id] + ($0.members ?? []) })
        var drawings = interviewerDrawings.filter { $0.id > report.through && !cueSeqsFailed.contains($0.id) }.map(\.drawing)
            + heldDrawings.map(\.drawing)
        if let u = utterance { for chunk in u.chunks { drawings += chunk.drawings[chunk.drawingsShown...].map(\.drawing) } }
        drawings += run?.drawings.map(\.drawing) ?? []
        for case .cues(let tag) in drawings {
            for cue in tag.cues {
                switch CueFigures.cleared(cue) {
                case .all?: on = []
                case .one(let id)?:
                    on.remove(id)
                    on.subtract(membersReported(of: id))
                case nil: break
                }
                on.formUnion(madeFigures(cue))
            }
        }
        return on
    }

    /// The members of a scene on the page's last report: they leave the board with it.
    func membersReported(of id: String) -> [String] {
        boardReportLatest?.figures.first { $0.id == id }?.members ?? []
    }

    /// The figures a cue puts up that its text and the question's facts name: what it makes (`CueFigures.made`), and for a run the
    /// scene, whose id is the solution's, with the figures the run shows (`formats/board.schema.json` facts.runs shows), so a cue
    /// of the same reply may address a member before the page has reported it. A run the facts don't list puts up nothing here:
    /// the page refuses it and the model is told.
    func madeFigures(_ cue: Cue) -> [String] {
        if let made = CueFigures.made(cue) { return [made] }
        guard cue.verb == "run" else { return [] }
        let words = CueReader.spaced(cue.text)
        guard words.count >= 2 else { return [] }
        // Their own run: the one the page holds, on the test it was recorded on when the cue names none.
        if words[1] == "yours" {
            guard let held = yoursHeld, words.count < 4 || words[3] == held.test else { return [] }
            return [held.solution] + held.shows
        }
        guard let facts = config.board?.facts, let runs = facts["runs"]?.arrayValue else { return [] }
        // With no test named the page runs the test in view, the question's example (formats/cues.json run).
        let solution = words[1], test = words.count >= 4 ? words[3] : facts["example"]?["id"]?.stringValue
        guard let found = runs.first(where: { $0["solution"]?.stringValue == solution && $0["test"]?.stringValue == test })
        else { return [] }
        return [solution] + (found["shows"]?.arrayValue ?? []).compactMap(\.stringValue)
    }

    /// The run line of the page's last report, as given: the teacher may say a value it holds, the step's now and its next alike
    /// (`formats/cues.json` tag.checks typed-number).
    func runLineTexts() -> [String] {
        boardReportLatest?.run.map { [Self.clamped($0.text, to: Self.runMost)] } ?? []
    }

    /// The texts the question states values in: its statement, its examples and its stored facts (`formats/cues.json` tag.checks
    /// typed-number, read by reading.forms).
    func questionTexts() -> [String] {
        let d = config.dossier
        var texts = [d.statement] + d.examples.flatMap { [$0.input, $0.output, $0.explanation ?? ""] }
        if let facts = config.board?.facts { texts.append(facts.compactText) }
        return texts.filter { !$0.isEmpty }
    }

    /// The board's room for this session: Learn's is a lesson, the rest interviews.
    /// Help is in a help room until the solution is shown, then in a lesson (`formats/cues.json` rights.rooms.help).
    var boardRoom: BoardRoom { config.isHelp && solutionIsShown ? .lesson : CueRights.room(purpose: config.purpose) }

    /// Outside an interview, what the teacher has taught so far gives values too (`formats/cues.json` tag.checks typed-number):
    /// every line it said, the reply being read, the notes column's lines and what the board shows. A number said once in a lesson
    /// may go up later, in a note of its own. An interview gives only the learner's words and the question's.
    func taughtTexts() -> [String] {
        guard boardRoom != .interview else { return [] }
        let lines = transcript.filter { $0.speaker == .interviewer }.map(\.text)
        // The reply as said, without its tags: a cue's own words give nothing.
        let reply = (run?.raw ?? "").replacingOccurrences(of: #"\[[^\[\]]*\]"#, with: " ", options: .regularExpression)
        // The lesson's step titles too: a step's title can hold a number its stretch rounds (42.9 MB/s, said as about 43).
        // A written lesson's own words: its numbers are worked out in the lesson ("164 GB on disk"), and a note of one said as
        // "a hundred and sixty-four" was refused, so the sizing stretch put nothing on the board (13 Dec).
        let written = (walk?.outline.steps ?? []).compactMap(\.story).flatMap { [$0.frame] + $0.beats.flatMap { [$0.say, $0.note ?? ""] } }
        return lines + [reply] + lessonNoteLines.map(\.1) + [boardReportLatest?.text ?? ""] + (walk?.outline.steps.map(\.title) ?? []) + written
    }

    /// What the candidate said, each turn a text: a value in any form there is given (`formats/cues.json` tag.checks typed-number).
    func learnerTexts() -> [String] {
        transcript.filter { $0.speaker == .candidate }.map(\.text)
    }

    /// A drawing that didn't reach the board: told on the next turn, so it can draw it again, fixed, rather than talk about a
    /// picture nobody can see. An interviewer is told too (round three, R3): its reasons are about the cue's form and the room,
    /// never the question's content.
    /// `thinker` is the reason in words true for the thinker, where the voice's own speak of its reply.
    /// `fix` is the page's working cue, when it gave one; `seq` the drawing the page refused it in. Each model keeps the newest
    /// `drawingProblemsKept`.
    func noteDrawingProblem(_ tag: String, _ reason: String, thinker: String? = nil, fix: BoardFix? = nil, seq: Int? = nil) {
        guard config.usesCues else { return }
        drawingTrouble = Array((drawingTrouble + [DrawingProblem(cue: tag, reason: reason, fix: fix, seq: seq)]).suffix(Self.drawingProblemsKept))
        thinkerTrouble = Array((thinkerTrouble + [DrawingProblem(cue: tag, reason: thinker ?? reason, fix: fix, seq: seq)]).suffix(Self.drawingProblemsKept))
    }

    /// The drawing problems the voice is told next, as lines.
    var drawingProblems: [String] { drawingTrouble.map(\.line) }

    /// The board page refused a drawing the engine let through: the candidate erased what it
    /// marks, say. Told the same way as one refused here.
    public func drawingFailed(tag: String, reason: String) {
        guard started, !ended else { return }
        forgetPointNeverDrawn([tag])
        logGuard("the board refused a drawing (\(reason)): \(tag)")
        log(.boardRefused(cue: tag, reason: reason))
        noteDrawingProblem(tag, cueRefusal(tag, reason))
        publish()
    }

    /// The page refused a cue after its word was said, with its typed refusal: told with the page's fix, when it gave one. The
    /// pre-flight is there so this is rare; each is logged so it can be counted.
    public func drawingRefused(_ result: BoardResult, seq: Int) {
        guard started, !ended else { return }
        let reason = result.failure ?? "refused"
        forgetPointNeverDrawn([result.cue])
        logGuard("the board refused a drawing (\(reason)): \(result.cue)")
        log(.boardRefused(cue: result.cue, reason: reason))
        noteDrawingProblem(result.cue, cueRefusal(result.cue, reason), fix: result.fix, seq: seq)
        publish()
    }

    /// How a cue the page refused is told (`formats/cues.json` reading.shown): a show or put refused is remembered; a later cue on
    /// that figure is told as following it, since the figure never reached the board.
    func cueRefusal(_ text: String, _ reason: String) -> String {
        let verb = String(text.prefix { $0 != " " })
        let cue = Cue(verb: verb, text: text, args: CueReader.args(verb: verb, cue: text))
        if let made = CueFigures.made(cue) {
            refusedFigures[made] = reason
            return reason
        }
        guard let figure = CueFigures.named(cue).first(where: { refusedFigures[$0] != nil }), let why = refusedFigures[figure] else { return reason }
        return "not-shown: \(figure) never reached the board, since its show was refused (\(why)); show something that fits first"
    }

    /// Drawings tagged after the reply's last sentence. The words they go with are mostly the end
    /// of the reply ("Now another case. A deploy restarts the cache. Where do the opens go?"), so
    /// they go with the start of the third sentence from the end: shown now if it is already
    /// playing. Never before a sentence holding an earlier drawing, so they still appear in the
    /// order written.
    func attachTrailingDrawings(_ drawings: [PlacedDrawing]) {
        guard var u = utterance, !u.chunks.isEmpty else { return }
        let lastWithDrawing = u.chunks.lastIndex { !$0.drawings.isEmpty } ?? 0
        let k = max(u.chunks.count - 3, lastWithDrawing)
        // After the drawings already in that sentence, which may sit further in.
        let at = u.chunks[k].drawings.map(\.at).max() ?? 0
        u.chunks[k].drawings += drawings.map { PlacedDrawing(drawing: $0.drawing, at: at) }
        utterance = u
        run?.drawings = []
        showDueDrawings()
    }

    /// Puts on the board every drawing the voice has reached: all of them without audio output (a line is heard as it is
    /// shown), else by the playback's words heard so far. A drawing whose tag opens a sentence is reached when the sentence
    /// starts (its first word heard; the first sentence's as soon as the line is audible); one tagged after `n` of a sentence's
    /// words, when the `n`th is heard, so it lands as the next word is said. `completed`: the line played to its end.
    func showDueDrawings(completed: Bool = false) {
        guard var u = utterance, u.chunks.contains(where: { $0.drawingsShown < $0.drawings.count }) else { return }
        let silent = deps.speechOutput == nil
        guard silent || completed || u.audibleAt != nil else { return }
        let heard = u.heardSpoken.spokenWords.count
        var before = 0
        for k in u.chunks.indices {
            let words = u.chunks[k].spoken.spokenWords.count
            let written = u.chunks[k].display.split(whereSeparator: \.isWhitespace).count
            while u.chunks[k].drawingsShown < u.chunks[k].drawings.count {
                let placed = u.chunks[k].drawings[u.chunks[k].drawingsShown]
                let reached = silent || completed
                    || Self.reached(placed.at, written: written, spoken: words, before: before, heard: heard, first: k == 0)
                guard reached else { break }
                put(placed.drawing)
                if Self.putsFigureUp(placed.drawing) { u.putFigure = true }
                walk?.shownParts.formUnion(Self.partsShown(placed.drawing))
                u.drawn.append(DrawnTag(tag: placed.drawing.tag, chunk: k, at: placed.at))
                u.chunks[k].drawingsShown += 1
            }
            before += words
        }
        utterance = u
        // A sketch whose figure came before its word goes up now that its cue is drawn.
        if !draws.isEmpty { sendReadyDraws() }
    }

    /// Whether the voice has reached a tag that sat after `at` of a sentence's `written` words.
    /// The sentence as spoken may have more or fewer words ("O(n)" says "O of n"), so the place
    /// is scaled to it.
    static func reached(_ at: Int, written: Int, spoken: Int, before: Int, heard: Int, first: Bool) -> Bool {
        guard at > 0, spoken > 0 else { return heard > before || (heard == before && (first || spoken == 0)) }
        let place = min(spoken, max(1, Int((Double(at) * Double(spoken) / Double(max(written, 1))).rounded())))
        return heard >= before + place
    }

    /// One drawing onto the board: published for the room, and into the log. A drawing with a try whose run the page does not hold
    /// yet waits up to 1.5 seconds for it, and the drawings after it wait behind it, so they reach the page in order
    /// (`formats/cues.json` reading.notRun).
    func put(_ drawing: BoardDrawing) {
        heldDrawings.append((drawing, now + Self.recordHold, now))
        releaseHeldDrawings(publishing: false)
    }

    /// Until when a held drawing still waits: for a try's run, up to its hold; for its pre-flight, a short while after its word,
    /// or the repair's deadline. Nil when it waits for nothing.
    func holdUntil(_ held: (drawing: BoardDrawing, until: TimeInterval, at: TimeInterval)) -> TimeInterval? {
        guard case .cues(let tag) = held.drawing else { return nil }
        var until: TimeInterval?
        if tag.cues.contains(where: { $0.verb == "try" && tries[$0.text] == .asking }) { until = held.until }
        if let wait = preflightWait(tag, reachedAt: held.at) { until = max(until ?? wait, wait) }
        return until
    }

    /// The drawings held for a try, in order, as far as none waits for a run still being recorded: each try whose run the page
    /// holds goes, and one with no run is dropped with not-run, or told as the page's refusal when the page refused it.
    func releaseHeldDrawings(publishing: Bool = true) {
        var changed = false
        while let head = heldDrawings.first {
            if let until = holdUntil(head), now < until { break }
            heldDrawings.removeFirst()
            changed = true
            // Cues on a sketch still being drawn wait for it, apart: nothing else waits behind them.
            guard let tried = settleTries(head.drawing), let preflown = settlePreflight(tried), let settled = holdForDraws(preflown) else { continue }
            interviewerDrawings.append(InterviewerDrawing(id: interviewerDrawings.count + 1, at: elapsed, drawing: settled))
            // Lines pointed at in the code are no drawing on the board, for the report's timeline.
            if case .cues = settled { log(.interviewerDrew(tag: settled.tag)) }
            collectLessonNotes(settled)
        }
        if let head = heldDrawings.first, let until = holdUntil(head) {
            let clock = deps.clock
            Task { [weak self] in
                try? await clock.sleep(until: until)
                await self?.releaseHeldDrawings()
            }
        }
        if changed { sendReadyDraws() }
        if changed && publishing { publish() }
    }

    /// A drawing with each try settled: one whose run the page holds stays; one without is dropped and told. Nil when nothing is
    /// left of it.
    private func settleTries(_ drawing: BoardDrawing) -> BoardDrawing? {
        guard case .cues(let tag) = drawing, tag.cues.contains(where: { $0.verb == "try" }) else { return drawing }
        var kept: [Cue] = []
        for cue in tag.cues {
            guard cue.verb == "try", let state = tries[cue.text] else { kept.append(cue); continue }
            let why: String
            switch state {
            case .ready:
                kept.append(cue)
                continue
            case .refused(let reason):
                logGuard("the board refused a drawing (\(reason)): \(cue.text)")
                noteDrawingProblem(cue.text, reason)
                continue
            case .failed(let reason):
                why = reason
            case .asking:
                why = "its run was not ready in time"
            }
            let drop = Drop(cue: cue.text, code: .notRun, hint: why)
            logGuard("dropped a cue (\(drop.code.rawValue): \(drop.hint)): \(drop.cue)")
            noteDrawingProblem(drop.cue, "\(drop.code.rawValue): \(drop.hint)")
            noteAimed([drop])
            log(.cuesRead(tag: tag.text, kept: [], drops: [drop]))
        }
        return kept.isEmpty ? nil : .cues(CueTag(text: tag.text, cues: kept))
    }

    // MARK: - try

    /// The learner's last turn, which a try's numbers must be in (`formats/board.schema.json` now.turn).
    func lastLearnerTurn() -> String? {
        transcript.last { $0.speaker == .candidate }?.text
    }

    /// The code of the session's last code run and its language: what yours runs (`formats/figure.json` steps.yours).
    var lastCodeRun: (code: String, language: CodeLanguage)? {
        lastRunRecord.map { ($0.code, $0.result.language) }
    }

    /// Asks the page what a try cue will run, records it unless the page holds it, and sends it by the trace call; when that is
    /// done, a drawing waiting for it goes (`formats/cues.json` reading.notRun).
    func startTry(_ text: String) {
        guard let page = boardPage else {
            tries[text] = .failed("the board can't take a recorded run now")
            return
        }
        tries[text] = .asking
        // yours is the code of the run the models were last told of; a newer code run begun since makes it stale, and the
        // try's run of it is then not sent. The try waits its turn behind any recording on its way to the page.
        let dossier = config.dossier, recorder = deps.runRecorder, yours = lastCodeRun, generation = yoursToldGeneration
        onYoursChain { [weak self] in
            let current: @Sendable () async -> Bool = { [weak self] in await self?.yoursGeneration == generation }
            let state = await Self.tryRun(text, page: page, recorder: recorder, dossier: dossier, yours: yours, isCurrent: current)
            await self?.tryLanded(text, state)
        }
    }

    func tryLanded(_ text: String, _ state: TryRun) {
        guard !ended else { return }
        tries[text] = state
        if case .failed(let why) = state { logGuard("no run for \(text): \(why)") }
        releaseHeldDrawings()
    }

    /// One try's run (`formats/figure.json` engine.try): the args call, the recording, and the trace call.
    static func tryRun(_ text: String, page: BoardPageCall, recorder: (any RunRecorder)?, dossier: ProblemDossier,
                       yours: (code: String, language: CodeLanguage)?,
                       isCurrent: @Sendable () async -> Bool = { true }) async -> TryRun {
        guard let response = await page(.args(cue: text)), response.ok, let answer = response.args else {
            return .failed("the board did not say what it would run")
        }
        guard case .will(_, let solution, let test, let held, let named) = answer else {
            if case .refused(let result) = answer { return .refused(result.failure ?? "bad-target: the board refused it") }
            return .failed("the board did not say what it would run")
        }
        if held { return .ready }
        guard let recorder else { return .failed("there is no Python 3 on this Mac to record it") }
        // A class question's run is one of its tests, the constructor and every call (engine.try): never on given values.
        let names: [String]
        switch dossier.signature {
        case .function(let signature): names = signature.params.map(\.name)
        case .design:
            guard test != "given" else { return .failed("a class question is tried on its tests") }
            names = ["calls", "inputs"]
        }
        let approach = dossier.solutionLadder.first { $0.id == solution }
        let code: String
        if solution == "yours" {
            guard let yours else { return .failed("the learner's code has not run yet") }
            guard await recorder.canRecord(yours.language) else { return .failed("their code's language can't be recorded on this Mac") }
            code = yours.code
        } else if let python = approach?.referencePython ?? dossier.wrongApproaches.first(where: { $0.id == solution })?.referencePython {
            code = python
        } else {
            return .failed("\(solution) has no Python to run")
        }
        var args: [JSONValue] = [], expected: JSONValue?
        if test == "given" {
            let values = names.compactMap { named?[$0] }
            guard values.count == names.count else { return .failed("the board did not give every argument") }
            args = values
        } else {
            guard let stored = dossier.tests.first(where: { $0.id == test }) else { return .failed("\(test) is not one of the question's tests") }
            args = stored.args
            expected = stored.expected
        }
        let language = solution == "yours" ? yours?.language ?? .python : .python
        var requests = [RunRecordRequest(code: code, language: language, solution: solution, test: test, args: args, stops: solution == "yours")]
        // On given values, yours or a wrong idea says the right answer beside its own: the first solution's (engine.try).
        let right = test == "given" && approach == nil ? dossier.solutionLadder.first { $0.referencePython != nil } : nil
        if let right, let python = right.referencePython {
            requests.append(RunRecordRequest(code: python, solution: right.id, test: test, args: args, stops: false))
        }
        let outcomes = await recorder.record(requests, dossier: dossier)
        guard case .recorded(let trace, let actual)? = outcomes.first else {
            if case .refused(let code, _)? = outcomes.first { return .failed(notRunHint(code, ownSolution: approach != nil)) }
            return .failed("no run came of it")
        }
        if test == "given" {
            if approach != nil {
                guard let actual else { return .failed(notRunHint("error", ownSolution: true)) }
                expected = actual
            } else {
                guard outcomes.count > 1, case .recorded(_, let answer?) = outcomes[1] else { return .failed(notRunHint("error", ownSolution: true)) }
                if let actual, await recorder.accepts(actual, expected: answer, args: args, dossier: dossier) {
                    expected = actual
                } else {
                    expected = answer
                }
            }
        }
        guard let expected else { return .failed("no run came of it") }
        let run = BoardRequest.recordedRun(solution: solution, test: test, args: Dictionary(zip(names, args), uniquingKeysWith: { a, _ in a }),
                                           expected: expected, trace: trace)
        if solution == "yours", !(await isCurrent()) { return .failed("their code changed since the run it would show") }
        switch await page(.trace(run: run))?.held {
        case .holds?: return .ready
        case .refused(let code, _, let hint)?: return .failed("\(code): \(hint)")
        case nil: return .failed("the board did not take the run")
        }
    }

    /// reading.notRun's plain line for a recorder's refusal: the run is too long, too big or too deep to step; the question's own
    /// solution stops with an error on these values; or what the code holds that a run can't show.
    static func notRunHint(_ code: String, ownSolution: Bool) -> String {
        switch code {
        case "too-long", "too-big", "too-deep", "too-slow", "ranOut": return "the run is too long, too big or too deep to step"
        case "error":
            return ownSolution ? "the question's own solution stops with an error on these values, so they may be outside what the question allows"
                : "the code could not be loaded to run on these values"
        case "unsupported": return "it uses something a run can't show"
        default: return "no run came of it (\(code))"
        }
    }

    /// What the talker remembers saying: the words heard, with each tag it drew where it sat, so its
    /// history shows tags in the middle of sentences, as it is asked to write them. Tags reached
    /// past the last word heard follow it.
    static func lineWithTags(_ chunks: [Chunk], drawn: [DrawnTag], heardWords: Int) -> String {
        var out: [String] = []
        var count = 0
        var placed = Set<Int>()
        func tags(chunk k: Int, at i: Int, orLater: Bool = false) {
            for (n, t) in drawn.enumerated() where t.chunk == k && (t.at == i || orLater && t.at > i) && !placed.contains(n) {
                out.append(t.tag)
                placed.insert(n)
            }
        }
        outer: for (k, chunk) in chunks.enumerated() {
            let words = chunk.display.split(whereSeparator: \.isWhitespace).map(String.init)
            for (i, word) in words.enumerated() {
                tags(chunk: k, at: i)
                guard count < heardWords else { break outer }
                out.append(word)
                count += 1
            }
            tags(chunk: k, at: words.count, orLater: true)
        }
        for (n, t) in drawn.enumerated() where !placed.contains(n) { out.append(t.tag) }
        return out.joined(separator: " ")
    }
}
