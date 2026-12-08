import Foundation

/// The session as the report model reads it, with an id on everything it may cite, and the same ids
/// resolved back to the words. The report cites ids and the app copies the words, so every quote is exactly what was said or written: nothing is
/// matched with tolerance, and a citation that names nothing shown is dropped.
///
/// - The candidate's lines: each turn is split into sentences (the system's sentence boundaries,
///   which know no particular language), and a sentence longer than `maxPiece` characters into
///   pieces at word boundaries. Pieces are numbered T1, T2 … through the whole transcript. The
///   interviewer's lines and events carry no id: they are context, never the candidate's evidence.
/// - Code: each snapshot shown is C1, C2 …, and its lines keep the numbers the listing prints.
///   A citation is `C2:14`, `C2:14-18`, or in a project `C2:<file>:14-18`.
///
/// One structure prints the session and resolves the citations, so the two can't drift apart.
public struct SessionIndex: Sendable {
    /// One numbered piece of a candidate's turn.
    struct Piece: Sendable {
        var entry: Int
        var range: Range<String.Index>
        /// Consecutive candidate turns with nothing else shown between them share a run.
        var run: Int
    }

    /// A line of the transcript as shown.
    enum Shown: Sendable {
        case candidate(entry: Int, pieces: [Int])
        case other(String)
    }

    struct Snapshot: Sendable {
        var at: TimeInterval
        var heading: String
        var lines: [ListingLine]
    }

    let transcript: [TranscriptEntry]
    let shown: [Shown]
    /// Piece n is id T(n+1).
    let pieces: [Piece]
    /// Snapshot k is id C(k+1).
    let snapshots: [Snapshot]

    /// A sentence longer than this is cut at word boundaries, so one id never stands for a whole
    /// unpunctuated minute of speech.
    static let maxPiece = 240
    /// The most transcript ids and code lines one citation may cover.
    static let maxTranscriptIDs = 4
    static let maxCodeLines = 8

    public init(_ input: ReportInput) {
        transcript = input.transcript
        let clock = DossierRenderer.clock
        var shown: [Shown] = []
        var pieces: [Piece] = []
        var run = 0
        var lastWasCandidate = false
        for (index, e) in input.transcript.enumerated() where !(e.speaker == .interviewer && e.text.isEmpty) {
            switch e.speaker {
            case .candidate:
                if !lastWasCandidate { run += 1 }
                let ids = Self.split(e.text).map { range -> Int in
                    pieces.append(Piece(entry: index, range: range, run: run))
                    return pieces.count - 1
                }
                shown.append(.candidate(entry: index, pieces: ids))
                lastWasCandidate = true
            case .interviewer:
                shown.append(.other("[\(clock(e.start))] Interviewer\(e.interrupted ? " (cut off)" : ""): \(e.text)"))
                lastWasCandidate = false
            case .event:
                shown.append(.other("[\(clock(e.start))] \(e.text)"))
                lastWasCandidate = false
            }
        }
        self.shown = shown
        self.pieces = pieces

        let d = input.config.dossier
        guard !d.isDesign else { snapshots = []; return }
        let switched = !(input.languageSwitches ?? []).isEmpty
        let picked = ReportGenerator.selectSnapshots(input.codeTimeline, limit: 5, keepLastOfEachLanguage: switched)
        snapshots = picked.enumerated().map { i, s in
            let label = i == picked.count - 1 ? "final code" : "code"
            let language = switched ? ", \(s.language(startingWith: input.config.language).displayName)" : ""
            return Snapshot(
                at: s.at, heading: "### C\(i + 1): \(label) at \(clock(s.at))\(language)",
                lines: TalkerTurnState.numberedLines(s.code, maxLines: 200, maxChars: 12_000))
        }
    }

    // MARK: - Splitting a turn

    /// A turn's sentences, each trimmed, a long one cut at word boundaries.
    static func split(_ text: String) -> [Range<String.Index>] {
        var sentences: [Range<String.Index>] = []
        text.enumerateSubstrings(in: text.startIndex..<text.endIndex, options: [.bySentences, .substringNotRequired]) { _, range, _, _ in
            if let trimmed = trim(range, in: text) { sentences.append(trimmed) }
        }
        if sentences.isEmpty, let whole = trim(text.startIndex..<text.endIndex, in: text) { sentences = [whole] }
        return sentences.flatMap { cut($0, in: text) }
    }

    static func trim(_ range: Range<String.Index>, in text: String) -> Range<String.Index>? {
        var lower = range.lowerBound, upper = range.upperBound
        while lower < upper, text[lower].isWhitespace { lower = text.index(after: lower) }
        while upper > lower, text[text.index(before: upper)].isWhitespace { upper = text.index(before: upper) }
        return lower < upper ? lower..<upper : nil
    }

