import Foundation

/// Renders a dossier as prompt text. Output is deterministic for a given dossier: it sits
/// in a cached prompt prefix, so the same input must give byte-identical text.
public enum DossierRenderer {
    public enum Audience: Sendable {
        /// Everything except reference code and the hidden test list: the talker speaks, and
        /// code in its context invites reading code aloud; failing tests reach it as run results.
        case talker
        /// Everything, including reference implementations and every test.
        case thinker
        /// Everything; the report also explains the optimal solution.
        case report
        /// Learn's teacher (talker): the talker's view, with the ladder and hints framed for
        /// teaching rather than withholding, and the dossier's teaching notes when it has them.
        case teacher
        /// Learn's second mentor (thinker) and the summary writer: everything, framed for teaching.
        case mentor
        /// A walkthrough's teacher: the teacher's view framed for explaining, with the written solution (a design's chapter, a
        /// DSA question's editorial) and the lesson numbered for its step tags. No hint ladder and no held-back words: nothing
        /// is held back. No reference code: the code step's solution comes in the live state when it is next.
        case walker

        var teaches: Bool { self == .teacher || self == .mentor || self == .walker }
        /// The written solution the voice explains from: the mentor's and the report's, and a walkthrough's teacher's.
        var seesChapter: Bool { seesCode || self == .walker }
        /// Reference code and every test: not for the voices (code in their context invites
        /// reading it aloud; failing tests reach them as run results).
        var seesCode: Bool { self != .talker && self != .teacher && self != .walker }
    }

