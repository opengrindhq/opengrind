import Foundation
import OpenGrindCore

/// What Learn, Interview and Practice read from a story question: its words (`terms.yaml`), its numbers (`numbers.yaml`), and the
/// written lesson, interview and practice (`lesson.yaml`, `interview.yaml`, `practice.yaml`), each with its numbers filled in by
/// the build. The YAML's own keys are kept (`wrong_roads`, `self_check`, `held_back`), so the page reads as the files do.
extension SystemDesignStory {
    /// A word of `terms.yaml`.
    public struct Term: Decodable, Sendable, Hashable {
        public var id: String
        public var name: String
        public var plain: String
        public var step: String
        public var also: [String]?
        public var heldBack: Bool?
        public var sayInstead: String?

        public init(id: String, name: String, plain: String, step: String, also: [String]? = nil, heldBack: Bool? = nil,
                    sayInstead: String? = nil) {
            self.id = id; self.name = name; self.plain = plain; self.step = step; self.also = also; self.heldBack = heldBack
            self.sayInstead = sayInstead
        }

        enum CodingKeys: String, CodingKey { case id, name, plain, step, also, heldBack = "held_back", sayInstead = "say_instead" }
    }

    /// A number of `numbers.yaml`, computed: its text is what every page and line says.
    public struct Number: Decodable, Sendable, Hashable {
        public var id: String
        public var label: String
        public var kind: String
        public var text: String
        /// The text as it is said aloud ("2 million views a second").
        public var said: String?
        public var worked: String?
        public var aside: Bool?

        public init(id: String, label: String, kind: String, text: String, said: String? = nil, worked: String? = nil, aside: Bool? = nil) {
            self.id = id; self.label = label; self.kind = kind; self.text = text; self.said = said; self.worked = worked; self.aside = aside
        }
    }

    /// A board move or a picture a step shows: `<figure>`, `<figure>@<group>`, or `map@<step>` for the growing map.
    public typealias PictureRef = String

    /// `lesson.yaml`: a step for every step of the outline, in order, and the recap.
    public struct Lesson: Decodable, Sendable, Hashable {
        public struct Step: Decodable, Sendable, Hashable {
            public struct Answers: Decodable, Sendable, Hashable {
                public var right: [String]?
                public var wrong: [Wrong]?
                public init(right: [String]? = nil, wrong: [Wrong]? = nil) { self.right = right; self.wrong = wrong }
            }

            public struct Wrong: Decodable, Sendable, Hashable {
                public var says: String
                public var breaks: String
                public var shows: PictureRef?
                public init(says: String, breaks: String, shows: PictureRef? = nil) { self.says = says; self.breaks = breaks; self.shows = shows }
            }

            public var step: String
            public var frame: String
            public var ask: String
            public var answers: Answers
            public var hint: String
            public var beats: [Beat]
            public var term: String?

            public init(step: String, frame: String, ask: String, answers: Answers, hint: String, beats: [Beat], term: String? = nil) {
                self.step = step; self.frame = frame; self.ask = ask; self.answers = answers; self.hint = hint; self.beats = beats
                self.term = term
            }
        }

        public struct Beat: Decodable, Sendable, Hashable {
            public var say: String
            public var board: PictureRef?
            public var note: String?
            public init(say: String, board: PictureRef? = nil, note: String? = nil) { self.say = say; self.board = board; self.note = note }
        }

        public var steps: [Step]
        public var recap: [Beat]

        public init(steps: [Step], recap: [Beat] = []) { self.steps = steps; self.recap = recap }

        public init(from decoder: any Decoder) throws {
            let c = try decoder.container(keyedBy: CodingKeys.self)
            steps = try c.decode([Step].self, forKey: .steps)
            recap = try c.decodeIfPresent([Beat].self, forKey: .recap) ?? []
        }

        enum CodingKeys: String, CodingKey { case steps, recap }
    }

