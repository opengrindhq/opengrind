// swift-tools-version: 6.0
import PackageDescription
import Foundation

// Module map (see docs/mac/architecture.md):
//   OpenGrindCore    – domain model, interview engine, talker/thinker prompt logic, policies. No I/O.
//   OpenGrindData    – user.db and catalog.db: SQLite, snapshots, migrations, shard sync. No domain types.
//   OpenGrindLLM     – Claude Messages API client, OpenAI-compatible client (local talker), fakes.
//   OpenGrindAudio   – mic + speaker (voice processing), VAD, turn detection, STT, TTS, phrase cache.
//   OpenGrindRunner  – runs candidate code against dossier tests in a sandboxed subprocess.
//   OpenGrindDossier – builds and verifies problem dossiers; bundled problem library.
//   OpenGrindSession – assembles a live interview from the modules: settings, keys, model and
//                   speech factories, session storage, problem catalog. Shared by App and CLI.
//   OpenGrindApp     – the SwiftUI Mac app.
//   OpenGrindCLI     – headless tools: simulate interviews, benchmarks, dossier generation.

let strict: [SwiftSetting] = [.swiftLanguageMode(.v6)]
let relaxed: [SwiftSetting] = [.swiftLanguageMode(.v5)]

// `OPENGRIND_SKIP_AUDIO=1 swift test` builds and tests only the modules that don't need
// FluidAudio (Core, LLM, Runner, Dossier). Fast, and what CI runs.
let skipAudio = ProcessInfo.processInfo.environment["OPENGRIND_SKIP_AUDIO"] == "1"

let package = Package(
    name: "OpenGrind",
    platforms: [.macOS("26.0")],
    products: [
        // The app product is "OpenGrindApp", not "OpenGrind": on case-insensitive APFS an
        // "OpenGrind" binary and the "opengrind" CLI would link to the same path.
        .executable(name: "OpenGrindApp", targets: ["OpenGrindApp"]),
        .executable(name: "opengrind", targets: ["OpenGrindCLI"]),
        .library(name: "OpenGrindCore", targets: ["OpenGrindCore"]),
    ],
    dependencies: [
        .package(url: "https://github.com/FluidInference/FluidAudio.git", exact: "0.18.3"),
        .package(url: "https://github.com/apple/swift-argument-parser.git", exact: "1.8.2"),
        // The updater (how it is wired and released).
        .package(url: "https://github.com/sparkle-project/Sparkle", exact: "2.10.1"),
    ],
    targets: [
        .target(
            name: "OpenGrindCore",
            resources: [.copy("Resources/Prompts"), .copy("Resources/Formats")],  // Formats: copies of formats/ files; jobs/verify/formats.py keeps them equal
            swiftSettings: strict
        ),
        .target(
            name: "OpenGrindData",
            resources: [.copy("Resources/formats"), .copy("Resources/Shards")],
            swiftSettings: strict
        ),
        .target(
            name: "OpenGrindLLM",
            dependencies: ["OpenGrindCore"],
            swiftSettings: strict
        ),
        .target(
            name: "OpenGrindAudio",
            dependencies: [
                "OpenGrindCore",
                .product(name: "FluidAudio", package: "FluidAudio"),
            ],
            resources: [.copy("Resources/SmartTurn")],  // Smart Turn in Core ML, made by tools/smart-turn-coreml
            swiftSettings: relaxed
        ),
        .target(
            name: "OpenGrindRunner",
            dependencies: ["OpenGrindCore"],
            resources: [.copy("Resources/Harness"), .copy("Resources/Formats")],  // Formats: a copy of formats/stacks.json (parity.json's copies)
            swiftSettings: strict
        ),
        .target(
            name: "OpenGrindDossier",
            dependencies: ["OpenGrindCore", "OpenGrindRunner"],
            resources: [.copy("Resources/Catalog")],
            swiftSettings: strict
        ),
        .target(
            name: "OpenGrindSession",
            dependencies: ["OpenGrindCore", "OpenGrindData", "OpenGrindLLM", "OpenGrindAudio", "OpenGrindRunner", "OpenGrindDossier"],
            resources: [.copy("Resources/server.json"), .copy("Resources/home.json")],  // copies: formats/server.json (jobs/verify/formats.py keeps them equal), shared/home.json (parity.json's copies)
            swiftSettings: relaxed
        ),
        .executableTarget(
            name: "OpenGrindApp",
            dependencies: [
                "OpenGrindCore", "OpenGrindData", "OpenGrindLLM", "OpenGrindAudio", "OpenGrindRunner", "OpenGrindDossier", "OpenGrindSession",
                .product(name: "Sparkle", package: "Sparkle"),
            ],
            resources: [.copy("Resources/Editor"), .copy("Resources/Board"), .copy("Resources/Story"), .copy("Resources/Themes")],
            swiftSettings: relaxed
        ),
        .executableTarget(
            name: "OpenGrindCLI",
            dependencies: [
                "OpenGrindCore", "OpenGrindLLM", "OpenGrindAudio", "OpenGrindRunner", "OpenGrindDossier", "OpenGrindSession",
                .product(name: "ArgumentParser", package: "swift-argument-parser"),
            ],
            swiftSettings: relaxed
        ),
        .testTarget(name: "OpenGrindCoreTests", dependencies: ["OpenGrindCore"], swiftSettings: strict),
        .testTarget(name: "OpenGrindDataTests", dependencies: ["OpenGrindData"], swiftSettings: strict),
        .testTarget(name: "OpenGrindLLMTests", dependencies: ["OpenGrindLLM"], swiftSettings: strict),
        .testTarget(
            name: "OpenGrindAudioTests", dependencies: ["OpenGrindAudio"],
            exclude: ["Fixtures/make_smart_turn_fixture.py"], swiftSettings: relaxed
        ),
        .testTarget(name: "OpenGrindSessionTests", dependencies: ["OpenGrindSession"], swiftSettings: relaxed),
        .testTarget(name: "OpenGrindAppTests", dependencies: ["OpenGrindApp"], swiftSettings: relaxed),
        .testTarget(name: "OpenGrindRunnerTests", dependencies: ["OpenGrindRunner"], swiftSettings: strict),
        .testTarget(name: "OpenGrindDossierTests", dependencies: ["OpenGrindDossier"], swiftSettings: strict),
    ]
)

if skipAudio {
    let audioTargets: Set<String> = [
        "OpenGrindAudio", "OpenGrindSession", "OpenGrindApp", "OpenGrindCLI", "OpenGrindAudioTests", "OpenGrindSessionTests",
        "OpenGrindAppTests",
    ]
    package.targets.removeAll { audioTargets.contains($0.name) }
    package.products.removeAll { $0.name == "OpenGrindApp" || $0.name == "opengrind" }
    // The dependencies stay declared (nothing uses them in this mode): dropping them made SwiftPM rewrite Package.resolved and unpin them.
}
