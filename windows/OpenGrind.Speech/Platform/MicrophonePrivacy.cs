using System.Runtime.Versioning;
using Microsoft.Win32;
using OpenGrind.Session;

namespace OpenGrind.Speech;

/// The microphone privacy switch (Settings, Privacy and security, Microphone), as `MicrophoneGate`'s Windows half sees it. Windows has no
/// permission prompt for a desktop app: the switches are values in the registry, and a closed one makes the microphone deliver silence
/// without an error, which is why they are read before the microphone is opened. Three levels, each "Allow" or "Deny":
///
/// - the machine's (an administrator's, or a policy): `HKLM\...\CapabilityAccessManager\ConsentStore\microphone`;
/// - the person's: the same key under `HKCU`, "Microphone access";
/// - "Let desktop apps access your microphone": `NonPackaged` under it, which an unpackaged OpenGrind is held to. A packaged app
///   (MSIX) is held to its own entry, `<package family name>`, which Windows asks the person about on the first use.
///
/// Any one of them on "Deny" is a Denied; a machine's "Deny" is Restricted (the person can't change it). Missing values mean allowed.
public static class MicrophonePrivacy
{
    private const string Key = @"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\microphone";

    /// What the switches say now.
    public static MicrophoneAuthorization Read()
    {
        if (!OperatingSystem.IsWindows()) return MicrophoneAuthorization.Authorized;
        return ReadWindows();
    }

    [SupportedOSPlatform("windows")]
    private static MicrophoneAuthorization ReadWindows()
    {
        if (Denied(Registry.LocalMachine, "")) return MicrophoneAuthorization.Restricted;
        if (Denied(Registry.CurrentUser, "") || Denied(Registry.CurrentUser, @"\NonPackaged")) return MicrophoneAuthorization.Denied;
        return MicrophoneAuthorization.Authorized;
    }

    [SupportedOSPlatform("windows")]
    private static bool Denied(RegistryKey hive, string sub)
    {
        try
        {
            using var key = hive.OpenSubKey(Key + sub);
            return key?.GetValue("Value") is string value && value.Equals("Deny", StringComparison.OrdinalIgnoreCase);
        }
        catch { return false; }
    }

    /// Installs this reading as the session's: `SpeechStack.MicrophoneAuthorizationNow` follows the switches, and a request is answered by
    /// reading them again (there is nothing to ask).
    public static void Install()
    {
        SpeechStack.MicrophoneAuthorizationReader = Read;
        SpeechStack.MicrophoneAccessRequest = () => Task.FromResult(Read() == MicrophoneAuthorization.Authorized);
    }
}
