import Foundation
import OpenGrindCore

/// The report as Markdown, the same shape as the app's export.
enum ReportMarkdown {
    static func render(_ report: Report, title: String, language: CodeLanguage) -> String {
        var out: [String] = []
        out.append("# Report: \(title)")
        out.append("")
        out.append("**\(report.overall.displayName).** \(report.headline)")
        out.append("")
        out.append("## By dimension")
        for dimension in report.dimensions {
            out.append("")
            out.append("### \(dimension.dimension.rawValue): \(dimension.signal.displayName)")
            out.append("")
            out.append(dimension.summary)
            if report.lacksQuote(dimension) { out.append("\n_\(Report.noQuoteLine)_") }
            for quote in dimension.shownEvidence {
                let minute = quote.minute.map { String(format: "%.0f min", $0) } ?? "—"
                out.append("- \(minute): \"\(quote.quote)\" — \(quote.comment)")
            }
        }
        if !report.wentWell.isEmpty {
            out.append("")
            out.append("## What went well")
            out += report.wentWell.map { "- \($0)" }
        }
        if !report.toWorkOn.isEmpty {
            out.append("")
            out.append("## What to work on")
            out += report.toWorkOn.map { "- \($0)" }
        }
        if !report.timeline.isEmpty {
            out.append("")
            out.append("## Timeline")
            out += report.timeline.map { String(format: "- %.0f min, %@: %@", $0.minute, $0.phase.displayName, $0.event) }
        }
        let solution = report.optimalSolution
        out.append("")
        out.append("## Optimal solution: \(solution.name)")
        out.append("")
        out.append(solution.idea)
        out.append("")
        out.append("Time \(solution.timeComplexity), space \(solution.spaceComplexity).")
        out.append("")
        out.append(solution.explanation)
        out.append("")
        out.append("```\(fence(language))")
        out.append(solution.code.trimmingCharacters(in: .newlines))
        out.append("```")
        out.append("")
        out.append("Compared with the candidate's: \(solution.comparedToCandidate)")
        return out.joined(separator: "\n") + "\n"
    }

    static func fence(_ language: CodeLanguage) -> String {
        switch language {
        case .python: "python"
        case .cpp: "cpp"
        case .java: "java"
        case .javascript: "javascript"
        case .sql: "sql"
        }
    }
}

/// A readable transcript: who said what and when, phase changes, test runs and the code the
/// candidate wrote, in time order.
enum TranscriptMarkdown {
    struct CodeMoment {
        var at: TimeInterval
        var code: String
    }

    static func render(
        transcript: [TranscriptEntry], phases: [PhaseMark], code: [CodeMoment], language: CodeLanguage, interviewerName: String,
        candidateName: String = "Candidate", notes: [(at: TimeInterval, text: String)] = [], format: SessionFormat = .coding,
        round: DesignRound = .hld
    ) -> String {
        enum Item {
            case entry(TranscriptEntry)
            case phase(PhaseMark)
            case code(CodeMoment)
            case note(TimeInterval, String)
            var at: TimeInterval {
                switch self {
                case .entry(let e): e.start
                case .phase(let p): p.at
                case .code(let c): c.at
                case .note(let t, _): t
                }
            }
            /// Ties: a phase change before the line that caused it is shown, code after.
            var order: Int {
                switch self {
                case .phase: 0
                case .entry: 1
                case .note: 2
                case .code: 3
                }
            }
        }
        var items: [Item] = transcript.map(Item.entry) + phases.dropFirst().map(Item.phase) + code.map(Item.code)
            + notes.map { Item.note($0.at, $0.text) }
        items.sort { ($0.at, $0.order) < ($1.at, $1.order) }

        var out: [String] = []
        for item in items {
            let at = Terminal.clock(item.at)
            switch item {
            case .entry(let entry):
                switch entry.speaker {
                case .interviewer:
                    let cut = entry.interrupted ? " —" + (entry.plannedText.map { " *(planned: \($0))*" } ?? "") : ""
                    out.append("**\(at) \(interviewerName):** \(entry.text)\(cut)")
                case .candidate:
                    out.append("**\(at) \(candidateName):** \(entry.text)")
                case .event:
                    out.append("*\(at) \(entry.text)*")
                }
            case .phase(let mark):
                out.append("*\(at) — phase: \(mark.phase.name(for: format, round: round)) —*")
            case .code(let moment):
                out.append("<details><summary>\(at) code</summary>\n\n```\(ReportMarkdown.fence(language))\n"
                    + moment.code.trimmingCharacters(in: .newlines) + "\n```\n</details>")
            case .note(_, let text):
                out.append("*\(at) \(text)*")
            }
            out.append("")
        }
        return out.joined(separator: "\n")
    }
}
