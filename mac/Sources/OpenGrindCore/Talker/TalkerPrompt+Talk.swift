import Foundation

/// Help on a card or a story question: one template for each role (`talk-help.md`, `talk-help-thinker.md`)
/// with the kind's own part (`card-help*.md`, `story-help*.md`) in its `{{KIND}}` slot, and help's earlier sessions and past
/// attempts (`help-before.md`) as the coding and Build help prompts have them.
extension TalkerPrompt {
    /// The teacher's prompt.
    static func talkHelp(_ config: InterviewConfig, template: String) throws -> String {
        guard config.isHelp, let talk = config.dossier.talk else { throw TalkIsHelpOnly() }
        return try PromptLibrary.render(template, name: PromptName.talkHelp.rawValue, values: [
            "INTERVIEWER_NAME": config.interviewerName,
            "CANDIDATE": try nameNote(config.candidateName, person: "learner"),
            "MODE": try modeNote(config.mode, dossier: config.dossier, dictionary: config.speechDictionary, person: "learner"),
            "KIND": try PromptLibrary.part("\(talk.kind.rawValue)-help"),
            "START": try PromptLibrary.part("\(talk.kind.rawValue)-help-start"),
            "WRAP_UP": try PromptLibrary.part("help-wrap-up"),
            "STATE": talkState(config),
            "BEFORE": try beforeNote(config, seed: config.help ?? HelpSeed(code: "")),
            "QUESTIONS": try questionsNote(),
            "DOSSIER": renderTalk(config.dossier),
        ])
    }

    /// Where the page stood as help was asked for: a card's answer and marks, or whether a story is saved on the question. Both
    /// prompts' `{{STATE}}`.
    static func talkState(_ config: InterviewConfig) -> String {
        let seed = config.help ?? HelpSeed(code: "")
        let attempt = seed.talk ?? HelpSeed.TalkAttempt()
        let day = Date.FormatStyle(date: .abbreviated, time: .omitted)
        switch config.dossier.format {
        case .card:
            let answer = seed.solutionShown ? "They had already revealed the card's answer." : "The card's answer is still hidden."
            guard let mark = attempt.lastMark, attempt.timesMarked > 0 else { return answer + " They have never marked this card." }
            let times = attempt.timesMarked == 1 ? "once" : "\(attempt.timesMarked) times"
            return answer + " They have marked this card \(times), last as \"\(mark)\"" + (attempt.markedAt.map { " (\($0.formatted(day)))." } ?? ".")
        default:
            return attempt.storyAttached
                ? "A story they saved is on this question; the fields hold it, with any changes not saved yet."
                : "No saved story is on this question yet; the fields hold their draft, if any."
        }
    }

    /// The question as help's two models read it: what the person sees, then the notes only the mentors see.
    static func renderTalk(_ d: ProblemDossier) -> String {
        guard let talk = d.talk else { return "" }
        var out = ["## \(d.title) (\(talk.kind == .card ? "fundamentals card" : "behavioural question"); \(d.difficulty.rawValue))",
                   "### The question (they see this)\n\(d.statement.trimmed)"]
        if talk.kind == .card {
            out.append("### The model answer (hidden from them until they reveal it)\n\(talk.answer.trimmed)")
            if !talk.points.isEmpty { out.append("### Its key points\n" + talk.points.map { "- \($0.trimmed)" }.joined(separator: "\n")) }
        } else {
            if !talk.followUps.isEmpty {
                out.append("### Follow-ups an interviewer may ask, and what to listen for\n"
                    + talk.followUps.map { "- \($0.ask.trimmed) Listen for: \($0.listenFor.trimmed)" }.joined(separator: "\n"))
            }
            if !talk.rubric.isEmpty {
                out.append("### What a strong answer shows\n"
                    + talk.rubric.map { "- \($0.skill.trimmed). Strong: \($0.strong.trimmed) Weak: \($0.weak.trimmed)" }.joined(separator: "\n"))
            }
        }
        return out.joined(separator: "\n\n")
    }
}

extension ThinkerSession {
    /// The second mentor's prompt on a card or a story.
    static func talkHelp(_ config: InterviewConfig, template: String, mode: String, speech: String) throws -> String {
        guard config.isHelp, let talk = config.dossier.talk else { throw TalkIsHelpOnly() }
        return try PromptLibrary.render(template, name: PromptName.talkHelpThinker.rawValue, values: [
            "INTERVIEWER_NAME": config.interviewerName,
            "MODE": mode,
            "SPEECH": speech,
            "KIND": try PromptLibrary.part("\(talk.kind.rawValue)-help-thinker"),
            "EVIDENCE_FOR": try PromptLibrary.part("help-evidence-for"),
            "STATE": TalkerPrompt.talkState(config),
            "BEFORE": try TalkerPrompt.beforeNote(config, seed: config.help ?? HelpSeed(code: "")),
            "QUESTIONS_THINKER": try TalkerPrompt.questionsThinkerNote(),
            "DOSSIER": TalkerPrompt.renderTalk(config.dossier),
        ])
    }
}
