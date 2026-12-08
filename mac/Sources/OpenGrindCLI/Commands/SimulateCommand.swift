import ArgumentParser
import Foundation
import OpenGrindCore
import OpenGrindRunner
import OpenGrindSession

extension SimulationSpeed: ExpressibleByArgument {}
extension ThinkerPace: ExpressibleByArgument {}
extension Effort: ExpressibleByArgument {}
extension TeachingStyle: ExpressibleByArgument {}

/// `opengrind simulate`: a whole interview, unattended, against the real engine.
struct SimulateCommand: AsyncParsableCommand {
    static let configuration = CommandConfiguration(
        commandName: "simulate",
        abstract: "Run a whole interview unattended against a simulated candidate.",
        discussion: """
            The interviewer is the real engine with the configured talker and thinker; the candidate \
            is a model playing a persona that sees only the statement and its editor. By default the \
            candidate speaks through simulated ears and mouth on a virtual clock, so a 45-minute \
            interview takes as long as its model calls. --typed sends typed turns instead; --audio \
            routes both voices through the real speech stack (TTS, recognition, turn detection) in \
            real time, with no microphone or speakers.

            Examples:
              opengrind simulate --problem coin-change --persona average --provider local \\
                  --local-url http://127.0.0.1:8091/v1 --local-model mlx-community/Qwen3-4B-Instruct-2507-4bit \\
                  --out runs/coin-change-average
              opengrind simulate --dossier draft.json --persona misreadsProblem --minutes 30
              opengrind simulate --problem coin-change --talker-provider gemini --thinker-provider gemini
              opengrind simulate --learn --problem best-time-to-buy-and-sell-stock --persona struggling --teacher-model claude-haiku-5-5

            A question whose page has board data runs on the board, as the app does: the board data, its \
            session sheet, cue reading, and every tag of cues sent to the app's board page in a headless browser \
            (mac/board/test/tools/board-page.mjs; node and Chrome), whose answers reach the engine as in the app. \
            cues.jsonl in --out has every cue with its verdicts; board-calls.jsonl has the page calls, which \
            mac/board/test/tools/board-replay.mjs turns into pictures. A question without board data runs with nothing drawn.
              opengrind simulate --learn --problem two-sum --typed --max-moves 12 --no-report --out runs/x

            --learn runs a Learn session instead: the teacher's prompts and policies \
            with the teacher's model (Settings → Models → Teacher, or --teacher-model) talking, a \
            learner playing the candidate, no clock (--minutes only caps the run), and a summary in \
            place of the report.

            --style walkthrough runs the walkthrough Learn style (a question with a lesson plan): the teacher explains \
            it step by step and carries on by itself, and the learner is a listener who is asked as each of the teacher's \
            lines begins and may start speaking over it. --persona is then quiet, curious (the default), lost or new: new \
            meets the topic for the first time and stops the teacher at every word it didn't explain. In a Socratic lesson, \
            --persona new is the same learner answering questions. A question with no lesson plan runs as Socratic.
              opengrind simulate --learn --style walkthrough --problem <system design id> --persona curious \\
                  --provider custom --local-url http://127.0.0.1:8787/v1 --local-model sonnet \\
                  --candidate-provider custom --candidate-model haiku --out runs/walk
            """)

    @OptionGroup var data: DataOptions
    @OptionGroup var providers: ProviderOptions

    @Option(help: "A problem from the library: its id.")
    var problem: String?

    @Option(help: ArgumentHelp("A dossier JSON file instead of a library problem.", valueName: "path"))
    var dossier: String?

    @Option(name: .customLong("persona"), help: ArgumentHelp(
        "Who the candidate is: \(CandidatePersona.allCases.filter { !$0.isListener }.map(\.rawValue).joined(separator: ", ")). With --codebase: \(CodebasePersona.allCases.map(\.rawValue).joined(separator: ", ")). With --style walkthrough: \(CandidatePersona.listeners.compactMap(\.listenerName).joined(separator: ", ")) (default curious).",
        valueName: "persona"))
    var personaName: String?

    /// A walkthrough's learner is a listener, named quiet, curious, lost or new; any other run's persona is a candidate's.
    var persona: CandidatePersona {
        guard let personaName else { return style == .walkthrough ? .curiousListener : .average }
        if style == .walkthrough, let listener = CandidatePersona(listenerNamed: personaName) { return listener }
        return CandidatePersona(rawValue: personaName) ?? .average
    }

