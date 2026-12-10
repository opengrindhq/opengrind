using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using Avalonia.Controls;
using Avalonia.Threading;

namespace OpenGrind.App;

/// One OpenGrind at a time on a data root, mirroring macOS' single window and Windows' `AppInstance`:
/// two instances would fight over the microphone and write to the same `user.db`.
/// A second launch connects to the first instance's Unix domain socket, asks it to activate, and exits.
public static class SingleWindow
{
    private static readonly Lock gate = new();
    private static InstanceHandle? primary;
    private static Action? onActivate;

    /// True when an OpenGrind on the same data root is already running: it has been asked to come forward, and this launch should end.
    public static async Task<bool> HandOff(string dataRoot)
    {
        var (handedOff, handle) = await TryHandOff(dataRoot, () =>
        {
            Action? callback;
            lock (gate) callback = onActivate;
            callback?.Invoke();
        }).ConfigureAwait(false);
        if (handedOff) return true;
        if (handle is not null)
        {
            lock (gate)
            {
                primary?.Dispose();
                primary = handle;
            }
            AppDomain.CurrentDomain.ProcessExit += (_, _) => Release();
        }
        return false;
    }

    /// Releases the process-wide single-instance socket (called at exit or in tests).
    public static void Release()
    {
        InstanceHandle? handle;
        lock (gate)
        {
            handle = primary;
            primary = null;
            onActivate = null;
        }
        handle?.Dispose();
    }

    /// In the running app: a second launch brings `window` to the front.
    public static void BringForwardOnRelaunch(Window window)
    {
        lock (gate)
        {
            onActivate = () => Dispatcher.UIThread.Post(() =>
            {
                try
                {
                    if (window.WindowState == WindowState.Minimized) window.WindowState = WindowState.Normal;
                    window.Activate();
                }
                catch (Exception e) { Log.Error($"Single window: {e.Message}"); }
            });
        }
    }

    /// Testable single-instance check and lock acquisition without mutating process-wide static state.
    internal static async Task<(bool HandedOff, InstanceHandle? Handle)> TryHandOff(string dataRoot, Action? activate = null)
    {
        var path = SocketPath(dataRoot);
        var lockPath = path + ".lock";
        EnsureSocketDirectory(path);

        for (var attempt = 0; attempt < 2; attempt++)
        {
            FileStream? lockFile = null;
            try
            {
                lockFile = new FileStream(lockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException)
            {
                // Another instance holds the lockfile: ask it to come forward (retry briefly if it is still binding its socket).
                for (var wait = 0; wait < 10; wait++)
                {
                    if (await TryNotifyExisting(path).ConfigureAwait(false)) return (true, null);
                    await Task.Delay(50).ConfigureAwait(false);
                }
                return (true, null);
            }
            catch (Exception e)
            {
                Log.Error($"Single window lock: {e.Message}");
                return (false, null);
            }

            try
            {
                if (Path.Exists(path))
                {
                    try { File.Delete(path); } catch { }
                }
                var listener = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
                try
                {
                    listener.Bind(new UnixDomainSocketEndPoint(path));
                    if (!OperatingSystem.IsWindows())
                        try { File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite); } catch { }
                    listener.Listen(8);
                }
                catch
                {
                    listener.Dispose();
                    throw;
                }
                return (false, new InstanceHandle(listener, path, lockFile, lockPath, activate));
            }
            catch (SocketException ex) when (ex.SocketErrorCode == SocketError.AddressAlreadyInUse && attempt == 0)
            {
                lockFile.Dispose();
                if (await TryNotifyExisting(path).ConfigureAwait(false)) return (true, null);
            }
            catch (Exception e)
            {
                lockFile.Dispose();
                Log.Error($"Single window: {e.Message}");
                return (false, null);
            }
        }
        return (false, null);
    }

    /// Deterministic short Unix domain socket path for `dataRoot` (always well below Linux's 108-byte `sun_path` limit).
    internal static string SocketPath(string dataRoot)
    {
        var full = Path.GetFullPath(dataRoot).TrimEnd('/');
        if (full.Length == 0) full = "/";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(full));
        var tag = Convert.ToHexString(hash, 0, 6).ToLowerInvariant();
        var fileName = $"og-{tag}.sock";

