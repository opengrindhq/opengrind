import Foundation
import OpenGrindCore

/// Turns compiler output into what a candidate (and the interviewer model) should read:
/// errors only, at most a few, located by the candidate's own line numbers. The
/// candidate's code is compiled as its own file, so its line numbers need no mapping;
/// errors inside generated harness code are rewritten without harness locations.
/// `projectFiles` are the candidate's files: an error in one but the entry names it.
enum CompileDiagnostics {
    static let maxErrors = 3

    /// "Line" for the entry file, "models/spot.cpp line" for another file of the project, nil for anything else.
    static func location(of file: String, sourceFile: String, projectFiles: Set<String>) -> String? {
        if file == sourceFile { return "Line" }
        return projectFiles.contains(file) ? "\(file) line" : nil
    }

    /// Compilers print paths as they reached them (`./models/a.hpp`, `models/../a.hpp`); project files are keyed without that.
    static func normalized(_ path: String) -> String {
        var parts: [Substring] = []
        for part in path.split(separator: "/", omittingEmptySubsequences: false) where part != "." {
            if part == "..", let last = parts.last, last != ".." { parts.removeLast() } else { parts.append(part) }
        }
        return parts.joined(separator: "/")
    }

    private struct Block {
        var file: String
        var line: Int
        var severity: String
        var message: String
        var context: [String] = []
    }

    // MARK: clang

