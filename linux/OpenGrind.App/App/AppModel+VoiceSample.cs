using OpenGrind.Session;
using OpenGrind.Speech;

namespace OpenGrind.App;

public sealed partial class AppModel
{
    private AddVoiceModel? addVoice;
    public AddVoiceModel? AddVoice { get => addVoice; private set => Set(ref addVoice, value); }

    public void PresentAddVoice(Guid? host)
    {
        if (AddVoice is not null) return;
        StopVoiceSample();
        AddVoice = MakeAddVoice(host);
    }

    public void CloseAddVoice(ClonedVoice? saving)
    {
        if (saving is not null) AddClonedVoice(saving);
        AddVoice = null;
    }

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

    public ClonedVoiceFiles ClonedVoiceFiles => new(Paths.Audio);
    public string ClonedVoiceClip(ClonedVoice voice) => ClonedVoiceFiles.Clip(voice);
    public bool ClonedVoiceClipExists(ClonedVoice voice) => ClonedVoiceFiles.ClipExists(voice);

    /// Add a voice's model for `host`: uses `SpeakerClipPlayer` (PipeWire/PulseAudio) on Linux, or `SilentClipPlayer` in demo mode.
    internal AddVoiceModel MakeAddVoice(Guid? host) => new(
        host, AddVoiceBackend(), new VoiceRecorder(Options.Demo ? VoiceRecorder.Environment.Demo : VoiceRecorder.Environment.Microphone),
        Options.Demo || !OperatingSystem.IsLinux() ? new SilentClipPlayer() : new SpeakerClipPlayer());

    private AddVoiceModel.Backend AddVoiceBackend()
    {
        var files = ClonedVoiceFiles;
        Func<string, Task<float[]>> read = path => Task.Run(() => VoiceClip.Read(path));
        if (Options.Demo)
        {
            return new AddVoiceModel.Backend(
                read,
                async (id, clip, progress) =>
                {
                    files.Write(clip, id);
                    foreach (var fraction in new[] { 0.0, 0.3, 0.65, 1.0 })
                    {
                        await progress(new VoiceCloneStep.DownloadingEncoder(fraction));
                        await Task.Delay(TimeSpan.FromMilliseconds(600));
                    }
                    await progress(new VoiceCloneStep.Encoding());
                    await Task.Delay(TimeSpan.FromMilliseconds(900));
                },
                id =>
                {
                    files.Delete(id);
                    return Task.CompletedTask;
                });
        }
        var stack = Speech();
        return new AddVoiceModel.Backend(
            read,
            async (id, clip, progress) =>
            {
                files.Write(clip, id);
                await stack.CloneVoice(id, progress);
            },
            id =>
            {
                files.Delete(id);
                stack.ForgetClone(id);
                return Task.CompletedTask;
            });
    }
}
