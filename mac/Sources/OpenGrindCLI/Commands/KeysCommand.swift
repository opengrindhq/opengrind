import ArgumentParser
import Foundation
import OpenGrindSession

extension APIKeyAccount: ExpressibleByArgument {}

/// `opengrind keys set|check|delete`: API keys in the Keychain, the same items the app uses.
///
/// Keys are read from stdin, never from an argument (arguments end up in shell history and in
/// `ps`), never echoed, and only ever shown masked.
struct KeysCommand: AsyncParsableCommand {
    static let configuration = CommandConfiguration(
        commandName: "keys",
        abstract: "Store, check or delete API keys in the Keychain.",
        subcommands: [Set.self, Check.self, Delete.self])

    struct Set: AsyncParsableCommand {
        static let configuration = CommandConfiguration(
            abstract: "Store a key in the Keychain, read from stdin without echo.",
            discussion: """
                Examples:
                  opengrind keys set                 # prompts; the key isn't shown as you paste it
                  pbpaste | opengrind keys set       # from the clipboard
                  opengrind keys set gemini          # a key from aistudio.google.com/apikey
                The key is checked with one free request (a model listing) unless --no-verify.
                """)

        @Argument(help: "anthropic, gemini, openai, openrouter, groq or custom.")
        var account: APIKeyAccount = .anthropic

        @Flag(name: .customLong("no-verify"), help: "Don't check the key with the API.")
        var noVerify = false

        func run() async throws {
            guard let line = Terminal.readSecretLine(prompt: "Paste the \(account.displayName) and press Return: "),
                  !line.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty
            else {
                throw ValidationError("No key on stdin.")
            }
            let key = line.trimmingCharacters(in: .whitespacesAndNewlines)
            if APIKeyVerifier.canVerify(account) && !noVerify {
                switch await APIKeyVerifier().verify(key, for: account) {
                case .valid:
                    Terminal.info("The API accepted the key.")
                case .rejected(let status, let message):
                    throw ValidationError("The API rejected the key (HTTP \(status): \(message)). Nothing was stored.")
                case .inconclusive(let reason):
                    Terminal.warn("Couldn't check the key (\(reason)); storing it anyway.")
                }
            }
            let store = APIKeyStore()
            try store.setKey(key, for: account)
            Terminal.say("Stored \(APIKeyStore.masked(key)) in the Keychain as \(APIKeyStore.service)/\(account.rawValue).")
            if let source = try? store.source(for: account), source == .environment {
                Terminal.warn("\(account.environmentVariable) is set in this environment and takes precedence over the Keychain.")
            }
        }
    }

    struct Check: AsyncParsableCommand {
        static let configuration = CommandConfiguration(
            abstract: "Say where each key comes from (environment or Keychain), masked, and whether the API accepts it.")

        @Flag(help: "Don't contact the API.")
        var offline = false

        func run() async throws {
            let store = APIKeyStore()
            var problems = 0
            for account in APIKeyAccount.allCases {
                let key: String?
                let source: APIKeySource?
                do {
                    key = try store.key(for: account)
                    source = try store.source(for: account)
                } catch {
                    Terminal.say("\(account.displayName): the Keychain couldn't be read (\(describe(error))).")
                    problems += 1
                    continue
                }
                guard let key, let source else {
                    Terminal.say("\(account.displayName): not set (Keychain or \(account.environmentVariable)).")
                    continue
                }
                let from = source == .environment ? account.environmentVariable : "the Keychain"
                var line = "\(account.displayName): \(APIKeyStore.masked(key)) from \(from)"
                if APIKeyVerifier.canVerify(account) && !offline {
                    switch await APIKeyVerifier().verify(key, for: account) {
                    case .valid: line += ", accepted by the API"
                    case .rejected(let status, let message):
                        line += ", REJECTED (HTTP \(status): \(message))"
                        problems += 1
                    case .inconclusive(let reason): line += ", not checked (\(reason))"
                    }
                }
                Terminal.say(line)
            }
            if problems > 0 { throw ExitCode.failure }
        }
    }

    struct Delete: AsyncParsableCommand {
        static let configuration = CommandConfiguration(abstract: "Remove a key from the Keychain.")

        @Argument(help: "anthropic, gemini, openai, openrouter, groq or custom.")
        var account: APIKeyAccount = .anthropic

        func run() async throws {
            let store = APIKeyStore()
            try store.deleteKey(for: account)
            Terminal.say("Removed the \(account.displayName) from the Keychain (if there was one).")
            if store.hasKey(for: account) {
                Terminal.warn("\(account.environmentVariable) is still set in this environment.")
            }
        }
    }
}
