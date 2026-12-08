using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The interviewer's voice for the chosen engine: the engine's own voices, then (PocketTTS) the cloned ones under "Your voices" with a Clone badge, and,
/// where it is offered, "Add a voice…". Settings → Voice and the setup screen.
public sealed partial class VoiceDropdown : UserControl
{
    private abstract record Choice
    {
        public sealed record Voice(string? Id) : Choice;
        public sealed record Add : Choice;
    }

    public VoiceDropdown(VoiceSettings voice, IReadOnlyList<ClonedVoice> clones, Action<string?> choose, Action? addVoice = null)
    {
        var items = VoiceCatalog.Options(voice.Engine, clones).Select(option =>
            new DropdownItem(new Choice.Voice(option.Id), option.Name, Group: option.Group, Subtitle: option.Subtitle,
                Badges: option.IsClone ? [new DropdownBadge("Clone", DropdownTone.Accent)] : null)).ToList();
        if (voice.Engine == VoiceEngine.Pocket && addVoice is not null)
        {
            // An unnamed group: a rule above it, no header.
            items.Add(new DropdownItem(new Choice.Add(), "Add a voice…", Group: "", SystemImage: "plus"));
        }
        Content = new Dropdown("Voice", items, new Choice.Voice(voice.Voice), id =>
        {
            switch (id)
            {
                case Choice.Voice picked: choose(picked.Id); break;
                case Choice.Add: addVoice?.Invoke(); break;
            }
        }, placeholder: VoiceCatalog.Name(voice, clones));
        IsTabStop = false;
    }
}
