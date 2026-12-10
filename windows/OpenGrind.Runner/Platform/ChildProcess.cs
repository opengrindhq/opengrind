using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace OpenGrind.Runner;

/// A process started in a Job Object of its own: the Windows counterpart of the Mac's `ChildProcess.swift`.
///
/// The job is the Mac's process group and rlimits in one: killing the job kills everything the candidate's code started, the job
/// caps its CPU time, its committed memory and how many processes it may hold, and closing the job's last handle kills whatever is
/// left. The child is put in the job as it is created (`PROC_THREAD_ATTRIBUTE_JOB_LIST`), so nothing it starts escapes. Only its three
/// standard handles are inherited (`PROC_THREAD_ATTRIBUTE_HANDLE_LIST`): the app's other handles, its connections to the model
/// providers among them, never reach the candidate's code. With an AppContainer SID it runs in that container (`Sandbox`).
internal sealed partial class ChildProcess
{
    internal sealed record Launch
    {
        /// Absolute path; nothing searches `PATH`.
        public required string Executable { get; init; }
        public required List<string> Arguments { get; init; }
        public required Dictionary<string, string> Environment { get; init; }
        public required string Directory { get; init; }
        public required string StdoutPath { get; init; }
        /// Null sends stderr to the stdout file.
        public string? StderrPath { get; init; }
        /// The job's limits.
        public JobLimits Limits { get; init; } = new();
        /// The AppContainer to run in, or 0 for none.
        public nint AppContainerSid { get; init; }
        /// Linux only: an optional file descriptor (>= 3, dup2'd to fd 3 in child) preserved across closefrom (e.g. bwrap --seccomp 3).
        public int? PreserveFd { get; init; }
        /// Linux only: translate shell/bwrap exit codes 128+signal back to Exit.Signaled(signal).
        public bool UnwrapSignalExit { get; init; }
    }

    /// What the job allows.
    internal sealed record JobLimits
    {
        /// User-mode CPU time of every process in the job together; 0 for none.
        public int CpuSeconds { get; init; }
        /// How many processes may be in the job at once; 0 for any number. 1 is the Mac's "no process creation".
        public int ActiveProcesses { get; init; }
    }

    internal abstract record Exit
    {
        internal sealed record Exited(int Code) : Exit;
        internal sealed record Signaled(int Signal) : Exit;
        /// The process's end couldn't be read.
        internal sealed record Unknown : Exit;

        public override string ToString() => this switch
        {
            Exited e => $"exited({e.Code})",
            Signaled s => $"signaled({s.Signal})",
            _ => "unknown",
        };
    }

    internal sealed class SpawnError(string executable, string why) : Exception($"could not start {executable}: {why}")
    {
        public string Executable { get; } = executable;
    }

    public int Pid { get; }
    private readonly Lock gate = new();
    private nint process, job;
    private readonly bool unwrapSignalExit;
    private Exit? state;

    private ChildProcess(int pid, nint process, nint job, bool unwrapSignalExit = false)
    {
        Pid = pid;
        this.process = process;
        this.job = job;
        this.unwrapSignalExit = unwrapSignalExit;
    }

    ~ChildProcess() => Close();

    static ChildProcess()
    {
        if (!OperatingSystem.IsWindows()) return;
        // A child inherits the error mode: no "a DLL is missing" or crash dialog may ever wait for a click in the candidate's run.
        var mode = Win32.SetErrorMode(0);
        Win32.SetErrorMode(mode | Win32.SEM_FAILCRITICALERRORS | Win32.SEM_NOGPFAULTERRORBOX | Win32.SEM_NOOPENFILEERRORBOX);
    }

    public static ChildProcess Spawn(Launch launch)
    {
        if (OperatingSystem.IsLinux()) return SpawnOnLinux(launch);
        if (!OperatingSystem.IsWindows()) throw new SpawnError(launch.Executable, "the runner starts programs on Windows and Linux only");
        return SpawnOnWindows(launch);
    }

