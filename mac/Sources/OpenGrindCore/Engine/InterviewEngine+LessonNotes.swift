import Foundation

/// A notes fallback call not landed yet: the step its line goes under (from 0), and whether its line was heard (nil while it
/// plays).
struct NoteAsk: Sendable {
    var step: Int?
    var heard: Bool?
}

/// Say it, write it: in a lesson each teaching reply leaves its point on the board as one short line in the notes column, a
/// note with no name (`formats/cues.json` verbs.note). The teacher writes it in its reply. When a reply that explains wrote
/// none, the app writes one: a small call to the talker's own model at low effort with the reply's words, asked as the reply
/// finishes streaming, so it runs while the line plays and never holds up speech. Its line goes up through the cue path, as the
/// teacher's would, as soon as it lands: while the line plays, as the sentence being heard comes; after it, at once.
extension InterviewEngine {
    /// A lesson whose board takes notes: Learn (walkthrough or Socratic, not help) with board data.
    var writesLessonNotes: Bool {
        settings.lessonNotes.enabled && config.purpose == .learn && config.usesCues
    }

    /// The words of a note with no name, which goes to the notes column; nil for any other cue.
    static func columnNoteWords(_ cue: Cue) -> String? {
        guard cue.verb == "note", cue.args["named"] == nil else { return nil }
        return cue.args["words"]?.stringValue
    }

    /// A reply finished streaming: when it explains (its sentences that aren't questions hold `minWords` words), its note is
    /// logged, or the fallback is asked for one. The opening (a greeting and the problem), the goodbye, a reply that ends the
    /// lesson and a stock line write nothing.
    func askLessonNote(for r: TalkerRun) {
        guard writesLessonNotes, let u = utterance, r.utteranceID == u.id, !r.carriesIntro, !r.endRequested,
              !r.directives.contains(.closeLesson)
        else { return }
        let explained = u.chunks.filter { !Self.endsOnAQuestion($0.display) }
        guard explained.map({ $0.spoken.spokenWords.count }).reduce(0, +) >= settings.lessonNotes.minWords else { return }
        let step = u.step ?? walk?.current
        if let note = Self.columnNote(in: u) {
            log(.lessonNote(step: step.map { $0 + 1 }, by: "teacher", text: note))
            return
        }
        // A stretch of the code walk points at its lines in the editor: the code is its note, and one is optional there.
        if Self.pointsAtCode(u) { return }
        let said = explained.map(\.display).joined(separator: " ")
        let title = step.flatMap { walk?.outline.steps.indices.contains($0) == true ? walk?.outline.steps[$0].title : nil }
        let n = settings.lessonNotes
        guard let system = try? PromptLibrary.part("lesson-note", values: [
                  "MOST_WORDS": String(n.mostWords), "MOST_CHARACTERS": String(Self.noteMost),
              ]),
              let message = try? PromptLibrary.part("lesson-note-said", values: [
                  "STEP": title ?? Self.noStepTitle, "SAID": said,
                  "WRITTEN": stepNoteLines(step).suffix(Self.notesShown).map { "- " + $0 }.joined(separator: "\n"),
              ])
        else { return }
        let request = ChatRequest(model: settings.talkerModel, system: [SystemBlock(system)], messages: [.user(message)],
                                  maxTokens: n.maxTokens, thinking: .disabled, effort: n.effort, purpose: .lessonNote)
        noteAsks[u.id] = NoteAsk(step: step)
        let model = deps.talker
        let id = u.id
        Task { [weak self] in
            let result: Result<ChatCompletion, Error>
            do { result = .success(try await model.complete(request)) } catch { result = .failure(error) }
            await self?.lessonNoteLanded(id, said: said, result)
        }
    }

    /// The first note with no name among a line's drawings: what the teacher wrote for the notes column. A note whose sentence the
    /// length cap cut is not among them, so its stretch gets the fallback's.
    static func columnNote(in u: Utterance) -> String? {
        for chunk in u.chunks {
            for placed in chunk.drawings {
                guard case .cues(let tag) = placed.drawing else { continue }
                if let words = tag.cues.lazy.compactMap(columnNoteWords).first { return words }
            }
        }
        return nil
    }

    /// Whether a line names lines of the code with a `[CODE …]` tag.
    static func pointsAtCode(_ u: Utterance) -> Bool {
        u.chunks.contains { chunk in
            chunk.drawings.contains { placed in
                if case .code = placed.drawing { return true }
                return false
            }
        }
    }

    /// The step's lines the call is shown, the newest, so it doesn't write one again. A judged lesson's opening wrote 30.
    static let notesShown = 12

