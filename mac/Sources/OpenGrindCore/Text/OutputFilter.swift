import Foundation

/// The last check on every interviewer sentence before it is spoken
///. It works sentence by sentence so it can sit in the
/// streaming path: the first sentence is filtered and spoken while the model is still
/// writing the second.
///
/// It strips formatting the voice can't say, removes or rewrites praise, drops sentences
/// that break character, name internal material or talk about the candidate instead of to
/// them, blocks `neverReveal` phrases until the hint ladder has reached them, and caps the
/// length of a turn.
public struct OutputFilter: Sendable {
    public struct Settings: Sendable, Hashable {
        /// Per-turn caps outside intro and wrap-up.
        public var maxSentences: Int
        public var maxWords: Int
        /// Caps for intro (presenting the problem) and wrap-up (closing), which run longer.
        public var longFormMaxSentences: Int
        public var longFormMaxWords: Int
        /// The opening's own caps, when it carries more than the long form allows: a stepped lesson's states the whole
        /// question (13 Dec: cut at five sentences, its numbers were never said and their notes never went up). Nil: the long form.
        public var openingMaxSentences: Int? = nil
        public var openingMaxWords: Int? = nil
        /// A walkthrough's answer to a short turn of theirs (at most `shortTurnWords` words: "So it's the cache, right?"), which
        /// otherwise ran to a full stretch of sixty to seventy-five words. A carry-on keeps the stretch's caps.
        public var shortTurnWords = 10
        public var shortAnswerMaxSentences = 2
        public var shortAnswerMaxWords = 45
        /// The interviewer's name: a line that starts with it and a colon ("Sam: Hmm.") is a script's label, not speech.
        public var ownName: String? = nil
        /// Prompts that tell the truth when sincerely asked may say "I'm an AI"; older prompts may not.
        public var honestAboutAI = false
        /// A Build interview keeps its verdict on the design for the report: a sentence that grades the design
        /// as it is made ("That's the direction.") is dropped, as praise is.
        public var holdsDesignVerdict = false
        /// A Codebase interview's voice never tells the candidate what to run, open or build, never says its own plan aloud, and
        /// never says the candidate's last turn back as its own line. A small model slips on these
        /// however the prompt puts them, so the filter drops the sentence.
        public var holdsHands = false
        /// A Codebase voice, interview or help, never says the candidate's last turn back as its own line. Help's teacher may tell
        /// them what to run, so it has this alone; an interview's has it with the rest of `holdsHands`.
        public var dropsEchoes = false
        /// A Socratic lesson's reply ends on its question: past the cap, the first sentence that asks one (at most
        /// `closingQuestionMostWords` words) is still said, and nothing after it. Cut at four sentences, the question at a reply's
        /// end was what a cap lost.
        public var keepsClosingQuestion = false
        public var closingQuestionMostWords = 25

        public init(maxSentences: Int = 3, maxWords: Int = 60, longFormMaxSentences: Int = 8, longFormMaxWords: Int = 150) {
            self.maxSentences = maxSentences; self.maxWords = maxWords
            self.longFormMaxSentences = longFormMaxSentences; self.longFormMaxWords = longFormMaxWords
        }
    }

    /// What the filter needs to know about the moment.
    public struct Context: Sendable, Hashable {
        public var phase: Phase
        /// Highest hint level the interviewer may have given by the end of this turn.
        public var hintLevelReached: Int
        /// Everything the candidate has said or typed. A phrase they used first is not a leak.
        public var candidateText: String { didSet { saidWords = LeakWords.of(candidateText) } }
        /// `candidateText` as the leak check reads it, worked out once rather than per sentence.
        private(set) var saidWords: [String]
        /// The interviewer's last few lines, so a neutral line isn't said twice running.
        public var recentLines: [String] = []
        /// What the candidate said last, since the interviewer last spoke: a line that only says it back is dropped.
        public var lastCandidateTurn = ""
        /// Keep the locked words held through wrap-up, which lifts them otherwise: help's wrap-up before the solution is shown
        ///.
        public var holdsThroughWrapUp = false
        /// A Learn session: a neutral line is a teacher's, not an interviewer's ("before you start" has no place in a lesson).
        public var teaching = false
        /// A walkthrough: the teacher explains, so its neutral line carries on rather than asks.
        public var walking = false

