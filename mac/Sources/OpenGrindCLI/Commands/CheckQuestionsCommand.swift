import ArgumentParser
import Foundation
import OpenGrindDossier

/// `opengrind check-questions <ids…>|--all`: the catalog tests' rules for each question
/// (`CatalogSafety`), on questions built from source, so a fix is checked in seconds.
struct CheckQuestionsCommand: ParsableCommand {
    static let configuration = CommandConfiguration(
        commandName: "check-questions",
        abstract: "Check catalog questions against the rules the catalog tests apply: invariants, figures, locked phrases, pace.",
        discussion: """
            Builds the questions from catalog/questions with jobs/build/build.py into a temporary folder, \
            then prints each issue as one line, "id: issue". Exits 1 if there is any. Python is $PYTHON, \
            else the nearest .venv above the repository, else python3.

            Examples:
              opengrind check-questions min-stack leap-year
              opengrind check-questions --all
              opengrind check-questions --all --catalog mac/build/catalog
            """)

    @Argument(help: ArgumentHelp("Question ids (DSA or SQL), as separate arguments or in one, split by spaces or commas.", valueName: "id"))
    var arguments: [String] = []

    /// zsh passes an unquoted `$ids` as one argument, so a pasted list is split here.
    var ids: [String] { arguments.flatMap { $0.split { $0 == "," || $0.isWhitespace }.map(String.init) } }

    @Flag(help: "Every DSA and SQL question.")
    var all = false

    @Option(help: ArgumentHelp(
        "The repository to build from. Default: the one holding the current directory, else the one this command was built from.",
        valueName: "dir"))
    var repo: String?

    @Option(help: ArgumentHelp("Check this built catalog instead of building one (for example mac/build/catalog).", valueName: "dir"))
    var catalog: String?

    func validate() throws {
        if all == !ids.isEmpty { throw ValidationError("Give question ids or --all.") }
    }

    func run() throws {
        let started = Date()
        let directory: URL
        var cleanup: Cleanup?
        defer { cleanup?.remove() }
        if let catalog {
            directory = URL(fileURLWithPath: (catalog as NSString).expandingTildeInPath, isDirectory: true)
        } else {
            // `temporaryDirectory` ignores $TMPDIR on this macOS; a whole build is 4.5 GB, so honour it.
            let temporary = ProcessInfo.processInfo.environment["TMPDIR"].map { URL(fileURLWithPath: $0, isDirectory: true) }
                ?? FileManager.default.temporaryDirectory
            let out = temporary.appending(path: "opengrind-check-\(UUID().uuidString)", directoryHint: .isDirectory)
            let repo = try Self.repoRoot(repo)
            let removal = Cleanup(folder: out)
            cleanup = removal
            try Self.build(repo: repo, ids: all ? nil : ids, into: out, cleanup: removal)
            directory = out
        }

        let library = ProblemLibrary(catalogDirectories: [directory])
        let listed = Set(library.list().problems.map(\.id))
        var seen = Set<String>()
        let wanted = all ? listed.sorted() : ids.filter { seen.insert($0).inserted }

        // A question with large tests takes a few hundred MB while it is decoded, and without a
        // pool per question it stays until the worker ends: the whole catalog on 15 workers
        // peaked at 6.9 GB. Six workers with a pool each peak at 1.8 GB and take 80 s.
        let results = Results(count: wanted.count)
        DispatchQueue.concurrentPerform(iterations: min(Self.workers, wanted.count)) { _ in
            while let i = results.next() {
                autoreleasepool {
                    let id = wanted[i]
                    let issues: [String]
                    if !listed.contains(id) {
                        issues = ["isn't a DSA or SQL question in this catalog, so it isn't checked"]
                    } else {
                        do {
                            issues = CatalogSafety.issues(for: try library.load(id: id))
                        } catch {
                            issues = ["doesn't load: \(error.localizedDescription)"]
                        }
                    }
                    results.set(i, issues)
                }
            }
        }

        var count = 0
        var failing = 0
        for (id, issues) in zip(wanted, results.all) where !issues.isEmpty {
            failing += 1
            count += issues.count
            for issue in issues { Terminal.say("\(id): \(issue)") }
        }
        let seconds = String(format: "%.1f", Date().timeIntervalSince(started))
        Terminal.info("checked \(wanted.count) question\(wanted.count == 1 ? "" : "s") in \(seconds) s: "
            + (count == 0 ? "no issues" : "\(count) issue\(count == 1 ? "" : "s") in \(failing) question\(failing == 1 ? "" : "s")"))
        if count > 0 { throw ExitCode.failure }
    }

    static let workers = 6

