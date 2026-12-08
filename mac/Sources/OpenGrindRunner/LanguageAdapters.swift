import Darwin
import Foundation
import OpenGrindCore

/// A program to start: the harness, a compiler, the checker.
struct Command: Sendable {
    var executable: String
    var arguments: [String]
    var environment: [String: String] = [:]
}

/// Process limits that shape a command line (Java's heap, Node's stack and heap).
struct RuntimeLimits: Sendable {
    var memoryLimitMB: Int
    var stackKB: Int
}

/// What differs between languages: the files written, how they are compiled and run,
/// and how compiler output is cleaned up.
protocol LanguageAdapter: Sendable {
    /// The code being run.
    var project: BuildProject { get }
    /// Memory the runtime itself needs on top of the candidate's allowance.
    var runtimeOverheadMB: Int { get }
    /// The file the harness captures a test's output into, if it is a file (C++).
    var captureFile: String? { get }
    /// Writes the project and the harness. Safe to run twice in one workspace: the C++ cache fallback does.
    func prepare(signature: Signature, in workspace: Workspace) throws
    /// Nil for interpreted languages.
    func compileCommand(in workspace: Workspace) -> Command?
    /// The harness invocation without its three protocol arguments.
    func runCommand(in workspace: Workspace, limits: RuntimeLimits) -> Command
    func cleanCompilerOutput(_ output: String) -> String
    /// Runtime diagnostics written outside stdout/stderr (C++ sanitizer reports), consumed
    /// after the harness dies.
    func crashLog(in workspace: Workspace) -> String
}

extension LanguageAdapter {
    /// The harness loads this file; diagnostics and stack traces in it read as plain line numbers.
    var sourceFile: String { project.entry }
    var captureFile: String? { nil }
    /// Project files first, so a harness file can never be the one that survives.
    func writeProject(to workspace: Workspace, firstLine: String = "") throws {
        for path in project.files.keys.sorted() {
            try workspace.write(projectFile: path, firstLine + (project.files[path] ?? ""), of: project)
        }
    }
    func compileCommand(in workspace: Workspace) -> Command? { nil }
    func cleanCompilerOutput(_ output: String) -> String { output }
    func crashLog(in workspace: Workspace) -> String { "" }
}

enum LanguageAdapters {
    static func make(for toolchain: Toolchain, project: BuildProject, cppRuntime: CppRuntimeCache.Artifacts?) -> any LanguageAdapter {
        switch toolchain.language {
        case .python: PythonAdapter(toolchain: toolchain, project: project)
        case .javascript: JavaScriptAdapter(toolchain: toolchain, project: project)
        case .java: JavaAdapter(toolchain: toolchain, project: project)
        case .cpp: CppAdapter(toolchain: toolchain, project: project, cachedRuntime: cppRuntime)
        // A SQL answer is judged by SQLiteJudge in this process; no toolchain has this language.
        case .sql: preconditionFailure("SQL has no toolchain; LocalCodeRunner hands it to SQLiteJudge")
        }
    }
}

/// The harness templates in Resources/Harness.
enum HarnessFiles {
    struct Missing: Error, CustomStringConvertible {
        var name: String
        var description: String { "the runner's bundled harness file \(name) is missing" }
    }

    static func text(_ name: String) throws -> String {
        guard let url = Bundle.module.url(forResource: name, withExtension: nil, subdirectory: "Harness") else {
            throw Missing(name: name)
        }
        return try String(contentsOf: url, encoding: .utf8)
    }

    /// A kind's Java classes (`Harness/kinds/<kind>/*.java`), by file name.
    static func javaClasses(for kind: ValueType.Kind) throws -> [(name: String, text: String)] {
        let urls = Bundle.module.urls(forResourcesWithExtension: "java", subdirectory: "Harness/kinds/\(kind.rawValue)") ?? []
        return try urls.sorted { $0.lastPathComponent < $1.lastPathComponent }.map {
            ($0.lastPathComponent, try String(contentsOf: $0, encoding: .utf8))
        }
    }
}

// MARK: - Python

struct PythonAdapter: LanguageAdapter {
    let toolchain: Toolchain
    let project: BuildProject
    let runtimeOverheadMB = 64

