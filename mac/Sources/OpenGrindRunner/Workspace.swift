import Darwin
import Foundation
import OpenGrindCore

/// A private directory for one run: candidate code, harness, spec, results, binaries.
struct Workspace: Sendable {
    /// The real path. Sandbox profiles match real paths, and the temporary directory lives
    /// under /var, a symlink to /private/var. `realpath` is used because Foundation's
    /// `resolvingSymlinksInPath` strips the /private prefix back off.
    let path: String

    enum Failure: Error, CustomStringConvertible {
        case cannotCreate(String)
        case unsafePath(String)
        var description: String {
            switch self {
            case .cannotCreate(let path): "could not create a run directory at \(path)"
            case .unsafePath(let problem): "refused to write outside the run directory: \(problem)"
            }
        }
    }

    static func create(in root: URL) throws -> Workspace {
        let directory = root.appendingPathComponent("opengrind-run-\(UUID().uuidString)", isDirectory: true)
        try FileManager.default.createDirectory(at: directory, withIntermediateDirectories: true)
        guard let real = realpath(directory.path, nil) else { throw Failure.cannotCreate(directory.path) }
        defer { free(real) }
        return Workspace(path: String(cString: real))
    }

    func file(_ name: String) -> String { path + "/" + name }

    /// Writes a file at a relative path, making its folders. The path is checked here and not only by the
    /// caller, because every file in a run directory goes through this.
    func write(_ name: String, _ text: String) throws {
        let segments = name.split(separator: "/", omittingEmptySubsequences: false)
        guard !segments.contains(where: { $0.isEmpty || $0 == "." || $0 == ".." || $0.contains("\0") }) else {
            throw Failure.unsafePath(name)
        }
        let target = URL(fileURLWithPath: file(name))
        let parent = target.deletingLastPathComponent()
        if segments.count > 1 {
            try FileManager.default.createDirectory(at: parent, withIntermediateDirectories: true)
        }
        guard let real = realpath(parent.path, nil) else { throw Failure.unsafePath(name) }
        defer { free(real) }
        let resolved = String(cString: real)
        guard resolved == path || resolved.hasPrefix(path + "/") else { throw Failure.unsafePath(name) }
        try Data(text.utf8).write(to: target)
    }

    /// Writes a file of the candidate's project, under the project's own path rules.
    func write(projectFile path: String, _ text: String, of project: BuildProject) throws {
        if let problem = BuildProject.pathProblem(path, language: project.language, entry: project.entry, rules: project.rules) {
            throw Failure.unsafePath(problem)
        }
        try write(path, text)
    }

    /// Up to `limit` bytes of a file, decoded leniently. Nil if the file doesn't exist.
    func read(_ name: String, limit: Int = 1 << 20) -> String? {
        guard let handle = FileHandle(forReadingAtPath: file(name)) else { return nil }
        defer { try? handle.close() }
        let data = (try? handle.read(upToCount: limit)) ?? Data()
        return String(decoding: data, as: UTF8.self)
    }

    /// The last `limit` bytes of a file: crash messages are at the end of stderr.
    func tail(_ name: String, limit: Int = 8192) -> String {
        guard let handle = FileHandle(forReadingAtPath: file(name)) else { return "" }
        defer { try? handle.close() }
        let size = (try? handle.seekToEnd()) ?? 0
        try? handle.seek(toOffset: size > UInt64(limit) ? size - UInt64(limit) : 0)
        return String(decoding: (try? handle.readToEnd()) ?? Data(), as: UTF8.self)
    }

    func remove() {
        try? FileManager.default.removeItem(atPath: path)
    }
}
