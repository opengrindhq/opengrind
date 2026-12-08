import CryptoKit
import Darwin
import Foundation

/// The C++ harness runtime, compiled once and reused: a precompiled header for
/// opengrind_runtime.hpp (with opengrind_hardening.hpp, which it includes) and an object file
/// for opengrind_runtime.cpp.
///
/// Measured on an M5 Pro: a solution compiles and links in ~1.35 s from scratch, of which
/// ~0.9 s is parsing the standard headers and ~0.4 s optimising the runtime's own code.
/// With both cached a whole C++ run takes ~0.4 s. Building the cache costs ~1 s, once.
///
/// Entries are keyed by everything that affects the output (compiler, SDK, flags, the
/// runtime's source), so an Xcode update or a harness change gets a fresh entry; older
/// entries are deleted when a new one is built.
actor CppRuntimeCache {
    struct Artifacts: Sendable, Equatable {
        var directory: String
        var pch: String { directory + "/opengrind_runtime.pch" }
        var object: String { directory + "/opengrind_runtime.o" }
    }

    static let shared = CppRuntimeCache()

    private var inFlight: [String: Task<Artifacts?, Never>] = [:]

    /// The cached runtime for this toolchain, built now if missing. Nil if it can't be built,
    /// in which case the runner compiles the runtime from source with each solution.
    /// `flags` replaces the runner's own (the C++ recorder's debug build); give each set of flags its own `root`.
    func artifacts(for toolchain: Toolchain, under root: URL, launcher: Launcher, flags: [String]? = nil) async -> Artifacts? {
        guard let header = try? HarnessFiles.text("opengrind_runtime.hpp"),
              let hardening = try? HarnessFiles.text("opengrind_hardening.hpp"),
              let source = try? HarnessFiles.text("opengrind_runtime.cpp") else { return nil }
        let flags = flags ?? CppAdapter.flags(sysroot: toolchain.sysroot)
        let key = Self.key([toolchain.executable, toolchain.version, toolchain.sysroot ?? "", flags.joined(separator: " "), header, hardening, source])
        let directory = root.appendingPathComponent(key, isDirectory: true)
        if let ready = Self.existing(at: directory) { return ready }
        // Keyed by the entry's path: runners configured with different cache directories
        // must not share a build.
        if let task = inFlight[directory.path] { return await task.value }
        let task = Task {
            await Self.build(in: directory, header: header, hardening: hardening, source: source, toolchain: toolchain, flags: flags, launcher: launcher)
        }
        inFlight[directory.path] = task
        let artifacts = await task.value
        inFlight[directory.path] = nil
        return artifacts
    }

    /// Drops an entry that failed to compile against, so the next run rebuilds it.
    func invalidate(_ artifacts: Artifacts) {
        try? FileManager.default.removeItem(atPath: artifacts.directory)
    }

    private static func existing(at directory: URL) -> Artifacts? {
        guard let real = realpath(directory.path, nil) else { return nil }
        defer { free(real) }
        let artifacts = Artifacts(directory: String(cString: real))
        let fm = FileManager.default
        return fm.fileExists(atPath: artifacts.pch) && fm.fileExists(atPath: artifacts.object) ? artifacts : nil
    }

    private static func build(in directory: URL, header: String, hardening: String, source: String, toolchain: Toolchain, flags: [String],
                              launcher: Launcher) async -> Artifacts? {
        do {
            try FileManager.default.createDirectory(at: directory, withIntermediateDirectories: true)
        } catch {
            return nil
        }
        guard let real = realpath(directory.path, nil) else { return nil }
        let workspace = Workspace(path: String(cString: real))
        free(real)
        // The precompiled header records the path, size and mtime of each header it read and
        // refuses to load if they change, so the headers are written once and never overwritten.
        guard writeOnce(header, to: workspace.file("opengrind_runtime.hpp")),
              writeOnce(hardening, to: workspace.file("opengrind_hardening.hpp")),
              writeOnce(source, to: workspace.file("opengrind_runtime.cpp")) else { return nil }

        let id = UUID().uuidString
        let pch = "opengrind_runtime.pch.\(id)", object = "opengrind_runtime.o.\(id)"
        async let headerBuild = launcher.runToCompletion(
            Command(executable: toolchain.executable, arguments: flags + ["-x", "c++-header", "-o", pch, "opengrind_runtime.hpp"]),
            in: workspace, allowProcessCreation: true, timeout: .seconds(60), memoryLimitMB: 4096, log: "pch-\(id).log")
        async let objectBuild = launcher.runToCompletion(
            Command(executable: toolchain.executable, arguments: flags + ["-c", "-o", object, "opengrind_runtime.cpp"]),
            in: workspace, allowProcessCreation: true, timeout: .seconds(60), memoryLimitMB: 4096, log: "object-\(id).log")
        let (headerResult, objectResult) = await (headerBuild, objectBuild)
        defer {
            for name in [pch, object, "pch-\(id).log", "object-\(id).log"] { try? FileManager.default.removeItem(atPath: workspace.file(name)) }
        }
        guard headerResult == .finished(.exited(0)), objectResult == .finished(.exited(0)) else { return nil }

        let artifacts = Artifacts(directory: workspace.path)
        // rename(2) is atomic: a concurrent build of the same entry just replaces an
        // identical file. The object goes first because readiness checks for both.
        guard rename(workspace.file(object), artifacts.object) == 0, rename(workspace.file(pch), artifacts.pch) == 0 else { return nil }
        removeSiblings(of: directory)
        return artifacts
    }

    /// Creates the file unless it exists; never replaces it. A temporary file plus link(2)
    /// makes the content complete before the name appears.
    private static func writeOnce(_ text: String, to path: String) -> Bool {
        if FileManager.default.fileExists(atPath: path) { return true }
        let temporary = path + ".\(UUID().uuidString)"
        guard FileManager.default.createFile(atPath: temporary, contents: Data(text.utf8)) else { return false }
        defer { unlink(temporary) }
        return link(temporary, path) == 0 || errno == EEXIST
    }

    private static func removeSiblings(of directory: URL) {
        let parent = directory.deletingLastPathComponent()
        let entries = (try? FileManager.default.contentsOfDirectory(atPath: parent.path)) ?? []
        for entry in entries where entry != directory.lastPathComponent {
            try? FileManager.default.removeItem(at: parent.appendingPathComponent(entry))
        }
    }

    private static func key(_ parts: [String]) -> String {
        let digest = SHA256.hash(data: Data(parts.joined(separator: "\u{0}").utf8))
        return digest.prefix(10).map { String(format: "%02x", $0) }.joined()
    }
}