    /// A range longer than `maxPiece` characters, as pieces that end on word boundaries. A word
    /// longer than the limit stays whole.
    static func cut(_ range: Range<String.Index>, in text: String) -> [Range<String.Index>] {
        guard text[range].count > maxPiece else { return [range] }
        var words: [Range<String.Index>] = []
        text.enumerateSubstrings(in: range, options: [.byWords, .substringNotRequired]) { _, word, _, _ in words.append(word) }
        guard !words.isEmpty else { return [range] }
        var pieces: [Range<String.Index>] = []
        var start = range.lowerBound
        var end = start
        for word in words {
            if end > start, text[start..<word.upperBound].count > maxPiece {
                if let piece = trim(start..<end, in: text) { pieces.append(piece) }
                start = word.lowerBound
            }
            end = word.upperBound
        }
        if let last = trim(start..<range.upperBound, in: text) { pieces.append(last) }
        return pieces
    }

    // MARK: - Printing

    /// How to cite, printed before the transcript: the forms `resolve` accepts and their limits,
    /// with one example of each built from this session's own ids, so the grammar and the caps are
    /// stated where they are enforced and no prompt has to repeat them. Only the kinds this session
    /// has: no code lines for a session with no code, and the file form when the code is a project.
    public func citingLines() -> [String] {
        var lines: [String] = []
        if !pieces.isEmpty {
            lines.append("- The candidate's lines: T<n> for one, T<n>-T<m> for a stretch of at most \(Self.maxTranscriptIDs) ids "
                + "with no interviewer line or event between them; for example T1.")
        }
        if let last = snapshots.last, let example = last.lines.first(where: { $0.number != nil }) {
            let k = snapshots.count
            if let path = example.path, let n = example.number {
                lines.append("- Code: C<k>:<file>:<line>, or C<k>:<file>:<first>-<last> for at most \(Self.maxCodeLines) lines "
                    + "the listing shows, with the file named as its header names it; for example C\(k):\(path):\(n).")
            } else if let n = example.number {
                lines.append("- Code: C<k>:<line>, or C<k>:<first>-<last> for at most \(Self.maxCodeLines) lines the listing shows; "
                    + "for example C\(k):\(n).")
            }
        }
        guard !lines.isEmpty else { return [] }
        return ["\n## How to cite", "Each citation is one id in one of these forms. Any other form, or a longer range, names nothing and is removed."]
            + lines
    }

    /// The transcript section's lines.
    public func transcriptLines() -> [String] {
        let clock = DossierRenderer.clock
        return shown.flatMap { line -> [String] in
            switch line {
            case .other(let text): return [text]
            case .candidate(let entry, let ids):
                return ["[\(clock(transcript[entry].start))] Candidate:"] + ids.map { "T\($0 + 1) \(text(of: $0))" }
            }
        }
    }

    /// The code timeline's lines: each snapshot's heading, then its listing.
    public func codeLines() -> [String] {
        snapshots.flatMap { [$0.heading] + $0.lines.map(\.rendered) }
    }

    var hasCode: Bool { !snapshots.isEmpty }

    func text(of piece: Int) -> String { String(transcript[pieces[piece].entry].text[pieces[piece].range]) }

    // MARK: - Resolving

    /// The words a citation names and the minute they were said or written; nil when it names
    /// nothing shown: an unknown id, a range too long or across speakers' turns, a line left out
    /// of the listing, or nothing at all.
    public func resolve(_ citation: String) -> (quote: String, minute: Double)? {
        let c = citation.trimmingCharacters(in: .whitespacesAndNewlines)
        guard let first = c.first else { return nil }
        switch first {
        case "T", "t": return resolveTranscript(String(c.dropFirst()))
        case "C", "c": return resolveCode(String(c.dropFirst()))
        default: return nil
        }
    }