    private final class Results: @unchecked Sendable {
        private var lines: [[String]]
        private var taken = 0
        private let lock = NSLock()
        init(count: Int) { lines = Array(repeating: [], count: count) }
        /// The next question's index, or nil when every one is taken.
        func next() -> Int? {
            lock.withLock {
                guard taken < lines.count else { return nil }
                taken += 1
                return taken - 1
            }
        }
        func set(_ index: Int, _ value: [String]) { lock.withLock { lines[index] = value } }
        var all: [[String]] { lock.withLock { lines } }
    }

    /// Removes the built folder at the end, and on Ctrl-C or SIGTERM too, stopping the build
    /// first: an interrupted `--all` would otherwise leave 4.5 GB behind.
    final class Cleanup: @unchecked Sendable {
        let folder: URL
        private let lock = NSLock()
        private var build: Process?
        private var sources: [DispatchSourceSignal] = []

        init(folder: URL) {
            self.folder = folder
            for number in [SIGINT, SIGTERM] {
                signal(number, SIG_IGN)
                let source = DispatchSource.makeSignalSource(signal: number, queue: .global())
                source.setEventHandler { [self] in
                    // The build may have inherited the ignored signals, so it is killed outright.
                    if let build = lock.withLock({ build }), build.isRunning {
                        kill(build.processIdentifier, SIGKILL)
                        build.waitUntilExit()
                    }
                    remove()
                    Darwin.exit(130)
                }
                source.resume()
                sources.append(source)
            }
        }

        func running(_ process: Process?) { lock.withLock { build = process } }

        func remove() { try? FileManager.default.removeItem(at: folder) }
    }

    // MARK: - Building

    /// The first folder holding `jobs/build/build.py`: `--repo`, else up from the current
    /// directory, else up from this source file.
    static func repoRoot(_ given: String?) throws -> URL {
        func isRepo(_ url: URL) -> Bool {
            FileManager.default.fileExists(atPath: url.appending(path: "jobs/build/build.py").path)
                && FileManager.default.fileExists(atPath: url.appending(path: "catalog/questions").path)
        }
        if let given {
            let url = URL(fileURLWithPath: (given as NSString).expandingTildeInPath, isDirectory: true)
            guard isRepo(url) else { throw ValidationError("\(url.path) has no jobs/build/build.py and catalog/questions.") }
            return url
        }
        for start in [URL(fileURLWithPath: FileManager.default.currentDirectoryPath, isDirectory: true), URL(fileURLWithPath: #filePath)] {
            var dir = start.standardizedFileURL
            while dir.path != "/" {
                if isRepo(dir) { return dir }
                dir = dir.deletingLastPathComponent()
            }
        }
        throw ValidationError("No repository found above the current directory; pass --repo.")
    }

    /// `$PYTHON`, else the nearest `.venv` at or above the repository (a worktree sits inside the
    /// main checkout, which has the venv), else `python3` on the PATH.
    static func python(repo: URL) -> (executable: URL, arguments: [String]) {
        if let given = ProcessInfo.processInfo.environment["PYTHON"], !given.isEmpty {
            return (URL(fileURLWithPath: given), [])
        }
        var dir = repo.standardizedFileURL
        while dir.path != "/" {
            let venv = dir.appending(path: ".venv/bin/python")
            if FileManager.default.isExecutableFile(atPath: venv.path) { return (venv, []) }
            dir = dir.deletingLastPathComponent()
        }
        return (URL(fileURLWithPath: "/usr/bin/env"), ["python3"])
    }

    /// Runs `jobs/build/build.py` into `out`, for just `ids` when given. Its output is shown only if it fails.
    static func build(repo: URL, ids: [String]?, into out: URL, cleanup: Cleanup) throws {
        let (executable, prefix) = python(repo: repo)
        let process = Process()
        process.executableURL = executable
        process.arguments = prefix + [repo.appending(path: "jobs/build/build.py").path, out.path] + (ids.map { ["--ids=" + $0.joined(separator: ",")] } ?? [])
        process.currentDirectoryURL = repo
        var environment = ProcessInfo.processInfo.environment
        environment["PYTHONDONTWRITEBYTECODE"] = "1"
        process.environment = environment
        let pipe = Pipe()
        process.standardOutput = pipe
        process.standardError = pipe
        cleanup.running(process)
        try process.run()
        let output = pipe.fileHandleForReading.readDataToEndOfFile()
        process.waitUntilExit()
        cleanup.running(nil)
        guard process.terminationStatus == 0 else {
            Terminal.info(String(decoding: output, as: UTF8.self))
            Terminal.warn("the catalog build failed (exit \(process.terminationStatus)); nothing was checked.")
            throw ExitCode(2)
        }
    }
}
