import Foundation

/// A walkthrough's lesson plan: the steps the teacher takes in order, the last of them a recap.
public struct LessonOutline: Sendable, Hashable {
    public struct Step: Sendable, Hashable {
        /// What the step list shows: the step's question on one line, an approach's name, or a fixed title ("Recap").
        public var title: String
        /// The question the step answers, what the learner should come away with, and the figures that go up in it.
        public var ask: String
        public var goal: String
        public var figures: [String]
        public var isRecap: Bool
        /// The code step: the solution goes into the editor as its reply starts to play (a coding or SQL lesson's only).
        public var isCode: Bool
        /// What of the dossier the step teaches, named for the live state: a ladder or wrong-approach id, or a recorded run.
        public var material: String?
        /// The recorded run the material names, step by step (`LessonOutline.runSteps`): what one step covers and what each
        /// writes, so the teacher reads the board's numbers rather than guesses them. Nil when it names none.
        public var run: String?
        /// The step as a story question's lesson writes it: its frame, expected answers, hint, beats and exit check. Nil in
        /// every other lesson.
        public var story: StoryStep?

        public init(title: String, ask: String, goal: String, figures: [String] = [], isRecap: Bool = false, isCode: Bool = false,
                    material: String? = nil, run: String? = nil, story: StoryStep? = nil) {
            self.title = title; self.ask = ask; self.goal = goal; self.figures = figures; self.isRecap = isRecap
            self.isCode = isCode; self.material = material; self.run = run; self.story = story
        }
    }

    public var steps: [Step]

    public init(steps: [Step]) { self.steps = steps }

    /// The Build stage of the step at `index`, from 0: the first step's before any is heard, and none for a step that takes none.
    func stage(at index: Int?) -> String? {
        let i = index ?? steps.firstIndex { $0.story?.stage != nil } ?? 0
        return steps.indices.contains(i) ? steps[i].story?.stage : nil
    }

    /// The outline for a question, or nil when its kind has none: the lesson is then Socratic, whatever the style says.
    /// Every lesson opens on the whole thing before its parts: system design on its whole-system map, Build on its class
    /// picture (each "The big picture"), DSA and SQL on the idea seen on a small example. System design explains the question
    /// first ("The question", with the question's picture from `board`'s menu), then takes the dossier's `teaching.lesson` as
    /// written, then a recap. A coding or SQL outline is built from the ladder, the wrong
    /// approaches, the recorded runs on the board (`board`'s facts) and the follow-ups. A Build lesson takes its
    /// `teaching.lesson` as written, then the reference project as its code step, then a recap.
    public init?(dossier: ProblemDossier, board: BoardData? = nil) {
        switch dossier.format {
        case .systemDesign:
            // The same numbered steps the teacher's prompt lists, opening and recap included, so a [STEP n] means one step to
            // both.
            guard let teaching = dossier.teaching, !teaching.lesson.isEmpty else { return nil }
            let numbered = DossierRenderer.walkthroughSteps(teaching, menu: DossierRenderer.menuFigures(board))
            let opens = DossierRenderer.opensWithMap(teaching)
            steps = numbered.enumerated().map { i, step in
                let last = i == numbered.count - 1
                let title = last ? Self.recapTitle : i == 0 ? Self.questionTitle : i == 1 && opens ? Self.bigPictureTitle
                    : step.story.map { Self.oneLine($0.title) } ?? Self.oneLine(step.ask)
                return Step(title: title, ask: Self.oneLine(step.ask),
                            goal: Self.oneLine(step.goal), figures: step.figures ?? [], isRecap: last, story: step.story)
            }
        case .coding:
            guard let steps = Self.codingSteps(dossier, board: board) else { return nil }
            self.steps = steps
        case .build:
            guard let steps = Self.buildSteps(dossier, board: board) else { return nil }
            self.steps = steps
        case .card, .story, .codebase:
            return nil
        }
    }

    /// A Build lesson: the classes' map first when its steps show the class picture, its written steps (6 to 11, each a
    /// question with its class diagrams), the reference project on screen, and a recap on the map. Nil outside a Build round,
    /// without a written lesson, or without a reference project. With the map on the board, a step's class picture is the map:
    /// `classes:boards` becomes `classes-map:boards`, that stage's change on the map, so the full class picture goes up only when
    /// the learner asks for it (a judged lesson ended on it, every member at once, read at 67%). A written lesson keeps its steps as
    /// written, has no big picture before them (its map grows from the first), and its recap says its own beats.
    static func buildSteps(_ d: ProblemDossier, board: BoardData? = nil) -> [Step]? {
        guard d.isBuildRound, let teaching = d.teaching, !teaching.lesson.isEmpty, solutionProject(d, in: .python) != nil
        else { return nil }
        let opens = !teaching.isStory
            && teaching.lesson.contains { ($0.figures ?? []).contains { DossierRenderer.figureID($0) == classesFigure } }
        let map = hasClassesMap(board)
        var steps = opens ? [buildBigPicture(board: board, upTo: firstClassesGroup(teaching))] : []
        steps += teaching.lesson.map { step in
            Step(title: oneLine(step.story?.title ?? step.ask), ask: oneLine(step.ask), goal: oneLine(step.goal),
                 figures: (step.figures ?? []).map { map ? onTheMap($0) : $0 }, story: step.story)
        }
        steps.append(Step(title: "The code", ask: "How does the project say it, file by file?",
                          goal: "Each class on screen, pointed at by file and line, tied to the decision it owns, and the main call "
                              + "followed through the files.", isCode: true, material: "the reference project, on screen"))
        if teaching.isStory {
            let recap = DossierRenderer.storyRecapStep(teaching, map: classesMapFigure)
            steps.append(Step(title: recapTitle, ask: recap.ask, goal: recap.goal, figures: recap.figures ?? [], isRecap: true))
            return steps
        }
        steps.append(Step(title: recapTitle, ask: "Recap: what shaped the design?",
                          goal: "Names the decisions that shaped the classes, the trap to avoid and the one idea to keep.",
                          figures: map ? [classesMapFigure] : [], isRecap: true))
        return steps
    }

    /// Whether the board's menu has the classes' map.
    static func hasClassesMap(_ board: BoardData?) -> Bool {
        (board?.facts["figures"]?.arrayValue ?? []).contains { $0["id"]?.stringValue == classesMapFigure }
    }

    /// A step's figure name with the class picture read as its map: `classes` and `classes:G` name the map.
    static func onTheMap(_ name: String) -> String {
        DossierRenderer.figureID(name) == classesFigure ? classesMapFigure + name.dropFirst(classesFigure.count) : name
    }

    /// The code step's index, from 0; nil in a lesson without one.
    public var codeStep: Int? { steps.firstIndex(where: \.isCode) }

    /// What the step list shows for the last step.
    static let recapTitle = "Recap"

    /// What the step list shows for a design lesson's first step, the question explained before any part of the solution.
    static let questionTitle = "The question"

    /// What the step list shows for a design or Build lesson's opening step, and for a DSA or SQL one's.
    static let bigPictureTitle = "The big picture"
    static let smallExampleTitle = "The idea on a small example"

    /// A Build lesson's class picture: the figure its steps show the classes on, a group at a time.
    static let classesFigure = "classes"
    /// Its map: the same classes and lines without their members, which the build adds beside every class picture. A round of
    /// judged lessons opened on the whole class picture, eleven methods on one class, read at 67%.
    static let classesMapFigure = "classes-map"

    /// A Build lesson's opening: the classes' map, each class in a sentence, one call followed through them. The full class
    /// picture only when the board has no map. As a design lesson's map does, it goes up only as far as the group of the class
    /// picture the first step names (`upTo`), so a lesson that builds the classes up one at a time doesn't show them all first;
    /// with no group named, it shows them all.
    static func buildBigPicture(board: BoardData?, upTo group: String? = nil) -> Step {
        let menu = (board?.facts["figures"]?.arrayValue ?? []).compactMap { $0["id"]?.stringValue }
        let map = menu.contains(classesMapFigure)
        let opening = group == nil
            ? (map ? "The map of the classes is on the board, each a box with no members yet. " : "The whole class picture is on the board. ")
                + "The classes are grouped into three or four roles in plain words. One call is followed through them once, from "
                + "start to end, in about two minutes. Each class gets its details in the step that zooms into it."
            : (map ? "The map's first classes are on the board, each a box with no members yet, " : "The class picture's first classes are on the board, ")
                + "the rest to come a class at a time. Say in plain words what the question asks of them and which one the "
                + "first step opens, in under a minute. Name no class that isn't up yet."
        let ask = group == nil ? "The big picture: what are the classes, and how does one call pass through them?"
            : "The big picture: what does the question ask of the classes, and where do we start?"
        return Step(title: bigPictureTitle, ask: ask, goal: opening, figures: ["\(map ? classesMapFigure : classesFigure):\(group ?? "all")"])
    }

    /// The group of the class picture a Build lesson's first step names (`base` for `classes:base`), or nil when it names
    /// none, or the whole (`classes:all`).
    static func firstClassesGroup(_ teaching: TeachingNotes) -> String? {
        let named = (teaching.lesson.first?.figures ?? []).first {
            DossierRenderer.figureID($0) == classesFigure && $0.contains(":") && !$0.hasSuffix(":all")
        }
        return named.map { String($0.dropFirst(classesFigure.count + 1)) }
    }

    /// The step that explains the question (a design lesson's first), from 0; nil in a lesson without one.
    public var questionStep: Int? { steps.first?.title == Self.questionTitle ? 0 : nil }