    @Flag(help: ArgumentHelp(
        "Run simulated candidates through a Codebase question with its assistant, not an interview.",
        discussion: "Needs --problem, --format and --out. Writes a folder per run and a table over them; see docs/writing-solutions.md."))
    var codebase = false

    @Option(name: .customLong("format"), help: ArgumentHelp("With --codebase: inherited-project, code-reading, assessment or on-your-own.", valueName: "format"))
    var codebaseFormat: CodebaseFormat?

    @Flag(help: ArgumentHelp(
        "With --codebase: one Interview instead: the candidate meets the real interviewer, typed, on a virtual clock.",
        discussion: "Needs --problem, --format (inherited-project, code-reading or on-your-own) and --out. The persona defaults to careful. "
            + "Writes transcript.md, worklog.jsonl, report.json and summary.json, which says what a judge checks."))
    var interview = false

    @Flag(name: .customLong("help-join"), help: ArgumentHelp(
        "With --codebase --format on-your-own: a simulated stuck session: the learner opens the class's file and runs once, then asks for help and the real teacher joins, typed, on a virtual clock.",
        discussion: "Needs --problem and --out. Writes transcript.md, worklog.jsonl, events.jsonl and summary.json."))
    var helpJoin = false

    @Option(help: "With --codebase: how many runs to make now. Each takes the next free number in its folder.")
    var runs = 1

    @Option(name: .customLong("max-prompts"), help: "With --codebase: the most prompts to the assistant in a run, a stand-in for the hour.")
    var maxPrompts = 40

    @Option(name: .customLong("max-runs"), help: "With --codebase: the most Runs of the tests in a run.")
    var maxRuns = 60

    @Option(help: "With --codebase: how many runs go at once.")
    var jobs = 1

    @Flag(help: "With --codebase: make no runs; read every summary.json under --out and print the table.")
    var summarize = false

    @Option(name: .customLong("ask"), help: ArgumentHelp(
        "With --codebase: no candidate; ask the assistant each question of this JSON file in a fresh room and time it (see CodebaseAskBench).",
        valueName: "path"))
    var askFile: String?

    @Flag(name: .customLong("attach-open"), help: "With --ask: attach each question's open file to its prompt, as the room's open-file chip does.")
    var attachOpen = false

    @Option(help: "Interview length in minutes. Default: 45, or 60 for a Build question (its rounds are an hour).")
    var minutes: Double?

    @Option(name: .customLong("build-format"), help: ArgumentHelp(
        "A Build question's round: implementation (stage by stage, tests judge; the default) or classic (talk and sketch).",
        valueName: "format"))
    var buildFormat: String = "implementation"

    @Option(help: "The candidate's language: python, cpp, java, javascript.")
    var language: CodeLanguage = .python

    @Option(help: "supportive, standard or demanding.")
    var strictness: Strictness = .standard

    @Option(help: ArgumentHelp(
        "virtual (a manual clock: model calls take no interview time; the default) or real (wall clock; --audio always is).",
        valueName: "speed"))
    var speed: SimulationSpeed?

    @Option(help: ArgumentHelp(
        "gated (time stands still while the thinker works), async (it runs in real time beside virtual time; for slow local models) or off.",
        valueName: "pace"))
    var thinker: ThinkerPace = .gated

    @Option(name: .customLong("thinker-debounce"), help: ArgumentHelp(
        "Seconds after a candidate turn before the thinker runs (the engine's default is 1). Longer means fewer thinker calls.",
        valueName: "seconds"))
    var thinkerDebounce: Double?

    @Flag(help: "Run a Learn session with the teacher instead of an interview; writes summary.md instead of report.md.")
    var learn = false

    @Option(help: ArgumentHelp(
        "With --learn: walkthrough (the teacher explains the solution step by step; a system design question with a lesson plan) "
            + "or socratic (the default).",
        valueName: "style"))
    var style: TeachingStyle = .socratic

    @Option(name: .customLong("reply-patience"), help: ArgumentHelp(
        "Seconds the learner waits for the interviewer or teacher to start answering before going on (default 4). "
            + "In a walkthrough, how long the teacher may stay quiet after the learner spoke before the learner is asked again.",
        valueName: "seconds"))
    var replyPatience: Double?

    @Option(name: .customLong("silent-move"), help: ArgumentHelp(
        "Seconds the learner stays quiet when they choose to say nothing and change nothing (default 15). "
            + "In a walkthrough, how long the teacher may stay quiet before the learner is asked again.",
        valueName: "seconds"))
    var silentMove: Double?

