using OpenGrind.Session;

namespace OpenGrind.App;

/// Runs Google's sign-in page in the person's own browser (the Mac uses macOS's sign-in sheet, `ASWebAuthenticationSession`) and hands back the address Google
/// sends the answer to, so the page can use the person's existing Google session in their browser. The answer comes back one of two ways. For an installed package
/// it is a loopback address this app listens on for the one sign-in (`LoopbackRedirect`); Google's reversed-client-id scheme can't be declared in a
/// manifest. For a build with no package identity it is that scheme, which Windows opens this app for (`ProtocolActivation`). Either way `GoogleSignIn.Code`
/// checks the answer's `state` and where it came from.
public static class GoogleWebSignIn
{
    /// How long a sign-in waits for the page's answer before it gives up.
    private static readonly TimeSpan Patience = TimeSpan.FromMinutes(5);

    /// The loopback way: opens `url`, and returns what the browser asks `loopback` for. The same ending as the scheme's.
    public static async Task<Uri> Run(Uri url, LoopbackRedirect loopback, CancellationToken cancellationToken = default)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Patience);
        var answer = loopback.Wait(timeout.Token);
        try
        {
            if (!await Windows.System.Launcher.LaunchUriAsync(url)) throw new GoogleSignIn.SignInError.Google("Your browser couldn't be opened.");
            return await answer;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new GoogleSignIn.SignInError.Denied();
        }
    }

    /// Opens `url`; returns the callback address, or throws `GoogleSignIn.SignInError.Denied` when it is closed without an answer. Cancelling stops the wait.
    public static async Task<Uri> Run(Uri url, string callbackScheme, CancellationToken cancellationToken = default)
    {
        ProtocolActivation.Register(callbackScheme);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Patience);
        // The pipe is listening before the page opens, so a quick answer is never lost.
        var answer = ProtocolActivation.Wait(timeout.Token);
        try
        {
            if (!await Windows.System.Launcher.LaunchUriAsync(url)) throw new GoogleSignIn.SignInError.Google("Your browser couldn't be opened.");
            return await answer;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new GoogleSignIn.SignInError.Denied();
        }
    }
}
