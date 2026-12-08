using OpenGrind.Core;
using OpenGrind.Session;
using Model = OpenGrind.Session.ModelManager.Model;

namespace OpenGrind.App.Tests;

/// The setup screen's Start: when it may be pressed, the line beside it while it can't, and a blocked card going back to the choices once its
/// cause is fixed elsewhere.
public class SetupStartTests
{
    private static SessionReadiness Readiness(SessionKind kind, IOMode mode, SessionReadiness.Chat? chat = null, HashSet<Model>? downloaded = null,
        MicrophoneAuthorization microphone = MicrophoneAuthorization.Authorized, bool teacher = false) =>
        new(SessionReadinessTests.Inputs(kind, mode, chat, downloaded: downloaded, microphone: microphone, teacher: teacher));

    [Fact]
    public void PracticeAlwaysStartsOthersWaitForReadiness()
    {
        var missing = Readiness(SessionKind.Learn, IOMode.Text, new SessionReadiness.Chat.MissingKey(APIKeyAccount.Anthropic), [], teacher: true);
        Assert.True(SetupModel.CanStart(SessionKind.Practice, missing));
        Assert.False(SetupModel.CanStart(SessionKind.Learn, missing));
        Assert.False(SetupModel.CanStart(SessionKind.Interview, missing));
        var ready = Readiness(SessionKind.Interview, IOMode.Text);
        Assert.True(SetupModel.CanStart(SessionKind.Interview, ready));
    }

    [Fact]
    public void WaitingLineNamesWhatIsLeft()
    {
        var ready = Readiness(SessionKind.Interview, IOMode.Text);
        Assert.Null(SetupModel.WaitingLine(ready, downloading: false));
        var key = Readiness(SessionKind.Interview, IOMode.Text, new SessionReadiness.Chat.MissingKey(APIKeyAccount.Anthropic));
        Assert.Equal("Add the key to start.", SetupModel.WaitingLine(key, downloading: false));
        var rejected = Readiness(SessionKind.Interview, IOMode.Text, new SessionReadiness.Chat.RejectedKey(APIKeyAccount.Anthropic));
        Assert.Equal("Check the key to start.", SetupModel.WaitingLine(rejected, downloading: false));
        var both = Readiness(SessionKind.Interview, IOMode.Voice, new SessionReadiness.Chat.MissingKey(APIKeyAccount.Anthropic), []);
        Assert.Equal("Add the key and download the voice to start.", SetupModel.WaitingLine(both, downloading: false));
        Assert.Equal("Add the key and wait for the voice download to start.", SetupModel.WaitingLine(both, downloading: true));
        var three = Readiness(SessionKind.Interview, IOMode.Voice, new SessionReadiness.Chat.RejectedKey(APIKeyAccount.Anthropic), [], MicrophoneAuthorization.Denied);
        Assert.Equal("Check the key, download the voice and allow the microphone to start.", SetupModel.WaitingLine(three, downloading: false));
    }

    [Fact]
    public void BlockedCardGoesBackOnlyWhenItsItemGoes()
    {
        var noKey = Readiness(SessionKind.Interview, IOMode.Text, new SessionReadiness.Chat.MissingKey(APIKeyAccount.Anthropic));
        var ready = Readiness(SessionKind.Interview, IOMode.Text);
        Assert.True(SetupModel.BlockerFixed(new SessionBlocker.MissingAPIKey(APIKeyAccount.Anthropic), noKey, ready));
        Assert.True(SetupModel.BlockerFixed(new SessionBlocker.ApiKeyRejected("401"), noKey, ready));
        // Readiness never saw it (a key the server refused): stay on the card.
        Assert.False(SetupModel.BlockerFixed(new SessionBlocker.ApiKeyRejected("401"), ready, ready));
        // Something else changed: stay.
        Assert.False(SetupModel.BlockerFixed(new SessionBlocker.MissingAPIKey(APIKeyAccount.Anthropic), noKey, noKey));

        var noVoice = Readiness(SessionKind.Interview, IOMode.Voice, downloaded: []);
        var voice = Readiness(SessionKind.Interview, IOMode.Voice);
        Assert.True(SetupModel.BlockerFixed(new SessionBlocker.SpeechModelsMissing([Model.Vad]), noVoice, voice));
        Assert.False(SetupModel.BlockerFixed(new SessionBlocker.MissingAPIKey(APIKeyAccount.Anthropic), noVoice, voice), "a download doesn't fix a key");
        // Causes readiness doesn't know about never go back by themselves.
        Assert.False(SetupModel.BlockerFixed(new SessionBlocker.SpeechUnavailable(), noVoice, voice));
        Assert.False(SetupModel.BlockerFixed(new SessionBlocker.ModelsUnavailable([]), noKey, ready));
    }

    // MARK: - Teaching style

    /// The rest of the Mac's teaching-style tests (the Teaching row's conditions, the remembered style Start passes, and a lesson's
    /// prefill) read a `SetupModel` made with an `AppModel`, which the App tests don't build; the Format part is here.
    [Fact]
    public void TheTeachingStyleHasPlainNamesAndNotes()
    {
        Assert.Equal(["Walkthrough", "Socratic"], Enum.GetValues<TeachingStyle>().Select(Format.Teaching));
        Assert.Equal("Sam explains the solution step by step; stop Sam any time to ask.", Format.TeachingDetail(TeachingStyle.Walkthrough, teacher: "Sam"));
        Assert.Equal("Sam asks and you work each step out.", Format.TeachingDetail(TeachingStyle.Socratic, teacher: "Sam"));
    }
}