    /// "14", "14-16" or "14-T16".
    private func resolveTranscript(_ rest: String) -> (quote: String, minute: Double)? {
        let ends = rest.split(separator: "-", omittingEmptySubsequences: false).map { $0.trimmingCharacters(in: .whitespaces) }
        guard (1...2).contains(ends.count), let a = Int(ends[0]) else { return nil }
        let b: Int
        if ends.count == 2 {
            let second = ends[1].first == "T" || ends[1].first == "t" ? String(ends[1].dropFirst()) : ends[1]
            guard let n = Int(second) else { return nil }
            b = n
        } else {
            b = a
        }
        guard a >= 1, b >= a, b <= pieces.count, b - a + 1 <= Self.maxTranscriptIDs else { return nil }
        let chosen = Array(pieces[(a - 1)...(b - 1)])
        guard Set(chosen.map(\.run)).count == 1 else { return nil }
        // Within one turn the words from the first piece to the last, exactly; turns joined by a line break.
        var parts: [String] = []
        var i = 0
        while i < chosen.count {
            let entry = chosen[i].entry
            var j = i
            while j + 1 < chosen.count, chosen[j + 1].entry == entry { j += 1 }
            let text = transcript[entry].text
            parts.append(String(text[chosen[i].range.lowerBound..<chosen[j].range.upperBound]))
            i = j + 1
        }
        return (parts.joined(separator: "\n"), transcript[chosen[0].entry].start / 60)
    }

    /// "2:14", "2:14-18" or "2:<file>:14-18" (the file is everything between the first colon and the last).
    private func resolveCode(_ rest: String) -> (quote: String, minute: Double)? {
        guard let firstColon = rest.firstIndex(of: ":"), let lastColon = rest.lastIndex(of: ":"),
              let k = Int(rest[..<firstColon].trimmingCharacters(in: .whitespaces)), snapshots.indices.contains(k - 1) else { return nil }
        let path: String? = firstColon == lastColon ? nil : String(rest[rest.index(after: firstColon)..<lastColon])
        let span = rest[rest.index(after: lastColon)...].split(separator: "-", omittingEmptySubsequences: false)
            .map { $0.trimmingCharacters(in: .whitespaces) }
        guard (1...2).contains(span.count), let a = Int(span[0]), let b = span.count == 2 ? Int(span[1]) : a,
              a >= 1, b >= a, b - a + 1 <= Self.maxCodeLines else { return nil }
        let snapshot = snapshots[k - 1]
        let byNumber = Dictionary(
            snapshot.lines.compactMap { line in line.number.map { ($0, line) } }.filter { $0.1.path == path },
            uniquingKeysWith: { first, _ in first })
        var texts: [String] = []
        for n in a...b {
            guard let line = byNumber[n] else { return nil }  // left out of the listing, or not there
            texts.append(line.text)
        }
        return (texts.joined(separator: "\n"), snapshot.at / 60)
    }
}

extension Report.DimensionAssessment {
    /// The evidence with words to show. A quote is filled whenever it is kept, so this leaves out
    /// nothing in practice; it guards the screens against an empty one.
    public var shownEvidence: [Report.EvidenceQuote] { evidence.filter { !$0.quote.trimmed.isEmpty } }
}

extension Report.EvidenceQuote {
    /// It cites lines of code, which are shown as code.
    public var isCode: Bool { cite.map { $0.trimmed.uppercased().hasPrefix("C") } ?? false }
}

extension Report {
    /// What resolving the citations found. Nil on a report from before quotes were checked.
    public struct QuoteCheck: Codable, Sendable, Hashable {
        public var checked: Int
        public var dropped: Int
        /// Dimensions left with no quote, whether they had none or lost theirs.
        public var dimensionsWithoutQuote: [RubricDimension]
        public init(checked: Int, dropped: Int, dimensionsWithoutQuote: [RubricDimension]) {
            self.checked = checked; self.dropped = dropped; self.dimensionsWithoutQuote = dimensionsWithoutQuote
        }
    }

    /// What the report screen and the exports say under a score that no quote backs.
    public static let noQuoteLine = "No quote from the session backs this score."

    /// The dimension had its quotes checked and none is left.
    public func lacksQuote(_ dimension: DimensionAssessment) -> Bool { quoteCheck != nil && dimension.evidence.isEmpty }

    /// The report with each piece of evidence's words copied from what it cites, and the minute
    /// from when they were said or written. Evidence whose citation names nothing shown, or that
    /// cites nothing, is removed and counted.
    public func citing(_ input: ReportInput) -> Report {
        let index = SessionIndex(input)
        var report = self
        var checked = 0, dropped = 0
        report.dimensions = dimensions.map { d in
            var d = d
            d.evidence = d.evidence.compactMap { e in
                checked += 1
                guard let cite = e.cite, let found = index.resolve(cite) else {
                    dropped += 1
                    return nil
                }
                var e = e
                e.quote = found.quote
                e.minute = found.minute
                return e
            }
            return d
        }
        report.quoteCheck = QuoteCheck(
            checked: checked, dropped: dropped, dimensionsWithoutQuote: report.dimensions.filter(\.evidence.isEmpty).map(\.dimension))
        return report
    }
}