    /// `lesson` is a DSA, SQL or Build walkthrough's outline, numbered for its step tags; a design's lesson is in its teaching notes.
    /// `menu` is the ids of the board's figure menu (`menuFigures`): a design walkthrough's first step shows the question's
    /// picture from it.
    public static func render(_ d: ProblemDossier, for audience: Audience, lesson: LessonOutline? = nil, menu: [String] = []) -> String {
        if let round = d.codebaseRound { return renderCodebase(d, round: round, for: audience) }
        if let round = d.buildRound, let blueprint = d.build { return renderBuild(d, round: round, blueprint: blueprint, for: audience, lesson: lesson) }
        var out: [String] = []
        if let design = d.design {
            out.append("## \(d.title) (\(design.level); \(design.track))")
        } else {
            out.append("## \(d.title) (\(d.difficulty.rawValue); \(d.topics.joined(separator: ", ")))")
        }
        out.append("### Statement (the candidate sees this)\n\(d.statement.trimmed)")
        if !d.examples.isEmpty {
            out.append("### Examples (the candidate sees these)\n" + d.examples.enumerated().map { i, e in
                var s = "\(i + 1). Input: \(e.input)\n   Output: \(e.output)"
                if let x = e.explanation, !x.isEmpty { s += "\n   Explanation: \(x)" }
                return s
            }.joined(separator: "\n"))
        }
        if !d.constraints.isEmpty {
            out.append("### Constraints (the candidate sees these)\n" + d.constraints.map { "- \($0)" }.joined(separator: "\n"))
        }
        if !d.statementFigures.isEmpty {
            out.append("### Figures (the candidate sees these drawn under the examples)\n"
                + d.statementFigures.map { "- \($0.caption.trimmed): \($0.alt.trimmed)" }.joined(separator: "\n"))
        }
        if !d.isDesign { out.append("### Signature\n\(signatureText(d.signature))") }
        if let design = d.design, !design.scale.isEmpty {
            out.append((audience == .walker ? "### Scale (the figures the design rests on; work each sum aloud, and say what it decides)\n"
                : "### Scale (the figures to answer with when they ask; the sums are theirs to do)\n")
                + design.scale.map { "- \($0)" }.joined(separator: "\n"))
        }

        if !d.clarifications.isEmpty {
            out.append((audience == .walker
                ? "### Clarifications (what the design assumes: state the ones a step needs as you reach it, and answer from them when asked)\n"
                : "### Clarifications (answer these when asked; volunteer only the marked ones)\n")
                + d.clarifications.map { c in
                    "- Q: \(c.question)\n  A: \(c.answer)\(c.volunteer ? "\n  (volunteer this without being asked)" : "")"
                        + figureLine(c.figures, for: audience)
                }.joined(separator: "\n"))
        }
        if !d.solutionLadder.isEmpty {
            out.append((audience == .walker
                ? (d.isDesign ? "### Ways to design it (from the simplest to the strongest: explain them in this order, each one's limit leading to the next)\n"
                              : "### Solution ladder (from brute force to optimal: explain it in this order, each one's limit leading to the next)\n")
                : audience.teaches
                ? (d.isDesign ? "### Ways to design it (from the simplest to the strongest: lead them up it one step at a time)\n"
                              : "### Solution ladder (from brute force to optimal: lead them up it one step at a time)\n")
                : (d.isDesign ? "### Ways to design it (never reveal; from the simplest to the strongest)\n"
                              : "### Solution ladder (never reveal; from brute force to optimal)\n"))
                + d.solutionLadder.map { step in
                    var s = "- [\(step.id)] \(step.name)\(step.optimal ? (d.isDesign ? " (strongest)" : " (optimal)") : ""): \(step.idea)\n"
                    s += d.isDesign ? "  Key idea: \(step.keyInsight)"
                        : d.sql != nil ? "  Key insight: \(step.keyInsight)"
                        : "  Time \(step.timeComplexity), space \(step.spaceComplexity). Key insight: \(step.keyInsight)"
                    if !step.commonBugs.isEmpty { s += "\n  \(d.isDesign ? "Common mistakes" : "Common bugs"): " + step.commonBugs.joined(separator: "; ") }
                    if audience.seesCode, let code = step.referencePython, !code.isEmpty {
                        let language = d.sql != nil ? "SQL" : "Python"
                        s += "\n  Reference (\(language)):\n```\(language.lowercased())\n\(code.trimmed)\n```"
                    }
                    return s
                }.joined(separator: "\n"))
        }
        if !d.wrongApproaches.isEmpty {
            out.append((audience == .walker
                ? "### Tempting wrong approaches (show each where the lesson meets it: the idea, the case that breaks it, and why)\n"
                : "### Tempting wrong approaches\n")
                + d.wrongApproaches.map { w in
                    "- [\(w.id)] \(w.idea)\n  Why it fails: \(w.whyWrong)\n  Counterexample: \(w.counterexample)"
                        + (audience == .walker ? "" : "\n  Probe question: \(w.probe)")
                        + figureLine(w.figures, for: audience)
                }.joined(separator: "\n"))
        }
        if !d.hints.isEmpty, audience != .walker {
            out.append((audience.teaches
                ? "### Hint ladder (Socratic first: one level at a time, lowest first)\n"
                : "### Hint ladder (one level at a time, lowest first)\n")
                + d.hints.sorted { $0.level < $1.level }.map { "- Level \($0.level): \($0.text)\n  When: \($0.when)" }
                .joined(separator: "\n"))
        }
        if !d.neverReveal.isEmpty, audience != .walker {
            out.append((audience.teaches
                ? "### Words that give the insight away (hold them back until they find the idea or ask for the answer; then name it plainly)\n"
                : "### Never say these until the hint ladder reaches them or the candidate says them first\n")
                + d.neverReveal.map { "- \($0)" }.joined(separator: "\n"))
        }
        if audience != .walker, let words = Self.safeWords(d) { out.append(words) }
        if audience.teaches, let teaching = d.teaching, !teaching.isEmpty {
            out.append(Self.teachingNotes(teaching, walks: audience == .walker, menu: menu))
        }
        if let lesson, !d.isDesign { out.append(Self.lessonText(lesson)) }
        if audience.seesCode, !d.tests.isEmpty {
            out.append("### Tests\n" + d.tests.map { t in
                let args = t.args.map { Self.abbreviated($0) }.joined(separator: ", ")
                var s = "- \(t.id) [\(t.category.rawValue)\(t.visible ? ", visible" : "")]: (\(args)) -> \(Self.abbreviated(t.expected))"
                if let note = t.note, !note.isEmpty { s += "  // \(note)" }
                return s
            }.joined(separator: "\n"))
        }
        if let design = d.design, !design.deepDives.isEmpty {
            out.append((audience == .walker
                ? "### Deeper questions (explain each in the step it belongs to, or when the learner asks)\n"
                : "### Deep dive questions (where to push; pick for the weakest part of their design)\n")
                + design.deepDives.map { q in
                    "- \(q.question)\n  Good answer: \(q.goodAnswer)" + (audience == .walker ? "" : pushLine(q.push)) + figureLine(q.figures, for: audience)
                }.joined(separator: "\n"))
        }
        if !d.followUps.isEmpty {
            out.append("### Follow-up questions\n"
                + d.followUps.map { "- \($0.question)\n  Good answer: \($0.goodAnswer)" + figureLine($0.figures, for: audience) }.joined(separator: "\n"))
        }
        if audience.seesCode, !d.rubric.isEmpty {
            out.append("### Rubric\n" + d.rubric.map { r in
                "- \(r.dimension.rawValue): strong = \(r.strong); weak = \(r.weak)"
            }.joined(separator: "\n"))
        }
        if !d.interviewerNotes.trimmed.isEmpty {
            out.append("### Interviewer notes\n\(d.interviewerNotes.trimmed)")
        }
        if audience.seesChapter, let design = d.design, !design.referenceDesign.trimmed.isEmpty {
            out.append((audience == .walker
                ? "### The written solution (the chapter you teach from: its reasons and numbers are what you explain, in your own words)\n"
                : "### A reference design (one good answer, not the only one)\n") + design.referenceDesign.trimmed)
        }
        if audience == .walker, let editorial = d.editorial, !editorial.trimmed.isEmpty {
            out.append("### The written solution (what you explain from: its reasons and its worked example are what you teach, "
                + "in your own words)\n" + editorial.trimmed)
        }
        return out.joined(separator: "\n\n")
    }