    /// `interview.yaml`.
    public struct Interview: Decodable, Sendable, Hashable {
        public struct Clarification: Decodable, Sendable, Hashable {
            public var ask: String
            public var answer: String
            public var shows: PictureRef?
            public init(ask: String, answer: String, shows: PictureRef? = nil) { self.ask = ask; self.answer = answer; self.shows = shows }
        }

        public struct Phase: Decodable, Sendable, Hashable {
            public var phase: String
            public var minutes: Double
            public var steps: [String]
            public init(phase: String, minutes: Double, steps: [String] = []) { self.phase = phase; self.minutes = minutes; self.steps = steps }
        }

        public struct Probe: Decodable, Sendable, Hashable {
            public var step: String
            public var first: String
            public var push: [String]?
            public var good: String
            public init(step: String, first: String, push: [String]? = nil, good: String) {
                self.step = step; self.first = first; self.push = push; self.good = good
            }
        }

        public struct WrongRoad: Decodable, Sendable, Hashable {
            public var says: String
            public var exposes: String
            public var shows: PictureRef?
            public init(says: String, exposes: String, shows: PictureRef? = nil) { self.says = says; self.exposes = exposes; self.shows = shows }
        }

        public struct Row: Decodable, Sendable, Hashable {
            public var dimension: String
            public var strong: String
            public var weak: String
            public var level: [String: String]?
            public init(dimension: String, strong: String, weak: String, level: [String: String]? = nil) {
                self.dimension = dimension; self.strong = strong; self.weak = weak; self.level = level
            }
        }

        public var opening: String
        public var clarifications: [Clarification]
        public var path: [Phase]
        public var probes: [Probe]
        public var wrongRoads: [WrongRoad]
        public var levels: Levels?
        public var rubric: [Row]
        public var notes: String?

        public init(opening: String, clarifications: [Clarification] = [], path: [Phase] = [], probes: [Probe] = [],
                    wrongRoads: [WrongRoad] = [], levels: Levels? = nil, rubric: [Row] = [], notes: String? = nil) {
            self.opening = opening; self.clarifications = clarifications; self.path = path; self.probes = probes
            self.wrongRoads = wrongRoads; self.levels = levels; self.rubric = rubric; self.notes = notes
        }

        public init(from decoder: any Decoder) throws {
            let c = try decoder.container(keyedBy: CodingKeys.self)
            opening = try c.decode(String.self, forKey: .opening)
            clarifications = try c.decodeIfPresent([Clarification].self, forKey: .clarifications) ?? []
            path = try c.decodeIfPresent([Phase].self, forKey: .path) ?? []
            probes = try c.decodeIfPresent([Probe].self, forKey: .probes) ?? []
            wrongRoads = try c.decodeIfPresent([WrongRoad].self, forKey: .wrongRoads) ?? []
            levels = try c.decodeIfPresent(Levels.self, forKey: .levels)
            rubric = try c.decodeIfPresent([Row].self, forKey: .rubric) ?? []
            notes = try c.decodeIfPresent(String.self, forKey: .notes)
        }

        enum CodingKeys: String, CodingKey { case opening, clarifications, path, probes, wrongRoads = "wrong_roads", levels, rubric, notes }
    }

    /// `practice.yaml`: what the learner is asked to design alone, and the cases their board is checked against at Finish.
    public struct Practice: Decodable, Sendable, Hashable {
        public struct Part: Decodable, Sendable, Hashable {
            public var part: String
            public var minutes: Double
            public init(part: String, minutes: Double) { self.part = part; self.minutes = minutes }
        }

        /// A case the finished board should pass: the situation, what passing looks like, the steps that teach it and three
        /// hints, gentlest first.
        public struct Checkpoint: Decodable, Sendable, Hashable, Identifiable {
            public var id: String
            public var `case`: String
            public var passes: String
            public var steps: [String]
            public var hints: [String]
            public init(id: String, case: String, passes: String, steps: [String] = [], hints: [String] = []) {
                self.id = id; self.case = `case`; self.passes = passes; self.steps = steps; self.hints = hints
            }
        }