    private static unsafe ChildProcess SpawnOnWindows(Launch launch)
    {
        var job = Win32.CreateJobObjectW(0, null);
        if (job == 0) throw new SpawnError(launch.Executable, $"no job object ({Marshal.GetLastPInvokeError()})");
        nint stdin = 0, stdout = 0, stderr = 0, attributes = 0;
        var started = false;
        try
        {
            SetLimits(job, launch.Limits);
            var inherit = new Win32.SECURITY_ATTRIBUTES { nLength = sizeof(Win32.SECURITY_ATTRIBUTES), bInheritHandle = 1 };
            stdin = Open("NUL", Win32.GENERIC_READ, Win32.OPEN_EXISTING, ref inherit, launch.Executable);
            stdout = Open(launch.StdoutPath, Win32.GENERIC_WRITE, Win32.CREATE_ALWAYS, ref inherit, launch.Executable);
            stderr = launch.StderrPath is { } path ? Open(path, Win32.GENERIC_WRITE, Win32.CREATE_ALWAYS, ref inherit, launch.Executable) : 0;

            var handles = stderr != 0 ? new[] { stdin, stdout, stderr } : new[] { stdin, stdout };
            var count = launch.AppContainerSid != 0 ? 3 : 2;
            nint size = 0;
            Win32.InitializeProcThreadAttributeList(0, count, 0, ref size);
            attributes = Marshal.AllocHGlobal(size);
            if (!Win32.InitializeProcThreadAttributeList(attributes, count, 0, ref size))
                throw new SpawnError(launch.Executable, $"no attribute list ({Marshal.GetLastPInvokeError()})");

            var info = new Win32.STARTUPINFOEXW();
            info.StartupInfo.cb = sizeof(Win32.STARTUPINFOEXW);
            info.StartupInfo.dwFlags = Win32.STARTF_USESTDHANDLES;
            info.StartupInfo.hStdInput = stdin;
            info.StartupInfo.hStdOutput = stdout;
            info.StartupInfo.hStdError = stderr != 0 ? stderr : stdout;
            info.lpAttributeList = attributes;

            var capabilities = new Win32.SECURITY_CAPABILITIES { AppContainerSid = launch.AppContainerSid };
            var jobs = stackalloc nint[1];
            jobs[0] = job;
            fixed (nint* handleList = handles)
            {
                Update(attributes, Win32.PROC_THREAD_ATTRIBUTE_HANDLE_LIST, (nint)handleList, handles.Length * sizeof(nint), launch.Executable);
                Update(attributes, Win32.PROC_THREAD_ATTRIBUTE_JOB_LIST, (nint)jobs, sizeof(nint), launch.Executable);
                if (launch.AppContainerSid != 0)
                    Update(attributes, Win32.PROC_THREAD_ATTRIBUTE_SECURITY_CAPABILITIES, (nint)(&capabilities), sizeof(Win32.SECURITY_CAPABILITIES), launch.Executable);

                var commandLine = CommandLine([launch.Executable, .. launch.Arguments]) + "\0";
                var environment = EnvironmentBlock(launch.Environment);
                // A run that may start no process gets no console, so it has no conhost.exe to count against its one process.
                // A compiler starts the linker, which needs a console it can share: a hidden one.
                var console = launch.Limits.ActiveProcesses == 1 ? Win32.DETACHED_PROCESS : Win32.CREATE_NO_WINDOW;
                var flags = Win32.EXTENDED_STARTUPINFO_PRESENT | Win32.CREATE_UNICODE_ENVIRONMENT | console;
                fixed (char* line = commandLine)
                fixed (char* block = environment)
                {
                    var made = Win32.CreateProcessW(launch.Executable, line, 0, 0, true, flags, block, launch.Directory, ref info, out var created);
                    if (!made)
                    {
                        var code = Marshal.GetLastPInvokeError();
                        throw new SpawnError(launch.Executable, new System.ComponentModel.Win32Exception(code).Message);
                    }
                    Win32.CloseHandle(created.hThread);
                    started = true;
                    return new ChildProcess(created.dwProcessId, created.hProcess, job);
                }
            }
        }
        finally
        {
            if (attributes != 0)
            {
                Win32.DeleteProcThreadAttributeList(attributes);
                Marshal.FreeHGlobal(attributes);
            }
            foreach (var handle in new[] { stdin, stdout, stderr }) if (handle != 0) Win32.CloseHandle(handle);
            if (!started) Win32.CloseHandle(job);
        }
    }

