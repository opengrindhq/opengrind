import Foundation

/// A design question written as a story, as the build publishes it under `story` (`formats/story.schema.json`): the page in
/// sections (the question, scope, the numbers, every step, the final design, the interview, the recap, then the deep dives), with
/// their HTML finished, and the growing map each step is read beside. Nil on a question written as a chapter.
public struct SystemDesignStory: Decodable, Sendable, Hashable {
    /// One section of the page.
    public struct Section: Decodable, Sendable, Hashable, Identifiable {
        /// What a section is, which says where it sits and how the reader marks it.
        public enum Kind: String, Decodable, Sendable, Hashable {
            case question, scope, numbers, step, final, interview, recap
            case goDeeper = "go-deeper"
            case deeper
        }

        /// A figure placed in it: its number on the page, and the stage it is shown at (nil: every stage).
        public struct Figure: Decodable, Sendable, Hashable {
            public var id: String
            public var group: String?
            public var n: Int

            public init(id: String, group: String?, n: Int) {
                self.id = id; self.group = group; self.n = n
            }
        }

        /// Its anchor: a fixed id (`question`, `scope`, …), a step's id or a deep dive's.
        public var id: String
        public var kind: Kind
        /// Its heading as written: "Step 4: Count 2 million views a second".
        public var title: String
        /// A step's number, from 1.
        public var number: Int?
        /// Its body, finished, the heading left out. A step's think-first question is `p.think` and what follows it is
        /// `div.after-think`.
        public var html: String
        /// A step's idea in a sentence, as plain text.
        public var idea: String?
        /// A step's think-first question.
        public var think: String?
        /// A step's check-yourself question.
        public var exit: String?
        /// The map's stage read beside it; nil before the map has one.
        public var map: String?
        public var figures: [Figure]
        /// The formats that show it, in a Build question's story; nil for all of them.
        public var formats: [String]?

        public init(id: String, kind: Kind, title: String, number: Int? = nil, html: String, idea: String? = nil, think: String? = nil, exit: String? = nil,
                    map: String? = nil, figures: [Figure] = [], formats: [String]? = nil) {
            self.id = id; self.kind = kind; self.title = title; self.number = number; self.html = html; self.idea = idea
            self.think = think; self.exit = exit; self.map = map; self.figures = figures; self.formats = formats
        }
    }

    /// The growing map: the board's figure, and its stages in order, each named by the step that adds it (or `final`).
    public struct Map: Decodable, Sendable, Hashable {
        public var figure: String
        public var stages: [String]
        /// The map drawn once with every stage in it (`svg[data-stages]`, a part shown at some stages only wrapped in
        /// `g[data-in][data-out]`), so a reader shows a stage, and moves between them, without drawing it again.
        public var html: String?

        public init(figure: String, stages: [String], html: String? = nil) {
            self.figure = figure; self.stages = stages; self.html = html
        }
    }

    /// What each level reaches in the interview.
    public struct Levels: Decodable, Sendable, Hashable {
        public var mid: String
        public var senior: String
        public var staff: String

        public init(mid: String, senior: String, staff: String) {
            self.mid = mid; self.senior = senior; self.staff = staff
        }
    }

    /// The recap's question for a step.
    public struct Check: Decodable, Sendable, Hashable {
        public var step: String
        public var question: String

        public init(step: String, question: String) {
            self.step = step; self.question = question
        }
    }

    public var format: Int
    /// The way into the design, such as `grow-by-pressure`.
    public var wayIn: String
    public var sections: [Section]
    public var map: Map?
    public var levels: Levels?
    public var checkYourself: [Check]
    /// What Learn, Interview and Practice read (`SystemDesignStory+Rooms.swift`). Nil until the question has them.
    public var numbers: [Number]?
    public var terms: [Term]?
    public var lesson: Lesson?
    public var interview: Interview?
    public var practice: Practice?

    public init(format: Int = 1, wayIn: String, sections: [Section], map: Map? = nil, levels: Levels? = nil, checkYourself: [Check] = [],
                numbers: [Number]? = nil, terms: [Term]? = nil, lesson: Lesson? = nil, interview: Interview? = nil, practice: Practice? = nil) {
        self.format = format; self.wayIn = wayIn; self.sections = sections; self.map = map; self.levels = levels
        self.checkYourself = checkYourself
        self.numbers = numbers; self.terms = terms; self.lesson = lesson; self.interview = interview; self.practice = practice
    }

    /// The steps, in order.
    public var steps: [Section] { sections.filter { $0.kind == .step } }

    /// The story as one of a Build question's formats shows it: without the sections other formats keep to themselves.
    public func shown(in format: String) -> SystemDesignStory {
        var story = self
        story.sections = sections.filter { $0.formats?.contains(format) ?? true }
        return story
    }
}
