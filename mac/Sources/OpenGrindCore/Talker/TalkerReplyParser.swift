import Foundation

/// Tags the talker may put at the start of a reply.
public enum ControlTag: String, Sendable, Hashable, Codable, CaseIterable {
    case wait = "WAIT"
    case toCoding = "TO_CODING"
    case toTesting = "TO_TESTING"
    case toFollowUps = "TO_FOLLOWUPS"
    case toWrapUp = "TO_WRAPUP"
    case end = "END"
    case needThinker = "NEED_THINKER"
    /// A walkthrough with code: the learner writes it themselves from here (`InterviewEngine.beginYourTurn`).
    case yourTurn = "YOUR_TURN"

    /// The phase a `TO_*` tag asks for.
    public var targetPhase: Phase? {
        switch self {
        case .toCoding: .coding
        case .toTesting: .testing
        case .toFollowUps: .followUps
        case .toWrapUp: .wrapUp
        case .wait, .end, .needThinker, .yourTurn: nil
        }
    }

    public var literal: String { "[\(rawValue)]" }

    /// The tag as a prompt of this format writes it: a system design interview has no coding or
    /// testing to move to, so it says what it is moving to. They read as the same tags.
    public func literal(for format: SessionFormat) -> String {
        guard format == .systemDesign else { return literal }
        switch self {
        case .toCoding: return "[TO_DESIGN]"
        case .toTesting: return "[TO_DEEP_DIVE]"
        case .toFollowUps: return "[TO_TRADEOFFS]"
        default: return literal
        }
    }

    private static let designAliases: [String: ControlTag] = [
        "TODESIGN": .toCoding, "TODEEPDIVE": .toTesting, "TOTRADEOFFS": .toFollowUps,
    ]

    /// Reads a tag the way a model may misspell it: any case, with spaces, hyphens or extra
    /// underscores ("to coding", "TO-FOLLOW-UPS", "To_Wrap_Up"). Only letters are compared.
    public init?(loose text: String) {
        let key = String(text.uppercased().filter(\.isLetter))
        guard let tag = Self.allCases.first(where: { $0.rawValue.filter(\.isLetter) == key }) ?? Self.designAliases[key] else { return nil }
        self = tag
    }
}

/// Parses the talker's streamed reply into control tags and speakable sentences.
///
/// - A tag at the very start (after whitespace) is the reply's control tag. Misspellings
///   ("[to coding]") count, so a small model's intent isn't lost. The only other tag the engine
///   acts on is an `[END]` later in the reply (`.lateEnd`): a small model writes it after its
///   goodbye, and refusing it kept an interview going 11 minutes past its wrap-up (18 Nov). An
///   `[END]` glued to a word ("Thanks[END]") stays a stray, as every tag there does.
/// - Any other tag-like bracket group, anywhere, is a stray: removed from speech, reported as
///   `.strayTag` for the log, and never acted on. One local reply had 27 tags. Tag-like means
///   a control tag (however spelled), a group that starts with one ("[WAIT — they're
///   thinking]", "[wait, they're still going]"), or a capitalised label ("[NOTE]", "[PHASE:
///   CODING]", "[NOTE: they haven't described an approach yet]"). After a letter or digit only
///   the first two count, so `dp[MAX_N]` and `nums[i]` stay code.
/// - A `[BOARD …]` group anywhere is a drawing (`BoardDrawing`), reported as `.board` just before the
///   sentence it sits in, with how many of its words come first, or before the next sentence when
///   it follows a finished one, so the drawing can appear as the voice reaches the word after it. Tags after the last sentence come last. It is never spoken, never ends a
///   sentence and doesn't take the place of the opening control tag. A `[CODE …]` group (`CodeLines`) is read the same way,
///   so the lines it names are marked as the voice reaches them.
/// - A walkthrough's step tag (`[STEP 4]`, `LessonOutline.tag`) before the reply's first words, board and control tags aside,
///   is reported as `.step`. It is not a `ControlTag`: it carries a number. One written late, within or just after the first
///   sentence ("Now one request through every box. [STEP 9]"), still opens its step, as if it stood first: dropped, the step
///   never showed in the list (round one of the walkthrough simulations). So does one further on that follows a finished
///   sentence: a reply that closes one step in two or three sentences and then opens the next lost the new step, its board
///   and its frame (story lessons of 13 Dec, six times in two lessons). Inside a later sentence, or a second one, it is a stray.
/// - Short bracketed stage directions ("[laughs]", "[pause]") are dropped silently.
/// - A model's own markup tag ("</think>", "</you>") is a stray too, wherever it stands (`markupTag`): the words around it are
///   said. Inline code, comparisons (`a < b`) and generics (`Map<K, V>`) stay.
/// - Fenced code blocks are dropped: the interviewer never reads code aloud.
/// - An unclosed tag-like bracket at the end of the stream (a reply cut by the token cap in
///   the middle of "[TO_COD") is dropped too.
/// - Everything else goes through a streaming `SentenceSegmenter`.
public struct TalkerReplyParser: Sendable {
    public enum Output: Sendable, Hashable {
        case tag(ControlTag)
        /// A tag-like bracket group that wasn't at the start, as written. Never spoken.
        case strayTag(String)
        /// An `[END]` that wasn't at the start, as written. Never spoken; the engine ends the interview
        /// after the reply if its guards allow, and the words around it are still said.
        case lateEnd(String)
        case sentence(String)
        /// A `[BOARD …]` tag's contents as written ("BOARD show a"), for the cue reader, or a `[CODE …]` tag's ("CODE 4-9").
        /// Comes before the sentence that carries it; `at` is how many of that sentence's words
        /// come before the tag (0 when it opens the sentence), so it can land on the next word.
        case board(String, at: Int = 0)
        /// A walkthrough's step tag before the reply's first words: the lesson step, from 1, the reply opens.
        case step(Int)
    }

