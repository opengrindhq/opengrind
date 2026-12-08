import Foundation
import Testing
@testable import OpenGrindCore

/// The parts of prompts kept in files of their own: they ship, they fill completely, and no
/// prompt wording is left in the talker's or thinker's Swift.
@Suite struct PromptPartsTests {
    static let parts = [
        "board-off", "board-runs", "board-runs-thinker", "board-runs-yours", "board-runs-yours-thinker",
        "speech-mishearings", "speech-dictionary", "mode-voice", "mode-typed-voice-out", "mode-voice-text-out", "mode-text",
        "strictness-supportive", "strictness-standard", "strictness-demanding",
        "thinker-speech-voice", "thinker-speech-typed", "thinker-mode-voice", "thinker-mode-typed",
        "prior-problems-none", "name-known", "name-unknown",
    ]

    @Test("Every part ships in the bundle", arguments: parts)
    func ships(name: String) throws {
        #expect(!(try PromptLibrary.template(named: name)).trimmed.isEmpty)
    }

    @Test("Every note the code renders leaves no slot unfilled")
    func noSlotLeft() throws {
        var texts = [try TalkerPrompt.boardNote(InterviewConfig(dossier: Fixtures.dossier))]
        for mode in IOMode.allCases {
            for dossier in [Fixtures.dossier, Fixtures.designDossier, Fixtures.sqlDossier] {
                texts.append(try TalkerPrompt.modeNote(mode, dossier: dossier, dictionary: ["memo"], person: "learner"))
            }
        }
        texts += try Strictness.allCases.map { try TalkerPrompt.strictnessNote($0) }
        texts += [try TalkerPrompt.priorProblemsNote([]), try TalkerPrompt.nameNote(nil, person: "candidate"),
                  try TalkerPrompt.nameNote("Ada", person: "learner")]
        for text in texts {
            #expect(PromptLibrary.placeholders(in: text).isEmpty, "\(text.prefix(80))")
            #expect(!text.hasSuffix("\n"))
        }
    }

    @Test("A voice session's speech notes name this question's words and no other's")
    func mishearingsAreTheQuestions() throws {
        let dossiers = [Fixtures.dossier, Fixtures.designDossier, Fixtures.mlDossier, Fixtures.sqlDossier]
        for dossier in dossiers {
            let terms = TalkerPrompt.questionTerms(dossier)
            let notes = [try TalkerPrompt.modeNote(.voice, dossier: dossier), try ThinkerSession(config: InterviewConfig(dossier: dossier, mode: .voice)).systemPrompt]
            for note in notes { for term in terms { #expect(note.contains("\"\(term)\""), "\(dossier.id): \(term)") } }
            let others = Set(dossiers.filter { $0.id != dossier.id }.flatMap(TalkerPrompt.questionTerms)).subtracting(terms)
            let mode = try TalkerPrompt.modeNote(.voice, dossier: dossier)
            for term in others { #expect(!mode.contains("\"\(term)\""), "\(dossier.id) names \(term)") }
        }
        // A question with no words of its own gets no list, only the rule.
        var bare = Fixtures.designDossier
        bare.vocabulary = []
        bare.solutionLadder = []
        #expect(try TalkerPrompt.likelyMishearings(bare).isEmpty)
        #expect(try TalkerPrompt.modeNote(.voice, dossier: bare).contains("mishears technical words. Assume"))
    }

    @Test("No Swift file of the talker or the thinker holds a drawing tag")
    func noTagsInSwift() throws {
        let core = URL(fileURLWithPath: #filePath).deletingLastPathComponent().deletingLastPathComponent()
            .deletingLastPathComponent().appendingPathComponent("Sources/OpenGrindCore")
        for folder in ["Talker", "Thinker"] {
            let dir = core.appendingPathComponent(folder)
            let files = try FileManager.default.contentsOfDirectory(atPath: dir.path).filter { $0.hasSuffix(".swift") }
            #expect(!files.isEmpty)
            for file in files {
                // Comments may name a tag; code may not hold one.
                let code = try String(contentsOf: dir.appendingPathComponent(file), encoding: .utf8)
                    .split(separator: "\n").filter { !$0.trimmingCharacters(in: .whitespaces).hasPrefix("//") }
                #expect(!code.contains { $0.contains("[BOARD") }, "\(folder)/\(file)")
            }
        }
    }
}