    /// A DSA or SQL walkthrough's steps, numbered for its step tags, with what each teaches.
    static func lessonText(_ lesson: LessonOutline) -> String {
        "### The lesson, in order (you take its steps one at a time. Open step n with [STEP n]. Pose its question and answer it; "
            + "its goal is what you have made clear before you move on, never a line to read out)\n"
            + lesson.steps.enumerated().map { i, step in
                "\(i + 1). \(step.title)\n   Question: \(step.ask)\n   Goal: \(step.goal)"
                    + (step.material.map { "\n   Teaches: \($0)" } ?? "")
                    + (step.run.map { "\n   Its run: \($0)" } ?? "")
                    + (step.figures.isEmpty ? "" : "\n   Figures: " + step.figures.joined(separator: ", "))
            }.joined(separator: "\n")
    }

    /// A Build round: the blueprint stage by stage, the classes to find, where to push, and for the
    /// second interviewer and the report the chapter of this round's format. A walkthrough's teacher sees it framed for explaining,
    /// with every stage open, the chapter, and `lesson` numbered for its step tags; nothing held back.
    static func renderBuild(_ d: ProblemDossier, round: BuildRoundNotes, blueprint: BuildBlueprint, for audience: Audience,
                            lesson: LessonOutline? = nil) -> String {
        let walker = audience == .walker
        var out: [String] = ["## \(d.title) (\(d.difficulty.rawValue); low-level design, \(round.format.title))"]
        if walker {
            out.append("### How this session runs\nA walkthrough with no clock. Their screen shows the brief and every stage's "
                + "requirements and methods from the start. You explain the design step by step, then the reference project in their "
                + "editor, read only. If they take their turn, they build it from the starter, a project of files you see in full each "
                + "turn, and a run checks every stage.")
        } else if audience.teaches {
            out.append("### How this session runs\nStage by stage, with no clock. Their screen shows the brief and the open stage's "
                + "requirements and methods; the next stage opens when a run passes every test so far. Their code is a project of "
                + "files, which you see in full each turn. Tests decide whether code works; the design is what you teach.")
        } else if round.staged {
            out.append("### How this round runs (implementation)\nWorking code with you there. Their screen shows the brief and the "
                + "open stage's requirements and methods, and the next stage opens when a run passes every test so far. Their code "
                + "is a project of files, which you see in full each turn. Tests judge each stage; the design and how they talk "
                + "decide the rest.")
        } else {
            out.append("### How this round runs (classic)\nThey talk and sketch. Their screen shows only the opener: \""
                + blueprint.scenario.opener + "\". Every requirement below is hidden until they ask for it, so answer each one "
                + "only when asked. They write class skeletons and the core flows as code in the editor; it may not run, and tests "
                + "aren't part of the verdict here. The design is.")
        }
        out.append("### The question in full (on the question's page; the brief below is what the room shows)\n\(d.statement.trimmed)")
        if round.staged || audience.teaches { out.append("### The brief (on their screen)\n\(blueprint.scenario.brief.trimmed)") }
        out.append("### The class the tests call\n\(signatureText(d.signature))")
        out.append((walker ? "### Stages, in order (every one is on their screen from the start)\n"
            : round.staged || audience.teaches
            ? "### Stages, in order (only the open stage and the ones before it are on their screen)\n"
            : "### Requirements (hidden until asked; answer with the answer given)\n")
            + blueprint.stages.enumerated().map { i, stage in
                var s = "\(i + 1). [\(stage.id)] \(stage.title): \(stage.goal)"
                let methods = BuildSpec.methods(of: stage.id, in: d).map(\.name)
                if !methods.isEmpty { s += "\n   Methods: " + methods.joined(separator: ", ") }
                for r in blueprint.requirements where r.stage == stage.id {
                    s += "\n   - \(r.text)\n     If asked \"\(r.ask)\": \(r.answer)\(r.volunteer == true ? " (say this without being asked)" : "")"
                }
                return s
            }.joined(separator: "\n"))
        if !d.clarifications.isEmpty {
            out.append("### Other questions they may ask\n" + d.clarifications.map { c in
                "- Q: \(c.question)\n  A: \(c.answer)\(c.volunteer ? "\n  (volunteer this without being asked)" : "")" + figureLine(c.figures, for: audience)
            }.joined(separator: "\n"))
        }
        if !round.entities.isEmpty {
            out.append((walker
                ? "### The classes a strong design has (bring each in where the lesson needs its job, and say why it is a class of its own)\n"
                : audience.teaches
                ? "### The classes a strong design has (let them find each one; name a class only once they have it)\n"
                : "### The classes a strong design has (never name them first; listen for each job)\n")
                + round.entities.map { "- \($0.className)\($0.optional == true ? " (optional)" : ""): \($0.responsibility)" }.joined(separator: "\n"))
        }
        if !d.solutionLadder.isEmpty {
            out.append((walker
                ? "### Ways to design it (from the simplest to the strongest: explain them in this order, each one's limit leading to the next)\n"
                : audience.teaches
                ? "### Ways to design it (from the simplest to the strongest: lead them up it one step at a time)\n"
                : "### Ways to design it (never reveal; from the simplest to the strongest)\n")
                + d.solutionLadder.map { step in
                    var s = "- [\(step.id)] \(step.name)\(step.optimal ? " (strongest)" : ""): \(step.idea)\n  Key idea: \(step.keyInsight)"
                    if !step.commonBugs.isEmpty { s += "\n  Common mistakes: " + step.commonBugs.joined(separator: "; ") }
                    return s
                }.joined(separator: "\n"))
        }
        if !d.wrongApproaches.isEmpty {
            out.append((walker
                ? "### Tempting wrong designs (show each where the lesson meets it: the idea, the case that breaks it, and why)\n"
                : "### Tempting wrong designs\n") + d.wrongApproaches.map { w in
                "- [\(w.id)] \(w.idea)\n  Why it fails: \(w.whyWrong)\n  The case that shows it: \(w.counterexample)"
                    + (walker ? "" : "\n  Probe question: \(w.probe)")
                    + figureLine(w.figures, for: audience)
            }.joined(separator: "\n"))
        }
        if !d.hints.isEmpty, !walker {
            out.append((audience.teaches
                ? "### Hint ladder (Socratic first: one level at a time, lowest first)\n"
                : "### Hint ladder (one level at a time, lowest first)\n")
                + d.hints.sorted { $0.level < $1.level }.map { "- Level \($0.level): \($0.text)\n  When: \($0.when)" }.joined(separator: "\n"))
        }
        if !d.neverReveal.isEmpty, !walker {
            out.append((audience.teaches
                ? "### Words that give the design away (hold them back until they find the idea or ask for it; then name it plainly)\n"
                : "### Never say these until the hint ladder reaches them or the candidate says them first\n")
                + d.neverReveal.map { "- \($0)" }.joined(separator: "\n"))
        }
        if !walker, let words = Self.safeWords(d) { out.append(words) }
        if audience.teaches, let teaching = d.teaching, !teaching.isEmpty {
            // A walkthrough's lesson is its outline, numbered below with the code step and the recap.
            var notes = teaching
            if walker, lesson != nil { notes.lesson = [] }
            out.append(Self.teachingNotes(notes, walks: walker))
        }
        if let lesson, let teaching = d.teaching, teaching.isStory {
            // A written lesson's steps are taught as written, so they are given whole.
            out.append(Self.storyLessonText(lesson.steps.map {
                TeachingNotes.LessonStep(ask: $0.ask, goal: $0.goal, figures: $0.figures, story: $0.story)
            }, walks: true))
            if let words = Self.storyTermsText(teaching) { out.append(words) }
        } else if let lesson {
            out.append(Self.lessonText(lesson))
        }
        func tagged(_ q: BuildQuestion) -> String {
            let tag = q.stage.map { " (once stage \($0) is built)" } ?? q.twist.map { " (as twist \($0))" } ?? ""
            return "- \(q.question)\(tag)\n  Good answer: \(q.goodAnswer)" + (walker ? "" : pushLine(q.push)) + figureLine(q.figures, for: audience)
        }
        if !round.deepDives.isEmpty {
            out.append((walker
                ? "### Deeper questions (explain each in the step it belongs to, or when the learner asks)\n"
                : "### Questions to push on (on the code they have; pick the weakest part)\n") + round.deepDives.map(tagged).joined(separator: "\n"))
        }
        if !blueprint.twists.isEmpty {
            out.append((walker
                ? "### Twists (every one is open from the start: explain each where the lesson reaches it, and say why the design bends for it)\n"
                : round.staged
                ? "### Twists (a twist with a stage arrives as that stage; talk the others through at the end, in order)\n"
                : "### Twists (give them in order once the design and core flows are down; two or three fit)\n")
                + blueprint.twists.map { t in
                    "- [\(t.id)] \"\(t.say)\"\(t.stage.map { " (built as stage \($0))" } ?? "")\n  "
                        + (walker ? "What changes: " : "Listen for: ") + t.listenFor.joined(separator: " ")
                }.joined(separator: "\n"))
        }
        if !round.followUps.isEmpty {
            out.append("### Follow-up questions\n" + round.followUps.map(tagged).joined(separator: "\n"))
        }
        if audience.seesCode, !d.rubric.isEmpty {
            out.append("### Rubric\n" + d.rubric.map { "- \($0.dimension.rawValue): strong = \($0.strong); weak = \($0.weak)" }.joined(separator: "\n"))
        }
        if !d.interviewerNotes.trimmed.isEmpty { out.append("### Interviewer notes\n\(d.interviewerNotes.trimmed)") }
        if audience.seesChapter, !round.referenceDesign.trimmed.isEmpty {
            out.append((walker
                ? "### The written solution (the chapter you teach from: its reasons are what you explain, in your own words; its code is the project on screen at the code step)\n"
                : "### A reference design, as a chapter (one good answer, not the only one; its code passes every test)\n") + round.referenceDesign.trimmed)
        }
        return out.joined(separator: "\n\n")
    }

