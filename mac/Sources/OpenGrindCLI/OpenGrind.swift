import ArgumentParser
import Foundation

@main
struct OpenGrindCommand: AsyncParsableCommand {
    static let configuration = CommandConfiguration(
        commandName: "opengrind",
        abstract: "OpenGrind's command-line tools: problems, dossiers, keys, simulated and real interviews, benchmarks, catalog checks.",
        discussion: "Every command reads the app's settings and data (~/Library/Application Support/OpenGrind) unless --data-dir says otherwise. See docs/mac/modules/cli.md.",
        subcommands: [
            ProblemsCommand.self, DossierCommand.self, KeysCommand.self, SimulateCommand.self, InterviewCommand.self,
            BenchCommand.self, SayCommand.self, ListenCommand.self, AudioCheckCommand.self, CheckQuestionsCommand.self, DevCommand.self,
        ]
    )
}