    /// The lesson's opening on the whole, from 0: the big picture, or the idea on a small example. The first step, or the second
    /// after the question; nil in a lesson that opens on neither.
    public var openingStep: Int? {
        let i = questionStep.map { $0 + 1 } ?? 0
        return steps.indices.contains(i) && [Self.bigPictureTitle, Self.smallExampleTitle].contains(steps[i].title) ? i : nil
    }

    /// The lesson opens on the whole: the big picture, or the idea on a small example, first or right after the question.
    public var opensOnTheWhole: Bool { openingStep != nil }

    /// The lesson's maps: the whole-system map of a design lesson, and a Build lesson's classes' map.
    static let maps = [DossierRenderer.mapFigure, classesMapFigure]

    /// Whether the recap walks the whole map in several stretches: a design lesson's with a map, and a written Build lesson's.
    func recapWalksTheMap(_ step: Step) -> Bool {
        step.figures.contains("\(DossierRenderer.mapFigure):all")
            || step.figures.contains(Self.classesMapFigure) && steps.contains { $0.story != nil }
    }

    /// The part of the lesson's map step `i` (from 0) is about: the last `diagram` or `classes-map` group its own figures name
    /// (on the classes' map, the stage whose change it shows); nil for a step that names none, the question and the opening. The recap names
    /// the classes' map whole when it has it, so a Build lesson ends on the map; a design lesson's recap names nothing. A step's
    /// part is never an earlier step's: carried over, a judged lesson kept the outage part lit through four steps about clocks,
    /// disk and deletes.
    public func mapPart(at i: Int) -> String? {
        guard steps.indices.contains(i), i != openingStep, i != questionStep else { return nil }
        if steps[i].isRecap { return steps[i].figures.first { $0 == Self.classesMapFigure || $0 == "\(DossierRenderer.mapFigure):all" } }
        let named = steps[i].figures.filter { Self.maps.contains(DossierRenderer.figureID($0)) && $0.contains(":") && !$0.hasSuffix(":all") }
        return named.last
    }

    /// The most approaches a coding outline explains, and wrong ideas it shows.
    static let mostApproaches = 4
    static let mostWrong = 2

    /// A DSA or SQL lesson: the problem and its one idea on a small example; the ladder from the slowest approach to the best, at
    /// most four; the best one run on the example when the board holds a recorded run (DSA); up to two wrong ideas, each with
    /// the case that breaks it (for DSA with its recorded input, right answer and what the idea returns, and its run when the
    /// board holds one, so the teacher shows the numbers rather than works them out); the code; its cost and edge cases (for SQL, NULLs, ties and empty groups); a variant when there
    /// is a follow-up (DSA); the recap. Nil without a ladder, or without code for its best approach.
    ///
    /// A DSA step says how much to show, so nothing is traced twice: a slower way shows two or three steps and jumps to its end;
    /// the best way works one or two moves by hand when "Watch it run" follows, which runs it to the end; a wrong idea with a
    /// run goes straight to it. Each approach's step names its time and space and the note that writes them, and a step that
    /// names a recorded run carries it step by step (`runSteps`). The best way's idea is said in full once, in the opening, so
    /// every step after it calls it by a short name, and the recap says it in full once more. "Watch it run" passes the moves
    /// the best way's step worked by hand in one line and narrates from the next. The recap names each approach's time and
    /// space, from the ladder, in its own goal.
    static func codingSteps(_ d: ProblemDossier, board: BoardData?) -> [Step]? {
        let sql = d.sql != nil
        guard let best = bestApproach(d), best.code(in: sql ? .sql : .python) != nil else { return nil }
        let bestRun = sql ? nil : recordedRun(of: best, board: board)
        let byHand = bestRun.map { handMoves(solution: best.id, test: $0, board: board) } ?? 0
        var steps = [smallExample(best, sql: sql, board: board)]
        for step in ladder(d) {
            let isBest = step.id == best.id
            let ask = isBest
                ? (sql ? "\(step.name): what makes this query right?" : "\(step.name): what is the key insight, and which pattern is it?")
                : (sql ? "\(step.name): how does it get the answer, and where does it fall short?"
                       : "\(step.name): how does it work, and why is it too slow?")
            if sql {
                steps.append(Step(title: oneLine(step.name), ask: ask, goal: oneLine(step.keyInsight.isEmpty ? step.idea : step.keyInsight),
                                  material: "the ladder's [\(step.id)]"))
                continue
            }
            var goal: String
            var material = "the ladder's [\(step.id)]", run: String?
            if isBest {
                goal = "The rule that makes the first step's idea a method, and the pattern's name. That idea was said in full in the "
                    + "first step: call it by its short name here, and add only what the small example could not show: why it holds "
                    + "at every move, in full only if the first step left that out."
                    + (byHand > 0 ? " Work only its \(firstMoves(byHand)) by hand, each saying which end moves and why by the short name, "
                        + "never the reason again; the run in the next step passes \(byHand == 1 ? "it" : "them") and takes it to the end."
                        : bestRun != nil ? " Leave its run to the next step." : " Work it on the example by hand to its answer.")
            } else {
                goal = sentence(oneLine(step.keyInsight.isEmpty ? step.idea : step.keyInsight))
                if let test = recordedRun(of: step, board: board) {
                    material += " and its recorded run on [\(test)]"
                    run = runSteps(solution: step.id, test: test, board: board)
                    goal += " Run it on the example: two or three steps, then step end and its answer."
                } else {
                    goal += " Work two or three of its moves by hand on the example, then say where it ends and its answer."
                }
            }
            steps.append(Step(title: oneLine(step.name), ask: ask, goal: goal + costLine(step), material: material, run: run))
        }
        if let test = bestRun {
            steps.append(Step(title: "Watch it run", ask: "How does it run on the example, one step at a time?",
                              goal: "The best approach run on the example to its end, one short line a step: what moved and what "
                                  + "it keeps now, read from the run. The rule was argued in the step before: don't argue it again."
                                  + (byHand > 0 ? " Its \(firstMoves(byHand)) \(byHand == 1 ? "was" : "were") worked by hand in that step: say "
                                      + "so in one short line (\"the \(firstMoves(byHand)) we did by hand\"), put the run up and move the board "
                                      + "past \(byHand == 1 ? "it" : "them") with `step \(byHand)` and no words of their own, then narrate from "
                                      + "step \(byHand + 1). Never tell \(byHand == 1 ? "that move" : "those moves") again." : ""),
                              material: "the recorded run of [\(best.id)] on [\(test)]",
                              run: runSteps(solution: best.id, test: test, board: board)))
        }
        for (i, wrong) in d.wrongApproaches.prefix(mostWrong).enumerated() {
            let breaking = sql ? nil : breakingCase(of: wrong, d, board: board)
            let wrongRun = breaking?.onBoard == true ? breaking?.test : nil
            var goal = (wrongRun != nil ? straightToTheRun : "") + oneLine(wrong.whyWrong) + " The case that breaks it: "
                + oneLine(wrong.counterexample)
            if let said = breaking?.said {
                if let last = goal.last, !".!?".contains(last) { goal += "." }
                goal += " " + said
            }
            steps.append(Step(title: i == 0 ? "A tempting wrong idea" : "Another wrong idea",
                              ask: "A tempting idea: \(oneLine(wrong.idea)) Why does it fail?", goal: goal,
                              figures: wrong.figures ?? [],
                              material: "the wrong approach [\(wrong.id)]" + (wrongRun.map { " and the recorded run of [\(wrong.id)] on [\($0)]" } ?? ""),
                              run: wrongRun.flatMap { runSteps(solution: wrong.id, test: $0, board: board) }))
        }
        steps.append(sql
            ? Step(title: "The query", ask: "How does the query say it, clause by clause?",
                   goal: "Each clause of the query on screen, pointed at by line, tied to the idea it carries.", isCode: true,
                   material: "the ladder's [\(best.id)], on screen")
            : Step(title: "The code", ask: "How does the code say it, line by line?",
                   goal: "Each part of the solution on screen, pointed at by line, tied to the idea it carries by its short name, "
                       + "never its reason again.", isCode: true,
                   material: "the ladder's [\(best.id)], on screen"))
        let costed = ladder(d).filter { !$0.timeComplexity.isEmpty }
        let slower = costed.filter { $0.id != best.id }.map(costText)
        steps.append(sql
            ? Step(title: "NULLs, ties and empty groups", ask: "What does the query do with NULLs, ties and empty groups?",
                   goal: "Where a NULL, a tie or a group with no rows changes the answer, and how the query handles each.")
            : Step(title: "Cost and edge cases", ask: "What does it cost, and which inputs need care?",
                   goal: "Time \(best.timeComplexity) and space \(best.spaceComplexity), each in plain words then as written"
                       + (slower.isEmpty ? "" : ", against " + slower.joined(separator: "; "))
                       + ". The reason for its time: what one pass of its loop does, and how many passes there can be. Then the "
                       + "edge cases the code handles, each tied to the idea by its short name, never its reason again."))
        if !sql, let variant = d.followUps.first {
            steps.append(Step(title: "A variant", ask: oneLine(variant.question),
                              goal: sentence(oneLine(variant.goodAnswer)) + " When an approach the lesson already taught answers it, "
                                  + "say so in one line, naming it, and add only what is new: never derive it again. It is the "
                                  + "lesson's one follow-up: never say more follow."))
        }
        steps.append(Step(title: recapTitle, ask: "Recap: what made it work?",
                          goal: sql ? "Names the pattern, the key insight, the trap to avoid and the one idea to keep."
                              : "Names the pattern, the key insight in full once more, the trap to avoid, each approach's time and "
                                + "space as written" + (costed.isEmpty ? "" : " (" + costed.map(costText).joined(separator: "; ") + ")")
                                + ", and the one idea to keep.", isRecap: true))
        return steps
    }

