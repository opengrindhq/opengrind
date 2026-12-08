// Ported in part: the list of cloned voices and the sheet that adds one. The speech stack, the sample player and the downloads are in AppModel.cs, where the Mac has them.
using OpenGrind.Session;

namespace OpenGrind.App;

public sealed partial class AppModel
{
    private AddVoiceModel? addVoice;
    /// The Add a voice sheet while it is open.
    public AddVoiceModel? AddVoice
    {
        get => addVoice;
        private set => Set(ref addVoice, value);
    }

    public void PresentAddVoice(Guid? host)
    {
        if (AddVoice is not null) return;
        StopVoiceSample();
        AddVoice = MakeAddVoice(host);
    }

    /// The sheet closed; `voice` is the one it made, if Save was pressed.
    public void CloseAddVoice(ClonedVoice? saving)
    {
        if (saving is not null) AddClonedVoice(saving);
        AddVoice = null;
    }

    /// Adds a voice to the list and makes it the interviewer's.
    public void AddClonedVoice(ClonedVoice voice) => UpdateSettings(p =>
    {
        p.ClonedVoices.RemoveAll(v => v.Id == voice.Id);
        p.ClonedVoices.Add(voice);
        p.Voice = VoiceSettings.CloneVoice(voice.Id);
    });

    public void RenameClonedVoice(Guid id, string name)
    {
        name = name.Trim();
        if (name.Length == 0) return;
        UpdateSettings(p =>
        {
            var index = p.ClonedVoices.FindIndex(v => v.Id == id);
            if (index >= 0) p.ClonedVoices[index] = p.ClonedVoices[index] with { Name = name };
        });
    }

    /// Deletes a voice and its files. Whatever had it chosen (Settings, an open setup) goes back to the default voice.
    public void DeleteClonedVoice(Guid id)
    {
        if (Settings.ClonedVoices.FirstOrDefault(v => v.Id == id) is not { } voice) return;
        if (voiceSamplePlayer?.Current?.CloneID == id) StopVoiceSample();
        UpdateSettings(p =>
        {
            p.ClonedVoices.RemoveAll(v => v.Id == id);
            if (p.Voice.CloneID == id) p.Voice = new VoiceSettings();
        });
        if (Setup is { } open && open.Voice.CloneID == id) open.Voice = new VoiceSettings();
        ClonedVoiceFiles.Delete(voice);
        if (speechStack is { } stack) stack.ForgetClone(id);
    }

    /// Where cloned voices' recordings and embeddings are kept.
    public ClonedVoiceFiles ClonedVoiceFiles => new(Paths.Audio);

    /// Where a cloned voice's recording is kept (`ClonedVoiceFiles`).
    public string ClonedVoiceClip(ClonedVoice voice) => ClonedVoiceFiles.Clip(voice);

    public bool ClonedVoiceClipExists(ClonedVoice voice) => ClonedVoiceFiles.ClipExists(voice);
}
