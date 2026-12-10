using OpenGrind.Session;
using OpenGrind.Speech;

namespace OpenGrind.App;

/// Voices offered by the Settings / Setup pickers on Linux (PocketTTS, Kokoro, and `espeak-ng` system voices).
public static class VoiceCatalog
{
    public sealed record Option(string? Id, string Name, bool IsClone = false, string? Subtitle = null, string? Group = null);

    public sealed record PocketVoice(string Id, string Name, string Description);

    public static readonly PocketVoice[] PocketVoices =
    [
        new("michael", "Michael", "Male"), new("eve", "Eve", "Female"), new("jane", "Jane", "Female"), new("alba", "Alba", "Female"),
        new("bill_boerst", "Bill Boerst", "Male"), new("caro_davy", "Caro Davy", "Female"), new("peter_yearsley", "Peter Yearsley", "Male"),
        new("stuart_bell", "Stuart Bell", "Male"), new("anna", "Anna", "Female"), new("azelma", "Azelma", "Female"), new("charles", "Charles", "Male"),
        new("eponine", "Eponine", "Female"), new("fantine", "Fantine", "Female"), new("george", "George", "Male"), new("paul", "Paul", "Male"),
        new("vera", "Vera", "Female"),
    ];

    public const string DefaultPocketVoice = "michael";

    public static List<Option> Options(VoiceEngine engine, IEnumerable<ClonedVoice>? clones = null)
    {
        clones ??= [];
        switch (engine)
        {
            case VoiceEngine.Pocket:
                return
                [
                    .. PocketVoices.Select(v => new Option(v.Id == DefaultPocketVoice ? null : v.Id, v.Name, Subtitle: v.Description)),
                    .. clones.Select(c => new Option(VoiceSettings.CloneVoice(c.Id).Voice, c.Name, IsClone: true, Group: "Your voices")),
                ];
            case VoiceEngine.Kokoro:
                return
                [
                    new Option(null, "Heart", Subtitle: "American, female"),
                    .. new (string, string, string)[]
                    {
                        ("af_alloy", "Alloy", "American, female"), ("af_nova", "Nova", "American, female"), ("af_sky", "Sky", "American, female"),
                        ("am_adam", "Adam", "American, male"), ("am_echo", "Echo", "American, male"), ("am_fenrir", "Fenrir", "American, male"),
                        ("am_onyx", "Onyx", "American, male"), ("am_puck", "Puck", "American, male"), ("bf_alice", "Alice", "British, female"),
                        ("bf_lily", "Lily", "British, female"), ("bm_daniel", "Daniel", "British, male"), ("bm_george", "George", "British, male"),
                        ("hf_beta", "Beta", "Indian, female"), ("hm_omega", "Omega", "Indian, male"),
                    }.Select(v => new Option(v.Item1, v.Item2, Subtitle: v.Item3)),
                ];
            default:
                return [new Option(null, "Best installed voice"), .. SystemVoices().Select(v => new Option(v.Id, $"{v.Name} ({v.Language})"))];
        }
    }

    /// English voices installed for Linux `espeak-ng`.
    public static List<(string Id, string Name, string Language)> SystemVoices()
    {
        try
        {
            return [.. LinuxSystemVoiceEngine.ListVoices().Select(v => (v.Id, v.Name, v.Id))];
        }
        catch { return []; }
    }

    public static VoiceSettings KeepingVoice(VoiceSettings voice, IEnumerable<ClonedVoice> clones)
    {
        if (voice.Voice is null || !Options(voice.Engine, clones).All(o => o.Id != voice.Voice)) return voice;
        return voice with { Voice = null };
    }

    public static string Name(VoiceSettings voice, IEnumerable<ClonedVoice> clones)
    {
        if (Options(voice.Engine, clones).FirstOrDefault(o => o.Id == voice.Voice) is { } option) return option.Name;
        return voice.IsClone ? "Deleted voice" : "Default";
    }
}
