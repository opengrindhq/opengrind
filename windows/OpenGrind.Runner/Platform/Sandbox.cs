using System.Collections.Concurrent;
using System.Runtime.InteropServices;

namespace OpenGrind.Runner;

/// The AppContainer the candidate's code runs in: the Windows counterpart of the Mac's `sandbox-exec` profile.
///
/// An AppContainer with no capabilities has no network at all (loopback included), and writes only where its SID is granted: the
/// run folder. It reads what Windows lets every app package read (the system's own files), and the runtimes, which are granted
/// read and execute once. Process creation is left to the Job Object's process count, which also stops a fork bomb. The threat
/// model is the Mac's: the user's own code, not malware.
internal static partial class Sandbox
{
    public const string ContainerName = "OpenGrind.CodeRunner";

    private static readonly Lazy<nint> sid = new(CreateContainer);
    private static readonly ConcurrentDictionary<string, bool> granted = new(StringComparer.OrdinalIgnoreCase);

    /// The container's SID, or 0 when this Windows can't make one (an old build, a profile that can't be loaded).
    public static nint ContainerSid => OperatingSystem.IsWindows() ? sid.Value : 0;

    private static nint CreateContainer()
    {
        var result = Win32.CreateAppContainerProfile(ContainerName, "OpenGrind code runner",
            "Runs the code you write in OpenGrind, with no network and no writes outside its run folder.", 0, 0, out var created);
        nint sid = 0;
        if (result == 0) sid = created;
        // HRESULT_FROM_WIN32(ERROR_ALREADY_EXISTS): made by an earlier launch.
        else if (result == unchecked((int)0x800700B7) && Win32.DeriveAppContainerSidFromAppContainerName(ContainerName, out var existing) == 0)
            sid = existing;
        if (sid != 0)
        {
            if (OnPersonsDesktop()) LeaveDesktop(sid);
            else GrantDesktop(sid);
        }
        return sid;
    }

    /// A program that loads user32 (node.exe, java.exe, clang) fails to start (STATUS_DLL_INIT_FAILED) unless its window station and
    /// desktop let it in. A person's own desktop lets every app package in already; a service's or an SSH session's doesn't (the tests
    /// run there), so that window station and desktop, which belong to that session alone, are granted to the container: no windows
    /// of its own are drawn, the job's UI limits stand.
    private static void GrantDesktop(nint sid)
    {
        AddAce(Win32.GetProcessWindowStation(), sid, Win32.GENERIC_READ | Win32.GENERIC_EXECUTE);
        AddAce(Win32.GetThreadDesktop(Win32.GetCurrentThreadId()), sid, Win32.GENERIC_READ | Win32.GENERIC_EXECUTE | Win32.GENERIC_WRITE);
    }

    /// Whether the app runs on a person's own window station (WinSta0, the one with a display). Its window station and desktop are shared
    /// by every program they run, so their security is never changed: rewriting it stops the sandboxed GPU process of Edge, Chrome and
    /// every WebView2 app from starting, for the rest of the person's session. When it can't be told, it counts as theirs.
    internal static unsafe bool OnPersonsDesktop()
    {
        var station = Win32.GetProcessWindowStation();
        if (station == 0) return true;
        var flags = new Win32.USEROBJECTFLAGS();
        if (!Win32.GetUserObjectInformation(station, Win32.UOI_FLAGS, ref flags, (uint)sizeof(Win32.USEROBJECTFLAGS), out _)) return true;
        return (flags.dwFlags & Win32.WSF_VISIBLE) != 0;
    }

    /// Takes the container off a person's own window station and desktop, where OpenGrind 1.0.0 granted it at every launch, so the
    /// browsers it stopped work again without signing out. Only the container's entries go; every other entry stays as it was, in its
    /// order. Nothing is written when there is none.
    private static void LeaveDesktop(nint sid)
    {
        RemoveAce(Win32.GetProcessWindowStation(), sid);
        RemoveAce(Win32.GetThreadDesktop(Win32.GetCurrentThreadId()), sid);
    }

