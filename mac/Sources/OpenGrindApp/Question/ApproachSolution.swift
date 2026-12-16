import AppKit
import OpenGrindCore
import OpenGrindDossier
import SwiftUI

/// An approach as a solution page shows it, from the catalog or from a dossier.
struct ShownApproach: Identifiable, Equatable {
    var id: String
    var name: String
    var idea: String
    var time: String
    var space: String
    var optimal: Bool
    var keyInsight: String?
    /// Language (`python`, `cpp`, `java`, `javascript`, `sql`) to source.
    var code: [String: String]
    var commonBugs: [String] = []
}

/// A DSA or SQL solution: its approaches from the first idea to the best, the editorial written about them, and the ideas
/// that look right but fail.
struct ApproachSolution: Equatable {
    struct WrongIdea: Equatable {
        var idea: String
        var whyWrong: String
    }

    var approaches: [ShownApproach]
    var editorial: String?
    var wrongIdeas: [WrongIdea]
    /// The figures the editorial places (`<figure data-figure="id"></figure>` on a line of its own), drawn by the build.
    var figures: [StatementFigure] = []

    var isEmpty: Bool { approaches.isEmpty && editorial == nil }

    init(approaches: [ShownApproach], editorial: String? = nil, wrongIdeas: [WrongIdea] = [], figures: [StatementFigure] = []) {
        self.approaches = approaches
        self.editorial = editorial
        self.wrongIdeas = wrongIdeas
        self.figures = figures
    }

    /// The published solution, or a dossier's own ladder (your questions) with its Python.
    init(question: CatalogQuestion?, dossier: ProblemDossier?) {
        let text = question?.solutionText?.trimmingCharacters(in: .whitespacesAndNewlines)
        editorial = text?.isEmpty == false ? text : nil
        figures = question?.solutionFigures ?? []
        if let published = question?.solutions?.approaches, !published.isEmpty {
            approaches = published.map {
                ShownApproach(id: $0.id, name: $0.name, idea: $0.idea, time: $0.time ?? "", space: $0.space ?? "", optimal: $0.optimal,
                              keyInsight: $0.keyInsight, code: $0.code, commonBugs: $0.commonBugs ?? [])
            }
            wrongIdeas = (question?.solutions?.wrongApproaches ?? []).map { WrongIdea(idea: $0.idea, whyWrong: $0.whyWrong) }
        } else {
            approaches = (dossier?.solutionLadder ?? []).map { step in
                ShownApproach(
                    id: step.id, name: step.name, idea: step.idea, time: step.timeComplexity, space: step.spaceComplexity,
                    optimal: step.optimal, keyInsight: step.keyInsight.isEmpty ? nil : step.keyInsight,
                    code: step.referencePython.map { [dossier?.sql == nil ? "python" : "sql": $0] } ?? [:], commonBugs: step.commonBugs)
            }
            wrongIdeas = (dossier?.wrongApproaches ?? []).map { WrongIdea(idea: $0.idea, whyWrong: $0.whyWrong) }
        }
    }

    static let languageOrder = ["python", "cpp", "java", "javascript"]

    /// An approach's languages, in the usual order.
    static func languages(_ approach: ShownApproach) -> [String] {
        languageOrder.filter { approach.code[$0] != nil } + approach.code.keys.filter { !languageOrder.contains($0) }.sorted()
    }

    static func title(_ language: String) -> String {
        switch language {
        case "python": "Python"
        case "cpp": "C++"
        case "java": "Java"
        case "javascript": "JavaScript"
        case "sql": "SQL"
        default: language
        }
    }

