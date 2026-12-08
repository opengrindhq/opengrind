import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The setup screen's Start: when it may be pressed, the line beside it while it can't, and a
/// blocked card going back to the choices once its cause is fixed elsewhere.
@Suite("Setup start")
struct SetupStartTests {
    typealias R = SessionReadinessTests

    @Test func practiceAlwaysStartsOthersWaitForReadiness() {
        let missing = R.readiness(R.inputs(.learn, .text, chat: .missingKey(.anthropic), teacher: true))
        #expect(SetupModel.canStart(kind: .practice, readiness: missing))
        #expect(!SetupModel.canStart(kind: .learn, readiness: missing))
        #expect(!SetupModel.canStart(kind: .interview, readiness: missing))
        let ready = R.readiness(R.inputs(.interview, .text))
        #expect(SetupModel.canStart(kind: .interview, readiness: ready))
    }

    @Test func waitingLineNamesWhatIsLeft() {
        let ready = R.readiness(R.inputs(.interview, .text))
        #expect(SetupModel.waitingLine(ready, downloading: false) == nil)
        let key = R.readiness(R.inputs(.interview, .text, chat: .missingKey(.anthropic)))
        #expect(SetupModel.waitingLine(key, downloading: false) == "Add the key to start.")
        let both = R.readiness(R.inputs(.interview, .voice, chat: .missingKey(.anthropic), downloaded: []))
        #expect(SetupModel.waitingLine(both, downloading: false) == "Add the key and download the voice to start.")
        #expect(SetupModel.waitingLine(both, downloading: true) == "Add the key and wait for the voice download to start.")
        let three = R.readiness(R.inputs(.interview, .voice, chat: .rejectedKey(.anthropic), downloaded: [], microphone: .denied))
        #expect(SetupModel.waitingLine(three, downloading: false) == "Check the key, download the voice and allow the microphone to start.")
    }

    @Test func blockedCardGoesBackOnlyWhenItsItemGoes() {
        let noKey = R.readiness(R.inputs(.interview, .text, chat: .missingKey(.anthropic)))
        let ready = R.readiness(R.inputs(.interview, .text))
        #expect(SetupModel.blockerFixed(.missingAPIKey(.anthropic), from: noKey, to: ready))
        #expect(SetupModel.blockerFixed(.apiKeyRejected("401"), from: noKey, to: ready))
        // Readiness never saw it (a key the server refused): stay on the card.
        #expect(!SetupModel.blockerFixed(.apiKeyRejected("401"), from: ready, to: ready))
        // Something else changed: stay.
        #expect(!SetupModel.blockerFixed(.missingAPIKey(.anthropic), from: noKey, to: noKey))

        let noVoice = R.readiness(R.inputs(.interview, .voice, downloaded: []))
        let voice = R.readiness(R.inputs(.interview, .voice))
        #expect(SetupModel.blockerFixed(.speechModelsMissing([.vad]), from: noVoice, to: voice))
        #expect(!SetupModel.blockerFixed(.missingAPIKey(.anthropic), from: noVoice, to: voice), "a download doesn't fix a key")
        // Causes readiness doesn't know about never go back by themselves.
        #expect(!SetupModel.blockerFixed(.speechUnavailable, from: noVoice, to: voice))
        #expect(!SetupModel.blockerFixed(.modelsUnavailable([]), from: noKey, to: ready))
    }

    // MARK: - Teaching style

    @Test func theTeachingStyleHasPlainNamesAndNotes() {
        #expect(TeachingStyle.allCases.map(Format.teaching) == ["Walkthrough", "Socratic"])
        #expect(Format.teachingDetail(.walkthrough, teacher: "Sam") == "Sam explains the solution step by step; stop Sam any time to ask.")
        #expect(Format.teachingDetail(.socratic, teacher: "Sam") == "Sam asks and you work each step out.")
    }

    @MainActor @Test func theRememberedStyleIsTheOneStartPassesAndAnInterviewSheetOffersNone() async {
        let temp = TemporaryDirectory()
        let app = TestApp.make(options: LaunchOptions.parse(["/x/OpenGrind", "--data-root=\(temp.url.path)"]))
        app.stopWatchingNetwork()
        app.rememberChoices(language: .python, durationMinutes: 45, strictness: .standard, teaching: .socratic, mode: .text, voice: VoiceSettings())
        #expect(app.settings.interview.teaching == .socratic)
        // The sheet passes the old value when it didn't offer the row, so an interview start leaves it as it was.
        let entry = CatalogEntry(id: "hld-x", title: "X", difficulty: .medium, topics: [], modes: [.learn, .interview])
        let interview = SetupModel(app: app, entry: entry, isRandom: false, designLevel: .medium, kind: .interview)
        interview.teaching = .walkthrough
        #expect(!interview.offersTeachingStyle && interview.teachingToStart == .socratic)
        #expect(app.settings.interview.teaching == .socratic)
        _ = temp
    }
}