    /// The dossier's teaching fields (`TeachingNotes`), for Learn's prompts. A walkthrough's lesson is numbered for its step tags,
    /// with the question and the recap the engine adds round it (`walkthroughSteps`).
    static func teachingNotes(_ t: TeachingNotes, walks: Bool = false, menu: [String] = []) -> String {
        var out = ["### Teaching notes"]
        if !t.intuition.trimmed.isEmpty { out.append("Intuition (the path to the insight):\n\(t.intuition.trimmed)") }
        if walks {
            if !t.prerequisites.isEmpty {
                out.append("Prerequisites (what a newcomer doesn't know yet: explain each in everyday words where it first comes up):\n" + t.prerequisites.map { "- \($0)" }.joined(separator: "\n"))
            }
            if t.isStory {
                out.append(storyLessonText(walkthroughSteps(t, menu: menu), walks: true))
                if let words = storyTermsText(t) { out.append(words) }
                return out.joined(separator: "\n")
            }
            if !t.lesson.isEmpty {
                let steps = walkthroughSteps(t, menu: menu)
                out.append("The lesson, in order (you take its steps one at a time. Open step n with [STEP n]. Pose its question and answer "
                    + "it; its goal is what you have made clear before you move on, never a line to read out):\n"
                    + steps.enumerated().map { i, step in
                        "\(i + 1). Question: \(step.ask)\n   Goal: \(step.goal)"
                            + ((step.figures ?? []).isEmpty ? "" : "\n   Figures: " + (step.figures ?? []).joined(separator: ", "))
                    }.joined(separator: "\n"))
            }
            return out.joined(separator: "\n")
        }
        if t.isStory {
            out.append(storyLessonText(t.lesson, walks: false))
            if let words = storyTermsText(t) { out.append(words) }
            return out.joined(separator: "\n")
        }
        if !t.prerequisites.isEmpty {
            out.append("Prerequisites (check them if the learner seems lost):\n" + t.prerequisites.map { "- \($0)" }.joined(separator: "\n"))
        }
        if !t.lesson.isEmpty {
            out.append("The lesson, in order (follow it unless the learner leads elsewhere; a step's goal is its exit test: move on "
                + "once the learner can say or do it, not when you have said it):\n"
                + t.lesson.enumerated().map { i, step in
                    "\(i + 1). Ask: \(step.ask)\n   Goal: \(step.goal)"
                        + ((step.figures ?? []).isEmpty ? "" : "\n   Figures: " + (step.figures ?? []).joined(separator: ", "))
                }.joined(separator: "\n"))
        }
        return out.joined(separator: "\n")
    }

