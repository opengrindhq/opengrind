import CryptoKit
import Foundation
import OpenGrindCore

/// Where a stack's packages stand, for the start sheet's row.
public enum PackageState: Sendable, Equatable {
    /// Unpacked and checked, in this folder.
    case ready(URL)
    /// Not here; `bytes` is what fetching them downloads.
    case missing(bytes: Int64)
    case downloading(received: Int64, total: Int64)
    /// The last try failed; `reason` is plain words, and a new `provide` tries again.
    case failed(String)
}

/// Downloads a stack's packages once, from their public registries, into the app's data folder, checks each against its pinned
/// size and SHA-256, and unpacks them the one way a run reads them:
///
///     <root>/<stack id>/<list hash, 16>/jars/*.jar             Java: the jars as they are
///     <root>/<stack id>/<list hash, 16>/site/                  Python: every wheel unzipped into one folder
///     <root>/<stack id>/<list hash, 16>/node_modules/<name>/   npm: each tarball at its path, scoped and nested names kept
///     <root>/<stack id>/<list hash, 16>/ready                  the list hash, written last
///     <root>/downloads/<sha256, 16>-<file>                     the checked files, kept so a new list fetches only what changed
///
/// A folder is used only once `ready` holds its list's hash, so a fetch cut off half-way is never read; a new list's folder replaces
/// the old one's. Callers asking for one stack
/// at once share one fetch; two processes fetching together each unpack into their own staging folder and the first to finish wins.
/// jobs/verify/apps_run.py keeps the same layout under ~/.cache/opengrind-packages.
public actor PackageStore {
    public static let shared = PackageStore(root: defaultRoot)

    /// `~/Library/Application Support/OpenGrind/packages`, beside the app's other data.
    public static var defaultRoot: URL {
        URL.applicationSupportDirectory.appending(path: "OpenGrind/packages", directoryHint: .isDirectory)
    }

    /// Fetches one file into a temporary file: URLSession's download, or a test's stand-in.
    public typealias Fetch = @Sendable (URL) async throws -> URL

    public nonisolated let root: URL
    private let fetch: Fetch
    /// How many files download at once.
    private let parallel = 6
    private var inFlight: [String: Task<URL, Error>] = [:]
    private var states: [String: PackageState] = [:]
    private var observers: [String: [@Sendable (PackageState) -> Void]] = [:]

    public init(root: URL, fetch: Fetch? = nil) {
        self.root = root
        self.fetch = fetch ?? { url in
            let (file, response) = try await URLSession.shared.download(from: url)
            if let http = response as? HTTPURLResponse, !(200..<300).contains(http.statusCode) {
                throw Failure.http(http.statusCode)
            }
            return file
        }
    }

    enum Failure: Error, CustomStringConvertible {
        case http(Int)
        case mismatch(String)
        case unpack(String)
        var description: String {
            switch self {
            case .http(let code): "the registry answered \(code)"
            case .mismatch(let file): "\(file) didn't match its pinned size and SHA-256"
            case .unpack(let why): "couldn't unpack: \(why)"
            }
        }
    }

    public nonisolated func folder(for stack: Stack) -> URL {
        root.appending(path: stack.id, directoryHint: .isDirectory).appending(path: String(stack.listHash.prefix(16)), directoryHint: .isDirectory)
    }

    /// The unpacked folder when it is ready, without starting anything.
    public nonisolated func readyFolder(for stack: Stack) -> URL? {
        let folder = folder(for: stack)
        let marker = folder.appending(path: "ready")
        guard let text = try? String(contentsOf: marker, encoding: .utf8), text.trimmingCharacters(in: .whitespacesAndNewlines) == stack.listHash
        else { return nil }
        return folder
    }

    /// Where the stack's packages stand now.
    public func state(of stack: Stack) -> PackageState {
        if let folder = readyFolder(for: stack) { return .ready(folder) }
        if let known = states[stack.listHash] { return known }
        return .missing(bytes: stack.totalBytes)
    }

    /// The unpacked folder, fetching what isn't here first. `progress` hears every change while this call waits.
    public func provide(_ stack: Stack, progress: (@Sendable (PackageState) -> Void)? = nil) async throws -> URL {
        if let folder = readyFolder(for: stack) { return folder }
        let key = stack.listHash
        if let progress { observers[key, default: []].append(progress) }
        let task: Task<URL, Error>
        if let running = inFlight[key] {
            task = running
        } else {
            task = Task { try await self.fetchAndUnpack(stack) }
            inFlight[key] = task
        }
        do {
            let folder = try await task.value
            finish(key, .ready(folder))
            return folder
        } catch {
            finish(key, .failed(Self.plain(error)))
            throw error
        }
    }

    private func finish(_ key: String, _ state: PackageState) {
        inFlight[key] = nil
        report(key, state)
        observers[key] = nil
        if case .ready = state { states[key] = nil }
    }

    private func report(_ key: String, _ state: PackageState) {
        states[key] = state
        for observer in observers[key] ?? [] { observer(state) }
    }

    static func plain(_ error: Error) -> String {
        if let failure = error as? Failure { return failure.description }
        if (error as? URLError) != nil { return "The download didn't finish: check the internet connection and try again." }
        return "\(error)"
    }

    private func fetchAndUnpack(_ stack: Stack) async throws -> URL {
        let key = stack.listHash
        let fm = FileManager.default
        let downloads = root.appending(path: "downloads", directoryHint: .isDirectory)
        try fm.createDirectory(at: downloads, withIntermediateDirectories: true)
        let total = stack.totalBytes
        report(key, .downloading(received: 0, total: total))

        // Fetch what isn't already checked in the downloads folder, a few at a time.
        var received: Int64 = 0
        var missing: [Stack.Package] = []
        for package in stack.packages {
            if Self.checked(Self.download(package, in: downloads), package) { received += package.size } else { missing.append(package) }
        }
        report(key, .downloading(received: received, total: total))
        let fetch = self.fetch
        try await withThrowingTaskGroup(of: Int64.self) { group in
            var next = 0
            func start() {
                guard next < missing.count else { return }
                let package = missing[next]
                next += 1
                group.addTask { try await Self.fetchOne(package, into: downloads, fetch: fetch) }
            }
            for _ in 0..<parallel { start() }
            while let bytes = try await group.next() {
                received += bytes
                report(key, .downloading(received: received, total: total))
                start()
            }
        }

        // Unpack into a staging folder of this call's own, then move it into place.
        let folder = folder(for: stack)
        try fm.createDirectory(at: folder.deletingLastPathComponent(), withIntermediateDirectories: true)
        let staging = folder.deletingLastPathComponent().appending(path: ".partial-\(UUID().uuidString)", directoryHint: .isDirectory)
        defer { try? fm.removeItem(at: staging) }
        try fm.createDirectory(at: staging, withIntermediateDirectories: true)
        // Parents before the packages nested in them.
        let ordered = stack.packages.sorted { ($0.path ?? "").count < ($1.path ?? "").count }
        for package in ordered {
            try await Self.unpack(package, file: Self.download(package, in: downloads), language: stack.language, into: staging)
        }
        try Data(key.utf8).write(to: staging.appending(path: "ready"))
        if let ready = readyFolder(for: stack) { return ready }
        try? fm.removeItem(at: folder)
        do {
            try fm.moveItem(at: staging, to: folder)
        } catch {
            // Another process moved its own copy in first.
            if let ready = readyFolder(for: stack) { return ready }
            throw error
        }
        Self.prune(around: folder)
        return folder
    }

    /// Removes the stack's folders for older lists, leaving another process's staging folders alone.
    static func prune(around folder: URL) {
        let parent = folder.deletingLastPathComponent()
        for name in (try? FileManager.default.contentsOfDirectory(atPath: parent.path)) ?? []
        where name != folder.lastPathComponent && !name.hasPrefix(".") {
            try? FileManager.default.removeItem(at: parent.appending(path: name))
        }
    }

    static func download(_ package: Stack.Package, in downloads: URL) -> URL {
        downloads.appending(path: "\(package.sha256.prefix(16))-\(package.file)")
    }

    /// Whether a downloaded file is the pinned one.
    static func checked(_ file: URL, _ package: Stack.Package) -> Bool {
        guard let data = try? Data(contentsOf: file, options: .mappedIfSafe), Int64(data.count) == package.size else { return false }
        return SHA256.hash(data: data).map { String(format: "%02x", $0) }.joined() == package.sha256
    }

    /// Fetches one package into the downloads folder, tried three times, and returns its size.
    private static func fetchOne(_ package: Stack.Package, into downloads: URL, fetch: Fetch) async throws -> Int64 {
        guard let url = URL(string: package.upstream) else { throw Failure.mismatch(package.file) }
        let target = download(package, in: downloads)
        var lastError: Error = Failure.mismatch(package.file)
        for _ in 0..<3 {
            try Task.checkCancellation()
            do {
                let temporary = try await fetch(url)
                // Moved beside the target first: a temporary file may be on another volume.
                let partial = downloads.appending(path: ".\(UUID().uuidString).partial")
                try FileManager.default.moveItem(at: temporary, to: partial)
                guard checked(partial, package) else {
                    try? FileManager.default.removeItem(at: partial)
                    lastError = Failure.mismatch(package.file)
                    continue
                }
                try? FileManager.default.removeItem(at: target)
                do {
                    try FileManager.default.moveItem(at: partial, to: target)
                } catch {
                    // Another process put the same file there first.
                    try? FileManager.default.removeItem(at: partial)
                    guard checked(target, package) else { throw error }
                }
                return package.size
            } catch {
                lastError = error
            }
        }
        throw lastError
    }

    static func unpack(_ package: Stack.Package, file: URL, language: CodeLanguage, into staging: URL) async throws {
        let fm = FileManager.default
        switch language {
        case .java:
            let jars = staging.appending(path: "jars", directoryHint: .isDirectory)
            try fm.createDirectory(at: jars, withIntermediateDirectories: true)
            try fm.copyItem(at: file, to: jars.appending(path: package.file))
        case .python:
            let site = staging.appending(path: "site", directoryHint: .isDirectory)
            try fm.createDirectory(at: site, withIntermediateDirectories: true)
            try await tool("/usr/bin/ditto", ["-x", "-k", file.path, site.path])
        default:
            guard let path = package.path else { throw Failure.unpack("\(package.name) has no path") }
            let work = staging.appending(path: ".unpack-\(UUID().uuidString)", directoryHint: .isDirectory)
            try fm.createDirectory(at: work, withIntermediateDirectories: true)
            defer { try? fm.removeItem(at: work) }
            try await tool("/usr/bin/tar", ["-xzf", file.path, "-C", work.path])
            // The tarball's one top folder ("package", or another name) is the package.
            let top = try fm.contentsOfDirectory(at: work, includingPropertiesForKeys: nil)
            guard top.count == 1 else { throw Failure.unpack("\(package.file) has \(top.count) top folders") }
            let target = staging.appending(path: path, directoryHint: .isDirectory)
            try fm.createDirectory(at: target.deletingLastPathComponent(), withIntermediateDirectories: true)
            if fm.fileExists(atPath: target.path) {
                // A package nested in this one was unpacked first.
                for entry in try fm.contentsOfDirectory(at: top[0], includingPropertiesForKeys: nil)
                where !fm.fileExists(atPath: target.appending(path: entry.lastPathComponent).path) {
                    try fm.moveItem(at: entry, to: target.appending(path: entry.lastPathComponent))
                }
            } else {
                try fm.moveItem(at: top[0], to: target)
            }
        }
    }

    /// Runs a system tool (ditto, tar) on a file this store checked, outside the sandbox.
    private static func tool(_ executable: String, _ arguments: [String]) async throws {
        let log = FileManager.default.temporaryDirectory.appending(path: "opengrind-unpack-\(UUID().uuidString).log")
        defer { try? FileManager.default.removeItem(at: log) }
        let child = try ChildProcess.spawn(ChildProcess.Launch(
            executable: executable, arguments: arguments, environment: ["PATH": "/usr/bin:/bin", "LANG": "en_US.UTF-8"],
            directory: FileManager.default.temporaryDirectory.path, stdoutPath: log.path, stderrPath: nil))
        let termination = await supervise(child, Watch(deadline: .now + .seconds(300)))
        guard termination == .finished(.exited(0)) else {
            let output = (try? String(contentsOf: log, encoding: .utf8)) ?? ""
            throw Failure.unpack("\(URL(fileURLWithPath: executable).lastPathComponent): \(output.prefix(500))")
        }
    }
}
