// Ported in part: which page shows. Missing: the microphone level check (`MicrophoneLevelMeter`), which comes with the voice part of the port.
namespace OpenGrind.App;

/// The welcome sheet's own state: which page shows. The key is the shared `APIKeyController`, the microphone permission is the app's, and the voice download
/// is the app's, so it goes on after the sheet closes and shows again when it opens.
public sealed class OnboardingModel : Observable
{
    public enum PageType { Checks, Toolchains }

    private PageType page = PageType.Checks;
    public PageType Page
    {
        get => page;
        set => Set(ref page, value);
    }

    public void Stop() { }
}
