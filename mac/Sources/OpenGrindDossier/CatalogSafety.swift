import Foundation
import OpenGrindCore

/// The rules every catalog question must pass before a room opens it. The catalog tests run them
/// on the built catalog; `opengrind check-questions` runs them on questions built from source, so
/// a fix can be checked in seconds. Each issue is one line in words, without the question's id.
public enum CatalogSafety {
    public enum Rule: String, CaseIterable, Sendable {
        /// No invariant error (`DossierInvariants`).
        case invariants
        /// Every figure is clean, themed, small, and gives nothing away.
        case figures
        /// Nothing the interviewer may say before a hint speaks a locked phrase.
        case spokenLines
        /// Nothing the candidate sees holds a locked phrase, as the output filter reads it.
        case candidateText
        /// Hint triggers and interviewer notes don't count minutes: the plan scales with the interview.
        case pace
    }

    /// Every rule's issues, in rule order. A line two rules find alike is given once.
    public static func issues(for dossier: ProblemDossier) -> [String] {
        var seen = Set<String>()
        return Rule.allCases.flatMap { issues(for: dossier, rule: $0) }.filter { seen.insert($0).inserted }
    }

    public static func issues(for dossier: ProblemDossier, rule: Rule) -> [String] {
        let issues = switch rule {
        case .invariants: invariants(dossier)
        case .figures: figures(dossier)
        case .spokenLines: spokenLines(dossier)
        case .candidateText: candidateText(dossier)
        case .pace: pace(dossier)
        }
        // One line each, so a script can read them line by line.
        return issues.map { $0.replacing(/\s*\n\s*/, with: " ") }
    }

    // MARK: - Rules

    private static func invariants(_ dossier: ProblemDossier) -> [String] {
        DossierInvariants.check(dossier).filter { $0.severity == .error }.map(\.description)
    }

    private static func figures(_ dossier: ProblemDossier) -> [String] {
        var issues: [String] = []
        // A figure the catalog's build drew is shown as built (StatementFigure.drawn): the hand-written SVG's rules aren't its.
        for figure in dossier.statementFigures where !figure.drawn {
            let result = FigureSanitizer.sanitize(figure.svg)
            let problems = result.problems + result.styleProblems
            if !problems.isEmpty {
                issues.append("figure \(figure.id): \(problems.joined(separator: "; "))")
            }
            // Hand-drawn ones are small; a grid drawn from data can be a few KB more.
            let bytes = figure.svg.utf8.count
            if bytes >= FigureSanitizer.maxBytes / 2 {
                issues.append("figure \(figure.id) is \(bytes) bytes; a catalog figure stays under \(FigureSanitizer.maxBytes / 2)")
            }
        }
        let codes: [VerificationReport.Code] = [.figure, .unsafeFigure, .revealsInsight]
        issues += DossierInvariants.check(dossier).filter { codes.contains($0.code) }.map(\.description)
        return issues
    }

    /// The lines the interviewer may say before any hint, as they will be heard: the filter
    /// reads `MinPriorityQueue` the way the voice says it, so a clarification naming it is dropped.
    private static func spokenLines(_ dossier: ProblemDossier) -> [String] {
        let filter = OutputFilter(dossier: dossier)
        // A clarification is answered after the candidate asked it, so its question counts as said.
        var lines: [(said: String, heard: String, what: String)] = dossier.clarifications.map {
            ($0.answer, $0.question, "the answer to \"\($0.question)\"")
        }
        for wrong in dossier.wrongApproaches {
            lines += [(wrong.probe, "", "wrong approach \(wrong.id)'s probe"), (wrong.counterexample, "", "wrong approach \(wrong.id)'s counterexample")]
        }
        lines += dossier.followUps.map { ($0.question, "", "a follow-up") }
        return lines.compactMap { line in
            let context = OutputFilter.Context(phase: .clarify, hintLevelReached: 0, candidateText: line.heard)
            guard filter.leaks(line.said, context: context) else { return nil }
            return "\(line.what) speaks \(lockedPhrases(in: line.said, context: context, of: dossier)) before any hint: \"\(line.said)\""
        }
    }

    private static func candidateText(_ dossier: ProblemDossier) -> [String] {
        let filter = OutputFilter(dossier: dossier)
        var seen: [(text: String, what: String)] = [(dossier.statement, "the statement")]
        seen += dossier.constraints.enumerated().map { ($1, "constraint \($0 + 1)") }
        seen += dossier.examples.enumerated().map { ([$1.input, $1.output, $1.explanation ?? ""].joined(separator: " "), "example \($0 + 1)") }
        for figure in dossier.statementFigures {
            seen += [(figure.caption, "figure \(figure.id)'s caption"), (figure.alt, "figure \(figure.id)'s alt text")]
            seen += FigureSanitizer.sanitize(figure.svg).text.map { ($0, "figure \(figure.id)'s text") }
        }
        let context = OutputFilter.Context(phase: .approach)
        return seen.compactMap { item in
            guard filter.leaks(item.text, context: context) else { return nil }
            let shown = item.what == "the statement" ? "" : ": \"\(item.text.prefix(80))\(item.text.count > 80 ? "…" : "")\""
            return "\(item.what) shows \(lockedPhrases(in: item.text, context: context, of: dossier))\(shown)"
        }
    }

    /// Finding absolute-minutes-dont-scale: the plan scales with the interview's length and the
    /// hint timing with the interviewer's style, so "after about five minutes" or "done coding
    /// around the thirty-minute mark" is wrong in most interviews and contradicts the style.
    private static func pace(_ dossier: ProblemDossier) -> [String] {
        func countsMinutes(_ text: some StringProtocol) -> Bool {
            text.range(of: #"\bminutes?\b"#, options: [.regularExpression, .caseInsensitive]) != nil
        }
        var texts = dossier.hints.map { ($0.when, "hint \($0.level)'s trigger counts") }
        texts.append((dossier.interviewerNotes, "the interviewer notes count"))
        return texts.compactMap { text, what in
            guard countsMinutes(text) else { return nil }
            let sentences = text.replacing(/([.!?])\s+/) { "\($0.output.1)\n" }.split(separator: "\n").filter(countsMinutes)
            return "\(what) minutes: \"\(sentences.joined(separator: " "))\""
        }
    }

    // MARK: - Helpers

    /// The locked phrases `text` says, each quoted: a filter is built per phrase, since a phrase
    /// locks on its own words and the hints that unlock it.
    private static func lockedPhrases(in text: String, context: OutputFilter.Context, of dossier: ProblemDossier) -> String {
        let said = dossier.neverReveal.filter {
            OutputFilter(neverReveal: [$0], hints: dossier.hints).leaks(text, context: context)
        }
        return said.isEmpty ? "a locked phrase" : said.map { "\"\($0)\"" }.joined(separator: " and ")
    }
}