        public init(phase: Phase, hintLevelReached: Int = 0, candidateText: String = "", recentLines: [String] = []) {
            self.phase = phase; self.hintLevelReached = hintLevelReached; self.candidateText = candidateText
            self.saidWords = LeakWords.of(candidateText)
            self.recentLines = recentLines
        }
    }

    /// A `neverReveal` phrase and the hint level that unlocks it.
    public struct LockedPhrase: Sendable, Hashable {
        public var phrase: String
        /// The lowest hint level whose text contains the phrase; nil if no hint does, in
        /// which case only the candidate saying it (or wrap-up) unlocks it.
        public var unlockLevel: Int?
        /// The phrase as the leak check reads it (`LeakWords`).
        var words: [String]
    }

    public enum DropReason: String, Sendable, Hashable, Codable {
        case empty, praise, aiIdentity, internalTerm, narration, leak, lengthCap
        /// A Codebase voice telling the candidate what to do, saying its own plan, or saying their turn back.
        case directing
    }

    public enum Verdict: Sendable, Hashable {
        case keep(String)
        case drop(DropReason)
    }

    public var settings: Settings
    public let lockedPhrases: [LockedPhrase]

    public init(neverReveal: [String], hints: [Hint], settings: Settings = Settings()) {
        self.settings = settings
        let hintWords = hints.map { (level: $0.level, words: LeakWords.of($0.text)) }
        self.lockedPhrases = neverReveal.filter { !$0.trimmed.isEmpty }.map { phrase in
            let words = LeakWords.of(phrase)
            let level = hintWords.filter { LeakWords.contains($0.words, words) }.map(\.level).min()
            return LockedPhrase(phrase: phrase, unlockLevel: level, words: words)
        }
    }

    public init(dossier: ProblemDossier, settings: Settings = Settings()) {
        self.init(neverReveal: dossier.neverReveal, hints: dossier.hints, settings: settings)
    }

    // MARK: - Single sentence

    /// Cleans one sentence. Length caps are a per-turn concern and live in `Session`.
    public func clean(_ sentence: String, context: Context) -> Verdict {
        var s = Self.withoutSpeechLabel(Self.stripFormatting(sentence))
        if let name = settings.ownName, !name.isEmpty, s.lowercased().hasPrefix(name.lowercased() + ":") {
            s = String(s.dropFirst(name.count + 1)).trimmed.capitalizingFirstLetter()
        }
        // "Ask about the parser: what happens to..." is a note's own label in front of the question; the question is kept.
        if settings.holdsHands, Rx.matches(Self.askLabel, s) {
            s = Rx.replace(Self.askLabel, in: s, with: "").trimmed.capitalizingFirstLetter()
        }
        guard !s.isEmpty, s.contains(where: { $0.isLetter || $0.isNumber }) else { return .drop(.empty) }

        if !settings.honestAboutAI, Rx.matches(Self.aiIdentity, s) { return .drop(.aiIdentity) }
        if Rx.matches(Self.internalTerms, s) { return .drop(.internalTerm) }
        if Self.narrates(s) { return .drop(.narration) }
        if !context.lastCandidateTurn.isEmpty, Rx.matches(Self.reportsTheirTurn, s), !Rx.matches(Self.secondPerson, s) {
            return .drop(.narration)
        }
        if settings.holdsHands || settings.dropsEchoes, context.phase != .intro, context.phase != .wrapUp, context.phase != .ended {
            if settings.holdsHands, Rx.matches(Self.directs, s) || Rx.matches(Self.announces, s) { return .drop(.directing) }
            if Self.echoes(s, of: context.lastCandidateTurn) { return .drop(.directing) }
        }

        switch Self.rewritePraise(s) {
        case .none: return .drop(.praise)
        case .some(let rewritten): s = rewritten
        }
        if Rx.matches(Self.embeddedPraise, s) { return .drop(.praise) }

        if settings.holdsDesignVerdict, Rx.matches(Self.designVerdict, s) { return .drop(.praise) }
        if leaks(s, context: context) { return .drop(.leak) }
        return .keep(s)
    }