    /// Longest bracket group examined in general: longer than any tag, so tags with a few
    /// extra words ("[WAIT — they're still thinking]") are recognised.
    private static let maxBracket = 40
    /// Longest group examined when it opens like a tag or a label ("[NOTE: ..."): a model's
    /// note to itself can run to a sentence. Speech waits for the closing bracket, so the
    /// limit bounds that wait; the common brackets (`[4, 6]`, `nums[i]`) never take this path.
    private static let maxTagLikeBracket = 200
    /// Longest stage direction ("[clears throat]").
    private static let maxStageDirection = 24
    /// Longest `[BOARD …]` tag examined: well past the cue format's longest tag (formats/cues.json tag.longest), so an
    /// over-long one still reaches the cue reader, which refuses it and says why.
    private static let maxBoardTag = 2600

    private var segmenter: SentenceSegmenter
    private var pending = ""        // raw text not yet classified (partial fence or bracket)
    private var atStart = true      // nothing but whitespace (and dropped stage directions) so far
    private var inFence = false
    private var inCode = false      // inside inline code (`…`)
    private var tagAfterSpace = false       // a markup tag was dropped after a space: the space after it goes too
    private var previous: Character = " "  // last character passed to the segmenter
    private var lastWritten: Character?     // last non-space character passed to the segmenter
    private var spaceBeforeBoard = false    // a space was taken out before a board tag
    private var wordsYet = false            // something sayable has been written
    private var stepGiven = false           // the reply's step tag has been read
    private var sentenceEnds = 0            // sentences ended so far: ".", "!" or "?" followed by a space
    /// Board tags read but not yet given out, each with its place counted from the start of the
    /// sentence the segmenter is building: they go out just before the sentence that holds them.
    private var waitingBoards: [(raw: String, at: Int)] = []

    public init(segmenter: SentenceSegmenter = SentenceSegmenter()) {
        self.segmenter = segmenter
    }

    public mutating func feed(_ delta: String) -> [Output] {
        pending += delta
        return placeBoards(process(final: false))
    }

    public mutating func finish() -> [Output] {
        var out = process(final: true)
        if !inFence { out += segmenter.finish().map(Output.sentence) }
        out = placeBoards(out)
        // Tags after the last sentence come last.
        out += waitingBoards.map { .board($0.raw, at: $0.at) }
        waitingBoards = []
        return out
    }

