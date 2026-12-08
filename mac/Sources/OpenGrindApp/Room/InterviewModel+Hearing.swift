import OpenGrindCore
import OpenGrindSession

/// Push-to-talk and what the ears made of the room, for the dock and the debug drawer.
extension InterviewModel {
    /// The key held to talk, when this interview listens only while it is held.
    var talkKey: TalkKey? {
        if isDemo, let previewTalk { return previewTalk.key }
        return usesMicrophone ? state.talkKey : nil
    }

    /// The talk key or the hold button is down.
    var isTalkHeld: Bool {
        if isDemo, let previewTalk { return previewTalk.held }
        return state.isTalkHeld
    }

    /// The key or the dock's button went down or up. Ignored without push-to-talk, and while
    /// muted the session ignores it too (mute wins).
    func setTalkHeld(_ held: Bool) {
        guard isLive, talkKey != nil else { return }
        talkQueue?.yield(held)
    }

    var roomMeasurement: RoomMeasurement? {
        if isDemo, let previewHearing { return previewHearing.room }
        return snapshot.room
    }

    var droppedFragments: [DroppedFragment] {
        if isDemo, let previewHearing { return previewHearing.dropped }
        return snapshot.droppedFragments
    }
}