    /// True if the sentence contains a phrase that is still locked. The sentence is read as it
    /// will be heard, identifiers split into words (`LeakWords`): the voice's normaliser runs
    /// after the filter and says `MinPriorityQueue` as "min priority queue".
    public func leaks(_ sentence: String, context: Context) -> Bool {
        guard context.phase < .wrapUp || context.holdsThroughWrapUp else { return false }
        let locked = lockedPhrases.filter { phrase in
            if let level = phrase.unlockLevel, level <= context.hintLevelReached { return false }
            return !LeakWords.contains(context.saidWords, phrase.words)
        }
        guard !locked.isEmpty else { return false }
        let words = LeakWords.of(sentence)
        return locked.contains { LeakWords.contains(words, $0.words) }
    }

    /// The part of the editor that counts as the candidate's own words (`OwnCode`): not a line
    /// the starter code has too, or a `ListNode` starter's "Definition for singly-linked list."
    /// would unlock "linked list" from the first keystroke. A starter line they changed is
    /// theirs, and so is a comment they wrote. Every session passes its starter.
    public static func ownCode(_ code: String, starter: String) -> String {
        OwnCode.lines(in: code, starter: starter).joined(separator: "\n")
    }

    // MARK: - Turn

    /// Filters one turn sentence by sentence, enforcing the length cap.
    public struct Session: Sendable {
        public let filter: OutputFilter
        public let context: Context
        public private(set) var kept: [String] = []
        public private(set) var dropped: [DropReason] = []
        private var words = 0
        private var capped = false
        /// A question was said past the cap (`Settings.keepsClosingQuestion`): nothing more is.
        private var askedPastCap = false
        /// The sentence just cut by the cap, said after all if the closing question comes next: cut alone, "Now say there's
        /// only one copy, and a cache node dies." left "What happens next?" asking about nothing (13 Dec).
        private var heldSetup: String?
        /// The reply answers a short turn of theirs: the short answer's caps (`Settings.shortAnswerMaxWords`).
        public var shortAnswer = false
        /// The reply runs long whatever the phase: a walkthrough's recap, written while the stage is still the lesson's.
        public var longForm = false
        /// Sentences kept before the stretch the caps now count (`startStretch`).
        private var stretchStart = 0

        init(filter: OutputFilter, context: Context) {
            self.filter = filter
            self.context = context
        }

        private var limits: (sentences: Int, words: Int) {
            let s = filter.settings
            if shortAnswer { return (s.shortAnswerMaxSentences, s.shortAnswerMaxWords) }
            if context.phase == .intro, let sentences = s.openingMaxSentences, let words = s.openingMaxWords { return (sentences, words) }
            return longForm || context.phase == .intro || context.phase == .wrapUp
                ? (s.longFormMaxSentences, s.longFormMaxWords) : (s.maxSentences, s.maxWords)
        }

        /// A lesson step opens here, at the reply's start or after a sentence or two that closed the step before: what follows
        /// is a stretch of its own, under the long caps when `longCaps` (a stepped lesson's frame, board and question, or the
        /// recap). Counted with what came before, the new step lost its frame, board and numbers to the cap and its bare
        /// question was asked (13 Dec).
        public mutating func startStretch(longCaps: Bool) {
            stretchStart = kept.count
            words = 0
            capped = false
            askedPastCap = false
            heldSetup = nil
            shortAnswer = false
            if longCaps { longForm = true }
        }

        /// A sentence that asks: it ends on a question mark, closing quotes and brackets aside.
        static func asks(_ text: String) -> Bool {
            text.trimmingCharacters(in: .whitespacesAndNewlines.union(CharacterSet(charactersIn: "\"'”’)"))).hasSuffix("?")
        }

