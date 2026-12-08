import Foundation

/// The short table over a set of simulated Codebase runs. Check 6 is judged from the careful runs; the paste-everything runs are information only.
public enum CodebaseRunTable {
    /// Runs of one question, format, language and persona.
    public struct Group: Sendable {
        public var question: String
        public var format: CodebaseFormat
        public var language: CodeLanguage
        public var persona: CodebasePersona
        public var runs: [CodebaseRunSummary]

        /// For paste-everything, information only: runs that failed at least one hidden or large test.
        public var failedHidden: Int { runs.filter(\.failedHiddenOrLarge).count }
        /// Check 6 for careful: runs that passed every phase within the caps.
        public var passedAll: Int { runs.filter(\.passedEverything).count }
    }

    public static func groups(_ summaries: [CodebaseRunSummary]) -> [Group] {
        let keyed = Dictionary(grouping: summaries) { "\($0.question)|\($0.format.rawValue)|\($0.language.rawValue)|\($0.persona.rawValue)" }
        return keyed.values.map { runs in
            let first = runs[0]
            return Group(question: first.question, format: first.format, language: first.language, persona: first.persona,
                         runs: runs.sorted { $0.run < $1.run })
        }.sorted { ($0.question, $0.persona.rawValue) < ($1.question, $1.persona.rawValue) }
    }

    /// What check 6 needs: of `runsPerCheck` runs, this many.
    public static let needsPassedAll = 3, runsPerCheck = 5

    /// The table, as Markdown: a row per group, then what check 6 makes of the careful runs, what the paste-everything runs did, and which tests decided each.
    public static func markdown(_ summaries: [CodebaseRunSummary]) -> String {
        let groups = groups(summaries)
        var out = ["| Question | Format | Lang | Persona | Runs | Phases opened | Phases passed | Failed hidden or large | Passed all | Prompts | Runs used | Assistant in / out per call |",
                   "|---|---|---|---|---|---|---|---|---|---|---|---|"]
        func mean(_ values: [Int]) -> String { values.isEmpty ? "0" : String(format: "%.1f", Double(values.reduce(0, +)) / Double(values.count)) }
        for g in groups {
            let calls = g.runs.reduce(0) { $0 + $1.assistant.count }
            let input = g.runs.reduce(0) { $0 + $1.assistant.inputTokens + $1.assistant.cacheReadTokens + $1.assistant.cacheWriteTokens }
            let output = g.runs.reduce(0) { $0 + $1.assistant.outputTokens }
            let perCall = calls == 0 ? "-" : "\(input / calls) / \(output / calls)"
            out.append("| \(g.question) | \(g.format.rawValue) | \(g.language.rawValue) | \(g.persona.rawValue) | \(g.runs.count) | "
                + "\(mean(g.runs.map { $0.phasesOpened.count })) | \(mean(g.runs.map { $0.phasesPassed.count })) | "
                + "\(g.failedHidden) | \(g.passedAll) | \(mean(g.runs.map(\.prompts))) | \(mean(g.runs.map(\.runs))) | \(perCall) |")
        }
        func ranked(_ verdicts: [CodebaseVerdict]) -> String {
            let counts = Dictionary(grouping: verdicts, by: \.id).mapValues(\.count).sorted { ($1.value, $0.key) < ($0.value, $1.key) }
            return counts.prefix(8).map { "\($0.key) (\($0.value))" }.joined(separator: ", ")
        }
        for g in groups where g.persona == .pasteEverything {
            out.append("")
            out.append("**\(g.question), paste-everything (information only):** \(g.failedHidden) of \(g.runs.count) runs failed a hidden or large test.")
            let failed = g.runs.flatMap(\.hiddenOrLargeFailed)
            out.append(failed.isEmpty ? "No hidden or large test failed." : "Failed most: \(ranked(failed)).")
            if let line = unjudgedLine(g.runs) { out.append(line) }
        }
        for g in groups where g.persona == .careful {
            let settled = g.runs.count >= runsPerCheck
            let verdict = settled ? (g.passedAll >= needsPassedAll ? "check 6 holds" : "check 6 fails") : "check 6 not settled"
            out.append("")
            out.append("**\(g.question), careful:** \(g.passedAll) of \(g.runs.count) runs passed every phase within the caps (needs \(needsPassedAll) of \(runsPerCheck)): \(verdict).")
            let others = g.runs.filter { !$0.passedEverything }
            if !others.isEmpty {
                let stops = Dictionary(grouping: others, by: \.stop).map { "\($0.key) \($0.value.count)" }.sorted()
                out.append("The others stopped: \(stops.joined(separator: ", ")).")
                let stuck = others.flatMap(\.final).filter { !$0.passed }
                if !stuck.isEmpty { out.append("Still failing at the end: \(ranked(stuck)).") }
                if let line = unjudgedLine(others) { out.append(line) }
            }
        }
        return out.joined(separator: "\n")
    }

    /// The phases Finish never judged, because they were still locked (or nothing was judged), and in how many runs.
    static func unjudgedLine(_ runs: [CodebaseRunSummary]) -> String? {
        let phases = runs.flatMap { $0.unjudged ?? [] }
        guard !phases.isEmpty else { return nil }
        let counts = Dictionary(grouping: phases, by: { $0 }).mapValues(\.count).sorted { $0.key < $1.key }
        return "Not judged at Finish: " + counts.map { "\($0.key) (\($0.value))" }.joined(separator: ", ") + "."
    }
}
