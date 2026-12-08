import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindSession

/// A Build round's editor opens with a project text: the starter is nobody's code, read back
/// through the editor's project, and a line typed in any file is one of theirs.
@Suite struct BuildStarterOwnCodeTests {
    @Test("Staged and classic project starters count nothing, in every language", arguments: CodeLanguage.programming)
    func projectStarters(language: CodeLanguage) {
        for format in [BuildFormat.implementation, .classic] {
            var dossier = BuildFixtures.dossier()
            dossier.buildRound = BuildRoundNotes(format: format)
            let starter = ProblemCatalog.buildRoundStarter(for: dossier, language: language)
            // As the editor sends it back: parsed into files, then written as one text again.
            var project = BuildProjectText.project(from: starter, language: language, signature: dossier.signature)
            #expect(OwnCode.count(in: BuildProjectText.text(project), starter: starter) == 0, "\(format) \(language)")
            project.files["notes.txt"] = "first idea\n"
            #expect(OwnCode.lines(in: BuildProjectText.text(project), starter: starter) == ["first idea"], "\(format) \(language)")
        }
    }
}