    /// A wrong idea's step with a recorded run on its case: the run first, with nothing worked by hand before it.
    static let straightToTheRun = "Straight to its run: put its input up, run it to its end, then its answer against the right "
        + "one. Nothing worked by hand first. "

    /// An approach's cost as its step says it: time and space, each in plain words and then as written, and the note that
    /// writes both. Empty when the approach has no time written.
    static func costLine(_ step: SolutionStep) -> String {
        guard !step.timeComplexity.isEmpty else { return "" }
        let space = step.spaceComplexity.isEmpty ? "" : ", \(step.spaceComplexity) space"
        return " Its time \(step.timeComplexity) and space \(step.spaceComplexity.isEmpty ? "unstated" : step.spaceComplexity): "
            + "say each in plain words, then as written (\"... written \(step.timeComplexity)\"), never in words alone; "
            + "the note \"\(step.timeComplexity) time\(space)\"."
    }

    /// An approach as the cost step and the recap list it: its name, time and space as written.
    static func costText(_ step: SolutionStep) -> String {
        "\(oneLine(step.name)), \(step.timeComplexity) time" + (step.spaceComplexity.isEmpty ? "" : " and \(step.spaceComplexity) space")
    }

    /// How many moves of the best way's recorded run its step works by hand before "Watch it run" takes over: two, or one when
    /// the run has only two steps, and none when it has one. The run's step count is the board facts', two when they have none.
    static func handMoves(solution: String, test: String, board: BoardData?) -> Int {
        let counted = (board?.facts["runs"]?.arrayValue ?? []).first {
            $0["solution"]?.stringValue == solution && $0["test"]?.stringValue == test
        }?["steps"]?.intValue
        guard let counted else { return 2 }
        return max(0, min(2, Int(counted) - 1))
    }

    /// The moves a step worked by hand, as the lesson says them: "first move", "first two moves".
    static func firstMoves(_ n: Int) -> String { n == 1 ? "first move" : "first two moves" }

    /// A text ending in a full stop, a question mark or an exclamation mark.
    static func sentence(_ text: String) -> String {
        guard let last = text.last, !".!?".contains(last) else { return text }
        return text + "."
    }

    /// The most steps of a recorded run a step spells out, and the most writes it gives one step.
    static let mostRunSteps = 12
    static let mostStepWrites = 6

    /// A recorded run step by step, read from its stored trace as the board steps it (`formats/figure.json` steps): what one
    /// step covers, what the frames before the first step set, what each step writes (each place once, with the value it ends
    /// with, in the order of those last writes), and what the run returns. Stepped by loop, a step is a pass of the followed
    /// function's loop with every pass of the loops inside it: a lesson took one step of an every-pair run for one pair, and
    /// called the board's best wrong. A place is a variable, or a place in an object written from the variable that last held
    /// it; a list or an object as a value is left out. Nil without the stored run, or when the steps counted here aren't the
    /// facts' count.
    static func runSteps(solution: String, test: String, board: BoardData?) -> String? {
        guard let board,
              let run = board.runs.first(where: { $0["solution"]?.stringValue == solution && $0["test"]?.stringValue == test }),
              let walk = run["walk"], let by = walk["steps"]?.stringValue, by == "loop" || by == "call",
              let frames = run["trace"]?["frames"]?.arrayValue
        else { return nil }
        let loop = walk["loop"]?.intValue, fn = walk["fn"]?.stringValue
        // A class's run steps a call the test makes each, named by no function: each is a call at the bottom of the stack,
        // and its text and what it returns are part of its step.
        let byTest = by == "call" && fn == nil, said = byTest ? 0 : 1
        var calls: [String] = [], holders: [String: String] = [:]
        var start: [(place: String, text: String)] = [], steps: [[(place: String, text: String)]] = []
        var openerSets: [String]?, inner = false
        func write(_ place: String, _ text: String) {
            if steps.isEmpty {
                start.removeAll { $0.place == place }
                start.append((place, text))
            } else {
                steps[steps.count - 1].removeAll { $0.place == place }
                steps[steps.count - 1].append((place, text))
            }
        }
        for (k, frame) in frames.enumerated() {
            let entered = frame["enter"]?["fn"]?.stringValue
            if let entered { calls.append(entered) }
            let followed = fn.map { calls.last == $0 } ?? (calls.count == 1)
            let passes = followed && frame["loop"] != nil
            let opens = by == "call" ? entered != nil && (byTest ? calls.count == 1 : entered == fn)
                : passes && (loop == nil || (frame["of"]?.intValue ?? 0) == loop)
            if opens {
                steps.append([])
                if openerSets == nil { openerSets = (frame["set"]?.objectValue ?? [:]).keys.filter(isName).sorted() }
            } else if passes, !steps.isEmpty {
                inner = true
            }
            for arg in frame["enter"]?["args"]?.arrayValue ?? [] {
                if let pair = arg.arrayValue, pair.count == 2, let name = pair[0].stringValue, let object = pair[1]["$"]?.stringValue {
                    holders[object] = name
                }
            }
            if calls.count > said, let text = frame["enter"]?["text"]?.stringValue { write("call \(k)", "calls \(text)") }
            for (place, value) in (frame["set"]?.objectValue ?? [:]).sorted(by: { $0.key < $1.key }) {
                if isName(place), let object = value["$"]?.stringValue, object.hasPrefix("o") {
                    holders[object] = place
                    continue
                }
                // A class's fields hold its lists and maps: `self.seen[0]`.
                if byTest, let object = value["$"]?.stringValue, object.hasPrefix("o"), let shown = placeText(place, holders: holders) {
                    holders[object] = shown
                    continue
                }
                guard let shown = placeText(place, holders: holders), let text = valueText(value) else { continue }
                write(shown, "\(shown) \(text)")
            }
            if let value = frame["exit"], !calls.isEmpty {
                if calls.count > said, !(byTest && value == .null), let text = valueText(value) {
                    write("return \(k)", "\(calls[calls.count - 1]) returns \(text)")
                }
                calls.removeLast()
            }
        }
        let counted = (board.facts["runs"]?.arrayValue ?? []).first {
            $0["solution"]?.stringValue == solution && $0["test"]?.stringValue == test
        }?["steps"]?.intValue
        guard !steps.isEmpty, counted.map({ Int($0) == steps.count }) ?? true else { return nil }
        func items(_ list: [(place: String, text: String)]) -> String {
            list.prefix(mostStepWrites).map(\.text).joined(separator: ", ")
                + (list.count > mostStepWrites ? ", and \(list.count - mostStepWrites) more" : "")
        }
        var out = byTest ? "One step is one call the test makes."
            : by == "call" ? "One step is one call of \(fn ?? "the function")."
            : "One step is one pass of the loop" + ((openerSets ?? []).isEmpty ? "" : " that sets " + (openerSets ?? []).joined(separator: " and "))
                + (inner ? ", with every pass of the loop inside it." : ".")
        if !start.isEmpty { out += " Before step 1: " + items(start) + "." }
        for (i, list) in steps.prefix(mostRunSteps).enumerated() {
            out += " Step \(i + 1): " + (list.isEmpty ? "writes nothing" : items(list)) + "."
        }
        if steps.count > mostRunSteps { out += " Steps \(mostRunSteps + 1) to \(steps.count) go on the same way." }
        if let error = frames.last?["error"]?.stringValue {
            out += " It stops with \(error)."
        } else if let result = run["trace"]?["result"] {
            out += (byTest ? " The calls return " : " It returns ") + "\(valueText(result) ?? result.compactText)."
        }
        return out
    }

    /// A variable's name as a trace writes it, not a place in an object.
    static func isName(_ place: String) -> Bool {
        place.wholeMatch(of: /[A-Za-z_][A-Za-z0-9_]*/) != nil
    }

    /// A place as the run's steps say it: a variable as it is, a place in an object after the variable that last held the
    /// object (`o2[4]` is `dp[4]`). Nil for a place no variable holds.
    static func placeText(_ place: String, holders: [String: String]) -> String? {
        if isName(place) { return place }
        guard let m = place.wholeMatch(of: /(o[1-9][0-9]*)(.+)/), let holder = holders[String(m.1)] else { return nil }
        return holder + m.2
    }

    /// A value as the run's steps say it: a number, a text, true, false or null as written, an endless number in words; nil for
    /// a list, a map or an object, which the board draws.
    static func valueText(_ value: JSONValue) -> String? {
        switch value {
        case .array: return nil
        case .object:
            switch value["$"]?.stringValue {
            case "inf": return "infinity"
            case "-inf": return "minus infinity"
            default: return nil
            }
        default: return value.compactText
        }
    }