    @Option(name: .customLong("help-seed"), help: ArgumentHelp(
        "Run a help session joined on the attempt in this HelpSeed JSON file, instead of a lesson's opening.",
        discussion: "The teacher talks, as in Learn; no summary is written. An empty code on a coding or Build question is the "
            + "blank editor, so it becomes the starter. A card or a story question (Fundamentals, Behavioural) runs only this way.",
        valueName: "path"))
    var helpSeed: String?

    @Flag(name: .customLong("help-run"), help: ArgumentHelp(
        "With --help-seed: run the seed's code once with this tool's runner before the join, and add it as the attempt's last run.",
        discussion: "The failing run the teacher joins on is then computed by running the code, as the practice room's Run does."))
    var helpRun = false

    @Flag(help: "Send the candidate's lines as typed turns (the app's text modes) instead of simulated speech.")
    var typed = false

    @Flag(help: "Route both voices through the real speech stack, offline, in real time. Writes conversation.wav.")
    var audio = false

    @Option(name: .customLong("candidate-voice"), help: "PocketTTS voice for the candidate in --audio runs.")
    var candidateVoice = "michael"

    @Option(name: .customLong("candidate-provider"), help: ArgumentHelp(
        "Who plays the candidate. Default: the thinker's provider and model.", valueName: "provider"))
    var candidateProvider: ModelProvider?

    @Option(name: .customLong("candidate-model"), help: ArgumentHelp(
        "The candidate's model id. Default: the thinker's, or the recommended thinker on --candidate-provider.", valueName: "id"))
    var candidateModel: String?

    @Flag(name: .customLong("candidate-claude"), help: "Play the candidate with Claude (Sonnet 5.5 unless --candidate-model).")
    var candidateOnClaude = false

    @Option(name: .customLong("max-moves"), help: "Stop after this many candidate moves.")
    var maxMoves = 300

    @Option(name: .customLong("report-effort"), help: ArgumentHelp(
        "The report writer's effort for this run (low, medium, high), whatever the settings say.", valueName: "effort"))
    var reportEffort: Effort?

    @Flag(name: .customLong("no-report"), help: "Skip the report.")
    var noReport = false

    @Flag(name: .customLong("no-run"), help: "Don't run code (no runner).")
    var noRun = false

    @Flag(help: "Print only the summary, not the interview as it happens.")
    var quiet = false

    @Option(help: ArgumentHelp("Save transcript, events and report (Markdown + JSON) here.", valueName: "dir"))
    var out: String?

    @Flag(name: .customLong("no-board-page"), help: ArgumentHelp(
        "Record the board's page calls without a page. The engine then never hears the board's report.",
        discussion: "Differs from the app: the models' board line lists every cue as not drawn yet."))
    var noBoardPage = false

    @Option(name: .customLong("board-page"), help: ArgumentHelp(
        "The board page script. Default: mac/board/test/tools/board-page.mjs in the tree this tool was built from.", valueName: "file"))
    var boardPageScript: String?

    @Option(name: .customLong("plan"), help: ArgumentHelp(
        "Run every app role through the OpenGrind plan's server at this https address, as the app does on the plan.",
        discussion: "The plan's own table picks each role's model at the start, through the same factory path as the app. The simulated "
            + "candidate keeps its own --candidate-* flags and keys. The session comes from --plan-session-file or OPENGRIND_PLAN_SESSION.",
        valueName: "url"))
    var planBase: String?

    @Option(name: .customLong("plan-session-file"), help: ArgumentHelp(
        "A file holding the signed-in session to send to the plan. Never printed. Default: OPENGRIND_PLAN_SESSION.", valueName: "path"))
    var planSessionFile: String?

