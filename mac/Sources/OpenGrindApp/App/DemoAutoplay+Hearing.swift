import Foundation
import OpenGrindCore
import OpenGrindSession

/// The tour's push-to-talk and hearing pictures. The demo interview is typed and has no ears,
/// so the room is drawn as a voice interview would show them (`previewTalk`, `previewHearing`);
/// nothing opens the microphone.
extension DemoAutoplay {
    /// The dock with Hold to talk, idle and held, and the debug drawer's Hearing tab. Call with
    /// the room previewing voice mode.
    static func hearingRoom(_ room: InterviewModel) async {
        room.previewTalk = (.rightOption, false)
        step("dock: hold to talk on, key up")
        await snap("room-voice-hold-to-talk")
        room.previewTalk = (.rightOption, true)
        step("dock: hold to talk, key held")
        await snap("room-voice-talking")
        room.previewTalk = nil

        room.previewHearing = (sampleRoom, sampleDropped)
        room.showDebugDrawer = true
        step("debug drawer on Hearing")
        await pause(1)
        await snap("room-debug-hearing")
        room.showDebugDrawer = false
        room.previewHearing = nil
        await pause(0.5)
    }

    /// Settings → Voice scrolled to Hearing you, with Hold to talk on so the key choice shows.
    static func hearingSettings(_ app: AppModel) async {
        let saved = app.settings.hearing
        app.settings.hearing.holdToTalk = true
        app.settings.hearing.room = .noisy
        step("Settings → Voice: hold to talk on, noisy room")
        await pause(1)
        await scrollFront(to: 100_000)
        await snap("settings-voice-hearing")
        await openList("Key", name: "settings-voice-talk-key-list")
        app.settings.hearing = saved
        await pause(0.5)
    }

    /// What a quiet room measured like on the noise bench (room at −62 dBFS).
    static let sampleRoom = RoomMeasurement(
        outcome: .measured, seconds: 2.0, floorDB: -64.7, noiseDB: -58.8, peakVoice: 0.41, marginDB: 10, thresholdDB: -54.7)

    /// Two fragments the bench's noises became, as the filter logged them.
    static let sampleDropped = [
        DroppedFragment(
            at: 312, text: "Mm.", reason: "1 word, 0.14 s voiced, voice 0.28",
            evidence: SpeechEvidence(speechSeconds: 0.26, voicedSeconds: 0.14, peakVoice: 0.56, meanVoice: 0.28,
                                     peakAboveFloorDB: 19, recognizerConfidence: 0.66, streamingHeard: false)),
        DroppedFragment(
            at: 405, text: "Okay.", reason: "1 word, 0.08 s voiced, voice 0.74, recogniser 0.54",
            evidence: SpeechEvidence(speechSeconds: 0.18, voicedSeconds: 0.08, peakVoice: 0.85, meanVoice: 0.74,
                                     peakAboveFloorDB: 31, recognizerConfidence: 0.54, streamingHeard: false)),
    ]
}
