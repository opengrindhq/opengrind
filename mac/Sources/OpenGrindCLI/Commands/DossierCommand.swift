import ArgumentParser
import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindRunner

struct DossierCommand: AsyncParsableCommand {
    static let configuration = CommandConfiguration(
        commandName: "dossier",
        abstract: "Verify problem dossiers.",
        subcommands: [Verify.self]
    )

    /// Runs a draft (a dossier plus the material that proves it) or a finished dossier through the
    /// verifier, with the real code runner, and optionally writes the result.
    /// It prints the evidence, not only the issues, so "every wrong approach proven" can be
    /// read off the output rather than inferred from the absence of warnings.
    struct Verify: AsyncParsableCommand {
        static let configuration = CommandConfiguration(
            abstract: "Verify a dossier or dossier draft by running its reference solutions.",
            discussion: """
                Prints the counts, each reference's agreement and slowest test, each wrong approach's \
                outcome, and every issue. Exits with an error when the report has errors, and under \
                --strict also unless the dossier is ready to ship: nothing corrected or dropped, every \
                wrong approach of a draft confirmed, and no warnings beyond slow references.
                """)

        @Argument(help: "Path to a dossier or draft JSON file.")
        var input: String

        @Option(help: ArgumentHelp("Write the verified dossier here.", valueName: "file"))
        var out: String?

        @Option(help: ArgumentHelp("Also write the full verification report (JSON) here.", valueName: "file"))
        var report: String?


        @Flag(help: "Fail unless the dossier is ready to ship (see above), not only on errors.")
        var strict = false

        func run() async throws {
            let data = try Data(contentsOf: URL(fileURLWithPath: input))
            let runner = LocalCodeRunner()
            let verifier = DossierVerifier(runner: runner, policy: .init(perTestTimeLimit: runner.configuration.perTestTimeout))
            let result: VerificationResult
            if let draft = try? DossierJSON.decodeDraft(data) {
                result = await verifier.verify(draft)
            } else {
                result = await verifier.verify(try DossierJSON.decodeDossier(data))
            }

            var dossier = result.dossier

            let verification = result.report
            print("\(dossier.id) (\(verification.input.rawValue)): \(verification.summary)")
            for line in verification.evidenceLines { print(line) }
            if !verification.issues.isEmpty {
                print("issues:")
                for issue in verification.issues { print("  \(issue)") }
            }

            if let report {
                let encoder = JSONEncoder()
                encoder.outputFormatting = [.prettyPrinted, .sortedKeys, .withoutEscapingSlashes]
                try encoder.encode(verification).write(to: URL(fileURLWithPath: report))
                print("wrote the report to \(report)")
            }
            if let out {
                try DossierJSON.encode(dossier).write(to: URL(fileURLWithPath: out))
                print("wrote \(out)")
            }
            if strict {
                let failures = verification.strictFailures
                print(failures.isEmpty ? "strict: passed" : "strict: failed: \(failures.joined(separator: "; "))")
                if !failures.isEmpty { throw ExitCode.failure }
            }
            if !verification.errors.isEmpty { throw ExitCode.failure }
        }
    }
}
