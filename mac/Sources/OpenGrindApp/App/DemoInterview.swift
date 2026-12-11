import Foundation
import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession
import Synchronization

/// The `--demo` launch: a text-mode interview whose talker, thinker and report are
/// `ScriptedChatModel`s, so the interview room, the editor bridge, the runner and the report can
/// be exercised without a Claude key, a microphone or audio.
///
/// The interviewer follows a fixed script through the phases (intro → clarify → approach →
/// coding → testing → follow-ups → end) one line per reply, whatever the candidate says, and
/// says up front that it is scripted. The report says so too. Nothing here is used outside demo
/// mode.
private extension String {
    /// The same number on every run, unlike `hashValue`.
    var hashValueStable: Int { unicodeScalars.reduce(0) { ($0 &* 31 &+ Int($1.value)) & 0xFFFF } }
}

enum DemoInterview {
    /// One line per talker reply, in order. Control tags move the phases the way a real talker
    /// would; `[END]` is only accepted from follow-ups on, which is where it comes.
    static let talkerLines = interviewerScript(.none)

    /// Learn's mentor, scripted the same way: the teaching path from the brute
    /// force to the insight, one line per reply.
    static let teacherLines = teacherScript(.none)

    /// A system design interview, scripted the same way.
    static let designInterviewerLines = designInterviewerScript(.none)

    /// Learn's mentor on a system, scripted the same way.
    static let designTeacherLines = designTeacherScript(.none)

    // The scripts with the board cues the session's own sheet gives (`DemoCues`). With none they are the lines above, word for
    // word: a question with no board data draws nothing.

    /// The interviewer draws once, while testing: an input put up and pointed at.
    static func interviewerScript(_ cues: DemoCues) -> [String] {
        [
            "Hi, I'm Sam, thanks for joining. This is a demo with scripted replies, so I won't really follow what you say. "
                + "The problem is on your screen now; read it and ask me anything.",
            "Okay. What's the first approach that comes to mind?",
            "I see. What would the time and space complexity of that be?",
            "[TO_CODING] Sounds reasonable. Go ahead and code it up.",
            "Okay. Run it whenever you're ready.",
            "[TO_TESTING] Let's test it. " + cues.tag(cues.line("put", "see"))
                + (cues.isEmpty ? "Dry run it on three, one, four, two. " : "Dry run it on the input on the board. ")
                + cues.tag(cues.line("point")) + "Where does your loop start?",
            "[TO_FOLLOWUPS] Right. What would change if the input didn't fit in memory?",
            "[END] Okay, that's time. Thanks for your time today; that's the end of the demo.",
        ]
    }

    /// The teacher puts an input up and points at it, marks it, then runs a stored solution and takes a step.
    static func teacherScript(_ cues: DemoCues) -> [String] {
        [
            "Hi, I'm Sam. This is a demo with scripted replies, so I won't really follow what you say. We'll learn this one "
                + "together, with no clock. The problem is on your screen; read it and tell me, in your own words, what it's asking.",
            "Okay. What's the simplest way you'd solve it, even if it's slow?",
            "Right. How much work is that on a big input, and which part of it gets repeated?",
            cues.tag(cues.line("put", "see"), cues.line("point")) + "Here's a nudge: as you go left to right, "
                + "what do you need to remember from what you've already passed?",
            "[TO_CODING] " + cues.tag(cues.line("highlight")) + "That's the idea, and it's yours. Try writing it.",
            "[TO_TESTING] " + cues.tag(cues.line("run"), cues.line("step")) + "Run it on the examples and see what happens.",
            "[TO_FOLLOWUPS] Nice. What would change if you could make two trades instead of one?",
            "[END] Good work today. Your summary is on its way; that's the end of the demo.",
        ]
    }

    /// A system design interviewer may put up a one-line note and nothing else.
    static func designInterviewerScript(_ cues: DemoCues) -> [String] {
        [
            "Hi, I'm Sam, thanks for joining. This is a demo with scripted replies, so I won't really follow what you say. "
                + "The question is on your screen now; read it and ask me anything.",
            cues.tag(cues.note("a scenario, in one line")) + "About a hundred million links a day. What else do you need to pin down?",
            "Okay. Work out the rough sizes for me.",
            "[TO_DESIGN] Alright. Draw the whole system and talk me through it.",
            "[TO_DEEP_DIVE] Let's go deeper. How do you make a code that never clashes?",
            "What happens if the part handing those out goes down?",
            "[TO_TRADEOFFS] What did your design give up, and what breaks first?",
            "[END] Okay, that's time. Thanks for your time today; that's the end of the demo.",
        ]
    }

