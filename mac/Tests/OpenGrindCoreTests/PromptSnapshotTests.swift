import CryptoKit
import Foundation
import Testing
@testable import OpenGrindCore

/// Every prompt the app renders, pinned byte for byte by digest. Recorded before the prompt text
/// that lived in Swift moved to resource files, so the move is proved to change no byte.
///
/// A deliberate change to a prompt re-records only the keys it touches, with a note here:
/// - 13 Nov: `report.system.*` re-recorded when the report began citing ids (its line on evidence).
/// - 13 Nov: `modeNote.voice*`, `likelyMishearings` and every `talker.*` and `thinker.*` key
///   re-recorded when the voice notes began naming the question's own words instead of a fixed
///   list of coding mishearings, and restating a probable mishearing stopped quoting a complexity.
/// - 13 Nov: `learnSummary.user.coding` re-recorded when run wording followed the run's status and
///   language (its Python compile error now reads "Error before running"). Nothing else changed it.
/// - 14 Nov: `talker.hld.interview`, `talker.ml.interview` and both `talker.build*.interview` re-recorded when the design
///   and Build interviewers' whiteboard part said the design is theirs and they may add only a one-line note or an input.
/// - 14 Nov, round four: every `talker.*.interview` key re-recorded when the interviewers' board part moved after their examples,
///   just before the problem, and the control-tag rule said a whiteboard tag goes inside its sentence. No thinker key moved: the
///   interview thinker's board part is empty with cues off.
/// - 15 Nov: the older drawing path removed. A question with no board data now gets `board-off.md` as its board part whatever
///   the policy (`boardNote.none` replaces the eight `drawingNote.*` keys), and Learn's templates are the cue ones, so every
///   `talker.*` key and every `thinker.*.learn` key re-recorded. The interview thinkers' keys did not move.
/// - 16 Nov: the lessons say the roles' order of a figure's groups, the design lesson takes the notes' lesson
///   and safe words, the design thinker drops the older drawing grammar, and no lesson speaks of analogies or practice
///   variants, so every `*.learn` key but `thinker.coding.learn` and `thinker.sql.learn` re-recorded; `talker.hld.interview`
///   too, when its deep dive named a question's second push. Then the Build lesson and its thinker took the notes' lesson
///   (`*.buildClassic.learn`, `*.buildStaged.learn`), and the design and Build interviewers' board line said they may add a
///   figure's example groups (`talker.hld.interview`, `talker.ml.interview`, both `talker.build*.interview`).
/// - 18 Nov: the control tags' line says an `[END]` ends the session wherever it stands in the reply, so every `talker.*` key
///   re-recorded.
/// - 18 Nov: the `*.help` keys recorded for the help purpose. No other key moved: a lesson's slots render its own
///   words, byte for byte.
///   Help on a design or Build question is refused until its prompts have help's slots (`HelpNotSupported`), so those `*.help` keys
///   were dropped: they had rendered a plain lesson prompt.
/// - 18 Nov: the Build lesson's templates took help's slots, with a lesson's own words moved byte for byte
///   into `build-learn-*.md` parts, so `talker.build*.learn` did not move; the `*.build*.help` keys recorded. The Build lesson
///   thinker's evidence line now reads "the summary at the end", as the coding lesson thinker's does (`learn-evidence-for.md`),
///   so `thinker.buildStaged.learn` and `thinker.buildClassic.learn` re-recorded.
/// - 18 Nov: the design lesson's templates took help's slots, with a lesson's own words moved byte for byte
///   into `design-learn-*.md` parts (its summary and thinker solution lines are the coding lesson's own), so no `*.hld.learn` or
///   `*.ml.learn` key moved; help's joined part and attempt note took slots for what only a coding attempt has (`help-start.md`,
///   `help-own-run.md`, `help-runs.md`), rendering the same bytes, so no other `*.help` key moved either. The `*.hld.help` and
///   `*.ml.help` keys recorded (nothing refuses a design help setup now).
/// - 18 Nov: help on a card and on a story, on their own templates; the `*.card.help` and `*.story.help`
///   keys recorded. Help's earlier sessions and past attempts moved into `help-before.md`, byte for byte, so no other key moved.
/// - 18 Nov, review of step 5: the card and story teachers take the kind's opening (`*-help-start.md`) and help's wrap-up, the
///   story teacher is told never to offer metrics or example situations; `talker.card.help` and `talker.story.help` re-recorded.
///   The mentors' keys did not move.
/// - 18 Nov, help simulation: help's wrap-up sends them off in a sentence, its opening names one thing in their work, it says
///   no more than the next hint level, a request for a part counts as one for the solution, and the story teacher changes angle
///   when a question doesn't land; every `talker.*.help` key re-recorded. No mentor's key and no lesson's key moved.
/// - 18 Nov, help simulation, second round: help's wrap-up shows one exact reply (the tag, then a sentence), the card and story
///   teachers no longer list the wrap-up move, and the story teacher says what the question looks for when they can't see the
///   fit; every `talker.*.help` key re-recorded. No mentor's key and no lesson's key moved.
/// - 20 Nov: the lesson and help templates take their words on figures from the question's facts (`*-figures-menu-*.md` with
///   a menu, `*-figures-own-*.md` without), the mentors' playbooks say a highlight where they said a cell and how a worked number
///   is said, and the board's grammar left the templates for the session sheet; every `*.learn` and `*.help` key re-recorded.
///   No interview key moved.
/// - 2 Dec: a summary's header says how long the session ran in words ("ran 45 min"), not as a clock ("ran 45:00"), which a model
///   read as minutes for a 6-second session; `learnSummary.user.coding` re-recorded from the Windows twin, whose other keys matched
///   this table byte for byte. No other key moved.
/// - 2 Dec: the system design walkthrough recorded: `talker.hld.walk` and `talker.ml.walk` (its teacher, on a dossier with a
///   lesson and the chapter) and `learnSummary.system.hld.walk` and `learnSummary.system.ml.walk` (its summary). No other key
///   moved: a Socratic lesson renders its own words, byte for byte.
/// - 2 Dec: the walkthrough teacher's stretches made short (one idea, under ninety words) and its return after a question made
///   explicit, so `talker.hld.walk` and `talker.ml.walk` re-recorded. No other key moved.
/// - 2 Dec: the DSA and SQL walkthrough recorded: `talker.coding.walk` and `talker.sql.walk` (its teacher, on dossiers whose outline
///   is built by code) and `learnSummary.system.coding.walk` and `learnSummary.system.sql.walk` (its summary). No other key moved.
/// - 3 Dec: the walkthrough teacher keeps to the lesson's pace, opens steps without formulas, confirms a right restatement
///   briefly, checks in only when the live state allows and closes after the recap's one question, so `talker.hld.walk` and
///   `talker.ml.walk` re-recorded, alone: a full re-record reformats the file, so only those two lines were taken. No other key moved.
/// - 3 Dec: the Build walkthrough recorded: `talker.build.walk` (its teacher, on a Build dossier with a lesson and a reference
///   project) and `learnSummary.system.build.walk` (its summary). No other key moved.
/// - 3 Dec: the walkthrough teachers size an answer to the question, teach only what their notes say, confirm a right
///   restatement in a dozen words at most and open every reply short, so the five `talker.*.walk` keys re-recorded, alone: a
///   full re-record reformats the file, so only those lines were taken. No Socratic key moved.
/// - 3 Dec: the walkthrough teachers answer a "so X?" check with "Yes" and a sentence, never preview the next step or say one is
///   done, ask nothing at the hand-over to Your turn, and a SQL lesson keeps to its own datasets and claims, so the five
///   `talker.*.walk` keys re-recorded, alone. No Socratic key moved.
/// - 3 Dec: the five `talker.*.walk` keys re-recorded when the walkthrough teachers' board part took colour meaning, row titles,
///   clearing and worked counterexamples. Only those keys were kept from the re-record, which also reformats the file.
/// - 3 Dec: every `learnSummary.system.*` key re-recorded when the Learn summaries were written for a first-time learner and given
///   the board's notes column (`{{NOTES}}`, empty with no notes); `talker.coding.walk`, `talker.sql.walk` and `talker.build.walk`
///   when the outlines opened on the idea on a small example and the big picture; the five `talker.*.walk` keys when a walker's
///   prerequisites are explained where they first come up. Only those keys were kept.
/// - 3 Dec: the Learn teachers' and second mentors' keys (`talker.*.walk`, `talker.*.learn`, `talker.*.help`, `thinker.*.learn`,
///   `thinker.*.help`) re-recorded, alone, when the teachers were written for someone meeting the topic for the first time.
///   No interviewer or summary key moved.
/// - 3 Dec, from judged sims: the Learn teachers' keys (`talker.*.walk`, `talker.*.learn`, `talker.*.help`) re-recorded when
///   the teachers put a word's meaning before its name, answer the question asked first, keep a short big picture and two
///   numbers a stretch. No other key moved.
/// - 3 Dec, judged round 2: the Learn teachers' keys (`talker.*.walk`, `talker.*.learn`, `talker.*.help`) re-recorded when they
///   took plain words in a special sense as new, one sum a stretch in a chain, group clauses in the big picture, no repeated
///   note, and no second show of a part the board lit. No other key moved.
/// - 4 Dec: the Socratic `talker.*.learn` and `talker.*.help` keys re-recorded when the Learn teachers were told to judge what was
///   actually said and never ask a missed question again. Only those keys were kept.
/// - 5 Dec: the lessons' board part and summaries say the teacher draws in the plain pen and the learner's drawings are indigo
///   (it was the other way round), so every `thinker.*.learn` and `thinker.*.help` key and every `learnSummary.system.*` key
///   re-recorded. No interview key moved.
/// - 5 Dec: `talker.build.walk` re-recorded when the Build walkthrough took the lesson's shape on the class map, a class opened
///   in place and a twist's change shown on the map. No other key moved.
/// - 6 Dec: `talker.hld.walk` and `talker.ml.walk` re-recorded when a design lesson's opening put the map up only as far as
///   the step's figures name it. No other key moved.
/// - 7 Dec: `talker.hld.walk` and `talker.ml.walk` re-recorded when a design walkthrough's first step became "The question"
///   (the problem in plain words, with the question's picture), and `talker.hld.learn` and `talker.ml.learn` when the Socratic
///   opening explained the question before asking for it back. The five Build teacher keys were re-recorded with them: their
///   words on parts changed on 6 Dec without a record.
/// - 7 Dec: a Socratic lesson on a question with a lesson outline goes by its steps, one deciding question a step, on its own
///   prompts (`*-learn-steps.md`, `learn-steps-each.md`, `*-learn-steps-summary.md`) and with its second mentor writing each
///   step's question (`learn-steps-thinker.md` in a `{{STEPS}}` slot, empty elsewhere). `talker.coding.learn`,
///   `thinker.coding.learn` and `learnSummary.system.coding` re-recorded, since `Fixtures.dossier` has an outline; the
///   `*.steps` keys recorded. No other key moved: the slot renders nothing outside a stepped lesson.
/// - 8 Dec: the walkthrough and stepped teachers say a wrong idea's recorded answers as given, run its recorded run, and fix a
///   slip in one sentence with no apology. `talker.coding.learn`, `talker.coding.walk`, `talker.sql.steps` and
///   `talker.sql.walk` re-recorded. No other key moved.
/// - 8 Dec, evening: the DSA lesson's steps say how much to show and each approach's cost, a step's recorded run is spelled
///   out step by step, the teachers correct only against a run or given values and say costs in notation, and a Socratic
///   lesson asks for each cost (`learn.md`, shared by SQL and help). `talker.coding.{learn,help,walk}`,
///   `talker.sql.{learn,help,walk,steps}`, `learnSummary.system.coding` and `learnSummary.system.coding.walk` re-recorded.
///   No other key moved.
/// - 8 Dec, night: the DSA lesson's recap carries each approach's time and space and says the idea in full once more, the best
///   way's step passes the moves worked by hand to "Watch it run", the code and edge cases name the idea by its short name, and
///   a variant the lesson already answered is said in one line. `talker.coding.learn`, `talker.coding.walk`,
///   `learnSummary.system.coding` and `learnSummary.system.coding.walk` re-recorded. No other key moved.
/// - 13 Dec: the design report counts an interviewer's nudge as help, faults nothing nobody raised, and keeps signal, score and summary in
///   agreement. `report.system.hld` and `report.system.ml` re-recorded. No other key moved.
/// - 15 Dec: a Build lesson whose first step names one group of the class picture opens on that group, with its own question and goal.
///   `talker.build.{walk,steps}` and `learnSummary.system.build.{walk,steps}` re-recorded. No other key moved.
///
/// Record: `OPENGRIND_RECORD_PROMPT_SNAPSHOT=1 swift test --filter PromptSnapshotTests` rewrites the fixture
/// (`shared/fixtures/prompts/prompt-snapshot.json`). `OPENGRIND_PROMPT_SNAPSHOT_DUMP=<folder>` writes every text there, to diff two trees.
/// On a mismatch each text of that key is written to a temporary folder, named in the failure.
@Suite struct PromptSnapshotTests {
    /// The digests recorded, in `shared/fixtures/prompts/prompt-snapshot.json`, which the Windows app's twin of this test reads too:
    /// the two apps' prompts are the same bytes when both pass it.
    static let fixture = URL(fileURLWithPath: #filePath).deletingLastPathComponent()
        .appending(path: "../../../shared/fixtures/prompts/prompt-snapshot.json").standardized
    static let expected: [String: String] =
        (try? JSONDecoder().decode([String: String].self, from: Data(contentsOf: fixture))) ?? [:]

    // MARK: - What is pinned

    enum Kind: String, CaseIterable {
        case coding, sql, hld, ml, buildStaged, buildClassic
        var dossier: ProblemDossier {
            switch self {
            case .coding: Fixtures.dossier
            case .sql: Fixtures.sqlDossier
            case .hld: Fixtures.designDossier
            case .ml: Fixtures.mlDossier
            case .buildStaged: Fixtures.buildDossier(format: .implementation)
            case .buildClassic: Fixtures.buildDossier(format: .classic)
            }
        }
    }

    static let modes: [(name: String, mode: IOMode, dictionary: [String])] = [
        ("voice", .voice, []), ("voiceWithWords", .voice, ["Dijkstra", "memoise"]),
        ("typedVoiceOut", .textInVoiceOut, []), ("text", .text, []),
    ]
    static let prior = [PriorProblem(title: "Stock Span", topics: ["stacks"], how: ["learned", "practiced"])]

    /// Each key and its texts: one text, or a group of variants by name.
    static func texts() -> [(key: String, variants: [(name: String, text: String)])] {
        var out: [(key: String, variants: [(name: String, text: String)])] = []
        func one(_ key: String, _ text: String) { out.append((key, [("text", text)])) }
        func attempt(_ make: () throws -> String) -> String {
            do { return try make() } catch { return "ERROR: \(error)" }
        }

        one("boardNote.none", attempt { try TalkerPrompt.boardNote(InterviewConfig(dossier: Fixtures.dossier)) })
        for m in modes {
            for person in ["candidate", "learner"] {
                one("modeNote.\(m.name).\(person)", attempt { try TalkerPrompt.modeNote(m.mode, dossier: Fixtures.dossier, dictionary: m.dictionary, person: person) })
            }
        }
        for s in Strictness.allCases { one("strictnessNote.\(s.rawValue)", attempt { try TalkerPrompt.strictnessNote(s) }) }
        one("priorProblems.none", attempt { try TalkerPrompt.priorProblemsNote([]) })
        one("priorProblems.some", attempt { try TalkerPrompt.priorProblemsNote(prior) })
        one("likelyMishearings", attempt { try TalkerPrompt.likelyMishearings(Fixtures.dossier) })

        for kind in Kind.allCases {
            for purpose in SessionPurpose.allCases {
                var talker: [(name: String, text: String)] = []
                var thinker: [(name: String, text: String)] = []
                for drawing in [nil] + BoardDrawingPolicy.allCases.map(Optional.some) {
                    for m in modes {
                        for strictness in Strictness.allCases {
                            for priorProblems in [[], prior] {
                                let config = InterviewConfig(
                                    dossier: kind.dossier, language: kind == .sql ? .sql : .python, interviewerName: "Sam",
                                    candidateName: "Ada", mode: m.mode, strictness: strictness, speechDictionary: m.dictionary,
                                    boardDrawing: drawing, purpose: purpose, priorProblems: priorProblems)
                                let name = "\(drawing?.rawValue ?? "default").\(m.name).\(strictness.rawValue).\(priorProblems.isEmpty ? "none" : "prior")"
                                talker.append((name, attempt { try TalkerPrompt(config: config).systemPrompt }))
                                thinker.append((name, attempt { try ThinkerSession(config: config).systemPrompt }))
                            }
                        }
                    }
                }
                out.append(("talker.\(kind.rawValue).\(purpose.rawValue)", talker))
                out.append(("thinker.\(kind.rawValue).\(purpose.rawValue)", thinker))
            }
            let config = InterviewConfig(dossier: kind.dossier, language: kind == .sql ? .sql : .python, strictness: .standard)
            let input = reportInput(config)
            one("report.system.\(kind.rawValue)", attempt { try ReportGenerator().request(for: input).system.map(\.text).joined() })
            var learning = config
            learning.purpose = .learn
            one("learnSummary.system.\(kind.rawValue)", attempt {
                try LearnSummaryGenerator().request(for: reportInput(learning)).system.map(\.text).joined()
            })
        }
        // Help on a card or a story: help only, on its own prompts, which read neither the strictness
        // nor a drawing policy.
        for (name, dossier) in [("card", HelpTalkTests.card), ("story", HelpTalkTests.story)] {
            var talker: [(name: String, text: String)] = []
            var thinker: [(name: String, text: String)] = []
            for m in modes {
                var config = InterviewConfig(dossier: dossier, language: .python, interviewerName: "Sam", candidateName: "Ada", mode: m.mode,
                                             speechDictionary: m.dictionary, purpose: .help)
                config.help = HelpSeed(code: "", talk: .init(lastMark: "Partly", timesMarked: 2, storyAttached: true))
                talker.append((m.name, attempt { try TalkerPrompt(config: config).systemPrompt }))
                thinker.append((m.name, attempt { try ThinkerSession(config: config).systemPrompt }))
            }
            out.append(("talker.\(name).help", talker))
            out.append(("thinker.\(name).help", thinker))
        }
        // A system design walkthrough: its teacher in every mode, with and without earlier systems, and its summary. Its
        // dossier has a lesson, so the steps it numbers are pinned too.
        for kind in [Kind.hld, .ml] {
            var talker: [(name: String, text: String)] = []
            for m in modes {
                for priorProblems in [[], prior] {
                    var config = InterviewConfig(
                        dossier: walkDossier(kind.dossier), language: .python, interviewerName: "Sam", candidateName: "Ada", mode: m.mode,
                        speechDictionary: m.dictionary, purpose: .learn, priorProblems: priorProblems)
                    config.teachingStyle = .walkthrough
                    talker.append(("\(m.name).\(priorProblems.isEmpty ? "none" : "prior")", attempt { try TalkerPrompt(config: config).systemPrompt }))
                }
            }
            out.append(("talker.\(kind.rawValue).walk", talker))
            var config = InterviewConfig(dossier: walkDossier(kind.dossier), language: .python, strictness: .standard, purpose: .learn)
            config.teachingStyle = .walkthrough
            one("learnSummary.system.\(kind.rawValue).walk", attempt {
                try LearnSummaryGenerator().request(for: reportInput(config)).system.map(\.text).joined()
            })
        }
        // A DSA, a SQL and a Build walkthrough: the same, on dossiers whose outline is built by code.
        for (name, dossier, language) in [("coding", Fixtures.codingWalkDossier, CodeLanguage.python), ("sql", Fixtures.sqlWalkDossier, .sql),
                                          ("build", Fixtures.buildWalkDossier, .python)] {
            var talker: [(name: String, text: String)] = []
            for m in modes {
                for priorProblems in [[], prior] {
                    var config = InterviewConfig(
                        dossier: dossier, language: language, interviewerName: "Sam", candidateName: "Ada", mode: m.mode,
                        speechDictionary: m.dictionary, purpose: .learn, priorProblems: priorProblems)
                    config.teachingStyle = .walkthrough
                    talker.append(("\(m.name).\(priorProblems.isEmpty ? "none" : "prior")", attempt { try TalkerPrompt(config: config).systemPrompt }))
                }
            }
            out.append(("talker.\(name).walk", talker))
            var config = InterviewConfig(dossier: dossier, language: language, strictness: .standard, purpose: .learn)
            config.teachingStyle = .walkthrough
            one("learnSummary.system.\(name).walk", attempt {
                try LearnSummaryGenerator().request(for: reportInput(config)).system.map(\.text).joined()
            })
        }
        // A Socratic lesson on the same outlines goes by its steps: its teacher in every mode, its second mentor and its summary.
        // (The coding kind's `*.learn` keys above are one too: `Fixtures.dossier` has an outline.)
        for (name, dossier, language) in [("hld", walkDossier(Fixtures.designDossier), CodeLanguage.python),
                                          ("ml", walkDossier(Fixtures.mlDossier), .python), ("sql", Fixtures.sqlWalkDossier, .sql),
                                          ("build", Fixtures.buildWalkDossier, .python)] {
            var talker: [(name: String, text: String)] = []
            var thinker: [(name: String, text: String)] = []
            for m in modes {
                for priorProblems in [[], prior] {
                    var config = InterviewConfig(
                        dossier: dossier, language: language, interviewerName: "Sam", candidateName: "Ada", mode: m.mode,
                        speechDictionary: m.dictionary, purpose: .learn, priorProblems: priorProblems)
                    config.teachingStyle = .socratic
                    let variant = "\(m.name).\(priorProblems.isEmpty ? "none" : "prior")"
                    talker.append((variant, attempt { try TalkerPrompt(config: config).systemPrompt }))
                    thinker.append((variant, attempt { try ThinkerSession(config: config).systemPrompt }))
                }
            }
            out.append(("talker.\(name).steps", talker))
            out.append(("thinker.\(name).steps", thinker))
            var config = InterviewConfig(dossier: dossier, language: language, strictness: .standard, purpose: .learn)
            config.teachingStyle = .socratic
            one("learnSummary.system.\(name).steps", attempt {
                try LearnSummaryGenerator().request(for: reportInput(config)).system.map(\.text).joined()
            })
        }
        var learning = InterviewConfig(dossier: Fixtures.dossier, language: .python)
        learning.purpose = .learn
        learning.priorProblems = prior
        one("learnSummary.user.coding", attempt {
            try LearnSummaryGenerator().request(for: reportInput(learning)).messages.map(\.text).joined()
        })
        return out
    }

    /// A design dossier with a lesson of two steps, one naming figures, for the walkthrough's keys.
    static func walkDossier(_ dossier: ProblemDossier) -> ProblemDossier {
        var d = dossier
        d.teaching = TeachingNotes(intuition: "Start from one box.", prerequisites: ["What a queue is"], lesson: [
            .init(ask: "What must the system keep?", goal: "Names what is stored and why.", figures: ["parts", "parts:store"]),
            .init(ask: "What breaks at peak?", goal: "Works out the peak rate and what it decides."),
        ])
        return d
    }

    /// A session with a run that passed some tests, one that did not compile and one that timed out.
    static func reportInput(_ config: InterviewConfig) -> ReportInput {
        let compile = RunResult(status: .compileError, language: .python, cases: [], message: "SyntaxError: invalid syntax", wallTimeMs: 5)
        let timeout = RunResult(status: .timeout, language: .python, cases: [
            CaseResult(testID: "ex1", passed: true, visible: true, args: [[1, 5, 3], 2], expected: true, actual: true),
        ], wallTimeMs: 2000)
        return ReportInput(
            config: config,
            transcript: [
                TranscriptEntry(speaker: .interviewer, text: "Hi, the problem is on your screen.", start: 2, end: 8),
                TranscriptEntry(speaker: .candidate, text: "Can k be zero? I think so. Then two equal values count.", start: 40, end: 46),
                TranscriptEntry(speaker: .interviewer, text: "", plannedText: "Never heard.", start: 47, interrupted: true),
                TranscriptEntry(speaker: .event, text: "[ran the tests: 1/2 passed]", start: 1500),
            ],
            codeTimeline: [CodeSnapshot(at: 900, code: "def f():\n    pass"), CodeSnapshot(at: 1400, code: "def f():\n    return True")],
            testRuns: [
                TestRunRecord(at: 1300, code: "def f(:\n", result: compile),
                TestRunRecord(at: 1400, code: "def f():\n    while True: pass", result: timeout),
                TestRunRecord(at: 1500, code: "def f():\n    return True", result: Fixtures.passingRun),
            ],
            evidence: [Notebook.EvidenceNote(minute: 0.7, dimension: .communication, polarity: .positive, observation: "Asked about k = 0", quote: "Can k be zero?")],
            finalNotebook: Fixtures.notebook(), phaseTimeline: [PhaseMark(phase: .intro, at: 0), PhaseMark(phase: .clarify, at: 30)],
            hintLevelGiven: 1, endReason: .timeUp, elapsed: 2700)
    }

    // MARK: - Digests

    static func digest(_ variants: [(name: String, text: String)]) -> String {
        var hasher = SHA256()
        var length = 0
        for v in variants {
            hasher.update(data: Data("\u{1}\(v.name)\u{2}".utf8))
            hasher.update(data: Data(v.text.utf8))
            length += v.text.utf8.count
        }
        let hex = hasher.finalize().map { String(format: "%02x", $0) }.joined()
        return "\(hex.prefix(24)) \(length)"
    }

    static func dump(_ key: String, _ variants: [(name: String, text: String)], to folder: URL) {
        let dir = folder.appendingPathComponent(key)
        try? FileManager.default.createDirectory(at: dir, withIntermediateDirectories: true)
        for v in variants { try? Data(v.text.utf8).write(to: dir.appendingPathComponent(v.name + ".txt")) }
    }

    @Test("Every prompt renders to the bytes recorded")
    func everyPromptMatchesItsSnapshot() throws {
        let env = ProcessInfo.processInfo.environment
        let all = Self.texts()
        if let folder = env["OPENGRIND_PROMPT_SNAPSHOT_DUMP"] {
            for entry in all { Self.dump(entry.key, entry.variants, to: URL(fileURLWithPath: folder)) }
        }
        if env["OPENGRIND_RECORD_PROMPT_SNAPSHOT"] == "1" {
            let table = Dictionary(uniqueKeysWithValues: all.map { ($0.key, Self.digest($0.variants)) })
            let encoder = JSONEncoder()
            encoder.outputFormatting = [.prettyPrinted, .sortedKeys, .withoutEscapingSlashes]
            try (encoder.encode(table) + Data("\n".utf8)).write(to: Self.fixture)
            let errors = all.flatMap { e in e.variants.filter { $0.text.hasPrefix("ERROR:") }.map { "\(e.key) \($0.name)" } }
            print("PROMPT SNAPSHOT recorded in \(Self.fixture.path)\nerrors: \(errors.count) \(errors.prefix(5))")
            return
        }
        let mismatchFolder = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-prompt-snapshot")
        #expect(Set(all.map(\.key)) == Set(Self.expected.keys), "keys differ from the recorded table")
        for entry in all {
            let got = Self.digest(entry.variants)
            if got != Self.expected[entry.key] {
                Self.dump(entry.key, entry.variants, to: mismatchFolder)
                Issue.record("\(entry.key): \(got), recorded \(Self.expected[entry.key] ?? "nothing"); texts in \(mismatchFolder.path)/\(entry.key)")
            }
        }
    }
}
