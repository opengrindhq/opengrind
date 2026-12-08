// Not in the Mac's AppModel.swift as a member of its own: `AppModel.presentAddVoice` makes the sheet's model inline, with `addVoiceBackend()`. Here
// they are one method, which `PresentAddVoice` calls.
using OpenGrind.Session;
using OpenGrind.Speech;

namespace OpenGrind.App;

public sealed partial class AppModel
{
    /// Add a voice's model for the view `host`: the real microphone and speakers, or the demo's made-up ones.
    internal AddVoiceModel MakeAddVoice(Guid? host) => new(
        host, AddVoiceBackend(), new VoiceRecorder(Options.Demo ? VoiceRecorder.Environment.Demo : VoiceRecorder.Environment.Microphone),
        Options.Demo || !OperatingSystem.IsWindows() ? new SilentClipPlayer() : new SpeakerClipPlayer());

    /// Reading, cloning and deleting for Add a voice. The demo's writes its clip under the demo's data root and makes no voice: it walks
    /// through the steps and its sample is silent.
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
