import OpenGrindSession
import SwiftUI

/// The interviewer's voice for the chosen engine: the engine's own voices, then (PocketTTS) the
/// cloned ones under "Your voices" with a Clone badge, and, where it is offered, "Add a voice…".
/// Settings → Voice and the setup screen.
struct VoiceDropdown: View {
    @Binding var voice: VoiceSettings
    let clones: [ClonedVoice]
    /// Shown as the list's last row (PocketTTS only) when set.
    var addVoice: (() -> Void)?

    enum Choice: Hashable {
        case voice(String?)
        case add
    }

    var body: some View {
        Dropdown(
            title: "Voice", items: items, selection: Choice.voice(voice.voice),
            placeholder: VoiceCatalog.name(of: voice, clones: clones),
            onChoose: { choice in
                switch choice {
                case .voice(let id): voice.voice = id
                case .add: addVoice?()
                }
            })
    }

    private var items: [DropdownItem<Choice>] {
        var items = VoiceCatalog.options(for: voice.engine, clones: clones).map { option in
            DropdownItem(
                id: Choice.voice(option.id), title: option.name, subtitle: option.subtitle,
                badges: option.isClone ? [DropdownBadge(text: "Clone", tone: .accent)] : [],
                group: option.group)
        }
        if voice.engine == .pocket, addVoice != nil {
            // An unnamed group: a rule above it, no header.
            items.append(DropdownItem(id: .add, kind: .action, title: "Add a voice…", systemImage: "plus", group: ""))
        }
        return items
    }
}