    /// A system design mentor shows the menu's stored figures one after another, marking and pointing at their parts. The
    /// arrow's ends may sit in the figure's second group, so it is added first: a cue naming a part not shown yet is refused.
    static func designTeacherScript(_ cues: DemoCues) -> [String] {
        [
            "Hi, I'm Sam. This is a demo with scripted replies, so I won't really follow what you say. We'll work out this design "
                + "together, with no clock. It's on your screen; read it and tell me, in your own words, what it's asking.",
            cues.tag(cues.note("a number to keep in mind")) + "Here's the number that matters: each link is opened a hundred times. What does that tell you?",
            "[TO_DESIGN] " + cues.tag(cues.show(0)) + "Here's the simplest thing that could work. " + cues.tag(cues.line("point"))
                + "Walk one request through it.",
            cues.tag(cues.show(1), cues.line("highlight")) + "Here's that request. What happens if this read is slow?",
            "[TO_DEEP_DIVE] Let's write down what's stored. " + cues.tag(cues.show(2)) + "And what one open decides. "
                + cues.tag(cues.line("callout")) + "Which of these branches is the hot one?",
            "A link has a life of its own. " + cues.tag(cues.show(3), cues.line("add"), cues.line("arrow"))
                + "And two ways to make codes. What goes wrong with a random one?",
            "[TO_TRADEOFFS] What did this design give up?",
            "[END] Good work today. Your summary is on its way; that's the end of the demo.",
        ]
    }

    /// The talker's script for a session: its lines carry the cues of the question's own board data, when it has any.
    static func script(for dossier: ProblemDossier, learn: Bool, board: BoardData?, walkthrough: Bool = false) -> [String] {
        let cues = DemoCues(board: board, learn: learn, dossier: dossier)
        if learn, walkthrough {
            if dossier.isDesign { return designWalkthroughScript(cues) }
            if let outline = LessonOutline(dossier: dossier, board: board) { return codingWalkthroughScript(outline) }
        }
        return dossier.isDesign ? (learn ? designTeacherScript(cues) : designInterviewerScript(cues))
            : (learn ? teacherScript(cues) : interviewerScript(cues))
    }

    /// The script moves the phases whatever the candidate says, so the phase guards (which judge
    /// a move by the candidate's progress) would refuse it; the demo runs without them.
    static var engineSettings: EngineSettings {
        var settings = EngineSettings()
        settings.phaseGuards.enabled = false
        return settings
    }

    /// The four chat models for a demo interview of `dossier` in `language`; with `learn`, the
    /// scripted mentor and a Learn summary in place of the interviewer and the report (a walkthrough's teacher with
    /// `walkthrough`). With `board`, the talker's lines carry
    /// the cues that board data gives (`DemoCues`); without, none.
    static func models(
        for dossier: ProblemDossier, language: CodeLanguage, learn: Bool = false, board: BoardData? = nil, walkthrough: Bool = false
    ) -> ChatModels {
        let counter = Counter()
        let lines = script(for: dossier, learn: learn, board: board, walkthrough: walkthrough)
        let talker = ScriptedChatModel(
            script: .handler { request, _ in
                // The notes fallback asks the talker's model too: it writes no line, and leaves the script's next line for the talker.
                if request.purpose == .lessonNote { return ScriptedChatModel.Response("NONE") }
                let index = counter.next()
                let line = lines[min(index, lines.count - 1)]
                return ScriptedChatModel.Response(line, usage: Usage(inputTokens: 2_400 + 300 * index, outputTokens: 30))
            },
            pacing: .realistic, providerName: "demo-talker")
        let thinker = ScriptedChatModel(
            script: .handler { _, index in
                ScriptedChatModel.Response(json(notebook(run: index)), usage: Usage(inputTokens: 6_000, outputTokens: 700))
            },
            pacing: ScriptedChatModel.Pacing(firstTokenDelay: .seconds(2), perTokenDelay: .zero), providerName: "demo-thinker")
        let report = ScriptedChatModel(
            script: .handler { _, _ in
                let answer = learn ? json(Self.summary(for: dossier, language: language)) : json(Self.report(for: dossier, language: language))
                return ScriptedChatModel.Response(answer, usage: Usage(inputTokens: 9_000, outputTokens: 1_500))
            },
            pacing: ScriptedChatModel.Pacing(firstTokenDelay: .milliseconds(1500), perTokenDelay: .zero), providerName: "demo-report")
        return ChatModels(talker: talker, thinker: thinker, report: report)
    }

    /// A plausible notebook so the debug drawer has something to show.
    static func notebook(run: Int) -> Notebook {
        var notebook = Notebook.blank
        notebook.summary = "Scripted demo notebook (run \(run + 1)); nothing here reflects the candidate."
        notebook.understanding = .init(level: .understood, evidence: "Demo: not assessed.")
        notebook.approach = .init(current: "novel", description: "Demo: not assessed.", correctness: .unclear)
        notebook.codeReview = .init(status: .inProgress, bugs: [], missingEdgeCases: ["Demo: not reviewed."])
        notebook.flags = .init(stuck: 0.1)
        notebook.playbook = [
            .init(condition: "they ask about input size", say: "Assume the constraints on screen."),
            .init(condition: "they finish coding", say: "Walk me through the first example."),
        ]
        notebook.phaseAdvice = .init(moveTo: nil, reason: "Demo.")
        notebook.evidence = run == 0
            ? [.init(minute: 1, dimension: .communication, polarity: .neutral, observation: "Demo evidence note.")]
            : []
        return notebook
    }