    /// Gives each board tag out just before the sentence it sits in, with its place in that
    /// sentence. A tag's place is counted when it is read, from the start of the sentence being
    /// built; a sentence the segmenter cuts at a clause break for length (`softLimit`) takes only
    /// the tags within its own words, and the rest count on from the next piece.
    private mutating func placeBoards(_ outputs: [Output]) -> [Output] {
        var out: [Output] = []
        for output in outputs {
            switch output {
            case .board(let raw, let at):
                waitingBoards.append((raw, at))
            case .sentence(let sentence):
                let words = sentence.split(whereSeparator: \.isWhitespace).count
                out += waitingBoards.filter { $0.at <= words }.map { .board($0.raw, at: $0.at) }
                waitingBoards = waitingBoards.filter { $0.at > words }.map { ($0.raw, $0.at - words) }
                out.append(output)
            default:
                out.append(output)
            }
        }
        return out
    }

    private mutating func process(final: Bool) -> [Output] {
        var out: [Output] = []
        var text = ""   // classified speech text to hand to the segmenter
        let chars = Array(pending)
        var i = 0
        func flushText() {
            if !text.isEmpty {
                out += segmenter.feed(text).map(Output.sentence)
                text = ""
            }
        }
        /// Before a board tag: what was written so far goes to the segmenter. If it ends a sentence
        /// ("Okay. [BOARD …] Let's…"), that sentence is let go now, so the drawing goes with the
        /// next one; otherwise ("Try it on [BOARD …] this array.") with the sentence it sits in. A
        /// space just before the tag is taken out, and put back only if words follow it.
        func boardBoundary() {
            if let last = text.last, last.isWhitespace {
                while let last = text.last, last.isWhitespace { text.removeLast() }
                spaceBeforeBoard = true
            }
            flushText()
            if lastWritten.map({ ".!?…".contains($0) }) ?? true {
                out += segmenter.finish().map(Output.sentence)
                spaceBeforeBoard = false
            }
        }
        while i < chars.count {
            let ch = chars[i]
            // Code fences: ``` toggles; content inside is discarded.
            if ch == "`" {
                var j = i
                while j < chars.count, chars[j] == "`" { j += 1 }
                if j == chars.count && !final && j - i < 3 { break }   // might become a fence
                if j - i >= 3 {
                    // The info string ("```python") is inside the fence and dropped with it.
                    if !inFence { flushText() }
                    inFence.toggle()
                    i = j
                    atStart = false
                    continue
                }
                if !inFence { inCode.toggle(); text.append(contentsOf: chars[i..<j]); previous = "`"; lastWritten = "`"; wordsYet = true }
                i = j
                continue
            }
            if inFence { i += 1; continue }

            if ch == "[" {
                // After a letter, digit or closing bracket a bracket is indexing (`nums[i]`).
                let indexing = !atStart && (previous.isLetter || previous.isNumber || previous == "]" || previous == ")")
                let board = Self.opensBoardTag(chars[(i + 1)...], indexing: indexing)
                if board == .undecided && !final { break }   // wait for the word
                if board != .no {
                    guard let close = Self.closingBracket(chars, from: i) else {
                        if chars.count - i <= Self.maxBoardTag + 1 && !final { break }   // wait for the rest
                        // Cut off by the token limit, or too long to be a drawing: never spoken.
                        boardBoundary()
                        out += segmenter.finish().map(Output.sentence)
                        out.append(.strayTag(String(chars[i...])))
                        spaceBeforeBoard = false
                        i = chars.count
                        continue
                    }
                    boardBoundary()
                    out.append(.board(String(chars[(i + 1)..<close]), at: segmenter.pendingWordCount))
                    i = close + 1
                    continue
                }
                let tagLike = !indexing && Self.opensLikeATag(chars[(i + 1)...].prefix(Self.maxBracket))
                let limit = tagLike ? Self.maxTagLikeBracket : Self.maxBracket
                guard let close = chars[i...].prefix(limit + 2).firstIndex(of: "]") else {
                    if chars.count - i <= limit + 1 && !final { break }   // wait for the rest
                    if final && (tagLike || Self.isTagFragment(String(chars[(i + 1)...]), indexing: indexing)) {
                        // Cut off mid-tag by the token limit: drop the fragment.
                        flushText()
                        out += segmenter.finish().map(Output.sentence)
                        out.append(.strayTag(String(chars[i...])))
                        i = chars.count
                        continue
                    }
                    write(ch, to: &text); atStart = false; i += 1
                    continue
                }
                let inner = String(chars[(i + 1)..<close])
                var end = close + 1
                // Before the first words, late within the first sentence or just after it, or after any finished sentence (`.step`).
                let lateStep = wordsYet && (sentenceEnds + (".!?".contains(previous) ? 1 : 0) <= 1 || lastWritten.map { ".!?".contains($0) } == true)
                if !indexing, !wordsYet || lateStep, !stepGiven, let step = Self.stepNumber(inner) {
                    flushText()
                    if wordsYet { out += segmenter.finish().map(Output.sentence) }
                    out.append(.step(step))
                    stepGiven = true
                    spaceBeforeBoard = false
                    i = end
                    continue
                }
                switch Self.classify(inner, indexing: indexing) {
                case .tag(let tag):
                    // A tag is a boundary: whatever came before it is a finished sentence.
                    flushText()
                    out += segmenter.finish().map(Output.sentence)
                    // A doubled closing bracket ("[[WAIT]]") goes with the tag.
                    while end < chars.count, chars[end] == "]" { end += 1 }
                    let raw = String(chars[i..<end])
                    out.append(atStart ? .tag(tag) : tag == .end && !indexing ? .lateEnd(raw) : .strayTag(raw))
                    atStart = false
                    spaceBeforeBoard = false
                    i = end
                case .stray:
                    flushText()
                    out += segmenter.finish().map(Output.sentence)
                    out.append(.strayTag(String(chars[i..<end])))
                    atStart = false
                    spaceBeforeBoard = false
                    i = end
                case .stageDirection:
                    i = end
                case .text:
                    for c in chars[i..<end] { write(c, to: &text) }
                    atStart = false
                    i = end
                }
                continue
            }
            if ch == "<", !inCode {
                let read = Self.markupTag(chars[i...], after: lastWritten, glued: !atStart && (previous.isLetter || previous.isNumber), final: final)
                if read == .undecided { break }   // wait for the rest
                if case .tag(let length) = read {
                    // After a finished sentence it is a boundary, as a stray bracket tag is.
                    if let last = lastWritten, ".!?…".contains(last) {
                        flushText()
                        out += segmenter.finish().map(Output.sentence)
                    }
                    out.append(.strayTag(String(chars[i..<(i + length)])))
                    tagAfterSpace = previous.isWhitespace
                    i += length
                    continue
                }
            }
            if tagAfterSpace {
                tagAfterSpace = false
                if ch.isWhitespace { i += 1; continue }
            }
            if atStart && ch.isWhitespace { i += 1; continue }
            atStart = false
            write(ch, to: &text)
            i += 1
        }
        // Trailing spaces wait for what follows them: a board tag next takes one away.
        var held = ""
        if !final {
            while let last = text.last, last.isWhitespace { held.insert(text.removeLast(), at: held.startIndex) }
        }
        flushText()
        pending = held + (i < chars.count ? String(chars[i...]) : "")
        if final && !pending.isEmpty && !inFence {
            out += segmenter.feed(pending).map(Output.sentence)
            pending = ""
        }
        return out
    }