    /// A design walkthrough's steps: the question first, then the big picture when the lesson shows the whole-system map, the
    /// lesson as written, then a recap. `menu` is the board's figure ids, for the question's picture.
    public static func walkthroughSteps(_ t: TeachingNotes, menu: [String] = []) -> [TeachingNotes.LessonStep] {
        if t.isStory { return [questionStep(menu: menu)] + t.lesson + [storyRecapStep(t)] }
        return [questionStep(menu: menu)] + (opensWithMap(t) ? [bigPictureStep(t)] : []) + t.lesson + [TeachingNotes.LessonStep(
            ask: "Recap: what shaped the design?",
            goal: "Names the questions that decided the design, the trap to avoid and the one idea to keep.",
            figures: opensWithMap(t) ? ["\(mapFigure):all"] : nil)]
    }

    /// A written lesson's recap: its beats in order, the map whole beside it. No big picture comes before a written lesson's first
    /// step: its map grows from that step, and the recap is where it is seen whole.
    /// `map` is the whole map's name on the board: a Build lesson's is its classes' map.
    static func storyRecapStep(_ t: TeachingNotes, map: String = "\(mapFigure):all") -> TeachingNotes.LessonStep {
        let beats = t.recap ?? []
        var figures = [map]
        for name in beats.compactMap(\.board) where !figures.contains(name) && figureID(name) != figureID(map) { figures.append(name) }
        return TeachingNotes.LessonStep(
            ask: "Recap: what shaped the design?",
            goal: beats.isEmpty ? "Names the questions that decided the design, the trap to avoid and the one idea to keep."
                : "The recap's beats, said in order, a stretch each, with the whole map up.",
            figures: figures)
    }

