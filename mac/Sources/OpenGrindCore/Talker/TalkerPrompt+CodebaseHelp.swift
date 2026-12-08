import Foundation

/// Help in a Codebase room: one template for each role (`codebase-help.md`, `codebase-help-thinker.md`),
/// with the room's work before the join (`codebase-help-attempt.md`) and help's earlier sessions and past attempts
/// (`help-before.md`) as every help prompt has them. The teacher reads the question as Learn's teacher does, with no key; the
/// second mentor reads the key, the bugs and the chapter.
extension TalkerPrompt {
    /// The teacher's prompt.
    static func codebaseHelp(_ config: InterviewConfig, template: String) throws -> String {
        try PromptLibrary.render(template, name: PromptName.codebaseHelp.rawValue, values: [
            "INTERVIEWER_NAME": config.interviewerName,
            "CANDIDATE": try nameNote(config.candidateName, person: "learner"),
            "LANGUAGE": config.language.displayName,
            "MODE": try modeNote(config.mode, dossier: config.dossier, dictionary: config.speechDictionary, person: "learner"),
            "WRAP_UP": try PromptLibrary.part("help-wrap-up"),
            "ATTEMPT": try codebaseAttemptNote(config),
            "QUESTIONS": try questionsNote(),
            "DOSSIER": DossierRenderer.render(config.dossier, for: .teacher),
        ])
    }

    /// The room's work before help joined, for both prompts: how long it was open, the files opened and edited, the phases open,
    /// and every run as the room showed it (examples by id with what came back, a hidden or large test only counted).
    static func codebaseAttemptNote(_ config: InterviewConfig) throws -> String {
        let seed = config.help ?? HelpSeed(code: "")
        let clock = DossierRenderer.clock
        let log = seed.codebase?.log ?? []
        var opened: [String] = []
        var edited: [String] = []
        for line in log {
            switch line.action {
            case .open(let file) where !opened.contains(file): opened.append(file)
            case .edit(let file, _, _) where !edited.contains(file), .paste(let file, _, _) where !edited.contains(file): edited.append(file)
            default: break
            }
        }
        var work: [String] = []
        work.append(opened.isEmpty ? "They had opened no file." : "They had opened " + opened.joined(separator: ", ") + ".")
        work.append(edited.isEmpty ? "They had changed nothing." : "They had changed " + edited.joined(separator: ", ") + ".")
        if let round = config.dossier.codebaseRound {
            let open = Set(seed.codebase?.open ?? [])
            let titles = round.phases.filter { open.contains($0.id) }.map(\.title)
            if !titles.isEmpty { work.append("Open on their screen: " + titles.joined(separator: ", ") + ".") }
        }
        if let last = seed.runs.last { work.append(last.code == seed.code ? "The project now is what their last run ran." : "They have changed the project since their last run.") }
        let runs = seed.runs.map { record -> String in
            var lines = ["- at \(clock(record.at)): \(record.result.summary)"]
            for c in record.result.testedCases where c.visible && c.ranAndFailed {
                if let message = c.onlyMessage {
                    lines.append("  \(c.testID): \(String(message.prefix(160)))")
                    continue
                }
                let got = c.error.map { "an error: \(String($0.prefix(160)))" } ?? c.actual.map(\.compactText) ?? "nothing"
                lines.append("  \(c.testID): expected \(c.expected.compactText), got \(got)")
            }
            lines += record.result.debugPrintLines(maxCases: 1, maxCharactersPerCase: 300).map { "  " + $0 }
            return lines.joined(separator: "\n")
        }
        return try PromptLibrary.part("codebase-help-attempt", values: [
            "OPEN": clock(seed.openSeconds), "WORK": work.joined(separator: " "),
            "RUNS": runs.isEmpty ? "none" : runs.joined(separator: "\n"),
            "BEFORE": try beforeNote(config, seed: seed),
        ])
    }
}

extension ThinkerSession {
    /// The second mentor's prompt.
    static func codebaseHelp(_ config: InterviewConfig, template: String, mode: String, speech: String) throws -> String {
        try PromptLibrary.render(template, name: PromptName.codebaseHelpThinker.rawValue, values: [
            "INTERVIEWER_NAME": config.interviewerName,
            "LANGUAGE": config.language.displayName,
            "MODE": mode,
            "SPEECH": speech,
            "EVIDENCE_FOR": try PromptLibrary.part("help-evidence-for"),
            "ATTEMPT": try TalkerPrompt.codebaseAttemptNote(config),
            "QUESTIONS_THINKER": try TalkerPrompt.questionsThinkerNote(),
            "DOSSIER": DossierRenderer.render(config.dossier, for: .mentor),
        ])
    }
}