    /// A DSA or SQL lesson's opening: what is asked, on a small example on the board worked by hand, and the best approach's
    /// one idea seen working on it, before any slower way or code. The example is the question's own (the board's, when it has
    /// one) unless that is too big to work by hand, when the teacher puts up a smaller one.
    static func smallExample(_ best: SolutionStep, sql: Bool, board: BoardData?) -> Step {
        var idea = oneLine(best.keyInsight.isEmpty ? best.idea : best.keyInsight)
        if let last = idea.last, !".!?".contains(last) { idea += "." }
        let example = board?.facts["example"]?["id"]?.stringValue
        return sql
            ? Step(title: smallExampleTitle, ask: "What do the tables hold, what must the query return, and what one idea gets it, "
                    + "seen on a few rows?",
                   goal: "Each table in plain words, a few rows of the first example on the board, the answer's rows worked by "
                    + "hand from them, and the one idea that gets them: \(idea) Other ways, and the query, come after.",
                   material: example.map { "the question's example [\($0)]" })
            : Step(title: smallExampleTitle, ask: "What is the problem asking, and what one idea solves it, seen on a small "
                    + "example?",
                   goal: "The task in plain words, a small example on the board with its answer worked by hand, and the one idea "
                    + "that gets it, seen working there: \(idea) Slower ways, and the code, come after.",
                   material: example.map { "the question's example [\($0)], or a smaller one when it is too big to work by hand" })
    }

    /// The approach the lesson ends on and shows as code: the last optimal one, else the last.
    static func bestApproach(_ d: ProblemDossier) -> SolutionStep? {
        d.solutionLadder.last(where: \.optimal) ?? d.solutionLadder.last
    }

    /// The ladder in the order to explain it, slowest first and the best last, at most `mostApproaches`: the slowest is kept
    /// and the ones nearest the best.
    static func ladder(_ d: ProblemDossier) -> [SolutionStep] {
        guard let best = bestApproach(d) else { return [] }
        let before = d.solutionLadder.filter { $0.id != best.id }
        let kept = before.count < mostApproaches ? before : [before[0]] + before.suffix(mostApproaches - 2)
        return kept + [best]
    }

    /// The test of the board's recorded run of an approach, the question's example first; nil without one.
    static func recordedRun(of step: SolutionStep, board: BoardData?) -> String? {
        guard let facts = board?.facts else { return nil }
        let runs = (facts["runs"]?.arrayValue ?? []).filter {
            $0["solution"]?.stringValue == step.id && $0["wrong"]?.boolValue != true
        }
        let example = facts["example"]?["id"]?.stringValue
        let run = runs.first { $0["test"]?.stringValue == example } ?? runs.first
        return run?["test"]?.stringValue
    }

    /// The case a wrong idea fails, as recorded: its test, whether the board's facts list a run of the wrong idea on it (so the
    /// teacher can run it rather than work it out), and the sentence that gives its input, its right answer and what the wrong
    /// idea returns. The input and answer are the stored run's, else the dossier's test's; what it returns is only ever the stored
    /// run's result (left out when the run was cut or failed). `said` is nil when there is no such test, or when its values are
    /// too long to say (`mostCaseText`).
    static func breakingCase(of wrong: WrongApproach, _ d: ProblemDossier, board: BoardData?) -> (test: String, onBoard: Bool, said: String?)? {
        let listed = (board?.facts["runs"]?.arrayValue ?? []).filter {
            $0["solution"]?.stringValue == wrong.id && $0["wrong"]?.boolValue == true
        }
        let listedRun = listed.first { $0["test"]?.stringValue == wrong.test } ?? listed.first
        let stored = (board?.runs ?? []).filter { $0["solution"]?.stringValue == wrong.id }
        guard let test = listedRun?["test"]?.stringValue ?? wrong.test ?? stored.first?["test"]?.stringValue else { return nil }
        let params: [String]
        if case .function(let signature) = d.signature { params = signature.params.map(\.name) } else { params = [] }
        var args: [String: JSONValue]?, expected: JSONValue?, returns: JSONValue?
        if let run = stored.first(where: { $0["test"]?.stringValue == test }) {
            args = run["args"]?.objectValue; expected = run["expected"]; returns = run["trace"]?["result"]
        } else if let found = d.tests.first(where: { $0.id == test }) {
            args = params.count == found.args.count ? Dictionary(zip(params, found.args), uniquingKeysWith: { a, _ in a }) : nil
            expected = found.expected
        }
        var said: String?
        if let expected {
            let names = params.filter { args?[$0] != nil } + (args?.keys.filter { !params.contains($0) }.sorted() ?? [])
            let input = names.compactMap { name in args?[name].map { "\(name) = \($0.compactText)" } }.joined(separator: ", ")
            let text = "Recorded on that case" + (input.isEmpty ? "" : " (\(input))") + ": the right answer is \(expected.compactText)"
                + (returns.map { ", and this idea returns \($0.compactText)." } ?? ".")
            said = text.count <= mostCaseText ? text : nil
        }
        return (test, listedRun != nil, said)
    }

    /// The longest a wrong idea's recorded case may be in its step's goal: a longer one is left to the counterexample's words.
    static let mostCaseText = 400

    /// The solution the code step shows, in a language: the best approach's code, or a Build lesson's reference project as one
    /// text (each file under its `=== path ===` line); nil when the catalog has none in it.
    public static func solution(_ d: ProblemDossier, in language: CodeLanguage) -> String? {
        if d.isBuildRound { return solutionProject(d, in: language).map(BuildProjectText.text) }
        return bestApproach(d)?.code(in: language)
    }

    /// A Build lesson's reference project, in the language the chapter shows its code in (`BuildChapter.codeLanguage`): theirs
    /// when it is Python or Java, else Python. Nil outside a Build round or when the catalog has no reference in it.
    public static func solutionProject(_ d: ProblemDossier, in language: CodeLanguage) -> BuildProject? {
        let shown = BuildChapter.codeLanguage(for: language.rawValue)
        guard let files = d.build?.reference[shown], !files.isEmpty, let code = CodeLanguage(rawValue: shown) else { return nil }
        let entry = BuildProject.entryFile(for: code, signature: d.signature)
        guard files[entry] != nil else { return nil }
        return BuildProject(language: code, files: files, entry: entry)
    }

    /// The tag a reply opens a step with: `[STEP 4]` for the fourth.
    public static func tag(_ number: Int) -> String { "[STEP \(number)]" }

    static func oneLine(_ text: String) -> String { text.split(whereSeparator: \.isWhitespace).joined(separator: " ") }
}

/// A walkthrough's lesson as the room shows it: the step list, the step heard last, and whether Go on is wanted.
public struct LessonProgress: Sendable, Hashable {
    public var titles: [String]
    /// The step the learner is hearing, from 0: the playing line's step from its first sound, else the step heard last; nil
    /// before the first.
    public var current: Int?
    /// The teacher waits for Go on (or the learner's words): after a hold, or after each stretch when the words are read.
    public var waitingForGoOn: Bool
    /// The code step, from 0: as its reply starts to play, the room puts the solution in the editor (`showSolution`). Nil in a
    /// lesson without one.
    public var codeStep: Int? = nil
    /// The language the solution is shown in, while it is on screen; nil otherwise.
    public var codeShown: CodeLanguage? = nil
    /// The learner took over (`yourTurn`, or the teacher's `[YOUR_TURN]`): the room brings back the starter code and turns Run
    /// on, and the lesson no longer carries on by itself.
    public var yourTurn = false
    /// A stepped Socratic lesson: the room shows the step list and takes a click on a step, with no Pause and no Go on, since
    /// the lesson waits for the learner. Its code step is theirs from the start (`codeStep` is nil).
    public var asks = false
    /// The Build stage the step being heard teaches, so the spec on screen gives away no later one. Nil once the learner takes over,
    /// and in a lesson whose steps name no stage: the spec then shows every stage open.
    public var stage: String? = nil
}

/// A walkthrough: the teacher runs the lesson from its outline, a stretch at a time, and carries on by itself after a short
/// beat of silence. The learner interrupts with doubts, picks a step, holds it, or presses Go on.
extension InterviewEngine {
    /// The lesson runs on an outline: a walkthrough, or a stepped Socratic lesson (`PromptName.steps`), on a question whose kind
    /// has one.
    static func walkOutline(_ config: InterviewConfig) -> LessonOutline? {
        config.teachesAlone || PromptName.steps(config) ? LessonOutline(dossier: config.dossier, board: config.board) : nil
    }

    /// The lesson is on its steps, until the learner takes over with Your turn (or the code step opens, in a stepped lesson).
    var stepping: Bool { walk.map { !$0.yourTurn } ?? false }

    /// The teacher runs the lesson and carries on by itself: a walkthrough on its steps. A stepped Socratic lesson is on its
    /// steps too, but waits for the learner.
    var walking: Bool { walk.map { !$0.yourTurn && !$0.asks } ?? false }

    /// The lesson carries on by itself now: a walkthrough on its steps, or a stepped lesson in a step's explanation
    /// (`stepCarriesOn`).
    var carryingOn: Bool { walking || stepCarriesOn }

    /// The words are heard, so the lesson carries on by itself. When they are read, people read at their own speed: it waits
    /// for Go on.
    var carriesOnByItself: Bool { deps.speechOutput != nil }

    // MARK: - The room's controls

    /// The room's lesson speed: the beat after the next line is divided by it (`carryOnBeat`).
    public func setLessonSpeed(_ speed: Double) {
        guard speed > 0 else { return }
        settings.silence.lessonSpeed = speed
        evaluate()
    }

    /// Go on: the next stretch now, without the beat. Lifts a hold, and ends a pause (the cut sentence is finished first).
    public func goOn() {
        guard var w = walk, !w.yourTurn, !w.asks, started, !ended else { return }
        w.held = false
        w.emptyCarryOns = 0
        w.goOnNow = true
        walk = w
        if pausedAt != nil { resume() }
        evaluate()
    }

