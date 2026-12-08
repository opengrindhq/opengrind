import Darwin
import Foundation

/// Output helpers. Results go to stdout; progress, warnings and errors to stderr, so
/// `opengrind problems list > file` and pipes get only the results.
enum Terminal {
    /// Whether stdout is a terminal (colour and live status lines only then).
    static let isInteractive = isatty(STDOUT_FILENO) == 1
    static let stderrIsInteractive = isatty(STDERR_FILENO) == 1

    static func say(_ text: String) {
        print(text)
        fflush(stdout)
    }

    static func info(_ text: String) {
        FileHandle.standardError.write(Data((text + "\n").utf8))
    }

    static func warn(_ text: String) {
        info(stderrIsInteractive ? "\u{1B}[33mwarning:\u{1B}[0m \(text)" : "warning: \(text)")
    }

    static func dim(_ text: String) -> String {
        isInteractive ? "\u{1B}[2m\(text)\u{1B}[0m" : text
    }

    static func bold(_ text: String) -> String {
        isInteractive ? "\u{1B}[1m\(text)\u{1B}[0m" : text
    }

    /// Reads one line from stdin without echoing it when stdin is a terminal (for API keys).
    /// When stdin is a pipe (`pbpaste | opengrind keys set`) it just reads the first line.
    static func readSecretLine(prompt: String) -> String? {
        guard isatty(STDIN_FILENO) == 1 else { return readLine(strippingNewline: true) }
        FileHandle.standardError.write(Data(prompt.utf8))
        var original = termios()
        tcgetattr(STDIN_FILENO, &original)
        var silent = original
        silent.c_lflag &= ~tcflag_t(ECHO)
        tcsetattr(STDIN_FILENO, TCSAFLUSH, &silent)
        defer {
            tcsetattr(STDIN_FILENO, TCSAFLUSH, &original)
            FileHandle.standardError.write(Data("\n".utf8))
        }
        return readLine(strippingNewline: true)
    }

    /// Seconds as `m:ss`.
    static func clock(_ seconds: TimeInterval) -> String {
        let total = Int(max(0, seconds).rounded(.down))
        return String(format: "%d:%02d", total / 60, total % 60)
    }

    /// Milliseconds with no decimals, or "—".
    static func ms(_ seconds: TimeInterval?) -> String {
        guard let seconds else { return "—" }
        let ms = (seconds * 1000).rounded()
        return String(format: "%.0f ms", ms == 0 ? 0 : ms)  // never "-0 ms"
    }

    /// A plain text table with columns padded to their widest cell.
    static func table(_ header: [String], _ rows: [[String]]) -> String {
        let all = [header] + rows
        let columns = all.map(\.count).max() ?? 0
        let widths = (0..<columns).map { column in all.map { $0.indices.contains(column) ? $0[column].count : 0 }.max() ?? 0 }
        func line(_ cells: [String]) -> String {
            cells.enumerated().map { $1.padding(toLength: widths[$0], withPad: " ", startingAt: 0) }
                .joined(separator: "  ").trimmingCharacters(in: .whitespaces)
        }
        let rule = widths.map { String(repeating: "-", count: $0) }.joined(separator: "  ")
        return ([line(header), rule] + rows.map(line)).joined(separator: "\n")
    }
}

/// Median and other order statistics for latency tables.
enum Stats {
    static func median(_ values: [Double]) -> Double? { percentile(values, 0.5) }

    /// Nearest-rank percentile.
    static func percentile(_ values: [Double], _ p: Double) -> Double? {
        let sorted = values.sorted()
        guard !sorted.isEmpty else { return nil }
        let rank = Int((p * Double(sorted.count)).rounded(.up))
        return sorted[min(max(rank, 1), sorted.count) - 1]
    }
}