        public struct SelfCheck: Decodable, Sendable, Hashable {
            public var mid: [String]
            public var senior: [String]
            public var staff: [String]
            public init(mid: [String] = [], senior: [String] = [], staff: [String] = []) { self.mid = mid; self.senior = senior; self.staff = staff }
        }

        public struct Variant: Decodable, Sendable, Hashable {
            public var id: String
            public var title: String
            public var change: String
            public init(id: String, title: String, change: String) { self.id = id; self.title = title; self.change = change }
        }

        public var brief: String
        public var plan: [Part]
        public var checkpoints: [Checkpoint]
        public var selfCheck: SelfCheck?
        public var variants: [Variant]?

        public init(brief: String, plan: [Part] = [], checkpoints: [Checkpoint] = [], selfCheck: SelfCheck? = nil, variants: [Variant]? = nil) {
            self.brief = brief; self.plan = plan; self.checkpoints = checkpoints; self.selfCheck = selfCheck; self.variants = variants
        }

        public init(from decoder: any Decoder) throws {
            let c = try decoder.container(keyedBy: CodingKeys.self)
            brief = try c.decode(String.self, forKey: .brief)
            plan = try c.decodeIfPresent([Part].self, forKey: .plan) ?? []
            checkpoints = try c.decodeIfPresent([Checkpoint].self, forKey: .checkpoints) ?? []
            selfCheck = try c.decodeIfPresent(SelfCheck.self, forKey: .selfCheck)
            variants = try c.decodeIfPresent([Variant].self, forKey: .variants)
        }

        enum CodingKeys: String, CodingKey { case brief, plan, checkpoints, selfCheck = "self_check", variants }
    }
}

// MARK: - The rooms' dossier

extension SystemDesignStory {
    /// Whether Learn and Interview can run on it: it has its written lesson and interview.
    public var hasRooms: Bool { lesson != nil && interview != nil }

    /// A step's title without its "Step N: ", as the lesson's step list shows it.
    public static func plainTitle(_ title: String) -> String {
        guard let colon = title.range(of: ": "), title.hasPrefix("Step ") else { return title }
        return String(title[colon.upperBound...])
    }

    /// The map's group shown at an outline step (`map@<step>`): the step's own stage, else the latest stage before it; `final`
    /// is the final stage, or the last one when the map adds nothing at the end. Nil before the map has a stage, or without a map.
    func mapGroup(at step: String) -> String? {
        guard let map else { return nil }
        if map.stages.contains(step) { return step }
        let order = steps.map(\.id)
        let at = step == "final" ? order.count : order.firstIndex(of: step) ?? -1
        guard at >= 0 else { return nil }
        return map.stages.last { stage in (order.firstIndex(of: stage) ?? .max) < at }
    }

    /// A picture reference as the board's menu names it: `map@<step>` is the map's figure at that step's group, `<figure>@<group>`
    /// is `<figure>:<group>`, a bare figure stays. Nil for the map before it has a stage.
    public func figureName(_ ref: PictureRef) -> String? {
        let parts = ref.split(separator: "@", maxSplits: 1).map(String.init)
        guard parts.count == 2 else { return ref }
        if parts[0] == "map" {
            guard let map, let group = mapGroup(at: parts[1]) else { return nil }
            return "\(map.figure):\(group)"
        }
        return "\(parts[0]):\(parts[1])"
    }