        /// Returns the sentence to speak, or nil if it was dropped.
        public mutating func process(_ sentence: String) -> String? {
            guard !capped || (filter.settings.keepsClosingQuestion && !askedPastCap) else { dropped.append(.lengthCap); return nil }
            switch filter.clean(sentence, context: context) {
            case .drop(let reason):
                if reason != .empty { dropped.append(reason) }
                return nil
            case .keep(var text):
                // A line's first sentence doesn't open the way either of the last two did.
                if kept.isEmpty { text = Openers.vary(text, recentLines: context.recentLines) }
                let count = text.spokenWords.count
                if capped {
                    guard Self.asks(text), count <= filter.settings.closingQuestionMostWords else { return holdOrDrop(text, count) }
                    return keepClosingQuestion(text, count)
                }
                // The first sentence always survives the word cap: an over-long sentence is
                // better than silence, and the prompt keeps first sentences short anyway.
                if kept.count > stretchStart && words + count > limits.words {
                    capped = true
                    if filter.settings.keepsClosingQuestion, Self.asks(text), count <= filter.settings.closingQuestionMostWords {
                        return keepClosingQuestion(text, count)
                    }
                    return holdOrDrop(text, count)
                }
                kept.append(text)
                words += count
                if kept.count - stretchStart >= limits.sentences { capped = true }
                return text
            }
        }

        /// The closing question said past the cap, with the sentence held just before it.
        private mutating func keepClosingQuestion(_ question: String, _ count: Int) -> String {
            askedPastCap = true
            let text = heldSetup.map { $0 + " " + question } ?? question
            heldSetup = nil
            kept.append(text)
            words += text.spokenWords.count
            return text
        }

        /// A sentence past the cap is dropped; with a closing question still to come, it is held in case that question is next.
        private mutating func holdOrDrop(_ text: String, _ count: Int) -> String? {
            dropped.append(.lengthCap)
            heldSetup = filter.settings.keepsClosingQuestion && !Self.asks(text) && count <= Self.setupMostWords ? text : nil
            return nil
        }

        /// The longest sentence held to set up a closing question.
        static let setupMostWords = 20

        /// Call at the end of the turn. If every sentence was removed for its content, returns
        /// a neutral line to say instead (and counts it as kept).
        public mutating func finish() -> String? {
            guard kept.isEmpty, dropped.contains(where: { $0 != .lengthCap }) else { return nil }
            let line = OutputFilter.fallbackLine(
                for: context.phase, avoiding: context.recentLines, teaching: context.teaching, walking: context.walking)
            kept.append(line)
            return line
        }
    }

    public func session(context: Context) -> Session {
        Session(filter: self, context: context)
    }

    /// Filters a whole reply at once. Returns nil if nothing is left to say. Everything before
    /// the last speech label ("Ask: ...") is the model's own planning and goes; a streamed reply
    /// can't do that, because what came before the label has been said by the time it arrives.
    public func filter(_ reply: String, context: Context) -> String? {
        var segmenter = SentenceSegmenter()
        var session = session(context: context)
        var sentences = segmenter.feed(reply) + segmenter.finish()
        if let last = sentences.lastIndex(where: { Self.hasSpeechLabel(Self.stripFormatting($0)) }) {
            sentences.removeFirst(last)
        }
        for sentence in sentences { _ = session.process(sentence) }
        _ = session.finish()
        return session.kept.isEmpty ? nil : session.kept.joined(separator: " ")
    }

    /// A neutral line for when a reply was filtered to nothing: the first of the phase's lines
    /// not among `recent`. The simulation of 30 Oct said "What would you try next?" three times
    /// in three minutes.
    public static func fallbackLine(for phase: Phase, avoiding recent: [String] = [], teaching: Bool = false, walking: Bool = false) -> String {
        let lines = walking ? walkFallbackLines : teaching ? lessonFallbackLines : fallbackLines(for: phase)
        return lines.first { !recent.contains($0) } ?? lines[0]
    }

    /// A lesson's neutral lines, for every phase. Seen 22 Nov: a teacher's goodbye filtered to nothing came out as the interview's
    /// "Any other questions before you start?".
    public static let lessonFallbackLines = ["Where would you like to go from here?", "Take your time. What would you like to look at next?"]