    /// The learner picked a step in the list (from 1): the teacher stops and goes there.
    public func pickStep(_ number: Int) {
        guard var w = walk, !w.yourTurn, started, !ended, talkerFailure == nil, w.outline.steps.indices.contains(number - 1)
        else { return }
        w.held = false
        w.emptyCarryOns = 0
        w.goOnNow = false
        w.pickedPending = number
        walk = w
        if pausedAt != nil { resume() }
        startRun(trigger: .pickedStep, directives: [.pickedStep(number: number)])
        publish()
    }

    /// The lesson for the snapshot.
    var lessonProgress: LessonProgress? {
        guard let w = walk else { return nil }
        let idle = started && !ended && pausedAt == nil && run == nil && utterance == nil && turn == nil && openingHeard
        // The list follows the line being heard as soon as it sounds; the cursor the teacher is told about moves only once
        // some of it is heard (`walkLineHeard`).
        let playing = utterance.flatMap { u in u.audibleAt != nil || deps.speechOutput == nil ? u.step : nil }
        let waiting = !w.yourTurn && !w.asks && started && !ended && (w.held || (!carriesOnByItself && idle && !w.finished))
        // A stepped lesson shows no solution: its code step is the learner's own, so the room has no code step to put up.
        return LessonProgress(
            titles: w.outline.steps.map(\.title), current: playing ?? w.current, waitingForGoOn: waiting,
            codeStep: w.asks ? nil : w.outline.codeStep, codeShown: w.codeShown, yourTurn: w.yourTurn, asks: w.asks,
            stage: w.yourTurn ? nil : w.outline.stage(at: playing ?? w.current))
    }

    // MARK: - Carrying on

    /// What a carry-on asks for: the next stretch, a note left by an empty reply, and a drawing when the last stretches
    /// drew nothing; while a step's exit check is still to ask, the stretch ends on it once the step is done. Once the recap
    /// was heard, only its question whether to go over anything; after that question met silence, the goodbye.
    var carryOnDirectives: [Directive] {
        if let w = walk, w.atRecap, w.recapAsked { return [.closeLesson] }
        if let w = walk, w.atRecap, w.recapHeard { return [.askGoOver] }
        return [overrunExitDue ? .continueLessonToExit : .continueLesson] + (walk?.note.map { [$0] } ?? []) + drawDirective(forTurn: "")
    }

    /// The next stretch, once a heard line is followed by the beat. It is asked at the line's end and held until the beat
    /// passes, so the gap is about the beat, not the beat plus the model's first sound. Nothing is asked while they speak,
    /// type, write a reply or draw, while a request or a line is in flight, while paused, after a hold, or once the recap
    /// has asked whether to go over anything and its goodbye was asked for. When a walkthrough's words are read, only Go on
    /// carries on. A stepped lesson carries on only in a step's explanation, never while its deciding question waits
    /// (`stepCarriesOn`), and has no Go on: when its words are read, it carries on once the line has been read
    /// (`stepReadingWait`).
    ///
    /// A step they picked whose reply nobody heard (a cough or an echo tail cancelled it) is asked again first, without the
    /// beat.
    func checkCarryOn() {
        if reissuePickedStep() { return }
        guard carryingOn, var w = walk, started, !ended, pausedAt == nil, !w.held, !w.finished, !startingRun, !w.addingTyped,
              w.goOnNow || carriesOnByItself || stepCarriesOn,
              talkerFailure == nil, talkerRetry == nil, !roomPending, utterance == nil, turn == nil, stall == nil,
              replyOwed == nil, openingHeard, !introOwed, drawingAgo == nil
        else { return }
        if let r = run, !r.isEarlyCarryOn { return }
        if !w.goOnNow {
            let hold = settings.silence.draftHold
            if let drafted = lastDraftedAt, elapsed - drafted < hold { return scheduleWake(atElapsed: drafted + hold) }
            if let typed = lastTypedAt, elapsed - typed < hold { return scheduleWake(atElapsed: typed + hold) }
        }
        let due = max(lastInterviewerLineEnd, lastCandidateSpokeAt) + carryOnBeat(w) + stepReadingWait
        let beatPassed = w.goOnNow || elapsed >= due

        if let early = run {
            guard beatPassed else { return scheduleWake(atElapsed: due) }
            // Played only if nothing it was asked on has moved while it waited.
            // The request was made with the lost switch's directives (`startRun`), so they are compared too.
            let asked = carryOnDirectives
            if directiveKey(early.directives) == directiveKey(directivesForTurn(extra: asked
                    + lostDirectives(lostState(forTurn: nil), given: asked))),
               early.moveNote == phaseGuards.note(phaseFacts()), early.askedAtWork == workRevision,
               early.askedAtBoard == boardRevision {
                w.goOnNow = false
                walk = w
                var r = early
                r.speculative = false
                r.latency.endOfTurnAt = now
                run = r
                commitSpeculative()
            } else {
                logGuard("the lesson changed while the next stretch waited for the beat: asked for it again")
                cancelRun(early, restore: false)
                // The board moved by the cues of the line just heard (a run's step, a figure landing). Told nothing, the stretch
                // asked again read the moved board as its own mistake and took back what it had said.
                if early.askedAtBoard != boardRevision, board?.byCandidate == false, walk?.note == nil {
                    walk?.note = .boardMovedByYourCues
                }
                startCarryOn(speculative: false)
            }
            return
        }
        let s = settings.silence
        guard elapsed - w.lastAskAt >= s.carryOnRetry else { return scheduleWake(atElapsed: w.lastAskAt + s.carryOnRetry) }
        if beatPassed {
            startCarryOn(speculative: false)
        } else if settings.speculativeStart {
            startCarryOn(speculative: true)
            scheduleWake(atElapsed: due)
        } else {
            scheduleWake(atElapsed: due)
        }
    }

    /// The step they picked, asked again when its reply was cancelled before a word of it was heard. Returns whether it was.
    @discardableResult
    func reissuePickedStep() -> Bool {
        guard let w = walk, !w.yourTurn, let number = w.pickedPending, started, !ended, pausedAt == nil, !w.held, !startingRun,
              !w.addingTyped, talkerFailure == nil, talkerRetry == nil, !roomPending, utterance == nil, turn == nil,
              stall == nil, replyOwed == nil
        else { return false }
        if let r = run {
            guard r.isEarlyCarryOn else { return false }
            cancelRun(r, restore: false)
        }
        logGuard("the reply to the step they picked wasn't heard: asked for \(LessonOutline.tag(number)) again")
        startRun(trigger: .pickedStep, directives: [.pickedStep(number: number)])
        return true
    }

    func startCarryOn(speculative: Bool) {
        walk?.lastAskAt = elapsed
        startRun(trigger: .carryOn, directives: carryOnDirectives, speculative: speculative)
    }

    /// The last line heard ended on a question ("Any questions so far?"): the beat is longer, and silence still means go on.
    var lastLineAsks: Bool { Self.endsOnAQuestion(lastInterviewerLine) }

    /// The beat after the last line heard: the question's, else the stretch's, longer when the line put a figure up, and
    /// shorter or longer with the lesson's speed.
    func carryOnBeat(_ w: WalkState) -> TimeInterval {
        let s = settings.silence
        if lastLineAsks { return s.carryOnAfterQuestion }
        let beat = s.carryOnAfter + (w.lastLineShowedFigure ? s.carryOnAfterFigure : 0)
        return max(s.carryOnFloor, beat / s.lessonSpeed)
    }

    /// The verbs whose cue puts a figure up or shows more of one: something new to look at. A note, a mark, the laser or a
    /// run's step is not.
    static let figureUpVerbs: Set<String> = ["show", "add", "see", "put", "run", "try", "draw", "picture"]

    /// Whether a drawing puts a figure up.
    static func putsFigureUp(_ drawing: BoardDrawing) -> Bool {
        guard case .cues(let tag) = drawing else { return false }
        return tag.cues.contains { figureUpVerbs.contains($0.verb) }
    }

    static func endsOnAQuestion(_ line: String) -> Bool {
        line.trimmingCharacters(in: .whitespacesAndNewlines.union(CharacterSet(charactersIn: "\"'”’)"))).hasSuffix("?")
    }

    /// A carry-on that ended with nothing heard. The next one asks again; a second in a row holds the lesson for Go on.
    func noteEmptyCarryOn() {
        guard var w = walk else { return }
        w.emptyCarryOns += 1
        if w.emptyCarryOns >= Self.emptyCarryOnsBeforeHold {
            w.held = true
            logGuard("\(w.emptyCarryOns) carry-ons in a row said nothing: the lesson waits for the learner or Go on")
        }
        walk = w
    }

    static let emptyCarryOnsBeforeHold = 2

    // MARK: - The step

