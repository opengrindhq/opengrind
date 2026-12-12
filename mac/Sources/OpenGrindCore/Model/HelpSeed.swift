import Foundation

/// What a help session starts from: the practice attempt as it stands when the learner asks for help, and what
/// they did on the question before. The room fills it; the engine joins at the stage the work shows (`joinStage`), with the hints
/// already shown counted on its one hint ladder, and records a failing last run for `run yours`.
///
/// Times are seconds into the attempt, the practice's own clock. Every field but `code` may be empty, so a room that has less
/// (a design page, a card, a story) fills what it has. Saved in the session's config, as the rest of the config is.
public struct HelpSeed: Codable, Sendable, Hashable {
    /// The editor's text now, in the config's language. A Build project in `BuildProjectText`'s form.
    public var code: String
    /// The drafts of the editor's other languages.
    public var drafts: [CodeDraft]
    /// Every run of the attempt, oldest first, with its result (the first failure and the printed output are in it).
    public var runs: [TestRunRecord]
    /// The hints the learner opened, in order.
    public var hints: [HintShown]
    /// When the learner showed the solution; nil while they haven't.
    public var solutionShownAt: TimeInterval?
    /// How long the attempt had been open when help was asked for.
    public var openSeconds: TimeInterval
    /// Earlier help sessions on this question, oldest first: turning help on again picks up the conversation.
    public var earlier: [EarlierHelp]
    /// The question's earlier attempts, newest first.
    public var past: [PastAttempt]
    /// What the room's editor started from, when it isn't the session's own starter (a Build practice room's project): lines of
    /// it are not theirs.
    public var starter: String?
    /// A Build attempt's format and stages; nil for any other question.
    public var build: BuildAttempt?
    /// A system design page: whether anything was drawn on its board when help was asked for. Nil for any other question.
    public var drawn: Bool?
    /// A card's marks or whether a story is attached; nil for any other question.
    public var talk: TalkAttempt?
    /// A Codebase room's work so far: its work log and the phases open; nil for any other question. Its runs
    /// are `runs`, with each hidden or large test's id and values taken out, as the room shows them.
    public var codebase: CodebaseWork?
    /// A story question's checkpoints, each a case and what passing it looks like, when the learner finished and asked Sam to check
    /// their board against them. Nil for any other help.
    public var checkpoints: [String]? = nil

    public init(
        code: String, drafts: [CodeDraft] = [], runs: [TestRunRecord] = [], hints: [HintShown] = [], solutionShownAt: TimeInterval? = nil,
        openSeconds: TimeInterval = 0, earlier: [EarlierHelp] = [], past: [PastAttempt] = [], starter: String? = nil,
        build: BuildAttempt? = nil, drawn: Bool? = nil, talk: TalkAttempt? = nil, codebase: CodebaseWork? = nil
    ) {
        self.code = code; self.drafts = drafts; self.runs = runs; self.hints = hints; self.solutionShownAt = solutionShownAt
        self.openSeconds = openSeconds; self.earlier = earlier; self.past = past; self.starter = starter; self.build = build
        self.drawn = drawn; self.talk = talk; self.codebase = codebase
    }

    public var solutionShown: Bool { solutionShownAt != nil }

    /// The highest hint level opened, 0 for none.
    public var hintLevel: Int { hints.map(\.level).max() ?? 0 }

    /// The last run, when the code is still what it ran: the run `run yours` can show at the join.
    public var lastRunOfCodeNow: TestRunRecord? {
        guard let last = runs.last, last.code == code else { return nil }
        return last
    }

    /// The stage help joins at, from the work alone: a failing last run is testing, code of their own is coding, and nothing
    /// written yet is the idea (approach). `starter` is the editor's starting text, whose lines are not theirs. A system design
    /// page has no code: an empty board starts from the requirements (clarify), a drawing is worked from in the high-level design.
    public func joinStage(starter: String) -> Phase {
        // A Codebase room has one stage of work across its phases; the phases themselves are the room's.
        if codebase != nil { return .coding }
        if let drawn { return drawn ? .coding : .clarify }
        if let last = runs.last, !last.result.passedEveryTest, build?.format.testsJudge != false { return .testing }
        return OwnCode.count(in: code, starter: self.starter ?? starter) > 0 ? .coding : .approach
    }