    private static bool RemoveAce(nint handle, nint trustee)
    {
        if (handle == 0) return false;
        if (Win32.GetSecurityInfo(handle, Win32.SE_WINDOW_OBJECT, Win32.DACL_SECURITY_INFORMATION, 0, 0, out var dacl, 0, out var descriptor) != 0)
            return false;
        nint rebuilt = 0;
        try
        {
            if (dacl == 0) return true;
            var revision = Marshal.ReadByte(dacl, 0);
            var size = (ushort)Marshal.ReadInt16(dacl, 2);
            var count = (ushort)Marshal.ReadInt16(dacl, 4);
            var kept = new List<nint>();
            for (uint i = 0; i < count; i++)
            {
                if (!Win32.GetAce(dacl, i, out var ace)) return false;
                var type = Marshal.ReadByte(ace, 0);
                var ours = (type == Win32.ACCESS_ALLOWED_ACE_TYPE || type == Win32.ACCESS_DENIED_ACE_TYPE) && Win32.EqualSid(ace + 8, trustee);
                if (!ours) kept.Add(ace);
            }
            if (kept.Count == count) return true;
            rebuilt = Marshal.AllocHGlobal(size);
            if (!Win32.InitializeAcl(rebuilt, size, revision)) return false;
            foreach (var ace in kept)
                if (!Win32.AddAceToAcl(rebuilt, revision, uint.MaxValue, ace, (ushort)Marshal.ReadInt16(ace, 2))) return false;
            return Win32.SetSecurityInfo(handle, Win32.SE_WINDOW_OBJECT, Win32.DACL_SECURITY_INFORMATION, 0, 0, rebuilt, 0) == 0;
        }
        finally
        {
            if (rebuilt != 0) Marshal.FreeHGlobal(rebuilt);
            Win32.LocalFree(descriptor);
        }
    }

    private static bool AddAce(nint handle, nint trustee, uint access)
    {
        if (handle == 0) return false;
        if (Win32.GetSecurityInfo(handle, Win32.SE_WINDOW_OBJECT, Win32.DACL_SECURITY_INFORMATION, 0, 0, out var dacl, 0, out var descriptor) != 0)
            return false;
        try
        {
            var entry = new Win32.EXPLICIT_ACCESS_W
            {
                grfAccessPermissions = access,
                grfAccessMode = Win32.GRANT_ACCESS,
                grfInheritance = Win32.NO_INHERITANCE,
                Trustee = new Win32.TRUSTEE_W { TrusteeForm = Win32.TRUSTEE_IS_SID, TrusteeType = Win32.TRUSTEE_IS_WELL_KNOWN_GROUP, ptstrName = trustee },
            };
            if (Win32.SetEntriesInAclW(1, ref entry, dacl, out var updated) != 0) return false;
            try { return Win32.SetSecurityInfo(handle, Win32.SE_WINDOW_OBJECT, Win32.DACL_SECURITY_INFORMATION, 0, 0, updated, 0) == 0; }
            finally { Win32.LocalFree(updated); }
        }
        finally
        {
            Win32.LocalFree(descriptor);
        }
    }

    /// Lets the container write in `directory` and below (a run folder, a cache entry being built).
    public static bool GrantWrite(string directory) => Grant(directory, Win32.FILE_ALL_ACCESS, remember: false);

    /// Lets the container read and run what is in `directory` and below (a runtime, the C++ cache). Done once per folder.
    public static bool GrantRead(string directory) => Grant(directory, Win32.FILE_GENERIC_READ_EXECUTE, remember: true);

    /// Whether a program runs in its job without the container. clang is the one: on start it expands its own path by listing every
    /// folder from C:\ down, which the container may not list (C:\ and C:\Users grant it nothing), and at low integrity it can't load
    /// its own DLLs (STATUS_DLL_NOT_FOUND, measured 29 Nov). It compiles the candidate's code and runs none of it; the program it
    /// builds runs in the container.
    public static bool RunsOutsideTheContainer(string executable) =>
        Path.GetFileName(executable).StartsWith("clang", StringComparison.OrdinalIgnoreCase);

    /// Whether a command is an Apps question's Java compile, which runs in its job without the container. javac reads the stack's jars
    /// through its zip file system, and closing one asks for the jar's real path, which Windows works out by reading every folder from
    /// C:\ down: the container may not read C:\Users, so every compile failed (AccessDeniedException, measured 1 Dec). With
    /// `-proc:none` javac runs nothing of the project's; the tests it compiled run in the container.
    public static bool CompilesOutsideTheContainer(Command command) =>
        Path.GetFileNameWithoutExtension(command.Executable).Equals("javac", StringComparison.OrdinalIgnoreCase)
        && command.Arguments.Contains("-proc:none") && command.Arguments.Any(a => a.StartsWith("@.opengrind", StringComparison.Ordinal));