    /// A written lesson's steps as the teacher's notes, numbered for its step tags when `walks` (the question and the recap round
    /// them, from `walkthroughSteps`): each step's frame, question, the answers it expects and the ones it knows are wrong, its
    /// one hint, its beats with their board moves and notes, its exit check, its word and the map's stage beside it.
    static func storyLessonText(_ steps: [TeachingNotes.LessonStep], walks: Bool) -> String {
        let head = walks
            ? "The lesson, written step by step, in order (you take its steps one at a time. Open step n with [STEP n]. Each step is "
                + "written to be taught as it stands: say its frame, ask its question, take the answer as the step expects, then say its "
                + "beats in order in your own words, each with its board move and note, then its exit check):\n"
            : "The lesson, written step by step, in order (follow it unless the learner leads elsewhere: frame each step, ask its "
                + "question, take the answer as the step expects, say its beats in order in your own words, then its exit check):\n"
        return head + steps.enumerated().map { i, step in
            guard let s = step.story else {
                var text = "\(i + 1). Question: \(step.ask)\n   Goal: \(step.goal)"
                if !(step.figures ?? []).isEmpty { text += "\n   Figures: " + (step.figures ?? []).joined(separator: ", ") }
                return text
            }
            var lines = ["\(i + 1). \(s.title)", "   Frame: \(s.frame)", "   Question: \(step.ask)"]
            if !s.right.isEmpty { lines.append("   A right answer says: " + s.right.joined(separator: "; ")) }
            for w in s.wrong {
                lines.append("   A known wrong answer: \"\(w.says)\". It breaks because \(w.breaks)" + (w.shows.map { ". Show: \($0)" } ?? ""))
            }
            if !s.hint.isEmpty { lines.append("   The hint, once, when they are stuck: \(s.hint)") }
            lines.append("   Beats, in order:")
            lines += s.beats.map { "   - " + beatText($0) }
            if let exit = s.exit { lines.append("   Exit check: \(exit)") }
            if let term = s.term { lines.append("   The word it teaches: \(term.name), meaning \(term.plain)") }
            if let map = s.map { lines.append("   The map beside it: \(map)") }
            return lines.joined(separator: "\n")
        }.joined(separator: "\n")
    }

