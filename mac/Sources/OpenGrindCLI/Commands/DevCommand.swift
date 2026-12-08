import ArgumentParser
import Foundation
import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession

/// `opengrind dev call|key|tags|cues|sheet`: tools for measuring the app's prompts. `call` is the one paid command: it sends one
/// job through the app's own clients, under a hard cap kept in a ledger (`DevCall`).
struct DevCommand: AsyncParsableCommand {
    static let configuration = CommandConfiguration(
        commandName: "dev",
        abstract: "Developer tools: one paid model call under a hard cap, whether a key is present, how the app reads cues, its session sheets, and one Run.",
        subcommands: [Call.self, Key.self, Cues.self, Sheet.self, Drawer.self, Run.self])

    struct Call: AsyncParsableCommand {
        static let configuration = CommandConfiguration(
            abstract: "Send one job file through the app's own client, under a hard spending cap.",
            discussion: """
                The job file is JSON: model, system, user (or messages), maxTokens, and optionally provider (anthropic),
                effort, thinking (on, off or default), schema (structured output) and cacheSystem (default true).
                Before the call, the ledger's spend plus the call's worst case at list prices must stay within --cap,
                or nothing is sent. Every call adds to one ledger, dev-ledger.jsonl in the app's data folder, which
                can't be changed: the cap counts all paid testing. The worst case is reserved there before the call
                and settled after it. The client makes one attempt and never retries. The reply, its usage and its
                priced cost go to --out; its folder is made and written to before the call, or nothing is sent. A
                paid reply that still can't be written there is kept in dev-replies/ beside the ledger, the error says
                where, and the command exits 4. The key is read as the app reads it (the environment first, then the
                Keychain), and never printed.
                Example:
                  opengrind dev call job.json --out reply.json
                  opengrind dev call job.json --dry-run
                """)

        @Argument(help: "The job file (JSON).")
        var job: String

        @Option(help: ArgumentHelp("Where the reply, usage and cost go (JSON).", valueName: "file"))
        var out: String?

        @Option(help: ArgumentHelp("The most all calls in the ledger may spend, in US dollars (at most 3.00).", valueName: "usd"))
        var cap: Double = DevCall.defaultCapUSD

        @Flag(name: .customLong("dry-run"), help: "Print the worst case and the ledger's spend; send nothing.")
        var dryRun = false

        func run() async throws {
            let job: DevCall.Job
            do {
                job = try JSONDecoder().decode(DevCall.Job.self, from: Data(contentsOf: URL(fileURLWithPath: expand(self.job))))
            } catch {
                throw ValidationError("Can't read the job file: \(describe(error))")
            }
            let ledgerURL = DevCall.standardLedger
            if dryRun {
                let worst = try DevCall.worstCase(of: try DevCall.request(for: job))
                let spent = try DevCall.spent(in: ledgerURL)
                let line = try JSONSerialization.data(withJSONObject: [
                    "job": job.id ?? "", "model": job.model, "worstInputTokens": worst.inputTokens,
                    "worstOutputTokens": worst.outputTokens, "worstCaseUSD": worst.costUSD, "spentUSD": spent, "capUSD": cap,
                    "fits": cap <= DevCall.ceilingUSD + 1e-9 && spent + worst.costUSD <= cap + 1e-9,
                ], options: [.sortedKeys])
                print(String(decoding: line, as: UTF8.self))
                return
            }
            guard let provider = job.modelProvider else { throw ValidationError("Unknown provider \(job.provider ?? "").") }
            let keys = CLIKeys.store()
            let hasKey = provider.keyAccount.map { (try? keys.summary(for: $0)) != nil } ?? false
            let result: DevCall.Result
            do {
                result = try await DevCall.run(job, ledger: ledgerURL, capUSD: cap, hasKey: hasKey,
                                               out: out.map { URL(fileURLWithPath: expand($0)) }) {
                    let choice = RoleModel(provider: provider, model: job.model, effort: job.effort ?? .medium)
                    return try ChatModelFactory(settings: OpenGrindSettings(), keys: keys)
                        .makeExtraModel(choice, name: "dev", retryPolicy: RetryPolicy.none)
                }
            } catch let failure as DevCall.Failure {
                Terminal.warn(failure.localizedDescription)
                if case .replyNotSaved(_, _, _, let reply) = failure {
                    // Paid for and not written to --out. Exit 4 tells a calling script to stop spending.
                    if let reply { print(reply) }
                    throw ExitCode(4)
                }
                throw ExitCode(2)
            } catch {
                // The call was charged its worst case. Say why it failed, with anything shaped like a key cut out.
                Terminal.warn("The call failed: " + DevCall.redacted(String(describing: error)))
                throw ExitCode(3)
            }
            if out == nil { print(String(decoding: try DevCall.encoded(result), as: UTF8.self)) }
            Terminal.info(String(format: "%@: $%.4f (worst case $%.4f); the ledger now holds $%.4f of $%.2f.",
                                 result.job ?? "call", result.costUSD, result.worstCaseUSD, result.spentAfterUSD, result.capUSD))
        }
    }

    struct Key: AsyncParsableCommand {
        static let configuration = CommandConfiguration(
            abstract: "Say whether a key is present and where from, without reading or printing it.")

        @Argument(help: "anthropic, gemini, openai, openrouter, groq or custom.")
        var account: APIKeyAccount = .anthropic

        func run() async throws {
            let summary: (masked: String?, source: APIKeySource)?
            do {
                summary = try CLIKeys.store().summary(for: account)
            } catch {
                print("\(account.rawValue): unknown (the Keychain couldn't be read)")
                throw ExitCode.failure
            }
            guard let summary else {
                print("\(account.rawValue): no")
                throw ExitCode(1)
            }
            print("\(account.rawValue): yes (\(summary.source == .environment ? account.environmentVariable : "Keychain"))")
        }
    }
}

private func expand(_ path: String) -> String { (path as NSString).expandingTildeInPath }