    /// Readies an Apps question's compiled classes for a JVM in the container. Java on Windows asks for the volume's longest file name
    /// before it makes any temporary file (`File.createTempFile`, `GetVolumeInformationW` on C:\), and the container may not open
    /// C:\, so no temporary file can be made: Mockito's inline mock maker writes one at its start, and every Spring test failed
    /// (measured 1 Dec, JDK 25.0.5.1). Mockito's subclass mock maker needs none; it can't mock a final class or a static method, the
    /// one difference from the Mac. A project that names its own mock maker keeps it.
    public static void PrepareJavaClasses(string classes)
    {
        if (!OperatingSystem.IsWindows()) return;
        var file = Path.Combine(classes, "mockito-extensions", "org.mockito.plugins.MockMaker");
        if (File.Exists(file)) return;
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, "mock-maker-subclass\n");
    }

    /// The folder a program's runtime lives in: a JDK's or llvm-mingw's root for `...\bin\java.exe`, else the program's own folder.
    /// Windows' own folder is left alone (every app may read it).
    public static string ToolchainHome(string executable)
    {
        var folder = Path.GetDirectoryName(executable) ?? executable;
        if (string.Equals(Path.GetFileName(folder), "bin", StringComparison.OrdinalIgnoreCase) && Path.GetDirectoryName(folder) is { } root) return root;
        return folder;
    }

    private static bool Grant(string directory, uint access, bool remember)
    {
        if (ContainerSid == 0) return false;
        var windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        if (windows.Length > 0 && directory.StartsWith(windows, StringComparison.OrdinalIgnoreCase)) return true;
        if (remember && granted.ContainsKey(directory)) return true;
        var ok = AddAce(directory, ContainerSid, access);
        if (ok && remember) granted[directory] = true;
        return ok;
    }

    private static bool AddAce(string path, nint trustee, uint access)
    {
        if (Win32.GetNamedSecurityInfoW(path, Win32.SE_FILE_OBJECT, Win32.DACL_SECURITY_INFORMATION, 0, 0, out var dacl, 0, out var descriptor) != 0)
            return false;
        try
        {
            var entry = new Win32.EXPLICIT_ACCESS_W
            {
                grfAccessPermissions = access,
                grfAccessMode = Win32.GRANT_ACCESS,
                grfInheritance = Win32.SUB_CONTAINERS_AND_OBJECTS_INHERIT,
                Trustee = new Win32.TRUSTEE_W { TrusteeForm = Win32.TRUSTEE_IS_SID, TrusteeType = Win32.TRUSTEE_IS_WELL_KNOWN_GROUP, ptstrName = trustee },
            };
            if (Win32.SetEntriesInAclW(1, ref entry, dacl, out var updated) != 0) return false;
            try
            {
                return Win32.SetNamedSecurityInfoW(path, Win32.SE_FILE_OBJECT, Win32.DACL_SECURITY_INFORMATION, 0, 0, updated, 0) == 0;
            }
            finally
            {
                Win32.LocalFree(updated);
            }
        }
        finally
        {
            Win32.LocalFree(descriptor);
        }
    }

    /// True if programs start in the sandbox here. Null when the check didn't answer in time (a busy machine): not known either way.
    public static async Task<bool?> IsAvailable()
    {
        if (OperatingSystem.IsLinux()) return await IsAvailableOnLinux();
        if (!OperatingSystem.IsWindows() || ContainerSid == 0) return false;
        var cmd = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "cmd.exe");
        var folder = Path.Combine(Path.GetTempPath(), "opengrind-sandbox-check-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(folder);
            if (!GrantWrite(folder)) return false;
            var launcher = new Launcher(Sandboxed: true, StackKB: 0);
            var (exit, timedOut) = await ProbeWatch.Watching(async () =>
            {
                try
                {
                    var child = launcher.Launch(new Command(cmd, ["/d", "/c", "echo ok> written.txt"]), new Workspace(folder), allowProcessCreation: false,
                        cpuSeconds: 30, stdout: "probe.log", stderr: null);
                    var termination = await Supervision.Supervise(child, new Watch { Deadline = MonotonicClock.Now + TimeSpan.FromSeconds(30) });
                    return termination;
                }
                catch (ChildProcess.SpawnError)
                {
                    return null;
                }
            });
            if (timedOut || exit is Termination.Killed { Reason: KillReason.Timeout }) return null;
            return exit is Termination.Finished { Exit: ChildProcess.Exit.Exited { Code: 0 } } && File.Exists(Path.Combine(folder, "written.txt"));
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
