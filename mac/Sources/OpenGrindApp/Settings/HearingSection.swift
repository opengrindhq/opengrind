import OpenGrindSession
import SwiftUI

/// Settings → Voice → Hearing you: how much it takes for a sound to count as you speaking, and
/// push-to-talk. Both apply from the next voice interview.
struct HearingSection: View {
    @Binding var hearing: HearingSettings
    let interviewer: String

    var body: some View {
        Section {
            LabeledContent {
                ChoiceTrack(options: RoomSensitivity.allCases, selection: $hearing.room, title: \.displayName)
                    .fixedSize()
            } label: {
                Text("Room")
                Text(hearing.room.explanation)
            }
            Toggle(isOn: $hearing.holdToTalk) {
                Text("Hold to talk")
                Text("\(interviewer) hears you only while you hold a key or the button in the room's dock; letting go hands over the turn. Voice interviews only.")
            }
            if hearing.holdToTalk {
                LabeledContent {
                    MenuPicker(title: "Key", selection: $hearing.talkKey, options: TalkKey.allCases, name: \.displayName)
                } label: {
                    Text("Key")
                    Text(keyNote)
                }
            }
        } header: {
            Text("Hearing you")
        } footer: {
            Text("Each voice interview also listens to the room for a moment before \(interviewer) speaks and sets its threshold from it.")
        }
    }

    private var keyNote: String {
        switch hearing.talkKey {
        case .rightOption, .rightCommand: "Held on its own it types nothing in the editor. ⌘M still mutes."
        case .function: "If fn is set to show emoji or start dictation (System Settings → Keyboard), pressing it alone does that too."
        }
    }
}