    /// Appends a character of speech, putting back the space a board tag took out before it
    /// unless the character is punctuation ("on this array [BOARD …]." says "on this array.").
    private mutating func write(_ ch: Character, to text: inout String) {
        if spaceBeforeBoard {
            spaceBeforeBoard = false
            if !".,!?;:…)".contains(ch) && !ch.isWhitespace { text.append(" ") }
        }
        if ch.isWhitespace && ".!?".contains(previous) { sentenceEnds += 1 }
        text.append(ch)
        previous = ch
        if !ch.isWhitespace { lastWritten = ch; wordsYet = true }
    }

    /// "STEP 4", "step: 4", "Step #4": a step tag's number, written in any case.
    static func stepNumber(_ inner: String) -> Int? {
        let t = inner.trimmed.uppercased()
        guard t.hasPrefix("STEP") else { return nil }
        let rest = t.dropFirst(4).drop { $0 == " " || $0 == ":" || $0 == "#" || $0 == "_" }
        guard !rest.isEmpty, rest.count <= 3, rest.allSatisfy(\.isNumber) else { return nil }
        return Int(rest)
    }

    enum Markup: Equatable { case no, undecided, tag(length: Int) }

    /// The names models give the parts of a reply: their tags are strays wherever they stand, opening or closing.
    private static let replyMarkup: Set<String> = ["think", "thinking", "thought", "reasoning", "you", "assistant", "user", "system"]
    /// Longest name of a markup tag examined: speech waits for its end.
    private static let maxMarkupName = 24