    func prepare(signature: Signature, in workspace: Workspace) throws {
        try writeProject(to: workspace)
        try workspace.write("harness.py", HarnessFiles.text("harness.py"))
    }

    func runCommand(in workspace: Workspace, limits: RuntimeLimits) -> Command {
        Command(
            executable: toolchain.executable, arguments: ["-B", workspace.file("harness.py")],
            environment: ["PYTHONDONTWRITEBYTECODE": "1", "PYTHONIOENCODING": "utf-8", "PYTHONHASHSEED": "0"])
    }
}

// MARK: - JavaScript

struct JavaScriptAdapter: LanguageAdapter {
    let toolchain: Toolchain
    let project: BuildProject
    /// V8's baseline plus the native stack a deep recursion touches.
    let runtimeOverheadMB = 160

    func prepare(signature: Signature, in workspace: Workspace) throws {
        try writeProject(to: workspace)
        try workspace.write("harness.js", HarnessFiles.text("harness.js"))
    }

    func runCommand(in workspace: Workspace, limits: RuntimeLimits) -> Command {
        // V8's own stack limit must stay below the thread's real stack, or deep recursion
        // segfaults instead of throwing RangeError. 6 MB of headroom was enough in testing.
        let v8Stack = max(984, limits.stackKB - 6 * 1024)
        return Command(
            executable: toolchain.executable,
            arguments: ["--stack-size=\(v8Stack)", "--max-old-space-size=\(limits.memoryLimitMB)", workspace.file("harness.js")],
            environment: ["NODE_DISABLE_COLORS": "1"])
    }
}

// MARK: - Java

struct JavaAdapter: LanguageAdapter {
    let toolchain: Toolchain
    let project: BuildProject
    /// `-Xmx` limits the heap exactly, so the watchdog is only a backstop here. The JVM
    /// itself is ~21 MB, but unwinding runaway recursion from JIT-compiled frames was
    /// measured at ~460 MB peak for the 64 MB worker stack.
    let runtimeOverheadMB = 512

    /// What online judges usually import implicitly. Prepended on the candidate's first line, without a
    /// newline, so every line number stays the candidate's own.
    static let implicitImports = "import java.util.*; import java.util.function.*; import java.util.stream.*; import java.math.*; "

    private var javaHome: String {
        URL(fileURLWithPath: toolchain.executable).deletingLastPathComponent().deletingLastPathComponent().path
    }

    func prepare(signature: Signature, in workspace: Workspace) throws {
        try writeProject(to: workspace, firstLine: Self.implicitImports)
        try workspace.write("OpenGrindHarness.java", HarnessFiles.text("OpenGrindHarness.java"))
        func declared(_ name: String) -> Bool { project.files.values.contains { Self.declaresClass(name, in: $0) } }
        // Supply ListNode and TreeNode unless the candidate wrote their own.
        for node in ["ListNode", "TreeNode"] where !declared(node) {
            try workspace.write("\(node).java", HarnessFiles.text("\(node).java"))
        }
        // Only the kinds this question uses: several are all called `Node`.
        for kind in signature.kinds {
            for file in try HarnessFiles.javaClasses(for: kind) where !declared(String(file.name.dropLast(5))) {
                try workspace.write(file.name, file.text)
            }
        }
    }

    /// Only a top-level class replaces the harness's: a nested one (an LRU cache's inner
    /// `ListNode`) is `LRUCache.ListNode`, and without the harness's own nothing compiled.
    static func declaresClass(_ name: String, in code: String) -> Bool {
        JavaSource.declaresClass(name, in: code)
    }

    func compileCommand(in workspace: Workspace) -> Command? {
        let sources = (try? FileManager.default.contentsOfDirectory(atPath: workspace.path))?.filter { $0.hasSuffix(".java") }.sorted() ?? []
        return Command(
            executable: toolchain.compiler ?? toolchain.executable,
            // javac is short-lived: C1 only and the serial GC start it faster.
            arguments: ["-J-XX:TieredStopAtLevel=1", "-J-XX:+UseSerialGC", "-J-Xshare:auto",
                        "-encoding", "UTF-8", "-g", "-proc:none", "-implicit:none", "-nowarn", "-Xlint:none",
                        "-Xmaxerrs", "10", "-d", "classes"] + sources,
            environment: ["JAVA_HOME": javaHome])
    }

