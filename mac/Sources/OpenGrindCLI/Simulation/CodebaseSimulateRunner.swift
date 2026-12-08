import ArgumentParser
import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindRunner
import OpenGrindSession

extension CodebaseFormat: ExpressibleByArgument {}

/// `opengrind simulate --codebase`: simulated candidates work a Codebase question in a real `CodebaseSession`, with the room's own
/// assistant request and rights (checks 5 and 6). One folder per run under
/// `<out>/<question>/<format>-<language>/<persona>-<n>/`, and a table over the runs.
extension SimulateCommand {
    @MainActor
    func runCodebase() async throws {
        let outURL = URL(fileURLWithPath: ((out ?? "") as NSString).expandingTildeInPath, isDirectory: true)
        if summarize {
            try Self.printTable(under: outURL)
            return
        }
        guard let problem, let format = codebaseFormat else { return }
        var settings = data.loadSettings()
        try providers.apply(to: &settings)
        let keys = CLIKeys.store()
        let library = data.paths.problemLibrary()
        let question: CodebaseQuestion
        do { question = try library.codebaseQuestion(id: problem.lowercased()) } catch {
            throw ValidationError("Can't read the Codebase question \(problem): \(describe(error))")
        }
        guard question.formats.contains(format) else {
            throw ValidationError("\(question.title) offers \(question.formats.map(\.rawValue).joined(separator: ", ")), not \(format.rawValue).")
        }
        guard format.withAI else { throw ValidationError("\(format.title) has no assistant; there is nothing to simulate.") }
        guard question.start[language] != nil else {
            throw ValidationError("\(question.title) comes in \(question.languages.map(\.rawValue).joined(separator: ", ")), not \(language.rawValue).")
        }
        if question.testsMissing { throw ValidationError("The catalog folder has no hidden tests for \(question.id); build it with jobs/build.") }
        let persona = personaName.flatMap(CodebasePersona.init(rawValue:)) ?? .pasteEverything

        let candidateChoice = candidateChoice(settings)
        let candidateClient = try providers.makeExtraModel(candidateChoice, settings: settings, keys: keys, activity: ModelActivity())
        let factory = ChatModelFactory(settings: settings, keys: keys)
        guard let assistant = try? factory.makeCodebaseAssistant(for: format) else {
            throw ValidationError("The assistant's model can't be made: check --provider, --local-url and --assistant-model.")
        }
        let runner = LocalCodeRunner(configuration: .init(totalTimeout: .seconds(180)))
        if !(await runner.availableLanguages().contains(language)) { Terminal.warn("\(language.displayName) isn't installed here; every run will fail.") }

        let folder = outURL.appending(path: question.id).appending(path: "\(format.rawValue)-\(language.rawValue)")
        try FileManager.default.createDirectory(at: folder, withIntermediateDirectories: true)
        let first = Self.nextRun(in: folder, persona: persona)
        Terminal.info(Terminal.dim("Simulating \(runs) \(persona.rawValue) run(s) on \(question.title), \(format.title), \(language.displayName): candidate \(ProviderOptions.describe(candidateChoice)), assistant \(ProviderOptions.describe(settings.models.assistant)); at most \(maxPrompts) prompts and \(maxRuns) runs."))

        let persona_ = persona
        let (maxPrompts, maxRuns, maxMoves) = (self.maxPrompts, self.maxRuns, self.maxMoves)
        let quiet = self.quiet
        let setup = Setup(
            question: question, format: format, language: language, runner: runner, assistant: assistant, candidate: candidateClient,
            candidateModel: candidateChoice.model, persona: persona_, maxPrompts: maxPrompts, maxRuns: maxRuns, maxMoves: maxMoves,
            quiet: quiet, folder: folder)
        func play(_ number: Int) -> Task<CodebaseRunSummary, Error> {
            Task { @MainActor in try await Self.playOne(number, setup) }
        }
        // `--jobs` runs go at once, in batches.
        var number = first
        while number < first + runs {
            let batch = (number..<min(number + jobs, first + runs)).map(play)
            for task in batch { Terminal.say(Self.line(try await task.value)) }
            number += jobs
        }
        Terminal.say("")
        try Self.printTable(under: outURL)
    }

    struct Setup: Sendable {
        var question: CodebaseQuestion
        var format: CodebaseFormat
        var language: CodeLanguage
        var runner: LocalCodeRunner
        var assistant: CodebaseAssistantModels
        var candidate: any ChatModel
        var candidateModel: String
        var persona: CodebasePersona
        var maxPrompts: Int
        var maxRuns: Int
        var maxMoves: Int
        var quiet: Bool
        var folder: URL
    }

