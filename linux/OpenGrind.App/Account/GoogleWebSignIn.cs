using OpenGrind.Session;

namespace OpenGrind.App;

/// Runs Google's sign-in page in the person's own browser via `xdg-open` (`PackageUpdates.OpenUrl`) and receives the
/// callback on a local loopback listener (`LoopbackRedirect`).
public static class GoogleWebSignIn
{
    private static readonly TimeSpan Patience = TimeSpan.FromMinutes(5);

    public static async Task<Uri> Run(Uri url, LoopbackRedirect loopback, CancellationToken cancellationToken = default)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Patience);
        var answer = loopback.Wait(timeout.Token);
        try
        {
            if (!PackageUpdates.TryOpenUrl(url)) throw new GoogleSignIn.SignInError.Google("Your browser couldn't be opened.");
            return await answer;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new GoogleSignIn.SignInError.Denied();
        }
    }

    public static Task<Uri> Run(Uri url, string callbackScheme, CancellationToken cancellationToken = default)
    {
        _ = url;
        _ = callbackScheme;
        _ = cancellationToken;
        return Task.FromException<Uri>(new GoogleSignIn.SignInError.Google("Google sign-in on Linux uses a desktop loopback client."));
    }
}