    /// A beat as the notes list it: what to say, then its board move and its note.
    static func beatText(_ b: StoryBeat) -> String {
        b.say + (b.board.map { " [board: \($0)]" } ?? "") + (b.note.map { " [note: \($0)]" } ?? "")
    }

    /// A written lesson's words and its recap: each word with its meaning and the step that teaches it, which is the first place
    /// it may be said; the recap's beats in order. Nil when it has neither.
    static func storyTermsText(_ t: TeachingNotes) -> String? {
        var out: [String] = []
        if let terms = t.terms, !terms.isEmpty {
            let titles = Dictionary(t.lesson.compactMap { s in s.story.map { ($0.id, $0.title) } }, uniquingKeysWith: { a, _ in a })
            out.append("Words (each is taught in its step, meaning first, then the name; never use one before its step):\n"
                + terms.map { "- \($0.name): \($0.plain) (taught in: \(titles[$0.step] ?? $0.step))" }.joined(separator: "\n"))
        }
        if let recap = t.recap, !recap.isEmpty {
            out.append("The recap's beats, in order:\n" + recap.map { "- " + beatText($0) }.joined(separator: "\n"))
        }
        return out.isEmpty ? nil : out.joined(separator: "\n")
    }

    /// The whole-system map's figure id: a design question's figure of the whole system, shown a group at a time.
    static let mapFigure = "diagram"

    /// The question's picture: its people and outside systems with its key numbers, never a part of the design.
    static let questionFigure = "question"
    /// The chart of a design question's numbers: the question's picture when it has no `question` figure.
    static let loadFigure = "load"

    /// The ids of a board's figure menu; none without a board.
    public static func menuFigures(_ board: BoardData?) -> [String] {
        (board?.facts["figures"]?.arrayValue ?? []).compactMap { $0["id"]?.stringValue }
    }

    /// The figure a design lesson's first step shows: `question` when the menu has it, else `load`, else none.
    public static func questionPicture(_ menu: [String]) -> String? {
        [questionFigure, loadFigure].first { menu.contains($0) }
    }

    /// A design lesson's first step: the question in plain words, before any part of the solution. Who uses the system and the
    /// one thing they do, what it must do, and the numbers that shape it, with the question's picture up when the menu has one.
    static func questionStep(menu: [String]) -> TeachingNotes.LessonStep {
        TeachingNotes.LessonStep(
            ask: "The question: who uses the system and for what, what must it do, and which numbers shape it?",
            goal: "In about a minute, two to four short stretches with a note each: who uses it and the one thing they do (the "
                + "story's person comes in here), what it must do, and the three or four numbers that shape it. No part of the design "
                + "is named yet. It ends by handing over to the whole system.",
            figures: questionPicture(menu).map { [$0] })
    }