    /// Whether a "<" opens a stray markup tag: an opening or closing tag of `replyMarkup`, or any other closing tag that stands
    /// where no sentence is under way (a judged lesson said "</you>" and "</think>" aloud after a full stop). Another closing tag
    /// inside a sentence is the subject ("close it with </div>"). `last` is the last character said; `glued`, that a letter or
    /// digit stands right before it: an opening tag there is a generic (`List<user>`). A closing tag the token limit cut off counts as whole.
    static func markupTag(_ rest: ArraySlice<Character>, after last: Character?, glued: Bool, final: Bool) -> Markup {
        var i = rest.startIndex + 1
        let closing = i < rest.endIndex && rest[i] == "/"
        if closing { i += 1 }
        let name = String(rest[i...].prefix(maxMarkupName + 1).prefix { $0.isLetter || $0 == "_" || $0 == "-" })
        i += name.count
        if name.count > maxMarkupName { return .no }
        let whole = i < rest.endIndex
        if !whole && !final { return .undecided }
        if whole ? rest[i] != ">" || name.isEmpty : !closing { return .no }
        let known = replyMarkup.contains(name.lowercased())
        let between = last.map { ".!?…\"”’)".contains($0) } ?? true
        guard closing ? known || between : known && !glued else { return .no }
        return .tag(length: i - rest.startIndex + (whole ? 1 : 0))
    }

    enum BoardOpening { case no, undecided, yes }

    /// Whether a bracket group opens with the word BOARD ("[BOARD array…", "[board: note…") or CODE ("[CODE Board.java:4-9]"),
    /// or can't tell yet. After a letter or digit (`foo[BOARD …]`) only in capitals, as other tags.
    static func opensBoardTag(_ rest: ArraySlice<Character>, indexing: Bool) -> BoardOpening {
        let words: [(word: String, isTag: (String) -> Bool)] = [(BoardDrawing.tagWord, BoardDrawing.isTag), (CodeLines.tagWord, CodeLines.isTag)]
        var undecided = false
        for (word, isTag) in words {
            let text = String(rest.drop { $0 == " " }.prefix(word.count + 1))
            let read = indexing ? text : text.uppercased()
            if text.count <= word.count {
                if word.hasPrefix(read) { undecided = true }
            } else if read.hasPrefix(word) && isTag(text) {
                return .yes
            }
        }
        return undecided ? .undecided : .no
    }

    /// The bracket closing the group opened at `start`, counting nested brackets (a model may write
    /// `[BOARD array [9, 4, 6]]`), within `maxBoardTag` characters.
    static func closingBracket(_ chars: [Character], from start: Int) -> Int? {
        var depth = 0
        var i = start
        while i < chars.count, i - start <= maxBoardTag + 1 {
            if chars[i] == "[" { depth += 1 }
            if chars[i] == "]" {
                depth -= 1
                if depth == 0 { return i }
            }
            i += 1
        }
        return nil
    }
    private enum Bracket {
        case tag(ControlTag)
        case stray
        case stageDirection
        case text
    }

    /// What a bracket group's contents are. `indexing` is true when the bracket follows a
    /// letter, digit or closing bracket, where only things that are clearly tags count.
    private static func classify(_ inner: String, indexing: Bool) -> Bracket {
        if indexing {
            // `arr[end]` is code; `answer[WAIT]` is a tag glued to a word.
            guard isCapitals(inner), let tag = ControlTag(loose: inner) ?? leadingTag(of: inner) else { return .text }
            return .tag(tag)
        }
        if let tag = ControlTag(loose: inner) ?? leadingTag(of: inner) { return .tag(tag) }
        if stepNumber(inner) != nil { return .stray }
        if isCapitals(inner) || isLabelled(inner) || startsWithTagWords(inner) { return .stray }
        if isStageDirection(inner) { return .stageDirection }
        return .text
    }