    /// A reply's step tag (from 1). In range, the reply opens that step; the cursor moves only once the line is heard.
    /// Out of range, it is ignored and the teacher is told on its next turn. Outside a walkthrough it is a stray.
    func applyStep(_ number: Int) {
        guard var w = walk, !w.yourTurn else {
            run?.strayTags.append(LessonOutline.tag(number))
            return
        }
        run?.stepWritten = number
        guard w.outline.steps.indices.contains(number - 1) else {
            w.outOfRange = number
            walk = w
            // This reply wrote the bad tag, so hearing it tells the teacher nothing about it.
            run?.toldOutOfRange = nil
            if let id = run?.utteranceID, utterance?.id == id { utterance?.toldOutOfRange = nil }
            logGuard("ignored \(LessonOutline.tag(number)): the lesson has \(w.outline.steps.count) steps")
            return
        }
        // A written lesson goes step by step: a tag that skips ahead or goes back, unless the learner picked that step, is
        // ignored. Taken, a learner's "can we go to page loads next?" opened steps 1 2 3 5 6 4 5 7, one step's answer given
        // away with its question never asked (13 Dec).
        if w.asks, w.outline.steps.contains(where: { $0.story != nil }), run?.trigger != .pickedStep, let current = w.current,
           number - 1 != current, number - 1 != current + 1 {
            w.outOfOrder = number
            walk = w
            logGuard("ignored \(LessonOutline.tag(number)): out of order on step \(current + 1)")
            return
        }
        // The next step, with words said and this step's exit check still to ask: the reply ends before it, and the carry-on
        // asks the exit check (`continueLessonToExit`). Taken, a judged lesson skipped the exit check in 5 of 11 steps (13 Dec).
        if w.asks, w.outline.steps.contains(where: { $0.story != nil }), run?.trigger != .pickedStep, let current = w.current,
           number - 1 == current + 1, overrunExitDue, (run?.delivered ?? 0) > 0 {
            logGuard("held \(LessonOutline.tag(number)): step \(current + 1)'s exit check is still to ask, so the reply ends here")
            run?.closedEarly = true
            finishRun()
            return
        }
        run?.step = number - 1
        if w.current != number - 1 { lightMapPart(step: number - 1) }
        // A reply that opens a step is the lesson, not a short answer: from the tag on it is a stretch of its own under the
        // long caps in a stepped lesson and at the recap, whatever came before it (`startStretch`). A walkthrough's stretch keeps
        // its short caps. The recap says the lesson again on purpose: no repetition check.
        run?.filter.startStretch(longCaps: w.asks || w.outline.steps[number - 1].isRecap)
        if w.outline.steps[number - 1].isRecap { run?.repetition = nil }
        if let id = run?.utteranceID, utterance?.id == id { utterance?.step = number - 1 }
    }

    /// A line of the lesson was heard: the cursor follows its step, a hold its okay asks for, and what it told is told. A
    /// reply to a picked step, or one that opens it, settles the pick. A line heard to its closing question is a check-in, or at
    /// the recap the question whether to go over anything again; a recap line heard whole is not said again.
    func walkLineHeard(_ u: Utterance, heard: String) {
        guard var w = walk, !w.yourTurn else { return }
        w.emptyCarryOns = 0
        w.lastLineShowedFigure = u.putFigure
        // The recap heard to its end is not said again; one cut off is. A map recap is heard once its stretches are.
        if let step = u.step ?? w.current, w.outline.steps[step].isRecap, u.feedDone, heard == u.displayText {
            w.recapLines += 1
            let walksTheMap = w.outline.recapWalksTheMap(w.outline.steps[step])
            if !walksTheMap || w.recapLines >= Self.recapStretches(w.outline) { w.recapHeard = true }
        }
        // A stepped lesson's line that opens another step starts that step's question afresh, a step gone back to included,
        // and so does the current step picked again in the list.
        let reopened = w.asks && u.trigger == .pickedStep && u.step != nil && u.step == w.current
        if w.asks, let opened = u.step, opened != w.current || reopened {
            w.askedIn = nil; w.answeredIn = nil; w.followUpWaits = false; w.answerReplyDue = false
            w.exitAskedIn = nil; w.exitAnsweredIn = nil; w.questionWaitsIn = nil
            w.outOfOrder = nil
        }
        let replyToAnswer = w.asks && w.answerReplyDue
        if let step = u.step ?? w.current, Self.endsOnAQuestion(heard) {
            if w.outline.steps[step].isRecap {
                w.recapAsked = true
            } else if w.asks {
                // The reply to their answer that ends on a question is the one follow-up to a partly right answer: it waits
                // for its own answer. A later question in the explanation doesn't stop it.
                if w.askedIn == step, w.answeredIn == step {
                    if w.answerReplyDue, !w.followUpWaits {
                        w.answeredIn = nil; w.followUpWaits = true
                    } else if !w.answerReplyDue || w.followUpWaits, w.outline.steps[step].story?.exit != nil, w.exitAskedIn != step {
                        // A written step's line that ends on a question once its own is answered and replied to: its exit check;
                        // so is a question in the reply to the follow-up's answer, as the follow-up is used.
                        w.exitAskedIn = step
                    }
                } else {
                    w.askedIn = step
                }
            } else {
                w.checkedInAt = step
            }
        }
        // A question in the reply to an answer, the exit check's included, waits for their words (a question earlier in the
        // explanation doesn't); a nudge, or a line ending on no question, ends the wait. Not waited for, a carry-on 15 s later
        // answered the reply's own question ("The ones left are the capitals.", 13 Dec).
        if w.asks, let step = u.step ?? w.current, !w.outline.steps[step].isRecap {
            w.questionWaitsIn = Self.endsOnAQuestion(heard) && (w.exitAnsweredIn == step || replyToAnswer) && u.trigger != .nudge
                ? step : nil
        }
        // A silence nudge told the deciding question's answer: the step counts as told, and its explanation carries on.
        if w.asks, u.directives.contains(.answerYourQuestion), let i = w.current, w.askedIn == i, w.answeredIn != i, !w.followUpWaits {
            w.answeredIn = i
        }
        // A silence nudge while a written step's exit check waits tells it: the step is done, and the lesson moves on.
        if w.asks, u.trigger == .nudge, let i = w.current, w.exitAskedIn == i, w.exitAnsweredIn != i, u.step == nil || u.step == i,
           !Self.endsOnAQuestion(heard) {
            w.exitAnsweredIn = i
        }
        if w.asks { w.answerReplyDue = false }
        if u.directives.contains(.closeLesson) { w.closed = true }
        // "Hold on": the teacher's okay, then nothing until they speak, type or press Go on.
        if u.directives.contains(.thinkingTime) { w.held = true }
        if let note = w.note, u.directives.contains(note) { w.note = nil }
        if let told = u.toldOutOfRange, w.outOfRange == told { w.outOfRange = nil }
        if let picked = w.pickedPending, u.trigger == .pickedStep || u.step == picked - 1 { w.pickedPending = nil }
        walk = w
        if reopened { stepReopened() }
        if let step = u.step { moveCursor(to: step) }
    }

    /// A line of the lesson started to sound: the step it opens is logged now, while the learner hears it begin, not when the
    /// line ends.
    func walkLineSounded(_ u: Utterance) {
        guard let step = u.step else { return }
        logLessonStep(step)
    }

    func logLessonStep(_ index: Int) {
        guard var w = walk, w.loggedStep != index else { return }
        w.loggedStep = index
        if w.lessonStartedAt == nil { w.lessonStartedAt = elapsed }
        walk = w
        log(.lessonStep(number: index + 1, title: w.outline.steps[index].title))
    }

    /// The lesson is on step `index` (from 0): logged unless its line already was, and the stage follows it, approach from
    /// the first step, wrap-up at the recap.
    func moveCursor(to index: Int) {
        guard var w = walk, !w.yourTurn, w.current != index else { return }
        w.current = index
        w.stepStartedAt = elapsed
        walk = w
        logLessonStep(index)
        let step = w.outline.steps[index]
        setPhase(step.isRecap ? .wrapUp : .approach, reason: "lesson step \(index + 1)")
        if w.asks { stepOpened(index) }
    }

    /// The live state's lesson line: the step heard last with its material, its pace and whether it may check in, and the step
    /// that comes next with its tag. At the recap, how to close. A tag that named no step is told until a reply asked with it is
    /// heard (`TalkerRun.toldOutOfRange`).
    func lessonLine() -> String? {
        guard let w = walk else { return nil }
        if w.yourTurn { return w.asks ? stepsYourTurnLine(w) : Self.yourTurnLine }
        if w.asks { return stepsLessonLine(w) }
        let steps = w.outline.steps
        var line: String
        if let i = w.current {
            let step = steps[i]
            line = "Lesson: step \(i + 1) of \(steps.count), "
            if step.isRecap {
                line += "the recap, the last step. "
                    + (w.recapAsked ? Self.recapAskedLine : w.recapHeard ? Self.recapHeardLine
                        : Self.recapLine(code: w.outline.codeStep != nil && !config.dossier.isBuildRound,
                            map: w.outline.recapWalksTheMap(step)))
            } else {
                line += "\"\(step.ask)\"."
                if !step.goal.isEmpty { line += " Its goal: " + step.goal + (step.goal.last.map { ".!?".contains($0) } == true ? "" : ".") }
                if !step.figures.isEmpty { line += " Its figures: " + step.figures.joined(separator: ", ") + "." }
                if let part = mapPartShown(at: i) { line += Self.mapPartLine.replacingOccurrences(of: "{part}", with: part) }
                if let material = step.material { line += " It teaches " + material + "." }
                if let run = step.run { line += " Its run: " + run }
                line += paceLine(step: i, w)
                line += mayCheckIn(at: i, w) ? Self.checkInAllowed : Self.noCheckIn
            }
        } else {
            line = "Lesson: \(steps.count) steps, none started yet."
        }
        let next = (w.current ?? -1) + 1
        if steps.indices.contains(next) {
            let step = steps[next]
            line += " Next: step \(next + 1), " + (step.isRecap ? "the recap" : "\"\(step.ask)\"")
                + ", opened with \(LessonOutline.tag(next + 1))."
        }
        if let bad = w.outOfRange {
            line += " Your tag \(LessonOutline.tag(bad)) named no step of this lesson, so it was ignored."
        }
        // The code, only when it is next or on screen: the line costs its length on every turn it is in.
        let onCode = w.current.map { steps[$0].isCode } ?? false
        if w.codeShown != nil || onCode, let listing = solutionListing(in: w.codeShown ?? language) {
            line += "\nThe solution on screen, read only (\(solutionLanguage(w.codeShown ?? language).displayName)), with line numbers:\n"
                + listing
        } else if steps.indices.contains(next), steps[next].isCode, let listing = solutionListing(in: language) {
            line += "\nNext is the code. The solution as it will appear on screen when that step opens "
                + "(\(solutionLanguage(language).displayName)), with line numbers:\n" + listing
        }
        return line
    }

