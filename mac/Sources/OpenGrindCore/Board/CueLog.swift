import Foundation

/// Every cue of a session as the new board saw it, one entry a cue in the order the reader read them: when, the
/// sentence it sits in, the reader's verdict, when its word was said, and what the page did with it. `opengrind simulate` writes
/// these as `cues.jsonl`, and the board replay tool puts a picture beside each.
public struct CueLogEntry: Codable, Sendable, Hashable {
    public enum Verdict: String, Codable, Sendable, Hashable {
        case accepted, refused
    }

    /// What the page did with an accepted cue.
    public struct Page: Codable, Sendable, Hashable {
        public var ok: Bool
        /// What it did, when it did it.
        public var did: String?
        /// Why not, as the page or the call put it: a refusal code of `formats/figure.json`, or a whole-call failure.
        public var code: String?
        public var hint: String?
        /// For a run or a step, the board's run line after its tag (`formats/board.schema.json` report.run): what the teacher's
        /// next turn is told this step did and the next will do.
        public var run: String?

        public init(ok: Bool, did: String? = nil, code: String? = nil, hint: String? = nil, run: String? = nil) {
            self.ok = ok; self.did = did; self.code = code; self.hint = hint; self.run = run
        }
    }

    /// 1, 2, … in the order read.
    public var order: Int
    /// Session seconds when the reader read the tag.
    public var t: TimeInterval
    /// The tag as the reply held it.
    public var tag: String
    /// The cue's text; empty when the whole tag could not be read.
    public var cue: String
    public var verb: String?
    public var reader: Verdict
    /// The reader's drop code and hint, for a refused cue.
    public var code: String?
    public var hint: String?
    /// The sentence of the reply the tag belongs to (the one it sits in, or opens), tags taken out.
    public var sentence: String?
    /// The whole line that was said, as heard.
    public var line: String?
    /// The learner's last message before the reply.
    public var learner: String?
    /// The drawing seq it was sent to the page as, once its word was said; nil for a cue never drawn (refused, or its line cut
    /// off before its word).
    public var seq: Int?
    /// Session seconds when its word was said.
    public var drawnAt: TimeInterval?
    /// Nil when it never reached the page, or the session ran with no page.
    public var page: Page?
    /// What the page's trial said before its sentence was spoken: the tag's verdict (ok, fixed, repair, dropped,
    /// none, stale, late), and for a cue it refused, "refused CODE, " before it; a repair's outcome after it. Nil with no trial.
    public var preflight: String?
    /// For a cue of a tag drawn in place of another: "fix of TAG", "repair of TAG" or "left of TAG".
    public var from: String?

    /// Whether the page refused it after its word was said: what the pre-flight is there to make rare.
    public var refusedLate: Bool { page?.ok == false && drawnAt != nil }
}

/// What the page answered for one tag of cues, by seq.
public enum CuePageOutcome: Sendable, Hashable {
    /// run is the report's run line after the tag, when a run is on the board.
    case performed([BoardResult], run: String? = nil)
    /// The call failed or the page refused the whole tag: "<code>: <hint>".
    case whole(String)
}

public enum CueLog {
    /// The entries of a session from its events (the reader's `cuesRead`, the talker's replies, the transcript), the drawings it
    /// published and the page's answers by seq.
    public static func entries(
        events: [SessionEvent], drawings: [InterviewerDrawing], page: [Int: CuePageOutcome] = [:]
    ) -> [CueLogEntry] {
        var out: [CueLogEntry] = []
        var learner: String?
        // The reads whose kept cues are still to be matched to a published drawing, with their entries' places in `out`.
        var reads: [(tag: String, kept: [String], entries: Range<Int>)] = []
        // Each tag's latest entries, and the tags drawn in place of another, with where they came from.
        var latest: [String: Range<Int>] = [:]
        var derived: [String: (from: String, original: String)] = [:]
        let replies = events.compactMap { event -> (t: TimeInterval, record: TalkerReplyRecord)? in
            if case .talkerReply(let record) = event.kind { return (event.t, record) }
            return nil
        }
        for event in events {
            switch event.kind {
            case .transcript(let entry) where entry.speaker == .candidate && !entry.text.isEmpty:
                learner = entry.text
            case .cuesRead(let tag, let kept, let drops):
                let reply = replies.first { $0.t >= event.t - 1e-9 && $0.record.raw.contains(tag) }?.record
                let sentence = reply.flatMap { sentence(around: tag, in: $0.raw) }
                func entry(_ cue: String, _ verdict: CueLogEntry.Verdict, _ drop: Drop?) -> CueLogEntry {
                    CueLogEntry(
                        order: out.count + 1, t: event.t, tag: tag, cue: cue, verb: verb(of: cue), reader: verdict,
                        code: drop?.code.rawValue, hint: drop?.hint, sentence: sentence, line: reply?.spoken, learner: learner)
                }
                // In the order the tag wrote them: kept cues and drops are each in written order, so interleave by position.
                let positions = (kept.map { ($0, nil as Drop?) } + drops.map { ($0.cue, $0 as Drop?) })
                    .sorted { (tag.range(of: $0.0)?.lowerBound ?? tag.endIndex) < (tag.range(of: $1.0)?.lowerBound ?? tag.endIndex) }
                let first = out.count
                for (cue, drop) in positions { out.append(entry(cue, drop == nil ? .accepted : .refused, drop)) }
                if let d = derived[tag] {
                    let original = latest[d.original]?.first.map { out[$0] }
                    for i in first..<out.count {
                        out[i].from = d.from
                        out[i].sentence = out[i].sentence ?? original?.sentence
                        out[i].line = out[i].line ?? original?.line
                        out[i].learner = original?.learner ?? out[i].learner
                    }
                }
                latest[tag] = first..<out.count
                if !kept.isEmpty { reads.append((tag, kept, first..<out.count)) }
            case .boardTrial(let tag, let verdict, _, let refused, let into):
                if let into, derived[into] == nil { derived[into] = (verdict == "fixed" ? "fix of \(tag)" : "left of \(tag)", tag) }
                guard let range = latest[tag] else { break }
                for i in range where out[i].reader == .accepted && out[i].preflight == nil {
                    let code = refused.first { $0.hasPrefix(out[i].cue + ": ") }.map { String($0.dropFirst(out[i].cue.count + 2)) }
                    out[i].preflight = code.map { "refused \($0), \(verdict)" } ?? verdict
                }
            case .boardSwap(let tag, _, _, let into):
                derived[into] = ("fix of \(tag)", tag)
            case .boardRepair(let tag, let result, _, let into, _, _, _):
                if let range = latest[tag] {
                    for i in range where out[i].reader == .accepted { out[i].preflight = (out[i].preflight ?? "repair") + ": " + result }
                }
                if let into, derived[into] == nil { derived[into] = (result == "drawn" ? "repair of \(tag)" : "left of \(tag)", tag) }
            default:
                break
            }
        }
        for drawing in drawings.sorted(by: { $0.id < $1.id }) {
            guard case .cues(let tag) = drawing.drawing else { continue }
            let texts = tag.cues.map(\.text)
            guard let k = reads.firstIndex(where: { $0.tag == tag.text && $0.kept == texts }) else { continue }
            let read = reads.remove(at: k)
            for i in read.entries where out[i].reader == .accepted {
                out[i].seq = drawing.id
                out[i].drawnAt = drawing.at
                out[i].page = pageEntry(page[drawing.id], cue: out[i].cue)
            }
        }
        return out
    }

