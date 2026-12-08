using System.IO.Pipes;
using System.Text;
using Microsoft.Win32;

namespace OpenGrind.App;

/// How a web page hands the app something back (Google's sign-in answer comes back as an address on a scheme of the app's own). Windows starts the app
/// again with that address as its argument; the new process passes it to the running one through a named pipe and ends. No account, window or file is
/// made for it, and nothing but a sign-in waiting for its answer ever listens (the Mac's `ASWebAuthenticationSession` catches its callback itself).
public static class ProtocolActivation
{
    private static string PipeName => "OpenGrind.callback." + Environment.UserName;

    /// Makes Windows open `scheme:` addresses with this app, for this Windows user only (`HKCU`): the scheme is Google's reversed client id, so it can
    /// belong to no other program, and nothing is installed system-wide.
    public static void Register(string scheme)
    {
        var exe = Environment.ProcessPath;
        if (exe is null) return;
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{scheme}");
            key.SetValue("", "URL:OpenGrind sign-in");
            key.SetValue("URL Protocol", "");
            using var command = key.CreateSubKey(@"shell\open\command");
            command.SetValue("", $"\"{exe}\" \"%1\"");
        }
        catch (Exception e) { Log.Error($"Protocol {scheme}: {e.Message}"); }
    }

    /// At launch: when the arguments are a callback address, hands it to the app already running and says so (the caller then quits).
    public static bool TryForward(string[] arguments)
    {
        if (arguments.FirstOrDefault(a => a.StartsWith("com.googleusercontent.apps.", StringComparison.OrdinalIgnoreCase)) is not { } address) return false;
        try
        {
            using var client = new NamedPipeClientStream(".", PipeName, PipeDirection.Out);
            client.Connect(3000);
            var bytes = Encoding.UTF8.GetBytes(address);
            client.Write(bytes, 0, bytes.Length);
            client.Flush();
        }
        catch { }
        return true;
    }

    /// Waits for one callback address from a second launch, for as long as `cancellationToken` allows.
    public static async Task<Uri> Wait(CancellationToken cancellationToken)
    {
        using var server = new NamedPipeServerStream(PipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
        await server.WaitForConnectionAsync(cancellationToken);
        using var reader = new StreamReader(server, Encoding.UTF8);
        var text = (await reader.ReadToEndAsync(cancellationToken)).Trim();
        return new Uri(text);
    }
}