    /// A report built from the dossier itself, clearly labelled as a demo.
    static func report(for dossier: ProblemDossier, language: CodeLanguage) -> Report {
        // Different on each axis, so the demo's radar has a shape. Still scripted, and it says so.
        let optimal = dossier.solutionLadder.first(where: \.optimal) ?? dossier.solutionLadder.last
        let dimensions = (dossier.rubric.isEmpty ? RubricDimension.dimensions(for: dossier.format, round: dossier.designRound) : dossier.rubric.map(\.dimension)).map {
            Report.DimensionAssessment(
                dimension: $0, signal: .leanHire, score: 2 + abs($0.rawValue.hashValueStable) % 3, summary: "Scripted demo: not an assessment.",
                evidence: [Report.EvidenceQuote(minute: 0.5, quote: "Demo", comment: "The demo report quotes nothing real.")])
        }
        return Report(
            overall: .leanHire,
            headline: "Demo report from a scripted model. It doesn't assess anything you did.",
            dimensions: dimensions,
            strengths: [Report.Insight(title: "The demo ran end to end", detail: "Nothing here looks at what you did.")],
            focusAreas: [Report.Insight(title: "Try a real interview", detail: "This report is scripted.", nextTime: "Run a real interview, outside the demo, for actual feedback.")],
            timeline: [
                Report.TimelineEntry(minute: 0, phase: .intro, event: "The scripted interviewer introduced the problem."),
                Report.TimelineEntry(minute: 1, phase: .coding, event: "Coding (scripted)."),
            ],
            optimalSolution: Report.OptimalSolution(
                name: optimal?.name ?? "Reference solution", idea: optimal?.idea ?? "",
                timeComplexity: optimal?.timeComplexity ?? "", spaceComplexity: optimal?.spaceComplexity ?? "",
                explanation: optimal?.keyInsight ?? "",
                code: language == .python ? (optimal?.referencePython ?? "") : "",
                comparedToCandidate: "Not compared: this is a scripted demo."))
    }

    /// A Learn summary built from the dossier itself, clearly labelled as a demo.
    static func summary(for dossier: ProblemDossier, language: CodeLanguage) -> LearnSummary {
        let optimal = dossier.solutionLadder.first(where: \.optimal) ?? dossier.solutionLadder.last
        let pattern = dossier.topics.first.map { $0.prefix(1).uppercased() + $0.dropFirst() } ?? "The pattern"
        let mistakes = dossier.wrongApproaches.prefix(2).enumerated().map { index, wrong in
            LearnSummary.Mistake(
                mistake: "Demo: \(wrong.idea)", lesson: "\(wrong.whyWrong) \(wrong.counterexample)",
                minute: Double(index + 2))
        }
        var steps = [
            LearnSummary.NextStep(kind: .practise, text: "Solve it again from a blank editor, without hints, to check the idea is yours.", inDays: 1),
            LearnSummary.NextStep(kind: .interview, text: "A mock interview on it after a gap: explaining it under a little pressure is the real test.", inDays: 4),
        ]
        if let variant = dossier.followUps.first {
            steps.append(LearnSummary.NextStep(kind: .variant, text: variant.question, inDays: nil))
        }
        return LearnSummary(
            headline: "Demo summary from a scripted model. It doesn't describe anything you did.",
            pattern: LearnSummary.Pattern(
                name: pattern, explanation: "Demo: the problem's first topic stands in for the pattern a real summary names."),
            keyInsight: optimal?.keyInsight ?? "Demo: the key insight goes here.",
            howItWorks: [optimal?.idea, dossier.isDesign ? nil : optimal.map { "Time \($0.timeComplexity), space \($0.spaceComplexity)." }]
                .compactMap { $0 }.joined(separator: " "),
            mistakes: Array(mistakes), connections: ["Demo: problems from your History would be named here."],
            nextSteps: steps, solutionCode: language == .python ? optimal?.referencePython : nil)
    }

    private static func json<T: Encodable>(_ value: T) -> String {
        let encoder = JSONEncoder()
        encoder.outputFormatting = .sortedKeys
        return (try? encoder.encode(value)).map { String(decoding: $0, as: UTF8.self) } ?? "{}"
    }

    /// Hands out 0, 1, 2… across concurrent requests.
    private final class Counter: Sendable {
        private let value = Mutex(0)
        func next() -> Int { value.withLock { v in defer { v += 1 }; return v } }
    }
}
