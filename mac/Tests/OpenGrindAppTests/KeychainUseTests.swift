import Foundation
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// A rebuilt app is a new binary to the Keychain, which then asks for the password before it lets the app read. Tests, tours,
/// the demo and any launch with its own data root keep secrets in memory, so none of them ever stops on that prompt.
@Suite("Keychain use")
struct KeychainUseTests {
    static func options(_ arguments: [String], environment: [String: String] = [:]) -> LaunchOptions {
        LaunchOptions.parse(["OpenGrind"] + arguments, environment: environment)
    }

    @Test func onlyAPersonsOwnLaunchUsesTheKeychain() {
        #expect(Self.options([]).usesKeychain)
        for arguments in [["--data-root=/tmp/x"], ["--demo"], ["--shell-tour"], ["--screens-tour"], ["--themes-tour"], ["--snapshots=/tmp/s"],
                          ["--system-design-tour"], ["--report-look"], ["--design-tour"], ["--build-tour"], ["--demo", "--autoplay"]] {
            #expect(!Self.options(arguments).usesKeychain, "\(arguments)")
        }
        #expect(!Self.options([], environment: ["OPENGRIND_NO_KEYCHAIN": "1"]).usesKeychain)
    }

    @Test func aLaunchWithItsOwnDataRootSignsInToMemory() {
        #expect(Secrets.account(for: Self.options(["--data-root=/tmp/x"])) is InMemoryAccountStore)
        #expect(Secrets.account(for: Self.options([])) is AccountKeychain)
    }

    /// Nothing but `Secrets` may make a Keychain store, and nothing in the app calls the Keychain itself.
    @Test func noOtherCodeMakesAKeychainStore() throws {
        let sources = URL(fileURLWithPath: #filePath).deletingLastPathComponent().appending(path: "../../Sources/OpenGrindApp").standardized
        let files = FileManager.default.enumerator(at: sources, includingPropertiesForKeys: nil)?.compactMap { $0 as? URL }.filter { $0.pathExtension == "swift" } ?? []
        #expect(files.count > 100)
        for file in files where file.lastPathComponent != "Secrets.swift" {
            let text = try String(contentsOf: file, encoding: .utf8)
            for pattern in [#"KeychainSecretBackend\("#, #"AccountKeychain\("#, #"APIKeyStore\(\)"#, #"SecItem[A-Z]"#] {
                #expect(text.range(of: pattern, options: .regularExpression) == nil, "\(file.lastPathComponent) matches \(pattern)")
            }
        }
    }

    @Test func aReleaseIsNeverReadAsADevelopmentBuild() {
        #expect(!AppModel.isDevelopmentBuild(info: ["CFBundleShortVersionString": "1.2.0"]))
        #expect(!AppModel.isDevelopmentBuild(info: ["CFBundleShortVersionString": "1.2"]), "an odd release number is still a release")
        #expect(!AppModel.isDevelopmentBuild(info: ["CFBundleShortVersionString": "0.0.0"]))
        #expect(!AppModel.isDevelopmentBuild(info: ["CFBundleShortVersionString": "1.2.0", AppModel.developmentBuildKey: false]))
    }

    @Test func aMarkedOrUnversionedBuildIsADevelopmentBuild() {
        #expect(AppModel.isDevelopmentBuild(info: ["CFBundleShortVersionString": "621df66aa", AppModel.developmentBuildKey: true]))
        #expect(AppModel.isDevelopmentBuild(info: [:]), "swift run: no bundle version")
        #expect(AppModel.isDevelopmentBuild(info: nil))
    }
}