    /// The column's lines under step `step` (from 0; nil outside a walkthrough), in order.
    func stepNoteLines(_ step: Int?) -> [String] {
        lessonNoteLines.filter { $0.step == step }.map(\.text)
    }

    /// A line the column already holds, compared as words: case, spacing and closing punctuation never count. A judged lesson's
    /// column had 12 of its 85 lines twice.
    func columnHolds(_ line: String) -> Bool {
        let key = Self.lineKey(line)
        return lessonNoteLines.contains { Self.lineKey($0.text) == key }
    }

    static func lineKey(_ line: String) -> String {
        line.lowercased().split(whereSeparator: \.isWhitespace).joined(separator: " ")
            .trimmingCharacters(in: .punctuationCharacters.union(.whitespaces))
    }

    /// What the call is told for a lesson with no set steps.
    static let noStepTitle = "(a lesson without set steps)"

    /// A line was heard, some of it or none: a call for its note learns whether to put it up.
    func lessonLineEnded(_ id: UUID, heard: Bool) {
        guard noteAsks[id] != nil else { return }
        noteAsks[id]?.heard = heard
    }

    /// The fallback answered: its line goes up through the cue reader with the reply's words given, as the teacher's own
    /// note would, unless the line was cut before a word of it was heard. Logged as a model call and as the reply's note.
    func lessonNoteLanded(_ id: UUID, said: String, _ result: Result<ChatCompletion, Error>) {
        guard let ask = noteAsks.removeValue(forKey: id) else { return }
        let number = ask.step.map { $0 + 1 }
        guard case .success(let completion) = result else {
            log(.lessonNote(step: number, by: "failed", text: nil))
            return
        }
        usage.record(completion.usage, model: completion.model, purpose: .lessonNote)
        log(.modelCall(purpose: .lessonNote, model: completion.model, usage: completion.usage, stopReason: completion.stopReason,
                       timeToFirstToken: completion.timeToFirstToken, totalTime: completion.totalTime))
        guard !ended else { return }
        // An answer cut off at the token limit with no closed note tag is reasoning that never reached its line.
        let cut = completion.stopReason == .maxTokens && !completion.text.contains(Self.noteClose)
        guard !cut, let line = Self.noteLine(completion.text) else {
            let none = Self.saysNone(completion.text)
            if !none { logGuard("the notes fallback's answer is no line for the board: \(completion.text)") }
            log(.lessonNote(step: number, by: none ? "none" : "failed", text: nil))
            return
        }
        if ask.heard == false {
            log(.lessonNote(step: number, by: "unheard", text: line))
            return
        }
        if columnHolds(line) {
            log(.lessonNote(step: number, by: "repeat", text: line))
            return
        }
        // No sentence: a line summing up the reply is mostly its words, which the echo check is there to refuse.
        let inner = "\(BoardDrawing.tagWord) note \"\(line)\""
        let read = readCues(inner, sentence: "", counts: CueCounts(), alsoSaid: [said])
        guard read.drops.isEmpty, let tag = read.tag, !tag.cues.isEmpty else {
            let why = read.drops.map { "\($0.code.rawValue): \($0.hint)" }.joined(separator: "; ")
            logGuard("the notes fallback's line was refused (\(why)): \(line)")
            log(.cuesRead(tag: "[\(inner)]", kept: [], drops: read.drops))
            log(.lessonNote(step: number, by: "failed", text: line))
            return
        }
        log(.cuesRead(tag: tag.text, kept: tag.cues.map(\.text), drops: []))
        log(.lessonNote(step: number, by: "fallback", text: line))
        if var u = utterance, u.id == id {
            // Into the sentence being heard, so it goes up as that sentence comes (at once if it is already sounding).
            let heard = u.heardSpoken.spokenWords.count
            var k = u.chunks.count - 1, before = 0
            for (i, chunk) in u.chunks.enumerated() {
                let words = chunk.spoken.spokenWords.count
                if heard < before + words { k = i; break }
                before += words
            }
            guard k >= 0 else { return }
            u.chunks[k].drawings.append(PlacedDrawing(drawing: .cues(tag), at: 0))
            utterance = u
            showDueDrawings()
        } else {
            put(.cues(tag))
        }
        publish()
    }

    /// The fallback's answer as a line for the board: its first line without quotes, brackets or a closing full stop, 2 to
    /// 12 words and at most `noteMost` characters; nil for "none", for a line about the rules (a judged lesson's fallback
    /// answered "Need sum with working, ≤8 words, ≤60 chars"), or anything else.
    static func noteLine(_ answer: String) -> String? {
        noteCandidates(answer).lazy.compactMap(cleanNote).first
    }