    /// The editorial cut at its `##` headings. When it has one part per approach, as nearly all do, each part is read with
    /// its approach and `lead` is what comes before the first heading. Otherwise `parts` is nil and the editorial is read
    /// whole, before the approaches.
    static func split(_ editorial: String?, count: Int) -> (lead: String?, parts: [String]?) {
        guard let editorial else { return (nil, nil) }
        var lead: [Substring] = []
        var parts: [[Substring]] = []
        var inFence = false
        for line in editorial.split(separator: "\n", omittingEmptySubsequences: false) {
            if line.hasPrefix("```") { inFence.toggle() }
            if !inFence, line.hasPrefix("## ") {
                parts.append([])
            } else if parts.isEmpty {
                lead.append(line)
            } else {
                parts[parts.count - 1].append(line)
            }
        }
        guard count > 0, parts.count == count else { return (editorial, nil) }
        let leadText = lead.joined(separator: "\n").trimmingCharacters(in: .whitespacesAndNewlines)
        return (leadText.isEmpty ? nil : leadText, parts.map { $0.joined(separator: "\n").trimmingCharacters(in: .whitespacesAndNewlines) })
    }
}

/// A DSA or SQL solution's pages in the chapter's look, one per step (`ApproachSteps`) or all of them on one: the question, the hints
/// one at a time, each approach with its part of the editorial, its cost and its key insight, the best one's code, the mistakes. The
/// code's language is switched in the page by our script, so the page doesn't load again and keeps its place.
enum ApproachPage {
    /// One step's page, or every step but the question's on one page (`step` nil).
    static func page(_ solution: ApproachSolution, steps: [ApproachSteps.Step], step: Int?, question: StatementContent?, hints: [String],
                     language: String) -> String {
        if let step, let shown = ApproachSteps.step(step, in: steps), shown.kind == .question {
            return StatementHTML.page(question ?? StatementContent(markdown: ""), style: .pane, size: .reading, centred: true)
        }
        let last = steps.last?.number ?? 0
        let shown = steps.filter { step == nil ? $0.kind != .question : $0.number == step }
        let body = shown.map { section($0, solution: solution, last: last, hints: hints, language: language) }.joined()
        return SystemDesignChapter.page(body, article: "approaches")
    }