    /// The first word of a group, so far, looks like a tag or a label: capitals ("[NOTE",
    /// "[TO_CODING") or a control tag's words in any case ("[wait,", "[to coding"). Decides how
    /// far to look for the closing bracket.
    private static func opensLikeATag(_ rest: ArraySlice<Character>) -> Bool {
        let text = String(rest).drop { $0 == " " }
        let word = text.prefix { $0.isLetter || $0 == "_" }
        guard word.filter(\.isLetter).count >= 2 else { return false }
        if word.allSatisfy({ $0 == "_" || $0.isUppercase }) { return true }
        return startsWithTagWords(String(text))
    }

    /// "[wait, they're still going]", "[to coding now]": the group's first one to three words,
    /// in any case, spell a control tag, and something follows. Such a group is never speech,
    /// but only an exact tag at the start of the reply is honoured.
    private static func startsWithTagWords(_ inner: String) -> Bool {
        let words = inner.split(whereSeparator: { !($0.isLetter || $0 == "_") })
        guard words.count > 1 else { return false }
        for n in 1...min(3, words.count - 1) where ControlTag(loose: words.prefix(n).joined()) != nil {
            return true
        }
        return false
    }

    /// "[NOTE: ask about k]", "[PHASE - coding]": a capitalised label, then a colon or dash.
    private static func isLabelled(_ inner: String) -> Bool {
        let trimmed = inner.trimmed
        let label = trimmed.prefix { $0.isLetter || $0 == "_" }
        guard label.filter(\.isLetter).count >= 2, label.allSatisfy({ $0 == "_" || $0.isUppercase }) else { return false }
        return String(trimmed.dropFirst(label.count)).trimmed.first.map { ":-—–".contains($0) } ?? false
    }

    /// "[WAIT — they're thinking]": a group whose first word, in capitals, is a tag.
    private static func leadingTag(of inner: String) -> ControlTag? {
        let trimmed = inner.trimmed
        let word = String(trimmed.prefix { $0.isLetter || $0 == "_" })
        guard word.count >= 3, word.count < trimmed.count, word.allSatisfy({ $0 == "_" || $0.isUppercase }),
              let next = trimmed.dropFirst(word.count).first, !next.isLetter
        else { return nil }
        return ControlTag(rawValue: word) ?? (word.contains("_") ? ControlTag(loose: word) : nil)
    }

    /// "[NOTE]", "[PHASE: CODING]", "[TO_FOLLOW_UPS]": capitals, digits and separators only,
    /// with at least two letters.
    private static func isCapitals(_ inner: String) -> Bool {
        let t = inner.trimmed
        guard t.filter(\.isLetter).count >= 2 else { return false }
        return t.allSatisfy { ($0.isLetter && $0.isUppercase) || $0.isNumber || " _-:/".contains($0) }
    }

    /// "[laughs]", "[pause]", "[thinking]": letters, spaces, hyphens, underscores only.
    private static func isStageDirection(_ inner: String) -> Bool {
        inner.count >= 3 && inner.count <= maxStageDirection
            && inner.allSatisfy { $0.isLetter || $0 == " " || $0 == "-" || $0 == "_" }
    }

    /// The start of a tag cut off by the end of the stream: "TO_COD", "WAI", "PHASE: CO". Not
    /// "0, n)" (a half-open range), however many of its letters a tag starts with.
    private static func isTagFragment(_ inner: String, indexing: Bool) -> Bool {
        let t = inner.trimmed
        guard !t.isEmpty else { return !indexing }
        guard t.allSatisfy({ $0.isLetter || "_ -".contains($0) }) else { return !indexing && isCapitals(t) }
        let letters = String(t.uppercased().filter(\.isLetter))
        let prefixOfTag = !letters.isEmpty && ControlTag.allCases.contains { $0.rawValue.filter(\.isLetter).hasPrefix(letters) }
        if indexing { return prefixOfTag && t.allSatisfy { ($0.isLetter && $0.isUppercase) || $0 == "_" } }
        return prefixOfTag || isCapitals(t)
    }
}