    /// A Build attempt as it stands: the format practised, and how far it got. Help runs every format but
    /// classic as implementation, from the stage open (machine coding: its last main stage, every requirement already shown).
    public struct BuildAttempt: Codable, Sendable, Hashable {
        public var format: BuildFormat
        /// The stage the help session opens at; nil in classic.
        public var stage: String?
        /// The stages skipped on purpose: they don't hold the next one shut.
        public var skipped: [String]
        /// Classic: what an interviewer tells only when asked, as far as they have drawn it out.
        public var drawnOut: [String]
        public init(format: BuildFormat, stage: String? = nil, skipped: [String] = [], drawnOut: [String] = []) {
            self.format = format; self.stage = stage; self.skipped = skipped; self.drawnOut = drawnOut
        }
    }

    /// A Codebase room as it stands: every work log line so far, and the phases open on their screen.
    public struct CodebaseWork: Codable, Sendable, Hashable {
        public var log: [CodebaseWorkLogLine]
        public var open: [String]
        public init(log: [CodebaseWorkLogLine], open: [String]) { self.log = log; self.open = open }
    }

    /// A card or story question as the page left it. A card's answer shown is `solutionShownAt`; a story's
    /// fields are `code`, as `TalkNotes.storyText` writes them.
    public struct TalkAttempt: Codable, Sendable, Hashable {
        /// A card: the mark last given ("Partly"), how many times it was marked, and when last. Nil and 0 when never marked.
        public var lastMark: String?
        public var timesMarked: Int
        public var markedAt: Date?
        /// A story question: whether a saved story of theirs is on it (else the fields are a draft).
        public var storyAttached: Bool
        public init(lastMark: String? = nil, timesMarked: Int = 0, markedAt: Date? = nil, storyAttached: Bool = false) {
            self.lastMark = lastMark; self.timesMarked = timesMarked; self.markedAt = markedAt; self.storyAttached = storyAttached
        }
    }

    /// A hint the learner opened.
    public struct HintShown: Codable, Sendable, Hashable {
        public var level: Int
        public var at: TimeInterval
        public init(level: Int, at: TimeInterval) { self.level = level; self.at = at }
    }

    /// An earlier help session on the question: what was said.
    public struct EarlierHelp: Codable, Sendable, Hashable {
        public var transcript: [TranscriptEntry]
        public init(transcript: [TranscriptEntry]) { self.transcript = transcript }
    }

    /// One earlier attempt: how they met the question and how it ended, in History's words ("learned", "practised",
    /// "interviewed"; "passed", "failed", "with help").
    public struct PastAttempt: Codable, Sendable, Hashable {
        public var how: String
        public var outcome: String?
        public var date: Date?
        public init(how: String, outcome: String? = nil, date: Date? = nil) { self.how = how; self.outcome = outcome; self.date = date }
    }

    public init(from decoder: any Decoder) throws {
        let c = try decoder.container(keyedBy: CodingKeys.self)
        code = try c.decode(String.self, forKey: .code)
        drafts = try c.decodeIfPresent([CodeDraft].self, forKey: .drafts) ?? []
        runs = try c.decodeIfPresent([TestRunRecord].self, forKey: .runs) ?? []
        hints = try c.decodeIfPresent([HintShown].self, forKey: .hints) ?? []
        solutionShownAt = try c.decodeIfPresent(TimeInterval.self, forKey: .solutionShownAt)
        openSeconds = try c.decodeIfPresent(TimeInterval.self, forKey: .openSeconds) ?? 0
        earlier = try c.decodeIfPresent([EarlierHelp].self, forKey: .earlier) ?? []
        past = try c.decodeIfPresent([PastAttempt].self, forKey: .past) ?? []
        starter = try c.decodeIfPresent(String.self, forKey: .starter)
        build = try c.decodeIfPresent(BuildAttempt.self, forKey: .build)
        drawn = try c.decodeIfPresent(Bool.self, forKey: .drawn)
        talk = try c.decodeIfPresent(TalkAttempt.self, forKey: .talk)
        codebase = try c.decodeIfPresent(CodebaseWork.self, forKey: .codebase)
    }
}

/// A test run as the engine recorded it: when, against which code, and the result.
public struct TestRunRecord: Codable, Sendable, Hashable {
    /// Seconds since the interview started.
    public var at: TimeInterval
    public var code: String
    public var result: RunResult
    public init(at: TimeInterval, code: String, result: RunResult) { self.at = at; self.code = code; self.result = result }
}
