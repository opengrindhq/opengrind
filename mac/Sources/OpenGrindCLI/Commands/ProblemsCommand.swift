import ArgumentParser
import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindRunner
import OpenGrindSession

/// `opengrind problems list|show`: the library as the app's sidebar shows it.
struct ProblemsCommand: AsyncParsableCommand {
    static let configuration = CommandConfiguration(
        commandName: "problems",
        abstract: "Browse the problem library (a built catalog folder).",
        subcommands: [List.self, Show.self],
        defaultSubcommand: List.self)

    struct List: AsyncParsableCommand {
        static let configuration = CommandConfiguration(
            abstract: "List problems with difficulty and topics.",
            discussion: """
                Examples:
                  opengrind problems list
                  opengrind problems list --difficulty medium --difficulty hard
                  opengrind problems list --search "coin" --json
                """)

        @OptionGroup var data: DataOptions

        @Option(help: "Only these difficulties (repeatable): easy, medium, hard.")
        var difficulty: [Difficulty] = []

        @Option(help: "Words that must all match the title, another name, the id or a topic.")
        var search: String = ""

        @Flag(help: "Only problems you have finished an interview on.")
        var practiced = false

        @Flag(help: "Only problems you haven't.")
        var unpracticed = false

        @Flag(help: "Machine-readable output.")
        var json = false

        func validate() throws {
            if practiced && unpracticed { throw ValidationError("--practiced and --unpracticed exclude each other.") }
        }

        func run() async throws {
            let catalog = data.catalog()
            let practicedIDs = SessionStore(paths: data.paths).practicedProblemIDs()
            let filter = ProblemFilter(
                difficulties: Set(difficulty), search: search,
                practiced: practiced ? true : unpracticed ? false : nil)
            let entries = catalog.entries(matching: filter, practiced: practicedIDs)

            if json {
                let rows: [JSONValue] = entries.map { entry in
                    .object([
                        "id": .string(entry.id), "title": .string(entry.title), "difficulty": .string(entry.difficulty.rawValue),
                        "status": .string(entry.status),
                        "topics": .array(entry.topics.map { .string($0) }),
                        "practiced": .bool(practicedIDs.contains(entry.id)),
                    ])
                }
                Terminal.say(JSONValue.array(rows).compactText)
                return
            }
            guard !entries.isEmpty else {
                Terminal.say(catalog.entries.isEmpty
                    ? "The library is empty. Point --catalog-dir at a built catalog."
                    : "No problems match.")
                return
            }
            let rows = entries.map { entry -> [String] in
                [entry.title, entry.difficulty.rawValue, entry.status, entry.id]
            }
            Terminal.say(Terminal.table(["Title", "Difficulty", "Status", "Id"], rows))
        }
    }

    struct Show: AsyncParsableCommand {
        static let configuration = CommandConfiguration(
            abstract: "Show one problem: topics, tests, and (with --statement) the statement and starter code.",
            discussion: """
                The statement stays hidden by default, as in the app: an interviewer presents it. \
                --dossier prints the whole dossier (solutions and hints included), which spoils it.
                """)

        @OptionGroup var data: DataOptions

        @Argument(help: "The problem's id.")
        var problem: String

        @Flag(help: "Also print the statement, examples, constraints and starter code.")
        var statement = false

        @Option(help: "Starter code language with --statement.")
        var language: CodeLanguage = .python

        @Flag(help: "Print the whole dossier as JSON (spoilers).")
        var dossier = false

        func run() async throws {
            let catalog = data.catalog()
            let full = try await ProblemLocator.dossier(problem: problem, dossierPath: nil, data: data)
            if dossier {
                Terminal.say(String(decoding: try DossierJSON.encode(full), as: UTF8.self))
                return
            }
            var lines: [String] = []
            lines.append(Terminal.bold(full.title) + "  (\(full.difficulty.rawValue))")
            if let summary = catalog.entry(id: full.id)?.summary, !summary.isEmpty { lines.append(summary) }
            lines.append("Topics: \(full.topics.joined(separator: ", "))")
            lines.append("Tests: \(full.tests.filter(\.visible).count) visible, \(full.tests.filter { !$0.visible }.count) hidden")
            lines.append("Time plan (45 min): " + Phase.allCases.compactMap { phase -> String? in
                let minutes = full.timePlan.minutes(for: phase)
                return minutes > 0 ? "\(phase.displayName) \(Self.trim(minutes))" : nil
            }.joined(separator: " · "))
            lines.append("Dossier: \(full.provenance)")
            if statement {
                lines.append("")
                lines.append(SimulatedCandidate.candidateView(of: full))
                lines.append("")
                lines.append("Starter code (\(language.displayName)):")
                lines.append(LocalCodeRunner.starterCode(for: full, language: language))
            }
            Terminal.say(lines.joined(separator: "\n"))
        }

        static func trim(_ value: Double) -> String {
            value == value.rounded() ? String(Int(value)) : String(format: "%.1f", value)
        }
    }
}