    func validate() throws {
        if interview, !codebase { throw ValidationError("--interview goes with --codebase.") }
        if interview, let codebaseFormat, !CodebaseRoundNotes.interviewFormats.contains(codebaseFormat) {
            throw ValidationError("\(codebaseFormat.title) has no interviewer; --interview takes inherited-project, code-reading or on-your-own.")
        }
        if codebase {
            guard out != nil else { throw ValidationError("--codebase needs --out <dir>.") }
            if let personaName, CodebasePersona(rawValue: personaName) == nil {
                throw ValidationError("--persona with --codebase is \(CodebasePersona.allCases.map(\.rawValue).joined(separator: " or ")).")
            }
            if !summarize, problem == nil || codebaseFormat == nil { throw ValidationError("--codebase needs --problem and --format.") }
            if runs < 1 || jobs < 1 || maxPrompts < 1 || maxRuns < 1 { throw ValidationError("--runs, --jobs, --max-prompts and --max-runs are at least 1.") }
        } else if style == .walkthrough, let personaName, CandidatePersona(listenerNamed: personaName) == nil {
            throw ValidationError("--persona with --style walkthrough is \(CandidatePersona.listeners.compactMap(\.listenerName).joined(separator: ", ")).")
        } else if let personaName, style != .walkthrough, CandidatePersona(rawValue: personaName).map({ !$0.isListener }) != true {
            throw ValidationError("--persona is \(CandidatePersona.allCases.filter { !$0.isListener }.map(\.rawValue).joined(separator: ", ")).")
        }
        if style == .walkthrough, !learn { throw ValidationError("--style goes with --learn.") }
        if let replyPatience, replyPatience < 0 { throw ValidationError("--reply-patience can't be negative.") }
        if let silentMove, silentMove <= 0 { throw ValidationError("--silent-move must be positive.") }
        if let planBase, !(planBase.hasPrefix("https://") && URL(string: planBase)?.host() != nil) {
            throw ValidationError("--plan takes an https address, like the pointer's planBase.")
        }
        if planSessionFile != nil, planBase == nil { throw ValidationError("--plan-session-file goes with --plan.") }
        if helpJoin, !codebase || codebaseFormat != .onYourOwn || interview {
            throw ValidationError("--help-join goes with --codebase --format on-your-own, without --interview: help is On your own Practice's alone.")
        }
        if helpRun, helpSeed == nil { throw ValidationError("--help-run goes with --help-seed.") }
        if helpRun, noRun { throw ValidationError("--help-run runs the seed's code; it can't go with --no-run.") }
        if helpSeed != nil, learn { throw ValidationError("--help-seed is a help session; leave out --learn.") }
        if typed && audio { throw ValidationError("--typed and --audio are different channels; pick one.") }
        if audio && speed == .virtual { throw ValidationError("--audio runs in real time only.") }
        if let minutes, minutes <= 0 { throw ValidationError("--minutes must be positive.") }
        if BuildFormat(rawValue: buildFormat).map(BuildRoundNotes.interviewFormats.contains) != true {
            throw ValidationError("--build-format is implementation or classic.")
        }
    }