    private static nint Open(string path, uint access, uint disposition, ref Win32.SECURITY_ATTRIBUTES inherit, string executable)
    {
        var handle = Win32.CreateFileW(path, access, Win32.FILE_SHARE_READ | Win32.FILE_SHARE_WRITE | Win32.FILE_SHARE_DELETE, ref inherit,
            disposition, Win32.FILE_ATTRIBUTE_NORMAL, 0);
        if (Win32.IsInvalid(handle))
            throw new SpawnError(executable, $"could not open {path} ({new System.ComponentModel.Win32Exception(Marshal.GetLastPInvokeError()).Message})");
        return handle;
    }

    private static void Update(nint attributes, nint attribute, nint value, int size, string executable)
    {
        if (!Win32.UpdateProcThreadAttribute(attributes, 0, attribute, value, size, 0, 0))
            throw new SpawnError(executable, $"attribute {attribute:x} refused ({Marshal.GetLastPInvokeError()})");
    }

    private static unsafe void SetLimits(nint job, JobLimits limits)
    {
        var extended = new Win32.JOBOBJECT_EXTENDED_LIMIT_INFORMATION();
        // A crash ends the process at once instead of waiting on Windows Error Reporting; the job's last handle kills what is left.
        // Below normal: the compiler and everything it starts yield to the app's own threads, the voice's above all. On a slow PC a
        // run at normal priority starves the speaker's playback and the speech re-decodes.
        extended.BasicLimitInformation.LimitFlags = Win32.JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE | Win32.JOB_OBJECT_LIMIT_DIE_ON_UNHANDLED_EXCEPTION
            | Win32.JOB_OBJECT_LIMIT_PRIORITY_CLASS;
        extended.BasicLimitInformation.PriorityClass = Win32.BELOW_NORMAL_PRIORITY_CLASS;
        if (limits.CpuSeconds > 0)
        {
            extended.BasicLimitInformation.LimitFlags |= Win32.JOB_OBJECT_LIMIT_JOB_TIME;
            extended.BasicLimitInformation.PerJobUserTimeLimit = limits.CpuSeconds * 10_000_000L;
        }
        if (limits.ActiveProcesses > 0)
        {
            extended.BasicLimitInformation.LimitFlags |= Win32.JOB_OBJECT_LIMIT_ACTIVE_PROCESS;
            extended.BasicLimitInformation.ActiveProcessLimit = (uint)limits.ActiveProcesses;
        }
        if (!Win32.SetInformationJobObject(job, Win32.JobObjectExtendedLimitInformation, (nint)(&extended), (uint)sizeof(Win32.JOBOBJECT_EXTENDED_LIMIT_INFORMATION)))
            throw new SpawnError("the job", $"limits refused ({Marshal.GetLastPInvokeError()})");
        // No clipboard, no desktop switch, no system settings, no other processes' windows: the code has no use for any.
        var ui = new Win32.JOBOBJECT_BASIC_UI_RESTRICTIONS
        {
            UIRestrictionsClass = Win32.JOB_OBJECT_UILIMIT_HANDLES | Win32.JOB_OBJECT_UILIMIT_READCLIPBOARD | Win32.JOB_OBJECT_UILIMIT_WRITECLIPBOARD
                | Win32.JOB_OBJECT_UILIMIT_SYSTEMPARAMETERS | Win32.JOB_OBJECT_UILIMIT_DISPLAYSETTINGS | Win32.JOB_OBJECT_UILIMIT_GLOBALATOMS
                | Win32.JOB_OBJECT_UILIMIT_DESKTOP | Win32.JOB_OBJECT_UILIMIT_EXITWINDOWS,
        };
        Win32.SetInformationJobObject(job, Win32.JobObjectBasicUIRestrictions, (nint)(&ui), (uint)sizeof(Win32.JOBOBJECT_BASIC_UI_RESTRICTIONS));
    }

    /// Caps the job's committed memory: past it an allocation fails. The watchdog kills at its own limit first; this only bounds a
    /// fast allocator between two polls.
    public unsafe void CapMemory(ulong bytes)
    {
        if (OperatingSystem.IsLinux()) return;
        lock (gate)
        {
            if (job == 0) return;
            var extended = new Win32.JOBOBJECT_EXTENDED_LIMIT_INFORMATION();
            if (!Win32.QueryInformationJobObject(job, Win32.JobObjectExtendedLimitInformation, (nint)(&extended), (uint)sizeof(Win32.JOBOBJECT_EXTENDED_LIMIT_INFORMATION), 0))
                return;
            extended.BasicLimitInformation.LimitFlags |= Win32.JOB_OBJECT_LIMIT_JOB_MEMORY;
            extended.JobMemoryLimit = (nuint)bytes;
            Win32.SetInformationJobObject(job, Win32.JobObjectExtendedLimitInformation, (nint)(&extended), (uint)sizeof(Win32.JOBOBJECT_EXTENDED_LIMIT_INFORMATION));
        }
    }

