import OpenGrindSession
import SwiftUI

/// Push-to-talk in the control dock: a button to hold while speaking, which also shows when the
/// talk key is held. Idle it reads "Hold to talk" with the key; held it fills with the accent
/// and says who is listening; muted it steps back, since mute wins over a held key. The interview
/// room's dock and a Codebase room's call both use it.
struct HoldToTalkControl: View {
    let key: TalkKey
    /// Who is listening.
    let name: String
    let isHeld: Bool
    let isMuted: Bool
    let isLive: Bool
    let setHeld: (Bool) -> Void
    @State private var pressing = false

    init(key: TalkKey, name: String, isHeld: Bool, isMuted: Bool, isLive: Bool, setHeld: @escaping (Bool) -> Void) {
        self.key = key
        self.name = name
        self.isHeld = isHeld
        self.isMuted = isMuted
        self.isLive = isLive
        self.setHeld = setHeld
    }

    /// The interview room's dock.
    init(model: InterviewModel, key: TalkKey) {
        self.init(key: key, name: model.setup.interviewerName, isHeld: model.isTalkHeld, isMuted: model.state.isMicrophoneMuted,
                  isLive: model.isLive, setHeld: { [model] held in model.setTalkHeld(held) })
    }

    var body: some View {
        let held = isHeld && !isMuted
        let muted = isMuted
        let shape = RoundedRectangle(cornerRadius: 9, style: .continuous)
        HStack(spacing: 9) {
            ZStack {
                Circle()
                    .fill(held ? Palette.onAccent.opacity(0.22) : Palette.accentTint)
                    .frame(width: 22, height: 22)
                Image(systemName: held ? "waveform" : "hand.point.up.left.fill")
                    .font(.ui(10.5, .semibold))
                    .foregroundStyle(held ? Palette.onAccent : Palette.accentText)
                    .symbolEffect(.variableColor.iterative, isActive: held)
            }
            VStack(alignment: .leading, spacing: 1) {
                Text(muted ? "Muted" : held ? "\(name) hears you" : "Hold to talk")
                    .font(.ui(12.5, .semibold))
                    .foregroundStyle(held ? Palette.onAccent : muted ? Palette.label3 : Palette.label)
                HStack(spacing: 5) {
                    if muted {
                        Text("Unmute to talk")
                    } else if held {
                        Text("Let go to send")
                    } else {
                        KeyHint(key.symbol, style: .cap)
                        Text("or hold here")
                    }
                }
                .font(.ui(11))
                .foregroundStyle(held ? Palette.onAccent.opacity(0.8) : Palette.label3)
            }
            Spacer(minLength: 0)
        }
        .padding(.leading, 8)
        .padding(.trailing, 10)
        .frame(width: 184, height: 40)
        .background(held ? AnyShapeStyle(Palette.accentGradient) : AnyShapeStyle(Palette.panel), in: shape)
        .overlay(shape.strokeBorder(held ? Color.clear : Palette.line, lineWidth: 1))
        .opacity(muted || !isLive ? 0.6 : 1)
        .contentShape(shape)
        .gesture(DragGesture(minimumDistance: 0)
            .onChanged { _ in
                guard !pressing else { return }
                pressing = true
                setHeld(true)
            }
            .onEnded { _ in
                pressing = false
                setHeld(false)
            })
        .animation(.easeOut(duration: 0.12), value: held)
        .help("Hold to talk: hold \(key.displayName) or this button while you speak; let go to hand \(name) the turn.")
        .accessibilityElement(children: .ignore)
        .accessibilityLabel(held ? "Talking" : "Hold to talk")
        .accessibilityHint("Hold \(key.displayName) while you speak")
        .accessibilityAddTraits(.isButton)
    }
}