    func run() async throws {
        if codebase, askFile != nil { return try await runCodebaseAsk() }
        if codebase { return interview || helpJoin ? try await runCodebaseInterview() : try await runCodebase() }
        var dossier = try await ProblemLocator.dossier(problem: problem, dossierPath: self.dossier, data: data, talk: helpSeed != nil)
        // The board's data, looked up for the question as the terminal interview does, before a Build question becomes a round.
        var settings = data.loadSettings()
        let board = data.boardData(id: dossier.id)
        // A Build question runs as a round of one format, from its dossier.
        if dossier.isBuild, !dossier.isBuildRound {
            guard let round = dossier.buildRound(format: BuildFormat(rawValue: buildFormat) ?? .implementation) else {
                throw ValidationError("\(dossier.title) has no dossier.yaml yet, so it has no Interview or Learn.")
            }
            dossier = round
        }
        let minutes = self.minutes ?? (dossier.isBuildRound ? BuildFormat.implementation.minutes : 45)
        var help = try helpSeed.map(Self.readSeed)
        let learn = self.learn || help != nil
        // A walkthrough needs the question's lesson plan. Without one the app teaches Socratic, and so does this.
        var teaching = style
        var persona = self.persona
        if learn, help == nil, teaching == .walkthrough, LessonOutline(dossier: dossier) == nil {
            Terminal.warn("\(dossier.title) has no walkthrough lesson plan yet: the lesson runs Socratic, with an average learner.")
            teaching = .socratic
            persona = .average
        }
        try providers.apply(to: &settings)
        if let reportEffort { settings.models.report.effort = reportEffort }
        // Learn's teacher talks in the talker's place, as in the app's session; so does a Build round's interviewer.
        if learn || dossier.isBuildRound { settings.models.talker = settings.models.teacher }
        let keys = CLIKeys.store()
        let activity = ModelActivity()
        // The candidate is chosen from the flags and keys before the plan fills the roles: it is never the plan's.
        let candidate = candidateChoice(settings)
        let candidateChat = try providers.makeExtraModel(candidate, settings: settings, keys: keys, activity: activity)

        let plan = try planAccess()
        if let plan {
            // As the app's session start does (`AppModel.sessionSettings`, `InterviewSession.init`): the plan's table for every role,
            // then the teacher in the talker's place for a lesson or a Build round.
            settings = try await Self.planSettings(settings, access: plan, teacherTalks: learn || dossier.isBuildRound)
        }
        let (models, raw) = try providers.makeModels(settings: settings, keys: keys, activity: activity, plan: plan)

        let runner: LocalCodeRunner? = noRun ? nil : LocalCodeRunner()
        if let runner, !(await runner.availableLanguages().contains(language)) {
            Terminal.warn("\(language.displayName) isn't installed here; Run will report that.")
        }
        if var seed = help {
            if seed.code.isEmpty, !dossier.isDesign, !dossier.isTalk {
                seed.code = ProblemCatalog.starterCode(for: dossier, language: language)
            }
            if helpRun, let runner { seed.runs.append(await Self.run(seed, on: dossier, language: language, runner: runner)) }
            help = seed
        }
        // A cloud talker gets the same warm-up as an app session. Cache priming is done by the runner, which builds the engine's
        // config (mode, board, names), so the prime and the first talker call share one prefix.
        if raw.talkerWarmsUp { _ = await raw.warmUp() }

        let channel: SimulationChannel = audio ? .audio : typed ? .typed : .voice
        var config = SimulationConfig(
            persona: persona, language: language, minutes: minutes, strictness: strictness, channel: channel,
            speed: audio ? .real : speed ?? .virtual, candidateModel: candidate.model)
        config.maxMoves = maxMoves
        config.thinkerPace = thinker
        config.thinkerDebounce = thinkerDebounce
        config.writeReport = !noReport
        config.echo = !quiet
        config.interviewerName = settings.interview.interviewerName
        config.learn = learn
        config.teaching = teaching
        if let replyPatience { config.replyPatienceSeconds = replyPatience }
        if let silentMove { config.silentMoveSeconds = silentMove }
        config.help = help
        // A help session writes no summary.
        if help != nil { config.writeReport = false }
        config.board = board
        let boardNote: String? = switch board != nil {
        case false: "none: \(dossier.id) has no board data, so nothing is drawn"
        case true: noBoardPage ? "board, with no page: the engine heard no board report" : "board, on the app's board page"
        }

        let describe = SimulationOutput.Description(
            problem: "\(dossier.title), \(dossier.difficulty.rawValue)",
            persona: persona.label, channel: channel.rawValue, speed: config.speed.rawValue,
            talker: Self.roleDescription(.talker, settings), thinker: Self.roleDescription(.thinker, settings),
            candidate: "persona \(persona.label), \(ProviderOptions.describe(candidate))",
            report: Self.roleDescription(.report, settings), board: boardNote)
        Terminal.info(Terminal.dim("Simulating \(learn ? "a Learn session on " : "")\(dossier.title) with a \(persona.label) \(learn ? "learner" : "candidate"): \(learn ? "teacher" : "talker") \(describe.talker), thinker \(describe.thinker), \(channel.rawValue) channel, \(config.speed.rawValue) time."))

        if let boardNote { Terminal.info(Terminal.dim("Board: \(boardNote).")) }

        let outURL = out.map { URL(fileURLWithPath: ($0 as NSString).expandingTildeInPath, isDirectory: true) }
        var boardPage: BoardPage?
        if board != nil, !noBoardPage {
            if let outURL { try FileManager.default.createDirectory(at: outURL, withIntermediateDirectories: true) }
            let script = boardPageScript.map { URL(fileURLWithPath: ($0 as NSString).expandingTildeInPath) } ?? BoardPage.defaultScript
            boardPage = try await BoardPage(script: script, log: outURL?.appending(path: "board-page.log"))
        }
        defer { boardPage?.close() }
        StopSignal.shared.install(message: "Stopping after the current step and saving what happened; Ctrl-C again to quit at once.")
        let paths = data.paths
        let voice = settings.voice
        let pace = SpeakingPace.of(settings, purpose: help != nil ? .help : learn ? .learn : .interview)
        let candidateVoice = candidateVoice
        let simulation = SimulationRunner(
            dossier: dossier, config: config, settings: settings, models: models, candidateModel: candidateChat,
            runner: runner, activity: activity, outDirectory: outURL,
            makeAudioRig: { clock in try await AudioRig.make(
                paths: paths, voice: voice, candidateVoice: candidateVoice, clock: clock, pace: pace) },
            boardPage: boardPage)
        let result = try await simulation.run()

        if let outURL {
            try SimulationOutput.write(result, description: describe, settings: settings, to: outURL)
        }
        Terminal.say("")
        Terminal.say(SimulationOutput.header(result, describe))
        if let outURL { Terminal.say("Saved to \(outURL.path)") }
    }