    /// The written lesson as the teacher's notes: each step framed, asked, its answers foreseen, its beats in order with their
    /// board moves, its exit and its word; then the recap. Steps the lesson doesn't write are left out. Nil without a lesson.
    public func lessonNotes() -> TeachingNotes? {
        guard let lesson, !lesson.steps.isEmpty else { return nil }
        let byID = Dictionary(steps.map { ($0.id, $0) }, uniquingKeysWith: { a, _ in a })
        let words = Dictionary((terms ?? []).map { ($0.id, $0) }, uniquingKeysWith: { a, _ in a })
        func beat(_ b: Lesson.Beat) -> StoryBeat { StoryBeat(say: b.say, board: b.board.flatMap(figureName), note: b.note) }
        func term(_ t: Term) -> StoryTerm {
            StoryTerm(name: t.name, plain: t.plain, step: t.step, also: t.also, heldBack: t.heldBack, sayInstead: t.sayInstead)
        }
        let written: [TeachingNotes.LessonStep] = lesson.steps.compactMap { s in
            guard let section = byID[s.step] else { return nil }
            let map = mapGroup(at: s.step).map { "\(self.map?.figure ?? DossierFigures.map):\($0)" }
            let wrong = (s.answers.wrong ?? []).map { StoryWrongAnswer(says: $0.says, breaks: $0.breaks, shows: $0.shows.flatMap(figureName)) }
            let beats = s.beats.map(beat)
            let story = StoryStep(
                id: s.step, title: Self.plainTitle(section.title), frame: s.frame, right: s.answers.right ?? [], wrong: wrong,
                hint: s.hint, beats: beats, exit: section.exit, term: (s.term ?? "").isEmpty ? nil : words[s.term ?? ""].map(term), map: map)
            // The step's figures, its map stage last, so the step's part of the map is the one it lights (`LessonOutline.mapPart`).
            var figures: [String] = []
            for name in beats.compactMap(\.board) + wrong.compactMap(\.shows) where !figures.contains(name) && name != map {
                if DossierFigures.figureID(name) == DossierFigures.map { continue }
                figures.append(name)
            }
            if let map { figures.append(map) }
            let goal = section.exit.map { "They can answer: \($0)" } ?? (s.answers.right ?? []).joined(separator: "; ")
            return TeachingNotes.LessonStep(ask: s.ask, goal: goal, figures: figures.isEmpty ? nil : figures, story: story)
        }
        return TeachingNotes(intuition: "", lesson: written, recap: lesson.recap.map(beat), terms: (terms ?? []).map(term))
    }

    /// The question as the engine takes it, from the story's interview, lesson, practice and words: the clarifications, the steps
    /// as the ways to design it, the wrong roads, the checkpoints' hints, the probes as deep dives, the rubric with each level's
    /// line, the held-back words and what to say instead, and the page itself as the written solution.
    func dossier(question: SystemDesignQuestion, trackName: String?) -> ProblemDossier? {
        guard let interview, let teaching = lessonNotes() else { return nil }
        let titles = Dictionary(steps.map { ($0.id, Self.plainTitle($0.title)) }, uniquingKeysWith: { a, _ in a })
        let ideas = Dictionary(steps.compactMap { s in s.idea.map { (s.id, $0) } }, uniquingKeysWith: { a, _ in a })
        let lessonSteps = lesson?.steps ?? []
        let ladder = lessonSteps.enumerated().map { i, s in
            SolutionStep(id: s.step, name: titles[s.step] ?? s.step, idea: ideas[s.step] ?? s.frame, timeComplexity: "", spaceComplexity: "",
                         optimal: i == lessonSteps.count - 1, keyInsight: (s.answers.right ?? []).joined(separator: "; "), commonBugs: [])
        }
        let wrong = interview.wrongRoads.enumerated().map { i, w in
            var approach = WrongApproach(id: "wrong-\(i + 1)", idea: w.says, whyWrong: w.exposes, counterexample: "", probe: "")
            approach.figures = w.shows.flatMap(figureName).map { [$0] }
            return approach
        }
        var hints: [Hint] = []
        for checkpoint in practice?.checkpoints ?? [] {
            for (i, text) in checkpoint.hints.enumerated() { hints.append(Hint(level: i + 1, text: text, when: checkpoint.case)) }
        }
        let held = (terms ?? []).filter { $0.heldBack == true }
        let rubric = interview.rubric.compactMap { row -> RubricItem? in
            guard let dimension = RubricDimension(rawValue: row.dimension) else { return nil }
            let levels = ["mid", "senior", "staff"].compactMap { l in row.level?[l].map { "\(l.capitalized): \($0)" } }
            return RubricItem(dimension: dimension, strong: ([row.strong] + levels).joined(separator: " "), weak: row.weak)
        }
        var out = ProblemDossier(
            id: question.id, title: question.title, difficulty: question.difficulty.commonLevel, topics: [], statement: question.statement,
            examples: [], constraints: [], signature: .function(FunctionSignature(name: "design", params: [], returns: .void)),
            clarifications: interview.clarifications.map { Clarification(question: $0.ask, answer: $0.answer, figures: $0.shows.flatMap(figureName).map { [$0] }) },
            solutionLadder: ladder, wrongApproaches: wrong, hints: hints, tests: [], followUps: [],
            timePlan: DesignRound(trackID: question.track).timePlan, rubric: rubric, neverReveal: held.map(\.name),
            vocabulary: (terms ?? []).flatMap { [$0.name] + ($0.also ?? []) }, interviewerNotes: interviewerNotes(interview, titles: titles),
            provenance: "catalog")
        out.teaching = teaching
        out.safeWords = held.compactMap { t in t.sayInstead.map { SafeWord(phrase: t.name, say: $0) } }
        out.design = DesignNotes(
            level: question.difficulty.rawValue, track: trackName ?? question.track, referenceDesign: referenceText(),
            scale: (numbers ?? []).filter { $0.kind == "assumption" && $0.aside != true }.map { n in "\(n.label): \(n.said ?? n.text)" + (n.worked.map { " (\($0))" } ?? "") },
            deepDives: interview.probes.map { p in
                FollowUp(question: p.first, goodAnswer: p.good, push: (p.push ?? []).isEmpty ? nil : (p.push ?? []).joined(separator: " Then: "))
            },
            trackID: question.track)
        return out
    }