        var runtimeDir = Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR");
        if (!string.IsNullOrWhiteSpace(runtimeDir) && Directory.Exists(runtimeDir))
        {
            var candidate = Path.Combine(runtimeDir, "opengrind", fileName);
            if (Encoding.UTF8.GetByteCount(candidate) < 100) return candidate;
        }
        var uid = GetUidTag();
        return Path.Combine(Path.GetTempPath(), $"opengrind-{uid}", fileName);
    }

    private static string GetUidTag()
    {
        try
        {
            var status = File.ReadAllText("/proc/self/status");
            foreach (var line in status.Split('\n'))
            {
                if (line.StartsWith("Uid:", StringComparison.Ordinal))
                {
                    var parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2) return parts[1];
                }
            }
        }
        catch { }
        return Environment.UserName.Length > 0 ? Environment.UserName : "user";
    }

    private static void EnsureSocketDirectory(string socketPath)
    {
        var dir = Path.GetDirectoryName(socketPath);
        if (string.IsNullOrEmpty(dir)) return;
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
            if (!OperatingSystem.IsWindows())
                try { File.SetUnixFileMode(dir, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute); } catch { }
        }
    }

    private static async Task<bool> TryNotifyExisting(string socketPath)
    {
        if (!Path.Exists(socketPath)) return false;
        try
        {
            using var client = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
            using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(500));
            await client.ConnectAsync(new UnixDomainSocketEndPoint(socketPath), cts.Token).ConfigureAwait(false);
            var payload = "ACTIVATE\n"u8.ToArray();
            await client.SendAsync(payload, SocketFlags.None, cts.Token).ConfigureAwait(false);
            return true;
        }
        catch
        {
            return false;
        }
    }

    internal sealed class InstanceHandle : IDisposable
    {
        private readonly Socket listener;
        private readonly string socketPath;
        private readonly FileStream lockFile;
        private readonly string lockPath;
        private readonly Action? onActivate;
        private readonly CancellationTokenSource stop = new();
        private readonly Task acceptTask;
        private int disposed;

        public InstanceHandle(Socket listener, string socketPath, FileStream lockFile, string lockPath, Action? onActivate)
        {
            this.listener = listener;
            this.socketPath = socketPath;
            this.lockFile = lockFile;
            this.lockPath = lockPath;
            this.onActivate = onActivate;
            acceptTask = Task.Run(AcceptLoop);
        }

        private async Task AcceptLoop()
        {
            var buffer = new byte[64];
            var token = stop.Token;
            try
            {
                while (Volatile.Read(ref disposed) == 0 && !token.IsCancellationRequested)
                {
                    Socket? client = null;
                    try
                    {
                        client = await listener.AcceptAsync(token).ConfigureAwait(false);
                        using var readCts = CancellationTokenSource.CreateLinkedTokenSource(token);
                        readCts.CancelAfter(TimeSpan.FromMilliseconds(500));
                        var received = await client.ReceiveAsync(buffer, SocketFlags.None, readCts.Token).ConfigureAwait(false);
                        if (received > 0)
                        {
                            var command = Encoding.UTF8.GetString(buffer, 0, received).Trim();
                            if (string.Equals(command, "ACTIVATE", StringComparison.Ordinal))
                                onActivate?.Invoke();
                        }
                    }
                    catch (OperationCanceledException) { break; }
                    catch (ObjectDisposedException) { break; }
                    catch (SocketException) when (Volatile.Read(ref disposed) != 0 || token.IsCancellationRequested) { break; }
                    catch { }
                    finally
                    {
                        try { client?.Dispose(); } catch { }
                    }
                }
            }
            catch (ObjectDisposedException) { }
            finally
            {
                try { stop.Dispose(); } catch { }
            }
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref disposed, 1) != 0) return;
            try { stop.Cancel(); } catch { }
            try { listener.Dispose(); } catch { }
            try { if (Path.Exists(socketPath)) File.Delete(socketPath); } catch { }
            try { lockFile.Dispose(); } catch { }
            try { if (Path.Exists(lockPath)) File.Delete(lockPath); } catch { }
            _ = acceptTask;
        }
    }
}
