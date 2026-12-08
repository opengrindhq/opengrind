import ArgumentParser
import Foundation
import OpenGrindCore
import OpenGrindRunner
import OpenGrindSession

extension DevCommand {
    /// `opengrind dev run`: one Run of a code file on a question, as the practice room runs it, printed as the models read it.
    /// For harnesses that play a session outside the app (learn-eval's help mode), so their runs are the app's runs.
    struct Run: AsyncParsableCommand {
        static let configuration = CommandConfiguration(
            abstract: "Run a code file against a question's tests with the app's runner, and print the result as the models read it.",
            discussion: """
                Prints one JSON line: passed, total and summary (the run's line in the models' live state). A Build question runs \
                as a project in its implementation format, the file in the editor's project form ("=== file ===" headers), \
                through the stages up to --stage. Calls no model.
                Example:
                  opengrind dev run --catalog-dir build/catalog --problem coin-change code.py
                """)

        @OptionGroup var data: DataOptions

        @Option(help: "The question's id.")
        var problem: String

        @Argument(help: "The code file: the whole editor.")
        var code: String

        @Option(help: "python, cpp, java, javascript or sql.")
        var language: CodeLanguage = .python

        @Option(help: ArgumentHelp("A Build question: run through this stage (default: every stage).", valueName: "id"))
        var stage: String?

        func run() async throws {
            var dossier = try await ProblemLocator.dossier(problem: problem, dossierPath: nil, data: data)
            let text = try String(contentsOfFile: (code as NSString).expandingTildeInPath, encoding: .utf8)
            let runner = LocalCodeRunner()
            let result: RunResult
            if dossier.isBuild {
                guard let round = dossier.buildRound(format: .implementation) else {
                    throw ValidationError("\(dossier.title) has no dossier.yaml, so it has no round to run.")
                }
                dossier = round
                let entry = BuildProject.entryFile(for: language, signature: dossier.signature)
                let project = BuildProject(language: language, files: BuildProjectText.files(in: text, entry: entry), entry: entry)
                let narrowed = dossier.forBuildStage(through: stage)
                result = await runner.run(project: project, dossier: narrowed, tests: narrowed.tests)
            } else {
                result = await runner.run(code: text, language: language, dossier: dossier, tests: dossier.tests)
            }
            let line = try JSONSerialization.data(
                withJSONObject: ["passed": result.passedCount, "total": result.cases.count, "summary": result.summary],
                options: [.sortedKeys, .withoutEscapingSlashes])
            print(String(decoding: line, as: UTF8.self))
        }
    }
}