    /// A walkthrough's neutral lines: the lesson goes on after them, so they ask nothing.
    public static let walkFallbackLines = ["Okay, let's carry on.", "Right, let's keep going."]

    public static func fallbackLines(for phase: Phase) -> [String] {
        switch phase {
        case .notStarted, .intro:
            ["Take a look at the problem on your screen, and tell me when you're ready."]
        case .clarify:
            ["Any other questions before you start?", "Anything else you'd like to check about the problem?"]
        case .approach:
            ["What would you try next?", "How are you thinking about it?", "Talk me through your idea so far."]
        case .coding:
            ["Okay, keep going.", "Sure, go ahead."]
        case .testing:
            ["Want to walk me through an example?", "How would you check it works?"]
        case .followUps:
            ["What do you think?", "Tell me more about that."]
        case .wrapUp, .ended:
            ["We're about out of time. Thanks for working through this with me."]
        }
    }

    // MARK: - Rules

    /// "Ask: What total do you get?": a label the model put before the line it meant to say,
    /// after a paragraph of planning. The label goes and the line stays.
    /// A story lesson's own note labels count too: "Beat to say: the live day slides, ..." was said aloud (13 Dec).
    static let speechLabel = Rx.make(
        #"^(?:ask|say|reply|response|answer|interviewer|you say|(?:the )?beat(?: to say)?|frame|exit check|line to say)\s*:\s*"#, .caseInsensitive)

    static func hasSpeechLabel(_ sentence: String) -> Bool { Rx.matches(speechLabel, sentence) }

    static func withoutSpeechLabel(_ sentence: String) -> String {
        guard hasSpeechLabel(sentence) else { return sentence }
        return Rx.replace(speechLabel, in: sentence, with: "").trimmed.capitalizingFirstLetter()
    }

    /// The candidate as "the candidate": always the model narrating, never the interviewer
    /// talking to them.
    static let candidateInThirdPerson = Rx.make(#"\b(?:the|this|our) candidate\b|\bcandidate['’]s\b"#, .caseInsensitive)

    /// Instructions to the interviewer: "help them finish", "ask what total they get". Only
    /// with no "you" in the sentence, since the interviewer always says "you" to the candidate.
    static let instruction = Rx.make(
        #"\b(?:help|ask|tell|remind|nudge|prompt|encourage) (?:them|him|her)\b"#
            + #"|\bask (?:what|whether|if|how|why|which|where|when) (?:[\w'’-]+ ){0,3}(?:they|he|she)\b"#
            + #"|\bthe next thing to do is\b"#,
        .caseInsensitive)

    /// An imperative to the interviewer at the start ("Ask what they get"); "Ask yourself" and
    /// "Tell me" are said to the candidate.
    static let imperativeStart = Rx.make(
        #"^(?:ask|tell|help|remind|nudge|prompt|encourage)\b(?!\s+(?:me|you|yourself|us)\b)"#, .caseInsensitive)
    static let thirdPerson = Rx.make(#"\b(?:they|them|their|theirs|themselves)\b"#, .caseInsensitive)
    /// "They asked how free_spots should count, so that's theirs to define." A Build mock's interviewer said this aloud: the
    /// candidate reported in the third person, which an interviewer never does to their face.
    /// "They misread one thing: watching twice counts as two views." (13 Dec): a cue's situation label said before its line.
    /// Not "want": a lesson tells what a story's people want ("They want yesterday's top 100, midnight to midnight."), and a
    /// step's frame was lost to it (13 Dec).
    static let reportsTheCandidate = Rx.make(
        #"^(?:they|they'?ve|they have)\s+(?:just\s+)?(?:asked|said|meant|seem|seemed|are asking|'re asking|already|misread|missed|mixed up|confused|forgot|skipped|guessed)\b"#, .caseInsensitive)

    /// In a reply to their own turn, "they" opening a sentence is them: "They're stopping, and they want the viral part to write
    /// down." was said to a learner who had just said they'd stop (13 Dec). A story's people ("They want yesterday's top 100")
    /// are told in the lesson's own stretches, which answer no turn.
    static let reportsTheirTurn = Rx.make(
        #"^(?:they|they['’]?re|they are|they['’]?ve|they have)\s+(?:just\s+)?(?:want|wanted|stopping|done|finishing|wrapping|leaving|asking|ready|stuck|lost|trying)\b"#,
        .caseInsensitive)

    static let secondPerson = Rx.make(#"\b(?:you|your|yours|yourself)\b"#, .caseInsensitive)

    /// True for a sentence that talks about the candidate or tells the interviewer what to do.
    static func narrates(_ sentence: String) -> Bool {
        if Rx.matches(candidateInThirdPerson, sentence) { return true }
        if Rx.matches(secondPerson, sentence) { return false }
        if Rx.matches(reportsTheCandidate, sentence) { return true }
        return Rx.matches(instruction, sentence)
            || (Rx.matches(imperativeStart, sentence) && Rx.matches(thirdPerson, sentence))
    }

    /// A Codebase voice telling what to do ("Run the examples now and tell me...", "Open sheet.py and point me to...", "Paste it in") or
    /// saying its own plan ("I'll stay out of this part", "I'm not sure how that fits"). The verb ends at a word boundary, so
    /// "Running that on the empty list, what would you see?", "Runtime on a big trace: what grows?" and "Open-ended question: why?"
    /// are kept, and so are "Run me through what you changed" and "Run through it". "Before you run it, walk me through it" and
    /// "Have a read" are kept too: they don't start with the verb.
    static let directs = Rx.make(
        #"^(?:(?:okay|alright|got it|fine|good|right|so|now|then|just|please)[,.!]?\s+)*(?:go ahead and\s+)?"#
            + #"(?:(?:run(?!\s+(?:me\s+)?through\b)|rerun|re-run|open|build|paste)(?![\w'’-])|try (?:running|opening|building|pasting)\b)"#
            + #"|^i'?ll (?:stay out|hold back|leave (?:that|it|this)|keep out|wait for)\b|^i'?m not sure how (?:that|this|the)\b"#
            + #"|^ask (?!me\b|you\b|yourself\b|us\b)"#,
        .caseInsensitive)

    /// A sentence that only announces what the interviewer is about to do ("Probe time.", "Next question.", "One more question.",
    /// "Let me ask you something."): it says nothing the question after it doesn't. The whole sentence has to be the announcement, so
    /// "Next question: what grows with n?" and every real question are kept.
    static let announces = Rx.make(
        #"^(?:(?:okay|alright|all right|right|so|now|then|well)[,.!]?\s+)*(?:(?:time for|here'?s|here is|on to|onto)\s+(?:a |another |my |the )?(?:next |last |final |one more )?"#
            + #"(?:probe|question|follow-?up)|(?:a |another |one more |the next |next |my next |last |final )?(?:quick )?(?:probe|question|follow-?up)(?:\s+(?:time|now|next|for you|coming up))?"#
            + #"|(?:let me|let'?s|i'?ll|i'?m going to|i will)\s+(?:ask|probe|push)\b[\w\s,'’]{0,30})\s*[.!…]*$"#,
        .caseInsensitive)

    /// "Ask about the parser: ..." or "Ask about sheet.py: ...": the label of a note read aloud, in front of the line it meant to say.
    /// A dot inside a name is part of the label; a dot before a space ends a sentence, and so ends the label's chance.
    static let askLabel = Rx.make(
        #"^ask (?:them |the candidate )?(?:about |for |what |whether |how )(?:[^:?.]|\.(?!\s)){0,80}:\s*"#, .caseInsensitive)

    /// A statement (not a question) of four or more key words, three in four of which the candidate's last turn used: the voice
    /// saying their answer back ("Honestly, I haven't tried it."), which a person on a call doesn't do.
    static func echoes(_ sentence: String, of turn: String) -> Bool {
        guard !turn.isEmpty, !sentence.trimmed.hasSuffix("?") else { return false }
        let words = RepetitionGuard.keyWords(sentence)
        guard words.count >= 4 else { return false }
        let said = Set(RepetitionGuard.keyWords(turn))
        return Double(words.filter(said.contains).count) / Double(words.count) >= 0.75
    }

    static let aiIdentity = Rx.make(
        #"\b(as an ai\b|i'?m an ai\b|i am an ai\b|an ai (model|assistant)|(large )?language model|ai assistant|i'?m (just )?a (bot|chatbot|computer program))"#,
        .caseInsensitive)

    /// "That's the direction", "that's the right shape", "you're thinking about it the right way", "your choice is sound": in the
    /// first Build mocks the interviewer graded the candidate's split this way after the prompt told it not to.
    /// Narrow on purpose: a neutral line such as "The test looks solid, run it again" or "Is that the right way to count?" is kept.
    static let designVerdict = Rx.make(
        #"\b(that'?s|that is|this is|it'?s)\s+(exactly\s+)?(the|a)\s+(right\s+|good\s+|correct\s+)?(direction|idea|shape|instinct|way to go)\b(?!\s+(of|for|to|in|on|from)\b)"#
            + #"|\b(you'?re|you are|you'?ve|you have|on|in|heading in)\s+the right (direction|shape|instinct|idea|design|split|track)\b"#
            + #"|\b(is|was|that'?s|it'?s)\s+the right (direction|shape|instinct|idea|design|split)\b(?!\s+(of|for|to|in|on|from)\b)"#
            + #"|\bthe shape i'?d want\b"#
            + #"|\b(your|that|this)\s+(\S+\s+){0,2}(choice|design|split|model|structure|approach|decision|breakdown|classes)\s+(is|looks|sounds)\s+(sound|solid|right|good)\b"#
            + #"|\bthinking about it the right way\b"#,
        .caseInsensitive)

    static let internalTerms = Rx.make(
        #"\b(notebooks?|dossiers?|playbooks?|hint ladder|rubric|system prompt|my instructions|control tags?|interviewer_state|live state|my notes|background notes|the notes (?:don't|do not|say|says|leave|give|list|set|mention))\b"#,
        .caseInsensitive)

    private static let praiseNouns = "question|point|idea|observation|catch|thinking|job|work|start|answer|insight|approach"

    /// Praise at the start of a sentence: "Great question!", "That's an excellent point, but ...".
    static let leadingPraise = Rx.make(
        #"^(?:(?:that'?s|that is|what|such)\s+)?(?:an?\s+)?(?:really\s+|very\s+)?"#
            + #"(?:(excellent|awesome|fantastic|amazing|brilliant|wonderful|perfect|absolutely)(?:\s+(?:"#
            + praiseNouns + #"))?|(?:great|good|nice)\s+(?:"# + praiseNouns + #"))"#
            + #"\s*(?:[!.,;:—–-]+\s*|$)"#,
        .caseInsensitive)

    /// Praise anywhere else: the sentence exists to praise, so it goes.
    static let embeddedPraise = Rx.make(
        #"\b(excellent|awesome|fantastic|amazing|brilliant|wonderful|impressive|well done|i love|love (that|it|this|how)|(great|good|nice) (question|job|work|catch|thinking|point|insight|observation))\b"#,
        .caseInsensitive)

    /// Removes leading praise. Returns nil if nothing is left, the sentence unchanged if
    /// there was none. A bare "Absolutely" is an answer ("yes"), so it becomes "Yes".
    static func rewritePraise(_ sentence: String) -> String? {
        let ns = sentence as NSString
        guard let match = leadingPraise.firstMatch(in: sentence, range: NSRange(location: 0, length: ns.length)) else {
            return sentence
        }
        let matched = ns.substring(with: match.range)
        let rest = ns.substring(from: match.range.location + match.range.length).trimmed
        let word = match.range(at: 1).location == NSNotFound ? "" : ns.substring(with: match.range(at: 1)).lowercased()
        let hasNoun = matched.lowercased().range(of: #"\b("# + praiseNouns + #")\b"#, options: .regularExpression) != nil
        if word == "absolutely" && !hasNoun {
            let punctuation = matched.trimmed.last.map { ".!,;:".contains($0) } == true ? String(matched.trimmed.last!) : "."
            let yes = "Yes" + (punctuation == "!" ? "." : punctuation)
            return rest.isEmpty ? "Yes." : "\(yes) \(rest)"
        }
        return rest.isEmpty ? nil : rest.capitalizingFirstLetter()
    }

    private static let link = Rx.make(#"\[([^\]]+)\]\([^)\s]+\)"#)
    private static let heading = Rx.make(#"^\s*#{1,6}\s+"#)
    private static let bullet = Rx.make(#"^\s*(?:[-*•]|\d{1,2}[.)])\s+"#)
    private static let bold = Rx.make(#"(\*\*|__)(?=\S)(.+?)(?<=\S)\1"#)
    private static let italicStar = Rx.make(#"(?<![\w*])\*(?=\S)([^*\n]+?)(?<=\S)\*(?![\w*])"#)
    private static let italicUnderscore = Rx.make(#"(?<![\w_])_(?=\S)([^_\n]+?)(?<=\S)_(?![\w_])"#)
    /// "[laughs]" but not "nums[left]": a stage direction never follows a word character. "[Sam, still on the interview]" was
    /// said aloud (13 Dec).
    private static let stageDirection = Rx.make(#"(?<![\w\]])\[(?=[^\]]*[A-Za-z]{3})[A-Za-z ,'’_-]{3,48}\]"#)
    /// A whole sentence in brackets, from a capital to its stop: a note or the model's own aside, never speech. "[Here, the
    /// read-only checks on the questions are done for now; no further tool work.]" and a bracketed note were said (13 Dec).
    private static let bracketedSentence = Rx.make(#"(?<![\w\]])\[[A-Z][^\[\]\n]{10,300}[.?!]\]"#)
    /// "</br>", "<br>", "<b>": markup a model slips into speech (round one of the walkthrough simulations), never "a < b".
    private static let markup = Rx.make(#"</?(?:br|p|b|i|u|em|strong|span|div|li|ul|ol|sub|sup|hr|small|code)\s*/?>"#,
                                        .caseInsensitive)
    private static let spaces = Rx.make(#"\s+"#)

    /// Markdown, bullets, inline code ticks, stage directions and emoji out; text kept.
    static func stripFormatting(_ text: String) -> String {
        var s = Rx.replace(markup, in: text, with: " ")
        s = Rx.replace(link, in: s, with: "$1")
        s = Rx.replace(heading, in: s, with: "")
        s = Rx.replace(bullet, in: s, with: "")
        s = Rx.replace(bold, in: s, with: "$2")
        s = Rx.replace(italicStar, in: s, with: "$1")
        s = Rx.replace(italicUnderscore, in: s, with: "$1")
        s = s.replacingOccurrences(of: "`", with: "")
        s = Rx.replace(stageDirection, in: s, with: "")
        s = Rx.replace(bracketedSentence, in: s, with: "")
        s = String(String.UnicodeScalarView(s.unicodeScalars.filter { scalar in
            !(scalar.properties.isEmojiPresentation || scalar.value == 0xFE0F || scalar.value == 0x200D
                || (scalar.properties.isEmoji && scalar.value >= 0x2600))
        }))
        return Rx.replace(spaces, in: s, with: " ").trimmed
    }

    /// `phrase` occurs in `text` starting at a word boundary (plural endings still match).
    static func containsPhrase(_ text: String, _ phrase: String) -> Bool {
        guard !phrase.isEmpty else { return false }
        var searchStart = text.startIndex
        while let r = text.range(of: phrase, range: searchStart..<text.endIndex) {
            if r.lowerBound == text.startIndex || !(text[text.index(before: r.lowerBound)].isLetter
                || text[text.index(before: r.lowerBound)].isNumber) {
                return true
            }
            searchStart = text.index(after: r.lowerBound)
        }
        return false
    }
}
