using System.Runtime.InteropServices;

namespace OpenGrind.Runner;

/// Linux Bubblewrap (`bwrap`) sandbox with seccomp-bpf process-creation blocking and graceful fallback when user namespaces are unavailable.
internal static partial class Sandbox
{
    private static readonly Lazy<string?> bwrapPath = new(FindBwrap);

    public static string? LinuxBwrapExecutable() => OperatingSystem.IsLinux() ? bwrapPath.Value : null;

    private static string? FindBwrap()
    {
        foreach (var candidate in new[] { "/usr/bin/bwrap", "/bin/bwrap", "/usr/local/bin/bwrap" })
            if (File.Exists(candidate)) return candidate;
        var path = Environment.GetEnvironmentVariable("PATH") ?? "";
        foreach (var dir in path.Split(':', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var candidate = Path.Combine(dir, "bwrap");
            if (File.Exists(candidate)) return candidate;
        }
        return null;
    }

    /// Builds `bwrap` arguments isolating network (`--unshare-net`) and restricting filesystem writes exclusively to `workspaceRealPath`
    /// and `/dev/null` (`--ro-bind / /` leaves `/tmp`, `/home`, and system paths read-only).
    public static List<string> BuildLinuxBwrapArgs(string workspaceRealPath, Command command, int? seccompFd = null)
    {
        List<string> args =
        [
            "--unshare-net",
            "--unshare-pid",
            "--die-with-parent",
            "--new-session",
            "--ro-bind", "/", "/",
            "--dev", "/dev",
            "--proc", "/proc",
            "--bind", workspaceRealPath, workspaceRealPath,
            "--chdir", workspaceRealPath,
        ];
        if (seccompFd is { } fd)
        {
            args.Add("--seccomp");
            args.Add(fd.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }
        args.Add("--");
        args.Add(command.Executable);
        args.AddRange(command.Arguments);
        return args;
    }

    /// Opens an `O_CLOEXEC` pipe holding a classic BPF seccomp filter that verifies `seccomp_data.arch` and denies process creation
    /// (`fork`/`vfork`/non-thread `clone`) while allowing `pthread_create` worker threads (`clone` with `CLONE_THREAD`, and `clone3` → `ENOSYS`).
    /// Caller owns the returned read-end fd and must close it after `ChildProcess.Spawn`.
    internal static unsafe int? CreateNoForkSeccompFd()
    {
        if (!OperatingSystem.IsLinux()) return null;
        var bytecode = NoForkBpfBytecode(RuntimeInformation.ProcessArchitecture);
        if (bytecode is null) return null;
        var fds = stackalloc int[2];
        if (Posix.Pipe2(fds, Posix.O_CLOEXEC) != 0) return null;
        try
        {
            fixed (byte* ptr = bytecode)
            {
                var written = 0;
                while (written < bytecode.Length)
                {
                    var n = Posix.WriteFd(fds[1], ptr + written, (nuint)(bytecode.Length - written));
                    if (n < 0 && Marshal.GetLastPInvokeError() == Posix.EINTR) continue;
                    if (n <= 0) { Posix.CloseFd(fds[0]); return null; }
                    written += (int)n;
                }
            }
            return fds[0];
        }
        finally
        {
            Posix.CloseFd(fds[1]);
        }
    }

    private static byte[]? NoForkBpfBytecode(Architecture arch)
    {
        const ushort BPF_LD_W_ABS = 0x20;
        const ushort BPF_JMP_JEQ_K = 0x15;
        const ushort BPF_JMP_JSET_K = 0x45;
        const ushort BPF_RET_K = 0x06;
        const uint AUDIT_ARCH_X86_64 = 0xc000_003e;
        const uint AUDIT_ARCH_AARCH64 = 0xc000_00b7;
        const uint CLONE_THREAD = 0x0001_0000;
        const uint SECCOMP_RET_ALLOW = 0x7fff_0000;
        const uint SECCOMP_RET_ERRNO_EPERM = 0x0005_0001;
        const uint SECCOMP_RET_ERRNO_ENOSYS = 0x0005_0026; // ENOSYS = 38 (glibc falls back from clone3 to clone)

        (ushort Code, byte Jt, byte Jf, uint K)[]? program = arch switch
        {
            Architecture.X64 =>
            [
                (BPF_LD_W_ABS, 0, 0, 4),             // 0: load seccomp_data.arch
                (BPF_JMP_JEQ_K, 0, 9, AUDIT_ARCH_X86_64), // 1: native x86_64 -> 2, else -> 11 (EPERM; blocks IA32/x32 compat)
                (BPF_LD_W_ABS, 0, 0, 0),             // 2: load seccomp_data.nr
                (BPF_JMP_JEQ_K, 6, 0, 435),          // 3: clone3 -> 10 (ENOSYS)
                (BPF_JMP_JEQ_K, 6, 0, 57),           // 4: fork -> 11 (EPERM)
                (BPF_JMP_JEQ_K, 5, 0, 58),           // 5: vfork -> 11 (EPERM)
                (BPF_JMP_JEQ_K, 0, 2, 56),           // 6: clone -> 7, else -> 9 (ALLOW)
                (BPF_LD_W_ABS, 0, 0, 16),            // 7: load args[0] low 32 bits (flags)
                (BPF_JMP_JSET_K, 0, 2, CLONE_THREAD),// 8: CLONE_THREAD -> 9 (ALLOW), else -> 11 (EPERM)
                (BPF_RET_K, 0, 0, SECCOMP_RET_ALLOW),// 9: ALLOW
                (BPF_RET_K, 0, 0, SECCOMP_RET_ERRNO_ENOSYS), // 10: ENOSYS
                (BPF_RET_K, 0, 0, SECCOMP_RET_ERRNO_EPERM),  // 11: EPERM
            ],
            Architecture.Arm64 =>
            [
                (BPF_LD_W_ABS, 0, 0, 4),             // 0: load seccomp_data.arch
                (BPF_JMP_JEQ_K, 0, 7, AUDIT_ARCH_AARCH64), // 1: native aarch64 -> 2, else -> 9 (EPERM)
                (BPF_LD_W_ABS, 0, 0, 0),             // 2: load seccomp_data.nr
                (BPF_JMP_JEQ_K, 4, 0, 435),          // 3: clone3 -> 8 (ENOSYS)
                (BPF_JMP_JEQ_K, 0, 2, 220),          // 4: clone -> 5, else -> 7 (ALLOW)
                (BPF_LD_W_ABS, 0, 0, 16),            // 5: load args[0] low 32 bits (flags)
                (BPF_JMP_JSET_K, 0, 2, CLONE_THREAD),// 6: CLONE_THREAD -> 7 (ALLOW), else -> 9 (EPERM)
                (BPF_RET_K, 0, 0, SECCOMP_RET_ALLOW),// 7: ALLOW
                (BPF_RET_K, 0, 0, SECCOMP_RET_ERRNO_ENOSYS), // 8: ENOSYS
                (BPF_RET_K, 0, 0, SECCOMP_RET_ERRNO_EPERM),  // 9: EPERM
            ],
            _ => null,
        };
        if (program is null) return null;
        var bytes = new byte[program.Length * 8];
        for (var i = 0; i < program.Length; i++)
        {
            var (code, jt, jf, k) = program[i];
            var off = i * 8;
            BitConverter.TryWriteBytes(bytes.AsSpan(off, 2), code);
            bytes[off + 2] = jt;
            bytes[off + 3] = jf;
            BitConverter.TryWriteBytes(bytes.AsSpan(off + 4, 4), k);
        }
        return bytes;
    }

    internal static async Task<bool?> IsAvailableOnLinux()
    {
        if (!OperatingSystem.IsLinux() || LinuxBwrapExecutable() is null) return false;
        var folder = Path.Combine(Path.GetTempPath(), "opengrind-sandbox-check-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(folder);
            var real = Posix.RealPath(folder) ?? folder;
            var launcher = new Launcher(Sandboxed: true, StackKB: 0);
            var (exit, timedOut) = await ProbeWatch.Watching(async () =>
            {
                try
                {
                    var child = launcher.Launch(new Command("/bin/sh", ["-c", "echo ok > written.txt"]), new Workspace(real),
                        allowProcessCreation: false, cpuSeconds: 15, stdout: "probe.log", stderr: null);
                    return await Supervision.Supervise(child, new Watch { Deadline = MonotonicClock.Now + TimeSpan.FromSeconds(15) });
                }
                catch (ChildProcess.SpawnError)
                {
                    return null;
                }
            });
            if (timedOut || exit is Termination.Killed { Reason: KillReason.Timeout }) return null;
            return exit is Termination.Finished { Exit: ChildProcess.Exit.Exited { Code: 0 } } && File.Exists(Path.Combine(real, "written.txt"));
        }
        catch (Exception)
        {
            return false;
        }
        finally
        {
            try { Directory.Delete(folder, recursive: true); } catch { }
        }
    }
}