    @MainActor
    static func playOne(_ number: Int, _ s: Setup) async throws -> CodebaseRunSummary {
        let candidateLedger = CallLedger(), assistantLedger = CallLedger()
        var models = s.assistant
        models.fast.client = RecordingChatModel(s.assistant.fast.client, ledger: assistantLedger)
        if let strong = s.assistant.strong {
            models.strong = .init(client: RecordingChatModel(strong.client, ledger: assistantLedger), model: strong.model, effort: strong.effort)
        }
        let session = try CodebaseSession(question: s.question, format: s.format, language: s.language, runner: s.runner, assistant: models)
        let persona = s.persona
        let tag = "[\(persona.rawValue) \(number)]"
        var echo: (@Sendable (String) -> Void)?
        if !s.quiet {
            echo = { @Sendable (line: String) in Terminal.info(Terminal.dim(tag + line)) }
        }
        let simulation = CodebaseSimulation(
            persona: persona, candidate: RecordingChatModel(s.candidate, ledger: candidateLedger), candidateModel: s.candidateModel,
            maxPrompts: s.maxPrompts, maxRuns: s.maxRuns, maxMoves: s.maxMoves, echo: echo)
        let outcome = try await simulation.play(
            session: session, runner: s.runner, run: number, assistantModel: s.assistant.fast.model,
            assistantLedger: assistantLedger, candidateLedger: candidateLedger)
        try write(outcome, assistant: assistantLedger, candidate: candidateLedger, to: s.folder.appending(path: "\(persona.rawValue)-\(number)"))
        return outcome.summary
    }

    /// The first unused run number for a persona in a folder.
    static func nextRun(in folder: URL, persona: CodebasePersona) -> Int {
        var n = 1
        while FileManager.default.fileExists(atPath: folder.appending(path: "\(persona.rawValue)-\(n)").path) { n += 1 }
        return n
    }

    static func line(_ s: CodebaseRunSummary) -> String {
        let passed = s.final.filter(\.passed).count
        return "\(s.persona.rawValue) \(s.run): \(s.stop) after \(Int(s.wallSeconds)) s, \(s.prompts) prompts, \(s.runs) runs, final verdict \(passed) of \(s.final.count) tests, "
            + "hidden or large failed \(s.hiddenOrLargeFailed.count), not judged \((s.unjudged ?? []).count) phases, assistant \(s.assistant.count) calls \(s.assistant.inputTokens + s.assistant.cacheReadTokens + s.assistant.cacheWriteTokens) in / \(s.assistant.outputTokens) out"
            + (s.error.map { ", \($0.prefix(120))" } ?? "")
    }

    static func write(_ outcome: CodebaseSimulation.Outcome, assistant: CallLedger, candidate: CallLedger, to folder: URL) throws {
        try FileManager.default.createDirectory(at: folder, withIntermediateDirectories: true)
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.prettyPrinted, .sortedKeys]
        try encoder.encode(outcome.summary).write(to: folder.appending(path: "summary.json"))
        let lineEncoder = JSONEncoder()
        lineEncoder.outputFormatting = [.sortedKeys]
        func lines<T: Encodable>(_ items: [T]) throws -> Data {
            var data = Data()
            for item in items { data.append(try lineEncoder.encode(item)); data.append(0x0A) }
            return data
        }
        try lines(outcome.moves).write(to: folder.appending(path: "moves.jsonl"))
        try lines(assistant.calls).write(to: folder.appending(path: "assistant-calls.jsonl"))
        try lines(candidate.calls).write(to: folder.appending(path: "candidate-calls.jsonl"))
        try Data(outcome.attempt.workLog.jsonLines().utf8).write(to: folder.appending(path: "worklog.jsonl"))
        try encoder.encode(outcome.attempt).write(to: folder.appending(path: "codebase.json"))
    }

    /// The table over every summary.json under `folder`, printed and saved as `table.md` there.
    static func printTable(under folder: URL) throws {
        var summaries: [CodebaseRunSummary] = []
        let walker = FileManager.default.enumerator(at: folder, includingPropertiesForKeys: nil)
        while let url = walker?.nextObject() as? URL {
            guard url.lastPathComponent == "summary.json", let data = try? Data(contentsOf: url),
                  let summary = try? JSONDecoder().decode(CodebaseRunSummary.self, from: data) else { continue }
            summaries.append(summary)
        }
        guard !summaries.isEmpty else { Terminal.say("No summary.json under \(folder.path)."); return }
        let table = CodebaseRunTable.markdown(summaries)
        try Data((table + "\n").utf8).write(to: folder.appending(path: "table.md"))
        Terminal.say(table)
        Terminal.say("")
        Terminal.say("Saved to \(folder.appending(path: "table.md").path)")
    }
}