    /// Step `i` (from 0) may end on "Any questions so far?": not the first, and not within `walkCheckInEvery` steps of the last.
    func mayCheckIn(at i: Int, _ w: WalkState) -> Bool {
        w.checkedInAt != i && i - (w.checkedInAt ?? -1) >= settings.silence.walkCheckInEvery
    }

    /// Where a carry-on may end on a question (`settleClosingQuestion`): at the recap, on the code step (the offer to write it
    /// themselves), and on a step that may check in. `step` is the one the reply opened, else the step heard last. In a stepped
    /// lesson, only a step's deciding question, while it hasn't been asked: its explanation asks nothing.
    func closingQuestionAllowed(step: Int?) -> Bool {
        guard let w = walk, let i = step ?? w.current, w.outline.steps.indices.contains(i) else { return true }
        let s = w.outline.steps[i]
        // A written step's stretch may end on its exit check once its own question is answered.
        if w.asks { return s.isRecap || w.askedIn != i || (s.story?.exit != nil && w.answeredIn == i && w.exitAskedIn != i) }
        return s.isRecap || s.isCode || mayCheckIn(at: i, w)
    }

    /// The live state's lesson line once the learner has taken over.
    static let yourTurnLine = "Lesson: your turn. They chose to write the code themselves: the starter code is back in the editor "
        + "and Run is on. The walkthrough is over; teach as your turn says, from the stage you are in."

    /// The best approach's code in a language, numbered as the editor numbers it; nil when there is none in it.
    func solutionListing(in language: CodeLanguage) -> String? {
        guard let code = LessonOutline.solution(config.dossier, in: language) else { return nil }
        // A Build project runs to a few hundred lines over several files.
        let build = config.dossier.isBuildRound
        return TalkerTurnState.numberedExcerpt(code, maxLines: build ? 500 : 200, maxChars: build ? 16000 : 8000)
    }

    /// The language the code step's listing is in: a Build lesson's reference comes in Python and Java only.
    func solutionLanguage(_ language: CodeLanguage) -> CodeLanguage {
        LessonOutline.solutionProject(config.dossier, in: language)?.language ?? language
    }

    // MARK: - The code step and Your turn

    /// The solution the code step shows, in a language: what the room puts in the editor, read only. Nil outside a lesson with a
    /// code step, or when the catalog has no code in that language.
    public func solutionCode(in language: CodeLanguage) -> String? {
        // A stepped lesson's code step is the learner's own: no solution goes on screen.
        guard let w = walk, w.outline.codeStep != nil, !w.asks else { return nil }
        return LessonOutline.solution(config.dossier, in: language)
    }

    /// The room put the solution in the editor, read only, in `language`: as the code step's reply starts to play, and again
    /// on a language switch. It is the teacher's code, not theirs: the editor's changes don't reach `code`, the code timeline
    /// or the lines they wrote, and Run is refused, until Your turn.
    public func showSolution(language: CodeLanguage) {
        guard var w = walk, !w.yourTurn, !w.asks, w.outline.codeStep != nil, started, !ended, w.codeShown != language else { return }
        w.codeShown = language
        walk = w
        publish()
    }

    /// The solution is on screen: the editor's text is the teacher's.
    var showsSolution: Bool { walk?.codeShown != nil }

    /// A language switch while the solution is on screen: the room shows it in the new language. Nothing of the editor is
    /// theirs to snapshot; their code is the new language's starter until Your turn.
    func solutionLanguageChanged(to newLanguage: CodeLanguage, starterCode: String) {
        let change = LanguageSwitch(at: elapsed, from: language, to: newLanguage)
        language = newLanguage
        languageSwitches.append(change)
        self.starterCode = starterCode
        code = starterCode
        codeLinesWritten = 0
        walk?.codeShown = newLanguage
        log(.languageChanged(from: change.from, to: change.to))
        addEvent(change.eventLine)
        publish()
    }

    /// Your turn: the learner writes it themselves. The room brings back the starter code and turns Run on; here the lesson
    /// stops carrying on, the stage moves to coding, the thinker starts (its first run reads the lesson so far, with the learn
    /// thinker's prompt), and hints, the misread-problem cut-in and the stage moves work as in a Socratic lesson. The teacher
    /// stops and hands over in a line.
    public func yourTurn() {
        guard started, !ended, beginYourTurn(reason: "they pressed Your turn") else { return }
        if let u = utterance, !u.stopRequested { takeOver() }
        if let r = run { cancelRun(r, restore: r.utteranceID == nil && !r.speculative) }
        addEvent(Self.yourTurnEvent)
        startRun(trigger: .yourTurn, directives: [.yourTurnBegan])
        publish()
    }

    static let yourTurnEvent = "[they chose to write it themselves: the starter code is back in the editor and Run is on]"

    /// The lesson hands over to the learner, by the button or the teacher's `[YOUR_TURN]`. Returns false where there is
    /// nothing to hand over: no walkthrough, a lesson without code, or a turn already begun.
    @discardableResult
    func beginYourTurn(reason: String) -> Bool {
        guard var w = walk, !w.yourTurn, w.outline.codeStep != nil, !ended else { return false }
        w.yourTurn = true
        w.codeShown = nil
        w.held = false
        w.goOnNow = false
        w.pickedPending = nil
        w.note = nil
        walk = w
        if let r = run, r.isEarlyCarryOn { cancelRun(r, restore: false) }
        // The thinker comes on now: the settings have no public setter, and its schedule was off for the walkthrough.
        settings.thinkerSchedule.enabled = true
        thinkerCadence = ThinkerCadence(schedule: settings.thinkerSchedule)
        enterCoding(reason: reason)
        return true
    }

    /// The stage moves to coding for Your turn. A recap heard already moved it to wrap-up; Your turn takes it back.
    func enterCoding(reason: String) {
        guard phase != .coding, phase < .ended else { return }
        guard phase > .coding else { return setPhase(.coding, reason: "your turn: \(reason)") }
        let from = phase
        phase = .coding
        phaseStartedAt = elapsed
        phaseTimeline.append(PhaseMark(phase: .coding, at: elapsed))
        log(.phaseChanged(from: from, to: .coding, reason: "your turn: \(reason)"))
        requestThinker(.phaseChange, delay: settings.thinkerSchedule.turnDebounce)
    }

    /// How the lesson keeps time: how long it and this step have run, and, once this step has run past its share while the
    /// lesson is behind (or past twice its share whatever the lesson), the order to leave out a stretch it can spare and move
    /// on. Once the steps already done took well over their share (`walkLessonBehind`), the same for every step from here.
    /// Neither ends the lesson, cuts an explanation short or skips what a word means: the learner may ask as much as they
    /// like, and the most either takes is one stretch from a step.
    func paceLine(step i: Int, _ w: WalkState) -> String {
        guard let started = w.lessonStartedAt else { return "" }
        let shares = stepShares(w.outline)
        let before = shares.prefix(i).reduce(0, +), share = shares[i]
        let inLesson = elapsed - started, onStep = elapsed - w.stepStartedAt
        let behind = (onStep > share && inLesson > before + share) || onStep > 2 * share
        let wellBehind = i > 0 && w.stepStartedAt - started > before * settings.silence.walkLessonBehind
        let state = wellBehind ? Self.wellBehindPace + (behind ? " " + Self.finishStep : "")
            : behind ? Self.behindPace : "on plan."
        return " Pace: \(PhaseGuards.clock(inLesson)) into the lesson, \(PhaseGuards.clock(onStep)) on this step, " + state
    }

    /// Each step's share of the lesson's time: `walkStepTarget`, the opening on the whole `walkOpeningShare` times it and the
    /// question `walkQuestionShare` times it. A written step gets `walkStoryStretch` for each of its stretches (frame and question,
    /// the answer, each beat, the exit check) when that is more: judged story steps of six beats were pushed shut at twice
    /// the plain share, their exit checks and a promised idea left out.
    ///
    /// The written steps together take at most `walkStoryLesson`: past it, each one's share is scaled down to fit.
    func stepShares(_ outline: LessonOutline) -> [TimeInterval] {
        let s = settings.silence
        let shares = outline.steps.indices.map { i in
            if let story = outline.steps[i].story {
                return max(s.walkStepTarget, s.walkStoryStretch * Double(story.beats.count + 3))
            }
            return i == outline.openingStep ? s.walkStepTarget * s.walkOpeningShare
                : i == outline.questionStep ? s.walkStepTarget * s.walkQuestionShare : s.walkStepTarget
        }
        let written = outline.steps.indices.filter { outline.steps[$0].story != nil }.map { shares[$0] }.reduce(0, +)
        guard written > s.walkStoryLesson else { return shares }
        let scale = s.walkStoryLesson / written
        return outline.steps.indices.map { outline.steps[$0].story != nil ? shares[$0] * scale : shares[$0] }
    }

    // MARK: - The map