    private static let clangHeader = try! NSRegularExpression(
        pattern: #"^(?:\./)?([^:\s][^:]*):(\d+):(?:\d+:)? (fatal error|error|warning|note): (.*)$"#)

    static func clang(_ output: String, sourceFile: String, projectFiles: Set<String> = []) -> String {
        var blocks: [Block] = []
        var loose: [String] = []
        for line in output.components(separatedBy: "\n") {
            if let m = match(clangHeader, line) {
                blocks.append(Block(file: normalized(m[1]), line: Int(m[2]) ?? 0, severity: m[3], message: m[4]))
            } else if line.hasPrefix("In file included from") || line.range(of: #"^\d+ (error|warning)s? generated\.$"#, options: .regularExpression) != nil || line.isEmpty {
                continue
            } else if !blocks.isEmpty, line.hasPrefix(" ") {
                blocks[blocks.count - 1].context.append(line)
            } else {
                loose.append(line)
            }
        }

        // Group each error with the notes that follow it.
        var groups: [[Block]] = []
        for block in blocks where block.severity != "warning" {
            if block.severity == "note" {
                if !groups.isEmpty { groups[groups.count - 1].append(block) }
            } else {
                groups.append([block])
            }
        }
        guard !groups.isEmpty else {
            // Linker errors ("Undefined symbols…") have no file:line header.
            return loose.suffix(15).joined(separator: "\n").trimmingCharacters(in: .whitespacesAndNewlines)
        }

        var lines: [String] = []
        for group in groups.prefix(maxErrors) {
            lines += describeClangGroup(group, sourceFile: sourceFile, projectFiles: projectFiles)
        }
        if groups.count > maxErrors { lines.append("(\(groups.count - maxErrors) more errors)") }
        return lines.joined(separator: "\n")
    }

    private static func describeClangGroup(_ group: [Block], sourceFile: String, projectFiles: Set<String>) -> [String] {
        let error = group[0]
        let everything = group.map { $0.message }.joined(separator: "\n")
        if let unsupported = firstCapture(#"opengrind::Conv<(.+?)>'"#, in: everything) {
            return ["error: the test harness can't pass or return a value of type \(unsupported). "
                + "Use int, long long, double, bool, char, string, vector<...>, ListNode* or TreeNode*."]
        }
        if let place = location(of: error.file, sourceFile: sourceFile, projectFiles: projectFiles) {
            var lines = ["\(place) \(error.line): \(error.severity): \(error.message)"] + error.context
            if error.message.contains("redefinition of 'ListNode'") || error.message.contains("redefinition of 'TreeNode'") {
                lines.append("(ListNode and TreeNode are already defined for you; remove your definition.)")
            }
            return lines
        }
        // An error in generated code: say what is wrong without a harness location, and keep
        // the notes that point into the candidate's file ("candidate function not viable").
        var lines = ["error: \(error.message)"]
        if error.message.hasPrefix("no member named") {
            lines[0] += " (the tests call this method; check its name)"
        }
        for note in group.dropFirst() {
            if let place = location(of: note.file, sourceFile: sourceFile, projectFiles: projectFiles) {
                lines.append("\(place) \(note.line): note: \(note.message)")
            }
        }
        return lines
    }

    // MARK: javac

    private static let javacHeader = try! NSRegularExpression(pattern: #"^([^:\s]+\.java):(\d+): (error|warning): (.*)$"#)

    static func javac(_ output: String, sourceFile: String, projectFiles: Set<String> = []) -> String {
        var blocks: [Block] = []
        for line in output.components(separatedBy: "\n") {
            if let m = match(javacHeader, line) {
                blocks.append(Block(file: m[1], line: Int(m[2]) ?? 0, severity: m[3], message: m[4]))
            } else if line.hasPrefix("Note:") || line.range(of: #"^\d+ (error|warning)s?$"#, options: .regularExpression) != nil || line.isEmpty {
                continue
            } else if !blocks.isEmpty {
                blocks[blocks.count - 1].context.append(line)
            }
        }
        let errors = blocks.filter { $0.severity == "error" }
        guard !errors.isEmpty else { return output.trimmingCharacters(in: .whitespacesAndNewlines) }
        var lines: [String] = []
        for error in errors.prefix(maxErrors) {
            if let place = location(of: error.file, sourceFile: sourceFile, projectFiles: projectFiles) {
                lines.append("\(place) \(error.line): error: \(error.message)")
                lines += error.context
            } else {
                // Harness or support file: the code excerpt is not the candidate's, the
                // symbol/location details still help.
                lines.append("error: \(error.message)")
                lines += error.context.filter { $0.hasPrefix("  ") && $0.contains(":") }
            }
        }
        if errors.count > maxErrors { lines.append("(\(errors.count - maxErrors) more errors)") }
        return lines.joined(separator: "\n")
    }

    // MARK: helpers

    private static func match(_ regex: NSRegularExpression, _ line: String) -> [String]? {
        let range = NSRange(line.startIndex..., in: line)
        guard let m = regex.firstMatch(in: line, range: range) else { return nil }
        return (0..<m.numberOfRanges).map { i in
            Range(m.range(at: i), in: line).map { String(line[$0]) } ?? ""
        }
    }

    static func firstCapture(_ pattern: String, in text: String) -> String? {
        guard let regex = try? NSRegularExpression(pattern: pattern),
              let m = regex.firstMatch(in: text, range: NSRange(text.startIndex..., in: text)),
              m.numberOfRanges > 1, let range = Range(m.range(at: 1), in: text)
        else { return nil }
        return String(text[range])
    }
}

/// Explains a harness process that died in the middle of a test.
enum CrashDiagnostics {
    enum Kind: Equatable { case crash, timeout, memory }

    /// `captured` is what the test printed (for C++ that includes libc++'s abort message);
    /// `stderr` is the tail of the process's own stderr; `sanitizerLog` is UBSan's report.
    static func explain(_ exit: ChildProcess.Exit, language: CodeLanguage, captured: String, stderr: String,
                        sanitizerLog: String = "", sourceFile: String, projectFiles: Set<String> = []) -> (message: String, kind: Kind) {
        let text = captured + "\n" + stderr
        if language == .cpp {
            if let ub = CompileDiagnostics.firstCapture(#"(?m)^(?:\./)?(\S+:\d+:\d+: runtime error: .+)$"#, in: sanitizerLog + "\n" + text) {
                return (undefinedBehaviour(ub, sourceFile: sourceFile, projectFiles: projectFiles), .crash)
            }
            if sanitizerLog.contains("UndefinedBehaviorSanitizer: stack-overflow") {
                return ("Stack overflow: the recursion is too deep, or never stops", .crash)
            }
            if let address = CompileDiagnostics.firstCapture(#"UndefinedBehaviorSanitizer: (?:SEGV|BUS) on unknown address (0x[0-9a-f]+)"#, in: sanitizerLog) {
                if sanitizerLog.contains("address points to the zero page") {
                    return ("Segmentation fault: a null pointer was dereferenced (address \(address))", .crash)
                }
                return ("Segmentation fault: invalid memory access at \(address) (a dangling pointer, or an index out of bounds)", .crash)
            }
            if let check = CompileDiagnostics.firstCapture(#"libc\+\+ Hardening assertion .*? failed: (.+)"#, in: text) {
                return ("Runtime error: \(check.trimmingCharacters(in: .whitespaces))", .crash)
            }
            if let uncaught = CompileDiagnostics.firstCapture(#"terminating due to (uncaught exception of type .+)"#, in: text) {
                return ("Runtime error: \(uncaught.trimmingCharacters(in: .whitespaces))", .crash)
            }
        }
        if text.contains("JavaScript heap out of memory") { return ("Memory limit exceeded (JavaScript heap out of memory)", .memory) }
        if text.contains("java.lang.OutOfMemoryError") { return ("Memory limit exceeded (OutOfMemoryError)", .memory) }
        if let fatal = CompileDiagnostics.firstCapture(#"(?m)^(Fatal Python error: .+)$"#, in: text) { return (fatal, .crash) }

        switch exit {
        case .signaled(let signal):
            if signal == SIGXCPU { return ("Timed out: used up its CPU time limit", .timeout) }
            return (signalDescription(signal), .crash)
        case .exited(let code):
            let last = stderr.split(separator: "\n").last.map { ": " + $0.trimmingCharacters(in: .whitespaces) } ?? ""
            return ("The program exited with code \(code) in the middle of this test\(last)", .crash)
        case .unknown:
            return ("The program stopped in the middle of this test", .crash)
        }
    }

    /// `solution.cpp:7:14: runtime error: signed integer overflow: …` → `Runtime error: signed integer overflow: … (line 7)`.
    private static func undefinedBehaviour(_ report: String, sourceFile: String, projectFiles: Set<String>) -> String {
        let parts = report.components(separatedBy: ": runtime error: ")
        let location = parts[0].split(separator: ":")
        let message = parts.count > 1 ? parts[1] : report
        if location.count >= 2 {
            let file = CompileDiagnostics.normalized(String(location[0]))
            if file == sourceFile { return "Runtime error: \(message) (line \(location[1]))" }
            if projectFiles.contains(file) { return "Runtime error: \(message) (\(file) line \(location[1]))" }
        }
        return "Runtime error: \(message)"
    }

    static func signalDescription(_ signal: Int32) -> String {
        switch signal {
        case SIGSEGV:
            "Segmentation fault: the code accessed memory it doesn't own (a null or dangling pointer, an index out of bounds, or recursion too deep for the stack)"
        case SIGBUS: "Bus error: invalid memory access"
        case SIGABRT: "Aborted"
        case SIGFPE: "Floating-point exception (integer division by zero?)"
        case SIGILL: "Illegal instruction: a runtime check failed"
        // A libc++ check that failed without its message (opengrind_hardening.hpp prints it).
        case SIGTRAP: "Runtime error: a library check failed (an index out of range, or an empty container read?)"
        case SIGKILL: "Killed by the system (out of memory?)"
        case SIGXFSZ: "Stopped for writing too large a file"
        default: "Crashed with signal \(signal) (\(String(cString: strsignal(signal))))"
        }
    }
}
