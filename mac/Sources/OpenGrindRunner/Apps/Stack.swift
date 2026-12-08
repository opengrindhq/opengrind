import CryptoKit
import Foundation
import OpenGrindCore

/// A framework an Apps question runs in (`formats/stacks.json`): its language, the oldest runtime that runs it, the run's limits,
/// and the packages its tests need, each pinned by size and SHA-256.
public struct Stack: Codable, Sendable, Hashable, Identifiable {
    public struct Limits: Codable, Sendable, Hashable {
        /// The compile step's wall-clock limit; 0 for a language with none.
        public var compileMs: Int
        /// The test run's wall-clock limit, every test together.
        public var runMs: Int
        /// The run's memory, runtime included.
        public var memoryMB: Int
    }

    public struct Package: Codable, Sendable, Hashable {
        public var name: String
        public var version: String
        public var file: String
        public var size: Int64
        public var sha256: String
        /// The file on its public registry.
        public var upstream: String
        /// npm only: the folder it is unpacked into (`node_modules/<name>`, nested where two versions are needed).
        public var path: String?
    }

    public var id: String
    public var name: String
    public var language: CodeLanguage
    public var version: String
    /// The oldest runtime that runs it: a major version, or major.minor for Python.
    public var runtime: String
    public var limits: Limits
    public var packages: [Package]

    /// Every package's size together: what a first run downloads.
    public var totalBytes: Int64 { packages.reduce(0) { $0 + $1.size } }

    /// The hash of the package list: names the folder it is unpacked into and is the ready marker's content, so a changed list is a
    /// new folder. The same as jobs/verify/apps_run.py's, which shares the layout.
    public var listHash: String {
        let text = packages.map { "\($0.sha256)  \($0.path ?? $0.file)\n" }.joined()
        return SHA256.hash(data: Data(text.utf8)).map { String(format: "%02x", $0) }.joined()
    }

    /// Whether a toolchain is new enough: its version ("Java 26.0.2.1", "Python 3.14.7", "Node 26.7.0") at or past `runtime`.
    public func accepts(_ toolchain: Toolchain) -> Bool {
        guard toolchain.language == language else { return false }
        var have = Self.numbers(in: toolchain.version)
        // Java's old "1.8" names version 8.
        if have.first == 1, have.count > 1 { have.removeFirst() }
        let want = Self.numbers(in: runtime)
        guard !have.isEmpty else { return false }
        return !Array(have.prefix(want.count)).lexicographicallyPrecedes(want)
    }

    private static func numbers(in text: String) -> [Int] {
        text.split(whereSeparator: { !$0.isNumber }).compactMap { Int($0) }
    }
}

/// The stacks the app knows, from its copy of `formats/stacks.json`.
public enum Stacks {
    private struct Manifest: Codable { var stacks: [Stack] }

    public static let all: [Stack] = {
        guard let url = Bundle.module.url(forResource: "stacks", withExtension: "json", subdirectory: "Formats"),
              let data = try? Data(contentsOf: url) else { return [] }
        return (try? decode(data)) ?? []
    }()

    public static func named(_ id: String) -> Stack? {
        all.first { $0.id == id }
    }

    static func decode(_ data: Data) throws -> [Stack] {
        try JSONDecoder().decode(Manifest.self, from: data).stacks
    }
}