    /// What the answer offers as its line, best first: the last `<note>…</note>` it holds, else its lines from the last up. A
    /// judged lesson's writer had reasoned aloud first ("Under 8 words …"), and its first line was the reasoning.
    static func noteCandidates(_ answer: String) -> [String] {
        if let open = answer.range(of: noteOpen, options: .backwards),
           let close = answer.range(of: noteClose, range: open.upperBound..<answer.endIndex) {
            return [String(answer[open.upperBound..<close.lowerBound]).trimmingCharacters(in: .whitespacesAndNewlines)]
        }
        return answer.split(whereSeparator: \.isNewline).map(String.init).reversed()
    }

    /// The wrapper the answer is asked to put its line in (`lesson-note.md`).
    static let noteOpen = "<note>"
    static let noteClose = "</note>"

    /// One candidate as a line for the board, or nil.
    static func cleanNote(_ candidate: String) -> String? {
        var line = candidate
        line = line.replacingOccurrences(of: "\"", with: "").replacingOccurrences(of: "[", with: "")
            .replacingOccurrences(of: "]", with: "").replacingOccurrences(of: "`", with: "")
        line = line.trimmingCharacters(in: .whitespaces)
        if line.hasPrefix("- ") { line = String(line.dropFirst(2)) }
        while line.hasSuffix(".") { line.removeLast() }
        line = line.trimmingCharacters(in: .whitespaces)
        let words = line.split(whereSeparator: \.isWhitespace)
        guard line.lowercased() != "none", (2...12).contains(words.count), line.count <= noteMost, !echoesRules(line) else { return nil }
        return line
    }

    /// A line that talks about its own length or the rules it was given, not about the lesson.
    static func echoesRules(_ line: String) -> Bool {
        let l = line.lowercased()
        if ["≤", "<=", "char", "word limit", "notes column", "final answer"].contains(where: l.contains) { return true }
        return l.range(of: #"\b\d+\s*words?\b"#, options: .regularExpression) != nil
    }

    /// The most characters a note's text holds: `formats/figure.json`'s words token.
    static let noteMost = 60

    /// The fallback answered that nothing is worth a line.
    static func saysNone(_ answer: String) -> Bool {
        guard let last = noteCandidates(answer).first(where: { !$0.trimmingCharacters(in: .whitespaces).isEmpty }) else { return false }
        return last.trimmingCharacters(in: .whitespacesAndNewlines.union(.punctuationCharacters)).lowercased() == "none"
    }

    /// A drawing went on the board: its notes with no name are the notes column's lines, kept with the step being heard.
    func collectLessonNotes(_ drawing: BoardDrawing) {
        guard config.purpose == .learn, case .cues(let tag) = drawing else { return }
        let step = utterance?.step ?? walk?.current
        for cue in tag.cues {
            guard let words = Self.columnNoteWords(cue) else { continue }
            // As the page's column keeps it (`formats/figure.json` engine.column): a line the step's group holds already, or the
            // line just before, is that note again, case, spacing and closing marks aside.
            let key = Self.sameNote(words)
            if lessonNoteLines.last.map({ Self.sameNote($0.1) == key }) == true
                || lessonNoteLines.contains(where: { $0.0 == step && Self.sameNote($0.1) == key }) { continue }
            lessonNoteLines.append((step, words))
        }
    }

    /// A column line as a repeat is compared: lowercased, its spaces one, its closing marks off.
    static func sameNote(_ line: String) -> String {
        line.lowercased().replacingOccurrences(of: #"\s+"#, with: " ", options: .regularExpression)
            .replacingOccurrences(of: #"[\s.,;:!?…]+$"#, with: "", options: .regularExpression)
            .trimmingCharacters(in: .whitespaces)
    }

    /// The notes column for the summary: the lines grouped by the step they went up in, in order; a lesson without steps is
    /// one group with no title. Nil when no note went up.
    var lessonNotesForReport: [LessonNotes]? {
        guard !lessonNoteLines.isEmpty else { return nil }
        var groups: [LessonNotes] = []
        for (step, text) in lessonNoteLines {
            let number = step.map { $0 + 1 }
            if let group = groups.last, group.step == number {
                groups[groups.count - 1].lines.append(text)
            } else {
                let title = step.flatMap { walk?.outline.steps.indices.contains($0) == true ? walk?.outline.steps[$0].title : nil }
                groups.append(LessonNotes(step: number, title: title, lines: [text]))
            }
        }
        return groups
    }
}