    /// Step `i`'s part of the map, when the board's menu has the map and that group: what the lesson line names and the board
    /// lights as the step opens, or in a written step once its question is settled (`mapPartHeld`). The classes' map takes the class picture's groups, the stages whose change it shows
    /// (`formats/figure.json` engine.classMap); the recap's bare map brings it back whole.
    func mapPartShown(at i: Int) -> String? {
        guard config.usesCues, let part = walk?.outline.mapPart(at: i) else { return nil }
        let pieces = part.split(separator: ":", maxSplits: 1).map(String.init)
        let figures = config.board?.facts["figures"]?.arrayValue ?? []
        let ids = figures.compactMap { $0["id"]?.stringValue }
        guard ids.contains(pieces[0]) else { return nil }
        guard pieces.count == 2 else { return part }
        let owner = pieces[0] == LessonOutline.classesMapFigure ? LessonOutline.classesFigure : pieces[0]
        let map = figures.first { $0["id"]?.stringValue == owner }
        guard let groups = map?["groups"]?.arrayValue?.compactMap(\.stringValue), groups.contains(pieces[1]) || pieces[1] == "all" else { return nil }
        return part
    }

    /// A reply opens step `i`: the board lights the step's own part of the map (a show of its group lights it on the pinned
    /// map, `formats/figure.json` engine.map), as the first cue of the reply's first sentence. It waits for that sentence's first
    /// tag (`releaseMapLight`): when the teacher's first cue shows or adds the same group, the teacher's goes alone, since the
    /// two had collided and the teacher's was refused as again. A step with no part of its own lights nothing, and the board's
    /// new step heading darkens what the last step lit. Judged lessons had gone up to five steps with the map lit where an
    /// earlier step left it.
    /// A written step's part is held while its question waits (`mapPartHeld`); the step before, left before its own was lit, has it lit here.
    func lightMapPart(step i: Int) {
        guard let r = run else { return }
        let left = r.trigger == .pickedStep ? nil : walk?.current.flatMap { asksWrittenQuestion(at: $0) ? unlitPart(at: $0) : nil }
        run?.mapLight = (mapPartHeld(at: i) ? nil : mapPartShown(at: i)) ?? left
    }

    /// Step `i` is a written one (a story question's) of a lesson that asks, with a question to answer before its part is seen.
    func asksWrittenQuestion(at i: Int) -> Bool {
        guard let w = walk, w.asks, !w.yourTurn, w.outline.steps.indices.contains(i) else { return false }
        return w.outline.steps[i].story != nil && !w.outline.steps[i].ask.isEmpty
    }

    /// They asked twice to be taught, not asked: step `i`'s question is dropped unless it was already answered.
    func stepQuestionDropped(at i: Int) -> Bool { lostApplies && lost.teachRequests >= 2 && walk?.answeredIn != i }

    /// Written step `i`'s question is settled: answered or told, with the reply that took the answer heard (a wrong answer's reply asks
    /// again, and `answeredIn` is nil once more), or dropped.
    func writtenAnswerTaken(at i: Int) -> Bool {
        guard let w = walk, asksWrittenQuestion(at: i) else { return false }
        return w.answeredIn == i && !w.answerReplyDue || stepQuestionDropped(at: i)
    }

    /// Step `i`'s part of the map while it isn't lit and no line on its way lights it.
    func unlitPart(at i: Int) -> String? {
        guard let w = walk, let part = mapPartShown(at: i), !w.shownParts.contains(part) else { return nil }
        let coming = (run?.drawings ?? []) + (utterance?.chunks.flatMap(\.drawings) ?? [])
        return coming.contains { Self.partsShown($0.drawing).contains(part) } ? nil : part
    }

    /// Step `i`'s part of the map waits: a written step's part is the answer to its own question. Lit as the step opened, a judged
    /// lesson's learner read the answer off the board before the question. A part an earlier step lit gives nothing away.
    func mapPartHeld(at i: Int) -> Bool {
        guard let w = walk, asksWrittenQuestion(at: i), let part = mapPartShown(at: i) else { return false }
        return !w.shownParts.contains(part) && !writtenAnswerTaken(at: i)
    }

    /// The parts of figures a drawing's cues show or add (`diagram:cache`).
    static func partsShown(_ drawing: BoardDrawing) -> [String] {
        guard case .cues(let tag) = drawing else { return [] }
        return tag.cues.filter { ["show", "add"].contains($0.verb) }.compactMap { $0.text.split(separator: " ").dropFirst().first.map(String.init) }
    }

    /// The lesson line's words on step `i`'s part of the map, empty without one.
    func mapPartWords(at i: Int) -> String {
        guard let part = mapPartShown(at: i) else { return "" }
        let words = mapPartHeld(at: i) ? Self.mapPartHeldLine : writtenAnswerTaken(at: i) ? Self.mapPartSettledLine : Self.mapPartLine
        return words.replacingOccurrences(of: "{part}", with: part)
    }

    /// The light-up waiting for the reply's first cue, sent now: before the tag `raw` the reply is about to read, or before its
    /// first sentence when no tag came first. Dropped when that tag's first cue is a show or an add of the same part.
    func releaseMapLight(beforeTag raw: String? = nil) {
        guard let part = run?.mapLight else { return }
        run?.mapLight = nil
        if let raw, Self.firstCueShows(raw, part: part) {
            logGuard("the teacher lights the step's part of the map itself: \(part)")
            return
        }
        logGuard("the board lights the step's part of the map: show \(part)")
        acceptCues("\(BoardDrawing.tagWord) show \(part)", at: 0)
    }

    /// Whether a tag's first cue is a show or an add of `part` (`show diagram:cache`).
    static func firstCueShows(_ raw: String, part: String) -> Bool {
        var inner = raw.trimmingCharacters(in: .whitespaces)
        if inner.uppercased().hasPrefix(BoardDrawing.tagWord) { inner = String(inner.dropFirst(BoardDrawing.tagWord.count)) }
        inner = inner.trimmingCharacters(in: CharacterSet.whitespaces.union(CharacterSet(charactersIn: ":")))
        let first = inner.split(separator: ";", maxSplits: 1, omittingEmptySubsequences: false).first.map(String.init) ?? ""
        let words = first.split(whereSeparator: \.isWhitespace).map(String.init)
        return words.count == 2 && ["show", "add"].contains(words[0]) && words[1] == part
    }

    /// The lesson line's words on the step's part of the map, `{part}` its group.
    static let mapPartLine = " Its part of the map: {part}. The app lights it as the step opens, so don't show it again; point at a "
        + "part inside it by its name if you need to, and say in a few words where it sits in the whole before you zoom in."
    /// The same for a written step: while its question waits, and once it is settled.
    static let mapPartHeldLine = " Its part of the map: {part}. It shows the answer to the step's question, so it isn't up yet: the app "
        + "lights it after the reply that takes their answer. Until then don't show it, point inside it or name what it will show; frame "
        + "the step on what is already up."
    static let mapPartSettledLine = " Its part of the map: {part}. The step's question is settled, so the app lights it now: don't show it "
        + "again; point at a part inside it by its name if you need to, and say in a few words where it sits in the whole."

    static let finishStep = "Take this step to its end with one stretch fewer: leave out a side point, but keep every new word's "
        + "meaning and every number's working, and open the next step once its goal is clear (a question of theirs gets a "
        + "sentence or two first)."
    static let behindPace = "behind the plan. " + finishStep
    static let wellBehindPace = "well behind the plan as a whole. From here, teach each step's main idea and leave out its side "
        + "points, at most one stretch a step; never cut an explanation short, skip a word's meaning or drop a number's working. "
        + "Answer a doubt in a sentence or two before you carry on. They may ask as much as they like: this only means no padding."
    static let checkInAllowed = " You may end this step's last stretch with a plain \"Any questions so far?\"."
    static let noCheckIn = " No check-in on this step: don't ask whether they have questions."
    /// The recap's order: what decided the design, or for a lesson with code, the solution. A design lesson that built its map
    /// ends on the whole map, walked once.
    static func recapLine(code: Bool, map: Bool = false) -> String {
        if map { return recapMapLine }
        return "In one stretch of about three sentences say in plain words what decided the \(code ? "solution" : "design") most, the trap to avoid and "
            + "the one idea to keep. Then ask once whether there's anything they'd like to go over again, and stop there."
    }
    static let recapMapLine = "The whole map is on the board. Walk it once, in three or four short stretches from where requests "
        + "come in to where things are kept: point at each part as you say in a sentence which question decided it, and keep the "
        + "reason, such as how parts that work side by side never clash. Then say the trap to avoid and the one idea to keep. Then "
        + "ask once whether there's anything they'd like to go over again, and stop there."
    static let recapHeardLine = "They have heard the recap: don't say it again. Ask once whether there's anything they'd like "
        + "to go over again, and stop there."
    static let recapAskedLine = "You have asked whether there's anything to go over again. If they said no, or nothing, close now "
        + "with [END] and a short goodbye. If they named something, go over it in a short stretch or two, with no [END], and "
        + "ask whether that settles it; close only once they have nothing more."
    /// The map recap's stretches heard before it counts as heard (`WalkState.recapLines`).
    static let mapRecapStretches = 3

    /// A written lesson's recap walks its steps about two a stretch: an eleven-step one counted as heard after three said
    /// only page loads and the flood of views (13 Dec).
    static func recapStretches(_ outline: LessonOutline) -> Int {
        max(mapRecapStretches, (outline.steps.filter { $0.story != nil }.count + 1) / 2)
    }
}