    /// A design lesson opens on its map when its steps show the map: every design question with a lesson and a map does.
    public static func opensWithMap(_ t: TeachingNotes) -> Bool {
        !t.isStory && t.lesson.contains { ($0.figures ?? []).contains { figureID($0) == mapFigure } }
    }

    /// A design lesson's opening: the map, each part in a sentence, one request walked through it. The whole map, unless the
    /// lesson's first step names a group of it: then the map as far as that group, and later steps build the rest in place.
    static func bigPictureStep(_ t: TeachingNotes) -> TeachingNotes.LessonStep {
        let first = (t.lesson.first?.figures ?? []).first { figureID($0) == mapFigure && $0.contains(":") }
        let upto = first ?? "\(mapFigure):all"
        return TeachingNotes.LessonStep(
            ask: "The big picture: what are the parts of the whole system, and how does one request pass through them?",
            goal: (first == nil ? "The whole map is on the board" : "The map's first parts are on the board, the rest to come a step at a time")
                + ", its parts grouped into three or four roles in plain words. One request is walked "
                + "through it once, from start to end, in about two minutes. Each part gets its name in the step that zooms into it.",
            figures: [upto])
    }

    /// The figure a step's figure entry names: `diagram` for `diagram:start`.
    static func figureID(_ entry: String) -> String { String(entry.prefix { $0 != ":" }) }

    /// The figures a dossier item names, for a teacher: ids of the sheet's menu, or id:group for one group
    /// of it. An interviewer's prompts leave them out until an interview can show example groups.
    static func figureLine(_ figures: [String]?, for audience: Audience) -> String {
        guard audience.teaches, let figures, !figures.isEmpty else { return "" }
        return "\n  Figures: " + figures.joined(separator: ", ")
    }

    /// A deep dive's second push.
    static func pushLine(_ push: String?) -> String {
        guard let push, !push.trimmed.isEmpty else { return "" }
        return "\n  If the answer stays at the surface, push: \(push.trimmed)"
    }

    /// The dossier's safe words: what to say for a held-back phrase before the learner has found it.
    static func safeWords(_ d: ProblemDossier) -> String? {
        guard let words = d.safeWords, !words.isEmpty else { return nil }
        return "### Safe words (when you must name one of those before they have found it, say this instead)\n"
            + words.map { "- for \"\($0.phrase)\": \($0.say)" }.joined(separator: "\n")
    }

    /// "two_sum(nums: list<int>, target: int) -> list<int>"
    public static func signatureText(_ signature: Signature) -> String {
        func params(_ ps: [Param]) -> String { ps.map { "\($0.name): \($0.type)" }.joined(separator: ", ") }
        switch signature {
        case .function(let f):
            var s = "\(f.name)(\(params(f.params))) -> \(f.returns)"
            if let i = f.inPlaceArgument, f.params.indices.contains(i) {
                s += " (modifies \(f.params[i].name) in place; its final value is the answer)"
            }
            return s
        case .design(let d):
            var lines = ["class \(d.className)(\(params(d.constructor)))"]
            lines += d.methods.map { "  \($0.name)(\(params($0.params))) -> \($0.returns)" }
            return lines.joined(separator: "\n")
        }
    }

    /// Minutes as "m:ss": 754 s → "12:34".
    public static func clock(_ seconds: TimeInterval) -> String {
        let total = max(0, Int(seconds.rounded(.down)))
        return String(format: "%d:%02d", total / 60, total % 60)
    }

    /// Large test values would put tens of thousands of tokens into every thinker prompt for no
    /// benefit: the thinker reasons about them from run results. Long values are summarised.
    static func abbreviated(_ value: JSONValue, limit: Int = 160) -> String {
        let text = value.compactText
        guard text.count > limit else { return text }
        if case .array(let items) = value {
            // The shown items are abbreviated too: a design test's first operation carries the
            // constructor's arguments, and a 10,000-value array there made the kth-largest
            // thinker prompt ~50K tokens (found by `opengrind simulate`).
            return "[\(items.count) items: \(items.prefix(5).map { abbreviated($0, limit: max(40, limit / 4)) }.joined(separator: ", ")), …]"
        }
        if case .string(let str) = value {
            return "\"\(str.prefix(40))…\" (\(str.count) chars)"
        }
        return String(text.prefix(limit)) + "…"
    }
}