    /// The interviewer's notes: the writer's notes, the opening line, the path with its minutes, and what each level reaches.
    /// Judged interviews handed over the fixes and the sizes the candidate should have worked out.
    static let noAnswersGiven = "Give no answer of theirs away: a good answer, a fix, a size or a sum below is for judging and pushing, never to say. When they are stuck, ask a smaller question; never name the mechanism or its numbers. Quote back only what they said: a number from these notes is yours, never \"you had\"."

    func interviewerNotes(_ interview: Interview, titles: [String: String]) -> String {
        var out: [String] = []
        if let notes = interview.notes, !notes.isEmpty { out.append(notes) }
        out.append("Open with: \(interview.opening)")
        out.append(Self.noAnswersGiven)
        if !interview.path.isEmpty {
            out.append("The path, in order:\n" + interview.path.map { p in
                let steps = p.steps.compactMap { titles[$0] }
                return "- \(p.phase), about \(Int(p.minutes.rounded())) min" + (steps.isEmpty ? "" : ": " + steps.joined(separator: "; "))
            }.joined(separator: "\n"))
        }
        if let l = interview.levels ?? levels {
            out.append("What each level reaches:\n- Mid: \(l.mid)\n- Senior: \(l.senior)\n- Staff: \(l.staff)")
        }
        return out.joined(separator: "\n\n")
    }

    /// The page as plain text for the second interviewer, the mentor and the report: each section under its heading, drawings
    /// left out (their captions stay).
    func referenceText() -> String {
        sections.map { s in
            let html = s.html.replacingOccurrences(of: "<svg\\b[\\s\\S]*?</svg>", with: "", options: .regularExpression)
                .replacingOccurrences(of: "</(div|figcaption|figure|summary)>", with: "\n", options: .regularExpression)
                .replacingOccurrences(of: "</t[dh]>", with: " | ", options: .regularExpression)
            return "## \(s.title)\n" + CodebaseRoundNotes.plainText(html: html)
        }.joined(separator: "\n\n")
    }
}

/// The figure ids a design lesson leans on, here for the story's notes: the map's id, and an entry's figure id.
enum DossierFigures {
    static let map = "diagram"
    static func figureID(_ entry: String) -> String { String(entry.prefix { $0 != ":" }) }
}