    private static func section(_ step: ApproachSteps.Step, solution: ApproachSolution, last: Int, hints: [String], language: String) -> String {
        let e = MarkdownHTML.escape
        var out = "<section class=\"step\"><p class=\"eyebrow\">Step \(step.number) of \(last)</p>"
        switch step.kind {
        case .question:
            return ""
        case .hints:
            out += "<h2>Hints</h2><p class=\"note\">Open one at a time. Each says a little more.</p><div class=\"hints\">"
            out += hints.enumerated().map { index, hint in
                "<details class=\"hint\"><summary>Show hint \(index + 1)</summary>\(MarkdownHTML.render(hint))</details>"
            }.joined()
            out += "</div>"
        case .approach(let index):
            let approach = solution.approaches[index]
            let (lead, parts) = ApproachSolution.split(solution.editorial, count: solution.approaches.count)
            let best = ApproachSteps.best(solution) == index
            out += "<h2>\(e(approach.name, false))\(best && solution.approaches.count > 1 ? " <span class=\"best\">Best</span>" : "")</h2>"
            let cost = [approach.time.isEmpty ? nil : "\(e(ApproachSteps.time(approach.time), false)) time",
                        approach.space.isEmpty ? nil : "\(e(ApproachSteps.time(approach.space), false)) space"].compactMap { $0 }
            if !cost.isEmpty { out += "<p class=\"chips\">" + cost.map { "<span class=\"chip\">\($0)</span>" }.joined() + "</p>" }
            // The editorial's opening leads the first approach; one that can't be cut per approach is read whole there.
            if index == 0, let lead { out += StatementHTML.renderPlacing(lead, figures: solution.figures) }
            if let parts, !parts[index].isEmpty {
                out += StatementHTML.renderPlacing(parts[index], figures: solution.figures)
            } else if parts == nil, index == 0, lead != nil {
                // Read whole above.
            } else {
                out += MarkdownHTML.render(approach.idea)
            }
            if let insight = approach.keyInsight, !insight.isEmpty {
                out += "<div class=\"insight\"><b>Key insight</b>\(MarkdownHTML.render(insight))</div>"
            }
            if !best { out += code(approach, language: language) }
        case .writeUp:
            out += "<h2>The solution</h2>" + StatementHTML.renderPlacing(solution.editorial ?? "", figures: solution.figures)
        case .code:
            guard let best = ApproachSteps.best(solution) else { return "" }
            let approach = solution.approaches[best]
            out += "<h2>The code</h2><p class=\"note\">\(e(approach.name, false)), in every language it is written in.</p>"
            out += code(approach, language: language)
        case .mistakes:
            out += "<h2>Mistakes to avoid</h2>" + mistakes(solution)
        }
        return out + "</section>"
    }

    private static func code(_ approach: ShownApproach, language: String) -> String {
        let languages = ApproachSolution.languages(approach)
        guard let shown = languages.contains(language) ? language : languages.first else { return "" }
        let e = MarkdownHTML.escape
        var head = ""
        if languages.count > 1 {
            head = "<span class=\"langs\">" + languages.map {
                "<button data-lang=\"\($0)\"\($0 == shown ? " class=\"on\"" : "")>\(ApproachSolution.title($0))</button>"
            }.joined() + "</span>"
        } else {
            head = "<span class=\"one\">\(ApproachSolution.title(shown))</span>"
        }
        // Many approaches are written in Python alone: say so, rather than pass Python off as the reader's language.
        let lacks = shown != language && ApproachSolution.languageOrder.contains(language) && ApproachSolution.languageOrder.contains(shown)
        head += "<span class=\"lacks\"\(lacks ? "" : " hidden")>\(lacks ? lacksNote(language, shown: shown) : "")</span>"
        let blocks = languages.map { lang in
            let source = (approach.code[lang] ?? "").trimmingCharacters(in: .newlines)
            return "<pre class=\"sol\(lang == shown ? " on" : "")\" data-lang=\"\(lang)\"><code>\(BuildChapterPage.wrapLines(CodeColours.html(source, language: lang)))</code></pre>"
        }.joined()
        return "<div class=\"codeblock\" aria-label=\"\(e(approach.name, true)) code\"><div class=\"codehead\">\(head)<button class=\"copy\">Copy</button></div>\(blocks)</div>"
    }

    /// "No Java version; shown in Python". The page's script writes the same words when the reader picks a language there.
    static func lacksNote(_ language: String, shown: String) -> String {
        "No \(ApproachSolution.title(language)) version; shown in \(ApproachSolution.title(shown))"
    }

    private static func mistakes(_ solution: ApproachSolution) -> String {
        let bugs = ApproachSteps.bugs(solution)
        var out = "<div class=\"mistakes\">"
        if !solution.wrongIdeas.isEmpty {
            out += "<h3>Ideas that look right but fail</h3><ul class=\"wrong\">"
            out += solution.wrongIdeas.map { "<li>\(MarkdownHTML.render($0.idea))<div class=\"why\">\(MarkdownHTML.render($0.whyWrong))</div></li>" }.joined()
            out += "</ul>"
        }
        if !bugs.isEmpty {
            out += "<h3>Bugs to watch for</h3><ul class=\"bugs\">"
            out += bugs.map { "<li>\(MarkdownHTML.render($0))</li>" }.joined()
            out += "</ul>"
        }
        return out + "</div>"
    }

    static let css = """
        article.approaches section + section { margin-top: 52px; padding-top: 40px; }
        .approaches h2 { font-size: 24px; margin: 2px 0 12px; }
        .approaches .eyebrow { margin-bottom: 2px; }
        .chips { display: flex; flex-wrap: wrap; gap: 6px; margin: -2px 0 18px; }
        .chip { font: 12.5px/1.5 ui-monospace, "SF Mono", Menlo, monospace; color: var(--ink2); background: var(--fill); border-radius: 6px; padding: 2px 8px; }
        .hints details { border: 1px solid var(--rule); border-radius: 9px; background: var(--plate); margin: 0 0 10px; padding: 0 16px; }
        .hints details[open] { padding-bottom: 4px; }
        .hints summary { font-size: 14px; font-weight: 600; color: var(--accent); padding: 11px 0; cursor: default; list-style: none; }
        .hints summary::-webkit-details-marker { display: none; }
        .hints details[open] summary { color: var(--ink3); }
        /* One at a time: a hint shows its button only once the one before it is open. */
        .hints details:not([open]) ~ details { display: none; }
        .best { display: inline-block; vertical-align: 4px; margin-left: 6px; font-size: 11.5px; font-weight: 600; letter-spacing: 0;
                line-height: 1.5; color: var(--good); background: var(--good-soft); border-radius: 5px; padding: 1px 7px; }
        .insight { background: var(--accent-soft); border-left: 3px solid var(--accent); border-radius: 0 8px 8px 0; padding: 11px 16px 12px; margin: 6px 0 22px; }
        .insight b { display: block; font-size: 12.5px; font-weight: 600; color: var(--accent); margin-bottom: 2px; }
        .insight p { margin: 0; font-size: 15px; }
        .codeblock { border: 1px solid var(--rule); border-radius: 9px; background: var(--plate); margin: 0 0 12px; overflow: hidden; }
        .codehead { display: flex; align-items: center; gap: 2px; padding: 5px 6px 5px 8px; border-bottom: 1px solid var(--rule); }
        .codehead button { font: 500 12px/1.4 -apple-system, BlinkMacSystemFont, sans-serif; color: var(--ink2); background: none;
                           border: 1px solid transparent; border-radius: 6px; padding: 2px 9px; cursor: default; }
        .codehead button:hover { color: var(--ink); }
        .codehead button.on { color: var(--ink); background: var(--paper); border-color: var(--rule2); }
        .codehead .one { font-size: 12px; font-weight: 500; color: var(--ink2); padding: 3px 4px; }
        .codehead .copy { margin-left: auto; }
        .codehead .lacks { font-size: 12px; color: var(--ink3); padding: 3px 6px; }
        .codehead .lacks[hidden] { display: none; }
        .codeblock pre.sol { display: none; margin: 0; border: none; border-radius: 0; background: none; padding: 13px 16px; }
        .codeblock pre.sol.on { display: block; }
        .codeblock pre.sol { white-space: pre-wrap; overflow-x: visible; }
        .mistakes ul { padding-left: 20px; }
        .mistakes li { margin-bottom: 14px; }
        .mistakes li p { margin: 0; }
        .mistakes .why { color: var(--ink2); font-size: 15px; margin-top: 2px; }
        .mistakes .bugs li { margin-bottom: 8px; }
        /* A run drawn at every step: the stepper under it (shared/web/story/story.js). */
        figure.drawn .stepper { display: flex; align-items: center; justify-content: center; gap: 6px; margin-top: 10px; }
        figure.drawn .stepper button { width: 30px; height: 28px; border-radius: 7px; border: 1px solid var(--rule2); background: var(--paper);
                                       color: var(--ink); font-size: 13px; line-height: 1; cursor: default; }
        figure.drawn .stepper button:disabled { opacity: .35; }
        figure.drawn .stepper .of { font-size: 12.5px; color: var(--ink2); min-width: 86px; text-align: center; font-feature-settings: "tnum"; }
        figure.drawn svg g[data-in], figure.drawn svg g[data-out] { transition: opacity .25s ease; }
        @media (prefers-reduced-motion: reduce) { figure.drawn svg g[data-in], figure.drawn svg g[data-out] { transition: none; } }
        /* A run that opens at its start shows its start before the stepper runs, not its last step for a moment (the stepper's own opacity wins). */
        figure.drawn[data-opens="start"] svg g[data-in]:not([data-in="0"]) { opacity: 0; }
        figure.drawn[data-opens="start"] svg g[data-in="0"] { opacity: 1; }
        """
}