    func runCommand(in workspace: Workspace, limits: RuntimeLimits) -> Command {
        Command(
            executable: toolchain.executable,
            arguments: ["-XX:+UseSerialGC", "-XX:-UsePerfData", "-Xshare:auto", "-Xmx\(limits.memoryLimitMB)m",
                        "-Djava.io.tmpdir=\(workspace.path)", "-Dfile.encoding=UTF-8", "-Dstdout.encoding=UTF-8",
                        "-cp", workspace.file("classes"), "OpenGrindHarness"],
            environment: ["JAVA_HOME": javaHome])
    }

    func cleanCompilerOutput(_ output: String) -> String {
        CompileDiagnostics.javac(output, sourceFile: sourceFile, projectFiles: Set(project.files.keys))
    }
}

// MARK: - C++

struct CppAdapter: LanguageAdapter {
    let toolchain: Toolchain
    let project: BuildProject
    /// The precompiled runtime, when the cache has one; otherwise the runtime is compiled
    /// from source along with the solution.
    let cachedRuntime: CppRuntimeCache.Artifacts?
    let runtimeOverheadMB = 32
    let captureFile: String? = "case_out.txt"

    /// Every compilation uses exactly these flags: a precompiled header only loads into a
    /// compilation with the same language options.
    static func flags(sysroot: String?) -> [String] {
        var flags = ["-std=c++17", "-O2"]
        if let sysroot { flags += ["-isysroot", sysroot] }
        return flags + [
            // libc++'s extensive hardening checks out-of-bounds indexing and front() on an
            // empty vector; opengrind_hardening.hpp makes a failed check a readable abort.
            // (DEBUG mode prints without it, but checks the whole tree on every map or set
            // erase: 100,000 erases take 10 s.) UBSan does the same for overflow, null member
            // access, bad shifts and division by zero. The common interview bugs, named.
            "-D_LIBCPP_HARDENING_MODE=_LIBCPP_HARDENING_MODE_EXTENSIVE",
            "-fsanitize=undefined", "-fno-sanitize-recover=all",
            // A missing return is undefined behaviour that -O2 turns into a crash; make it
            // the compile error a judge shows instead.
            "-Werror=return-type",
            "-fno-color-diagnostics", "-ferror-limit=10",
        ]
    }

    func prepare(signature: Signature, in workspace: Workspace) throws {
        try writeProject(to: workspace)
        try workspace.write("main.cpp", CppDispatch.mainSource(for: signature))
        if !signature.kinds.isEmpty {
            try workspace.write("opengrind_kinds.hpp", HarnessFiles.text("opengrind_kinds.hpp"))
        }
        if cachedRuntime == nil {
            try workspace.write("opengrind_runtime.hpp", HarnessFiles.text("opengrind_runtime.hpp"))
            try workspace.write("opengrind_hardening.hpp", HarnessFiles.text("opengrind_hardening.hpp"))
            try workspace.write("opengrind_runtime.cpp", HarnessFiles.text("opengrind_runtime.cpp"))
        }
    }

    func compileCommand(in workspace: Workspace) -> Command? {
        // main.cpp includes the entry, so the entry is never compiled on its own.
        let units = project.files.keys.filter { $0.hasSuffix(".cpp") && $0 != project.entry }.sorted()
        // A header can be included by its project path from any folder. -iquote, because plain -I
        // would let a project's math.h replace the C one.
        let search = project.files.count > 1 ? ["-iquote", "."] : []
        let inputs = if let cachedRuntime {
            ["-include-pch", cachedRuntime.pch, "-o", "solution", "main.cpp"] + units + [cachedRuntime.object]
        } else {
            ["-include", "opengrind_runtime.hpp", "-o", "solution", "main.cpp"] + units + ["opengrind_runtime.cpp"]
        }
        return Command(executable: toolchain.executable, arguments: Self.flags(sysroot: toolchain.sysroot) + search + inputs)
    }

