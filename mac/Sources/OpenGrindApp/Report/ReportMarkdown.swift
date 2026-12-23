import Foundation
import OpenGrindCore
import OpenGrindSession

/// The report as a Markdown file ("Export as Markdown"): the same sections as the report
/// screen, in the same order, with the optimal solution and full transcript at the end.
enum ReportMarkdown {
    static func render(_ document: ReportDocument) -> String {
        var out: [String] = []
        func line(_ text: String = "") { out.append(text) }

        line("# \(document.title)")
        line()
        var facts = [
            Format.dateTime(document.startedAt),
            Format.difficulty(document.problem.difficulty),
            document.isDesign ? HomeFile.shared.name(ofCategory: "system-design") : document.languageLabel,
            document.isLearn ? "Learn, no time limit" : "\(Int(document.durationMinutes)) min planned",
            Format.mode(document.mode),
            document.isLearn ? "with \(document.interviewerName)" : Format.strictness(document.strictness) + " interviewer",
        ]
        if document.isRandom { facts.append("random interview") }
        line(facts.joined(separator: " · "))
        if let outcome = document.outcome {
            line()
            line("\(Format.endReason(outcome.endReason)) after \(Format.duration(outcome.elapsed)); last phase: \(outcome.lastPhase.displayName).")
        }

        if document.isLearn {
            line()
            if let summary = document.summary {
                line(summary.markdown(fence: fence(document.language)))
            } else {
                line("_No summary\(document.outcome?.reportError.map { ": \($0)" } ?? ".")_")
            }
        } else if let report = document.report {
            line()
            line("## Overall: \(report.overall.displayName)")
            line()
            line(report.headline)

            line()
            line("## By dimension")
            for dimension in report.dimensions {
                line()
                line("### \(Format.rubricDimension(dimension.dimension)): \(dimension.score)/5, \(dimension.signal.displayName)")
                line()
                line(dimension.summary)
                if report.lacksQuote(dimension) {
                    line()
                    line("_\(Report.noQuoteLine)_")
                }
                for quote in dimension.shownEvidence {
                    let at = quote.minute.map { "[\(Format.clock($0 * 60))] " } ?? ""
                    line("- \(at)“\(quote.quote)”: \(quote.comment)")
                }
            }

            list("## Strengths", report.wentWell, into: &out)
            list("## Where to focus", report.toWorkOn, into: &out)

            if !report.timeline.isEmpty {
                line()
                line("## Timeline")
                line()
                for entry in report.timeline {
                    line("- \(Format.clock(entry.minute * 60)) \(entry.phase.name(for: document.format, round: document.designRound)): \(entry.event)")
                }
            }
        } else if let problem = document.outcome?.reportError {
            line()
            line("_No report: \(problem)_")
        }

        if !document.isLearn, document.phaseTimings.contains(where: { $0.actual != nil }) {
            line()
            line("## Time plan")
            line()
            line("| Phase | Planned | Actual |")
            line("|---|---|---|")
            for row in document.phaseTimings {
                line("| \(row.phase.name(for: document.format, round: document.designRound)) | \(Format.duration(row.planned)) | \(row.actual.map(Format.duration) ?? "skipped") |")
            }
        }

        if !document.isDesign, let code = document.finalCode {
            line()
            line("## Final code")
            line()
            line("```\(fence(document.language))")
            line(code.trimmingCharacters(in: .newlines))
            line("```")
        }
        for draft in document.otherDrafts {
            line()
            line("### Draft left in \(draft.language.displayName)")
            line()
            line("```\(fence(draft.language))")
            line(draft.code.trimmingCharacters(in: .newlines))
            line("```")
        }
        if let run = document.lastRun {
            let summary = RunSummary(run)
            line()
            line("Last run: \(summary.headline)." + (summary.hiddenSummary.map { " \($0)." } ?? ""))
        }

        if let solution = document.report?.optimalSolution {
            line()
            line("## \(document.isDesign ? "Reference design" : "Optimal solution"): \(solution.name)")
            line()
            line(document.isDesign ? solution.idea : "\(solution.idea) \(complexity(time: solution.timeComplexity, space: solution.spaceComplexity))")
            if !solution.explanation.isEmpty { line(); line(solution.explanation) }
            if !solution.comparedToCandidate.isEmpty { line(); line("Compared with yours: \(solution.comparedToCandidate)") }
            if !solution.code.isEmpty {
                line()
                line("```\(fence(document.language))")
                line(solution.code.trimmingCharacters(in: .newlines))
                line("```")
            }
        }

        if !document.transcript.isEmpty {
            line()
            line("## Transcript")
            line()
            for entry in document.transcript {
                line("**\(Format.clock(entry.start)) \(speaker(entry, interviewer: document.interviewerName)):** \(entry.text)\(entry.interrupted ? "…" : "")")
                line()
            }
            if out.last == "" { out.removeLast() }
        }
        return out.joined(separator: "\n") + "\n"
    }

    private static func list(_ title: String, _ items: [String], into out: inout [String]) {
        guard !items.isEmpty else { return }
        out.append("")
        out.append(title)
        out.append("")
        out += items.map { "- \($0)" }
    }

    /// "Time O(n), space O(1).": the model often ends each with its own stop, which is dropped before the join.
    static func complexity(time: String, space: String) -> String {
        func clause(_ text: String) -> String {
            let trimmed = text.trimmingCharacters(in: .whitespacesAndNewlines)
            return trimmed.hasSuffix(".") && !trimmed.hasSuffix("...") ? String(trimmed.dropLast()) : trimmed
        }
        return "Time \(clause(time)), space \(clause(space))."
    }

    static func speaker(_ entry: TranscriptEntry, interviewer: String) -> String {
        switch entry.speaker {
        case .interviewer: interviewer
        case .candidate: "You"
        case .event: "Event"
        }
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

    /// "2026-10-29 Trapping Rain Water.md".
    static func suggestedFileName(_ document: ReportDocument) -> String {
        let day = document.startedAt.formatted(.iso8601.year().month().day())
        let title = document.problem.title.replacingOccurrences(of: "/", with: "-").replacingOccurrences(of: ":", with: "-")
        return "\(day) \(title).md"
    }
}