    private static func pageEntry(_ outcome: CuePageOutcome?, cue: String) -> CueLogEntry.Page? {
        switch outcome {
        case nil:
            return nil
        case .whole(let reason):
            let (code, hint) = split(reason)
            return CueLogEntry.Page(ok: false, code: code, hint: hint)
        case .performed(let results, let run):
            guard let result = results.first(where: { $0.cue == cue }) else { return nil }
            let walks = ["run", "step"].contains(verb(of: cue) ?? "")
            return CueLogEntry.Page(ok: result.ok, did: result.did, code: result.code, hint: result.hint, run: walks ? run : nil)
        }
    }

    private static func split(_ reason: String) -> (String, String?) {
        guard let colon = reason.range(of: ": ") else { return (reason, nil) }
        return (String(reason[..<colon.lowerBound]), String(reason[colon.upperBound...]))
    }

    static func verb(of cue: String) -> String? {
        cue.split(separator: " ").first.map(String.init)
    }

    /// The sentence of `raw` a tag belongs to: the one it sits in, or the one it opens. A tag after the reply's last sentence
    /// belongs to that sentence. Every `[…]` tag is taken out of the result.
    public static func sentence(around tag: String, in raw: String) -> String? {
        guard let range = raw.range(of: tag) else { return nil }
        let before = raw[..<range.lowerBound]
        let after = raw[range.upperBound...]
        let start = lastBoundary(in: before).map { before.index(after: $0) } ?? raw.startIndex
        let end = firstBoundary(in: after).map { after.index(after: $0) } ?? raw.endIndex
        let sentence = clean(String(raw[start..<end]))
        if !sentence.isEmpty { return sentence }
        // Nothing after the tag: the sentence before it.
        let earlier = clean(String(before))
        guard !earlier.isEmpty else { return nil }
        let head = earlier.dropLast()
        let from = lastBoundary(in: head).map { head.index(after: $0) } ?? earlier.startIndex
        return clean(String(earlier[from...]))
    }

    private static func isBoundary(_ c: Character, next: Character?) -> Bool {
        if c == "\n" { return true }
        guard ".?!".contains(c) else { return false }
        return next == nil || next!.isWhitespace || next == "["
    }

    private static func lastBoundary(in text: Substring) -> String.Index? {
        var i = text.endIndex
        while i > text.startIndex {
            let j = text.index(before: i)
            let next = i < text.endIndex ? text[i] : nil
            if isBoundary(text[j], next: next) { return j }
            i = j
        }
        return nil
    }

    private static func firstBoundary(in text: Substring) -> String.Index? {
        var i = text.startIndex
        while i < text.endIndex {
            let n = text.index(after: i)
            if isBoundary(text[i], next: n < text.endIndex ? text[n] : nil) { return i }
            i = n
        }
        return nil
    }

    private static func clean(_ text: String) -> String {
        text.replacingOccurrences(of: #"\[[^\]]*\]"#, with: "", options: .regularExpression)
            .replacingOccurrences(of: #"\s+"#, with: " ", options: .regularExpression)
            .trimmingCharacters(in: .whitespaces)
    }
}