    /// True if a failed compilation is the cache's fault (a stale or damaged precompiled
    /// header or object) rather than the candidate's. clang names the .pch only when it
    /// can't load it ("input is not a PCH file", "has been modified since the precompiled
    /// header was built"); errors inside the runtime name the .hpp instead.
    func cacheFailed(_ output: String) -> Bool {
        guard let cachedRuntime else { return false }
        return output.contains(cachedRuntime.pch) || output.contains(cachedRuntime.object)
    }

    func runCommand(in workspace: Workspace, limits: RuntimeLimits) -> Command {
        // Sanitizer reports (including UBSan's own SEGV and stack-overflow reports) go to
        // ubsan.<pid> instead of stderr, which is the candidate's captured output.
        let options = "print_stacktrace=0:dump_registers=0:log_path=\(workspace.file(Self.sanitizerLogPrefix))"
        return Command(executable: workspace.file("solution"), arguments: [], environment: ["UBSAN_OPTIONS": options])
    }

    static let sanitizerLogPrefix = "ubsan"

    /// Reads and removes the sanitizer logs, so a relaunch starts clean.
    func crashLog(in workspace: Workspace) -> String {
        let names = (try? FileManager.default.contentsOfDirectory(atPath: workspace.path))?
            .filter { $0.hasPrefix(Self.sanitizerLogPrefix + ".") } ?? []
        defer { names.forEach { try? FileManager.default.removeItem(atPath: workspace.file($0)) } }
        return names.compactMap { workspace.read($0, limit: 16384) }.joined(separator: "\n")
    }

    func cleanCompilerOutput(_ output: String) -> String {
        CompileDiagnostics.clang(output, sourceFile: sourceFile, projectFiles: Set(project.files.keys))
    }
}

/// Generates main.cpp: the only problem-specific C++ is naming what to call. Argument
/// types come from the candidate's declarations through template deduction, except for
/// design-problem constructors, whose arguments are built from the dossier's types.
enum CppDispatch {
    /// The runtime header arrives through `-include` or `-include-pch`, ahead of this file.
    /// The kinds' definitions come from opengrind_kinds.hpp, one `#define` each, so the precompiled
    /// runtime never defines a `Node`. jobs/verify/runner.py writes the same file.
    static func mainSource(for signature: Signature) -> String {
        let kinds = signature.kinds
        var out = kinds.map { "#define OPENGRIND_KIND_\($0.rawValue.uppercased())\n" }.joined()
        if !kinds.isEmpty { out += "#include \"opengrind_kinds.hpp\"\n" }
        out += """
        #include "solution.cpp"


        """
        switch signature {
        case .function(let f):
            let method = Naming.camelCase(f.name)
            out += """
            static opengrind::Json opengrind_case(const opengrind::Json& args) {
                Solution solution;
                return opengrind::invoke(solution, &Solution::\(method), args, \(f.inPlaceArgument ?? -1));
            }

            """
        case .design(let d):
            let cls = d.className
            // The runtime strips constructor values that aren't passed (a provided global's) first.
            let constructor = d.constructor.filter(\.isPassed)
            let locals = constructor.enumerated().map { i, p in
                "        \(CppTypes.value(p.type)) a\(i) = opengrind::Conv<\(CppTypes.value(p.type))>::from(args[\(i)]);\n"
            }.joined()
            let constructorArgs = constructor.indices.map { "a\($0)" }.joined(separator: ", ")
            let table = d.methods.map { m in
                "        {\"\(m.name)\", [](\(cls)& self, const opengrind::Json& args) { return opengrind::invoke(self, &\(cls)::\(Naming.camelCase(m.name)), args, -1); }},\n"
            }.joined()
            out += """
            static opengrind::Json opengrind_case(const opengrind::Json& test) {
                opengrind::Factory<\(cls)> make = [](const opengrind::Json& args) {
                    opengrind::expect_arity(args, \(constructor.count));
            \(locals)        return opengrind::timed([&] { return std::make_unique<\(cls)>(\(constructorArgs)); });
                };
                opengrind::MethodTable<\(cls)> methods = {
            \(table)    };
                return opengrind::run_design<\(cls)>(test, make, methods);
            }

            """
        }
        out += "int main(int argc, char** argv) { return opengrind::run_main(argc, argv, opengrind_case); }\n"
        return out
    }
}