    /// Reads the exit if the process has ended, without blocking; null while it runs. Whatever else the job holds is killed then.
    public Exit? PollExit()
    {
        if (OperatingSystem.IsLinux()) return PollExitOnLinux();
        lock (gate)
        {
            if (state is not null) return state;
            if (process == 0) return state = new Exit.Unknown();
            var wait = Win32.WaitForSingleObject(process, 0);
            if (wait == Win32.WAIT_TIMEOUT) return null;
            state = wait == Win32.WAIT_OBJECT_0 && Win32.GetExitCodeProcess(process, out var code) ? ExitOf(code) : new Exit.Unknown();
            if (job != 0) Win32.TerminateJobObject(job, 1);
            return state;
        }
    }

    /// The exit a Mac process would have had: a crash's NTSTATUS is the signal it stands for.
    public static Exit ExitOf(uint code) =>
        Signals.FromExitCode(code) is { } signal ? new Exit.Signaled(signal) : new Exit.Exited(unchecked((int)code));

    /// Kills every process in the job. A no-op once the process has been reaped.
    public void KillGroup()
    {
        if (OperatingSystem.IsLinux()) { KillGroupOnLinux(); return; }
        lock (gate)
        {
            if (state is null && job != 0) Win32.TerminateJobObject(job, 1);
        }
    }

    /// The most memory the job's processes have had committed together, in bytes: the Windows reading of the Mac's footprint.
    public unsafe ulong GroupFootprint()
    {
        if (OperatingSystem.IsLinux()) return GroupFootprintOnLinux();
        lock (gate)
        {
            if (job == 0) return 0;
            var extended = new Win32.JOBOBJECT_EXTENDED_LIMIT_INFORMATION();
            return Win32.QueryInformationJobObject(job, Win32.JobObjectExtendedLimitInformation, (nint)(&extended), (uint)sizeof(Win32.JOBOBJECT_EXTENDED_LIMIT_INFORMATION), 0)
                ? extended.PeakJobMemoryUsed : 0;
        }
    }

    /// The user-mode CPU time the job's processes have used, in seconds.
    public unsafe double CpuSeconds()
    {
        if (OperatingSystem.IsLinux()) return 0;
        lock (gate)
        {
            if (job == 0) return 0;
            var accounting = new Win32.JOBOBJECT_BASIC_ACCOUNTING_INFORMATION();
            return Win32.QueryInformationJobObject(job, Win32.JobObjectBasicAccountingInformation, (nint)(&accounting), (uint)sizeof(Win32.JOBOBJECT_BASIC_ACCOUNTING_INFORMATION), 0)
                ? accounting.TotalUserTime / 1e7 : 0;
        }
    }

    /// Closes the handles; closing the job kills anything still in it.
    public void Close()
    {
        if (OperatingSystem.IsLinux()) { KillGroupOnLinux(); return; }
        lock (gate)
        {
            if (process != 0) { Win32.CloseHandle(process); process = 0; }
            if (job != 0) { Win32.CloseHandle(job); job = 0; }
        }
    }

    /// One command line from arguments, quoted as `CommandLineToArgvW` and the C runtimes read it back.
    public static string CommandLine(IEnumerable<string> arguments) => string.Join(' ', arguments.Select(Quote));

    public static string Quote(string argument)
    {
        if (argument.Length > 0 && argument.IndexOfAny([' ', '\t', '\n', '\v', '"']) < 0) return argument;
        var quoted = new StringBuilder("\"");
        for (var i = 0; i < argument.Length; i++)
        {
            var backslashes = 0;
            while (i < argument.Length && argument[i] == '\\') { backslashes++; i++; }
            if (i == argument.Length) { quoted.Append('\\', backslashes * 2); break; }
            if (argument[i] == '"') quoted.Append('\\', backslashes * 2 + 1).Append('"');
            else quoted.Append('\\', backslashes).Append(argument[i]);
        }
        return quoted.Append('"').ToString();
    }

