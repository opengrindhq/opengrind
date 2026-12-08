import Foundation

/// What is on the board, from the page (`formats/board.schema.json` report). `text` is built by the page from
/// `formats/sheet.json`'s report words alone, at most 400 characters; Swift passes it to a model and never rebuilds it.
public struct BoardReport: Codable, Sendable, Hashable {
    /// The last cue seq applied; 0 after open.
    public var through: Int
    public var focus: String?
    /// Oldest first.
    public var figures: [Figure]
    public var text: String

    /// The marks the last reply took off for age (`formats/figure.json` marks.ageing); the text names them too.
    public var aged: [Aged]?
    /// The run on the board, when one is (`formats/board.schema.json` report.run): the page builds its line from
    /// `formats/sheet.json` report.run, and it goes to the model after `text`.
    public var run: Run?

    public init(through: Int = 0, focus: String? = nil, figures: [Figure] = [], text: String = "", aged: [Aged]? = nil, run: Run? = nil) {
        self.through = through; self.focus = focus; self.figures = figures; self.text = text; self.aged = aged; self.run = run
    }

    /// What a model was last told of the board: the seq applied, the text and the run line, since a reply's ageing changes the
    /// text alone and a step changes the run line.
    public var told: String { "\(through)\n\(text)" + (run.map { "\n" + $0.text } ?? "") }

    /// The run on the board. `text` is at most `formats/sheet.json` report.runMost code points.
    public struct Run: Codable, Sendable, Hashable {
        public var solution: String
        public var test: String
        /// The step shown; 0 is the start.
        public var step: Int
        /// The last step.
        public var last: Int
        public var text: String

        public init(solution: String, test: String, step: Int, last: Int, text: String) {
            self.solution = solution; self.test = test; self.step = step; self.last = last; self.text = text
        }
    }

    public struct Aged: Codable, Sendable, Hashable {
        public var figure: String
        public var id: String

        public init(figure: String, id: String) {
            self.figure = figure; self.id = id
        }
    }

    public struct Figure: Codable, Sendable, Hashable {
        public var id: String
        public var form: String
        public var style: String?
        public var title: String
        public var made: String
        public var illustration: Bool?
        /// The learner erased all its ink.
        public var gone: Bool?
        /// A scene's figures by id, in order; nil for a figure that is no scene. An address may name a member before its colon,
        /// so the host counts each as on the board (`formats/cues.json` reading.shown).
        public var members: [String]?
        public var groups: [Group]
        public var marks: [Mark]

        public init(id: String, form: String, style: String? = nil, title: String, made: String, illustration: Bool? = nil, gone: Bool? = nil,
                    members: [String]? = nil, groups: [Group] = [], marks: [Mark] = []) {
            self.id = id; self.form = form; self.style = style; self.title = title; self.made = made
            self.illustration = illustration; self.gone = gone; self.members = members; self.groups = groups; self.marks = marks
        }
    }

    public struct Group: Codable, Sendable, Hashable {
        public var id: String
        public var label: String?
        public var shown: Bool
        public var parts: Int
        public var partsShown: Int

        public init(id: String, label: String? = nil, shown: Bool, parts: Int, partsShown: Int) {
            self.id = id; self.label = label; self.shown = shown; self.parts = parts; self.partsShown = partsShown
        }
    }

    public struct Mark: Codable, Sendable, Hashable {
        public var id: String
        public var kind: String
        public var at: [String]
        public var words: String?
        public var tone: String?
        public var hidden: Bool

        public init(id: String, kind: String, at: [String], words: String? = nil, tone: String? = nil, hidden: Bool = false) {
            self.id = id; self.kind = kind; self.at = at; self.words = words; self.tone = tone; self.hidden = hidden
        }
    }
}