    /// The seed file, read as the app's config keeps it.
    static func readSeed(_ path: String) throws -> HelpSeed {
        let url = URL(fileURLWithPath: (path as NSString).expandingTildeInPath)
        do {
            return try JSONDecoder().decode(HelpSeed.self, from: Data(contentsOf: url))
        } catch {
            throw ValidationError("--help-seed: can't read \(url.path): \(describe(error))")
        }
    }

    /// The seed's code run once, as the practice room's Run runs it: a Build project through its stages up to the seed's open one,
    /// anything else against every test. Recorded at the moment help is asked for.
    static func run(_ seed: HelpSeed, on dossier: ProblemDossier, language: CodeLanguage, runner: LocalCodeRunner) async -> TestRunRecord {
        let result: RunResult
        if dossier.isBuildRound {
            let entry = BuildProject.entryFile(for: language, signature: dossier.signature)
            let project = BuildProject(language: language, files: BuildProjectText.files(in: seed.code, entry: entry), entry: entry)
            let narrowed = dossier.forBuildStage(through: seed.build?.stage)
            result = await runner.run(project: project, dossier: narrowed, tests: narrowed.tests)
        } else {
            result = await runner.run(code: seed.code, language: language, dossier: dossier, tests: dossier.tests)
        }
        return TestRunRecord(at: seed.openSeconds, code: seed.code, result: result)
    }

    /// Where and as whom the plan is called, from `--plan` and the session file or environment; nil without `--plan`. The session
    /// is read once and never printed.
    func planAccess(environment: [String: String] = ProcessInfo.processInfo.environment) throws -> PlanAccess? {
        guard let planBase, let url = URL(string: planBase) else { return nil }
        let session: String
        if let planSessionFile {
            let path = (planSessionFile as NSString).expandingTildeInPath
            guard let text = try? String(contentsOfFile: path, encoding: .utf8) else {
                throw ValidationError("--plan-session-file: couldn't read \(path).")
            }
            session = text.trimmingCharacters(in: .whitespacesAndNewlines)
        } else {
            session = environment["OPENGRIND_PLAN_SESSION"]?.trimmingCharacters(in: .whitespacesAndNewlines) ?? ""
        }
        guard !session.isEmpty else {
            throw ValidationError("--plan needs the signed-in session: --plan-session-file <path>, or OPENGRIND_PLAN_SESSION.")
        }
        return PlanAccess(planBase: url, session: session)
    }

    /// `settings` with every role from the plan's table, asked for now; the teacher then talks when `teacherTalks`. Throws the plan's
    /// own words when it has nothing to run on.
    static func planSettings(_ settings: OpenGrindSettings, access: PlanAccess, teacherTalks: Bool) async throws -> OpenGrindSettings {
        let state: PlanState
        do {
            state = try await access.client.plan()
        } catch let failure as PlanFailure {
            throw ValidationError("The plan: \(failure.line)")
        }
        guard state.allowsCalls, !state.isUsedUp() else {
            throw ValidationError("The plan: \(state.isUsedUp() ? PlanWords.usedUpTitle(state) : PlanWords.noPlanTitle).")
        }
        guard let roles = state.roles else { throw ValidationError("The plan: \(PlanFailure.updateRequired.line)") }
        var applied = settings.applying(roles)
        if teacherTalks { applied.models.talker = applied.models.teacher }
        return applied
    }

    static func roleDescription(_ role: ModelRole, _ settings: OpenGrindSettings) -> String {
        ProviderOptions.describe(settings.models[role])
    }

    /// The thinker's provider and model unless the flags say otherwise: before providers were
    /// per role, a local run played the candidate locally and a Claude run on Sonnet 5.5, which
    /// is what the default thinker gives.
    func candidateChoice(_ settings: OpenGrindSettings) -> RoleModel {
        var choice = settings.models.thinker
        choice.effort = .low
        if candidateOnClaude { choice = RoleModel(provider: .anthropic, model: "claude-sonnet-5-5", effort: .low) }
        if let candidateProvider, candidateProvider != choice.provider {
            choice = ModelCatalog.recommendation(for: .thinker, on: candidateProvider).choice
            choice.effort = .low
            if candidateProvider.usesConfiguredServer, let localModel = providers.localModel { choice.model = localModel }
        }
        if let candidateModel { choice.model = candidateModel }
        return choice
    }
}