    /// `name=value` strings, sorted by name as Windows wants, each ended by a NUL, then one more.
    public static string EnvironmentBlock(Dictionary<string, string> environment)
    {
        var block = new StringBuilder();
        foreach (var (key, value) in environment.OrderBy(e => e.Key, StringComparer.OrdinalIgnoreCase)) block.Append(key).Append('=').Append(value).Append('\0');
        if (environment.Count == 0) block.Append('\0');
        return block.Append('\0').ToString();
    }
}

/// Why the supervisor stopped a process.
internal abstract record KillReason
{
    internal sealed record Timeout : KillReason;
    internal sealed record Memory(ulong Bytes) : KillReason;
    internal sealed record Output : KillReason;
    internal sealed record Cancelled : KillReason;

    public override string ToString() => this switch
    {
        Timeout => "timeout",
        Memory m => $"memory(bytes: {m.Bytes})",
        Output => "output",
        _ => "cancelled",
    };
}

internal abstract record Termination
{
    internal sealed record Finished(ChildProcess.Exit Exit) : Termination;
    internal sealed record Killed(KillReason Reason) : Termination;

    public override string ToString() => this switch
    {
        Finished f => $"finished({f.Exit})",
        Killed k => $"killed({k.Reason})",
        _ => "?",
    };
}

/// Monotonic time for deadlines: `ContinuousClock.Instant` on the Mac.
internal static class MonotonicClock
{
    private static readonly long origin = Stopwatch.GetTimestamp();
    public static TimeSpan Now => Stopwatch.GetElapsedTime(origin);
}

/// Limits enforced while a child runs.
internal sealed record Watch
{
    public required TimeSpan Deadline { get; init; }
    public ulong? MemoryLimit { get; init; }
    /// Files the child writes; the child is killed when any grows past `OutputLimit` bytes.
    public List<string> OutputFiles { get; init; } = [];
    public long OutputLimit { get; init; } = long.MaxValue;
    public TimeSpan PollInterval { get; init; } = TimeSpan.FromMilliseconds(5);
}

internal static class Supervision
{
    /// Polls a child until it exits, killing its job when it overruns the watch. `progress` runs on every poll (the runner reads
    /// harness records there) and may return an earlier deadline, which is how per-test timeouts work without per-language timers.
    public static async Task<Termination> Supervise(ChildProcess child, Watch watch, Func<TimeSpan?>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (watch.MemoryLimit is { } cap) child.CapMemory(cap + Math.Max(cap / 4, 64UL << 20));
        KillReason? reason = null;
        try
        {
            while (true)
            {
                if (child.PollExit() is { } exit)
                {
                    if (reason is not null) return new Termination.Killed(reason);
                    // Past the hard cap an allocation failed and the runtime gave up before a poll saw it: the same memory kill.
                    if (watch.MemoryLimit is { } limit && child.GroupFootprint() is var used && used > limit)
                        return new Termination.Killed(new KillReason.Memory(used));
                    return new Termination.Finished(exit);
                }
                if (reason is null)
                {
                    var deadline = progress?.Invoke() is { } early && early < watch.Deadline ? early : watch.Deadline;
                    reason = Violation(watch, child, deadline, cancellationToken);
                    if (reason is not null) child.KillGroup();
                }
                if (cancellationToken.IsCancellationRequested) Thread.Sleep(1);
                else
                {
                    try { await Task.Delay(watch.PollInterval, cancellationToken); } catch (OperationCanceledException) { }
                }
            }
        }
        finally
        {
            child.Close();
        }
    }

    private static KillReason? Violation(Watch watch, ChildProcess child, TimeSpan deadline, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested) return new KillReason.Cancelled();
        if (MonotonicClock.Now >= deadline) return new KillReason.Timeout();
        if (watch.MemoryLimit is { } limit)
        {
            var used = child.GroupFootprint();
            if (used > limit) return new KillReason.Memory(used);
        }
        if (watch.OutputFiles.Any(f => FileSize(f) > watch.OutputLimit)) return new KillReason.Output();
        return null;
    }

    public static long FileSize(string path)
    {
        try { return new FileInfo(path).Length; } catch { return 0; }
    }
}
