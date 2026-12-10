using System.Runtime.InteropServices;

namespace OpenGrind.Runner;

/// Linux glibc POSIX calls for spawning, reaping, memory accounting, and path resolution (`IsAotCompatible`, `[LibraryImport]`).
/// Struct buffer sizes and constants match LP64 Linux (`x86_64` and `aarch64`, glibc >= 2.34).
internal static unsafe partial class Posix
{
    public const int O_RDONLY = 0;
    public const int O_WRONLY = 1;
    public const int O_CREAT = 0x40;
    public const int O_TRUNC = 0x200;
    public const int O_CLOEXEC = 0x80000;

    public const int P_PID = 1;
    public const int WNOHANG = 1;
    public const int WEXITED = 4;
    public const int WNOWAIT = 0x0100_0000;

    public const short POSIX_SPAWN_SETPGROUP = 0x02;
    public const short POSIX_SPAWN_SETSIGDEF = 0x04;
    public const short POSIX_SPAWN_SETSIGMASK = 0x08;

    public const int RLIMIT_STACK = 3;
    public const int SIGKILL = 9;
    public const int SIGSTOP = 19;
    public const int EINTR = 4;
    public const int ECHILD = 10;

    public const int FileActionsBufferSize = 128; // glibc sizeof(posix_spawn_file_actions_t) == 80
    public const int SpawnAttrBufferSize = 512;   // glibc sizeof(posix_spawnattr_t) == 336
    public const int SigSetBufferSize = 128;      // glibc sizeof(sigset_t) == 128
    public const int SigInfoBufferSize = 128;     // glibc sizeof(siginfo_t) == 128
    public const int SigInfoPidOffset = 16;       // offsetof(siginfo_t, si_pid) on LP64 Linux

    [StructLayout(LayoutKind.Sequential)]
    public struct RLimit
    {
        public ulong Cur;
        public ulong Max;
    }

    [LibraryImport("libc", EntryPoint = "posix_spawn_file_actions_init")]
    public static partial int SpawnFileActionsInit(nint actions);

    [LibraryImport("libc", EntryPoint = "posix_spawn_file_actions_destroy")]
    public static partial int SpawnFileActionsDestroy(nint actions);

    [LibraryImport("libc", EntryPoint = "posix_spawn_file_actions_addopen", StringMarshalling = StringMarshalling.Utf8)]
    public static partial int SpawnFileActionsAddOpen(nint actions, int fd, string path, int oflag, uint mode);

    [LibraryImport("libc", EntryPoint = "posix_spawn_file_actions_adddup2")]
    public static partial int SpawnFileActionsAddDup2(nint actions, int fd, int newFd);

    [LibraryImport("libc", EntryPoint = "posix_spawn_file_actions_addchdir_np", StringMarshalling = StringMarshalling.Utf8)]
    public static partial int SpawnFileActionsAddChdir(nint actions, string path);

    [LibraryImport("libc", EntryPoint = "posix_spawn_file_actions_addclosefrom_np")]
    public static partial int SpawnFileActionsAddCloseFrom(nint actions, int lowFd);

    [LibraryImport("libc", EntryPoint = "posix_spawnattr_init")]
    public static partial int SpawnAttrInit(nint attr);

    [LibraryImport("libc", EntryPoint = "posix_spawnattr_destroy")]
    public static partial int SpawnAttrDestroy(nint attr);

    [LibraryImport("libc", EntryPoint = "posix_spawnattr_setflags")]
    public static partial int SpawnAttrSetFlags(nint attr, short flags);

    [LibraryImport("libc", EntryPoint = "posix_spawnattr_setpgroup")]
    public static partial int SpawnAttrSetPGroup(nint attr, int pgroup);

    [LibraryImport("libc", EntryPoint = "posix_spawnattr_setsigdefault")]
    public static partial int SpawnAttrSetSigDefault(nint attr, nint sigdefault);

    [LibraryImport("libc", EntryPoint = "posix_spawnattr_setsigmask")]
    public static partial int SpawnAttrSetSigMask(nint attr, nint sigmask);

    [LibraryImport("libc", EntryPoint = "sigemptyset")]
    public static partial int SigEmptySet(nint set);

    [LibraryImport("libc", EntryPoint = "sigfillset")]
    public static partial int SigFillSet(nint set);

    [LibraryImport("libc", EntryPoint = "sigdelset")]
    public static partial int SigDelSet(nint set, int signum);

    [LibraryImport("libc", EntryPoint = "posix_spawn", StringMarshalling = StringMarshalling.Utf8)]
    public static partial int PosixSpawn(out int pid, string path, nint fileActions, nint attrp, byte** argv, byte** envp);

    [LibraryImport("libc", EntryPoint = "waitid", SetLastError = true)]
    public static partial int WaitId(int idType, uint id, nint siginfo, int options);

    [LibraryImport("libc", EntryPoint = "waitpid", SetLastError = true)]
    public static partial int WaitPid(int pid, out int status, int options);

    [LibraryImport("libc", EntryPoint = "kill", SetLastError = true)]
    public static partial int Kill(int pid, int sig);

    [LibraryImport("libc", EntryPoint = "getrlimit", SetLastError = true)]
    public static partial int GetRLimit(int resource, out RLimit limit);

    [LibraryImport("libc", EntryPoint = "realpath", StringMarshalling = StringMarshalling.Utf8, SetLastError = true)]
    private static partial nint RealPathRaw(string path, nint resolved);

    [LibraryImport("libc", EntryPoint = "free")]
    private static partial void Free(nint ptr);

    [LibraryImport("libc", EntryPoint = "close")]
    public static partial int CloseFd(int fd);

    [LibraryImport("libc", EntryPoint = "dup", SetLastError = true)]
    public static partial int Dup(int oldFd);

    [LibraryImport("libc", EntryPoint = "pipe2", SetLastError = true)]
    public static partial int Pipe2(int* fds, int flags);

    [LibraryImport("libc", EntryPoint = "write", SetLastError = true)]
    public static partial nint WriteFd(int fd, byte* buf, nuint count);

    public static string ErrorMessage(int errnum) => Marshal.GetPInvokeErrorMessage(errnum);

    public static string? RealPath(string path)
    {
        var raw = RealPathRaw(path, 0);
        if (raw == 0) return null;
        try
        {
            var resolved = Marshal.PtrToStringUTF8(raw);
            return resolved is null ? null : Path.TrimEndingDirectorySeparator(resolved);
        }
        finally
        {
            Free(raw);
        }
    }

    /// The largest main-thread stack this process may give its children, in KB, capped at 64 MB (as on macOS).
    public static int AvailableStackKB()
    {
        if (GetRLimit(RLIMIT_STACK, out var limit) != 0) return 0;
        var cap = Math.Min(limit.Max, 64UL << 20);
        return (int)(cap / 1024);
    }
}
