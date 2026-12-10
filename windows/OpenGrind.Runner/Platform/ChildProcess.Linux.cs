using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace OpenGrind.Runner;

internal sealed partial class ChildProcess
{
    private ulong peakFootprint;

    private static unsafe ChildProcess SpawnOnLinux(Launch launch)
    {
        var actions = Marshal.AllocHGlobal(Posix.FileActionsBufferSize);
        var attr = Marshal.AllocHGlobal(Posix.SpawnAttrBufferSize);
        var defaults = Marshal.AllocHGlobal(Posix.SigSetBufferSize);
        var mask = Marshal.AllocHGlobal(Posix.SigSetBufferSize);
        var actionsInit = false;
        var attrInit = false;
        var allocs = new List<nint>();
        try
        {
            NativeMemory.Clear((void*)actions, Posix.FileActionsBufferSize);
            NativeMemory.Clear((void*)attr, Posix.SpawnAttrBufferSize);
            NativeMemory.Clear((void*)defaults, Posix.SigSetBufferSize);
            NativeMemory.Clear((void*)mask, Posix.SigSetBufferSize);

            CheckPosix(Posix.SpawnFileActionsInit(actions), launch.Executable, "file actions init");
            actionsInit = true;
            CheckPosix(Posix.SpawnFileActionsAddOpen(actions, 0, "/dev/null", Posix.O_RDONLY, 0), launch.Executable, "open /dev/null");
            CheckPosix(Posix.SpawnFileActionsAddOpen(actions, 1, launch.StdoutPath, Posix.O_WRONLY | Posix.O_CREAT | Posix.O_TRUNC, 0x1A4), launch.Executable, "open stdout");
            if (launch.StderrPath is { } stderrPath)
                CheckPosix(Posix.SpawnFileActionsAddOpen(actions, 2, stderrPath, Posix.O_WRONLY | Posix.O_CREAT | Posix.O_TRUNC, 0x1A4), launch.Executable, "open stderr");
            else
                CheckPosix(Posix.SpawnFileActionsAddDup2(actions, 1, 2), launch.Executable, "dup2 stderr");

            var closeFrom = 3;
            if (launch.PreserveFd is { } keepFd && keepFd >= 3)
            {
                if (keepFd != 3) CheckPosix(Posix.SpawnFileActionsAddDup2(actions, keepFd, 3), launch.Executable, "dup2 preserved fd");
                closeFrom = 4;
            }
            CheckPosix(Posix.SpawnFileActionsAddCloseFrom(actions, closeFrom), launch.Executable, "closefrom");
            CheckPosix(Posix.SpawnFileActionsAddChdir(actions, launch.Directory), launch.Executable, "chdir");

            CheckPosix(Posix.SpawnAttrInit(attr), launch.Executable, "spawnattr init");
            attrInit = true;
            short flags = Posix.POSIX_SPAWN_SETPGROUP | Posix.POSIX_SPAWN_SETSIGDEF | Posix.POSIX_SPAWN_SETSIGMASK;
            CheckPosix(Posix.SpawnAttrSetFlags(attr, flags), launch.Executable, "setflags");
            CheckPosix(Posix.SpawnAttrSetPGroup(attr, 0), launch.Executable, "setpgroup");

            Posix.SigFillSet(defaults);
            Posix.SigDelSet(defaults, Posix.SIGKILL);
            Posix.SigDelSet(defaults, Posix.SIGSTOP);
            CheckPosix(Posix.SpawnAttrSetSigDefault(attr, defaults), launch.Executable, "setsigdefault");
            Posix.SigEmptySet(mask);
            CheckPosix(Posix.SpawnAttrSetSigMask(attr, mask), launch.Executable, "setsigmask");

            var argv = BuildNullTerminated(launch.Arguments.Prepend(launch.Executable), allocs);
            var envp = BuildNullTerminated(launch.Environment.Select(kv => $"{kv.Key}={kv.Value}"), allocs);

            var err = Posix.PosixSpawn(out var pid, launch.Executable, actions, attr, argv, envp);
            if (err != 0) throw new SpawnError(launch.Executable, Posix.ErrorMessage(err));
            return new ChildProcess(pid, 0, 0, launch.UnwrapSignalExit);
        }
        finally
        {
            foreach (var p in allocs) Marshal.FreeHGlobal(p);
            if (attrInit) Posix.SpawnAttrDestroy(attr);
            if (actionsInit) Posix.SpawnFileActionsDestroy(actions);
            Marshal.FreeHGlobal(mask);
            Marshal.FreeHGlobal(defaults);
            Marshal.FreeHGlobal(attr);
            Marshal.FreeHGlobal(actions);
        }
    }

    private static void CheckPosix(int code, string executable, string step)
    {
        if (code != 0) throw new SpawnError(executable, $"{step}: {Posix.ErrorMessage(code)}");
    }

    private static unsafe byte** BuildNullTerminated(IEnumerable<string> values, List<nint> allocs)
    {
        var items = values.ToList();
        var arrayPtr = Marshal.AllocHGlobal((items.Count + 1) * sizeof(nint));
        allocs.Add(arrayPtr);
        var ptrs = (byte**)arrayPtr;
        for (var i = 0; i < items.Count; i++)
        {
            var bytes = Encoding.UTF8.GetBytes(items[i]);
            var mem = Marshal.AllocHGlobal(bytes.Length + 1);
            allocs.Add(mem);
            Marshal.Copy(bytes, 0, mem, bytes.Length);
            Marshal.WriteByte(mem, bytes.Length, 0);
            ptrs[i] = (byte*)mem;
        }
        ptrs[items.Count] = null;
        return ptrs;
    }

    private unsafe Exit? PollExitOnLinux()
    {
        lock (gate)
        {
            if (state is not null) return state;
            var info = stackalloc byte[Posix.SigInfoBufferSize];
            NativeMemory.Clear(info, Posix.SigInfoBufferSize);
            // WNOWAIT keeps the zombie alive so the pgid cannot be reused while we SIGKILL any remaining group/tree members.
            if (Posix.WaitId(Posix.P_PID, (uint)Pid, (nint)info, Posix.WEXITED | Posix.WNOHANG | Posix.WNOWAIT) != 0)
            {
                if (Marshal.GetLastPInvokeError() == Posix.ECHILD) state = new Exit.Unknown();
                return state;
            }
            var siPid = *(int*)(info + Posix.SigInfoPidOffset);
            if (siPid != Pid) return null;
            KillTreeLocked();
            if (Posix.WaitPid(Pid, out var status, 0) < 0)
                return state = new Exit.Unknown();
            var low = status & 0x7F;
            if (low == 0)
            {
                var code = (status >> 8) & 0xFF;
                state = unwrapSignalExit && code > 128 && code <= 192
                    ? new Exit.Signaled(Signals.FromPosixSignal(code - 128))
                    : new Exit.Exited(code);
            }
            else
            {
                state = new Exit.Signaled(Signals.FromPosixSignal(low));
            }
            return state;
        }
    }

    private void KillGroupOnLinux()
    {
        lock (gate)
        {
            if (state is null && Pid > 0) KillTreeLocked();
        }
    }

    private void KillTreeLocked()
    {
        // Kill descendants first (covers children placed in a new session by bwrap --new-session), then the process group.
        foreach (var member in ProcessGroupMembers(Pid))
            if (member != Pid) Posix.Kill(member, Posix.SIGKILL);
        Posix.Kill(-Pid, Posix.SIGKILL);
    }

    /// Physical memory footprint of every process in `pgid == Pid` or descended from `Pid` (including inside `bwrap --new-session`),
    /// in bytes, summed from `/proc/<p>/smaps_rollup` (PSS) with `/proc/<p>/statm` fallback; retains the peak observed across polls.
    private ulong GroupFootprintOnLinux()
    {
        ulong current = 0;
        if (state is null && Pid > 0)
        {
            foreach (var member in ProcessGroupMembers(Pid))
                current += ReadProcessFootprintBytes(member);
        }
        lock (gate)
        {
            if (current > peakFootprint) peakFootprint = current;
            return peakFootprint;
        }
    }

    private static List<int> ProcessGroupMembers(int rootPid)
    {
        var children = new Dictionary<int, List<int>>();
        var result = new HashSet<int>();
        try
        {
            foreach (var dir in Directory.EnumerateDirectories("/proc"))
            {
                var name = Path.GetFileName(dir);
                if (!int.TryParse(name, NumberStyles.None, CultureInfo.InvariantCulture, out var pid)) continue;
                if (ReadProcessParentAndGroup(pid) is not var (ppid, pgrp)) continue;
                if (pid == rootPid || pgrp == rootPid) result.Add(pid);
                if (!children.TryGetValue(ppid, out var list)) children[ppid] = list = [];
                list.Add(pid);
            }
        }
        catch { }
        var queue = new Queue<int>(result);
        while (queue.Count > 0)
        {
            var cur = queue.Dequeue();
            if (!children.TryGetValue(cur, out var kids)) continue;
            foreach (var kid in kids)
                if (result.Add(kid)) queue.Enqueue(kid);
        }
        if (result.Count == 0 && Directory.Exists($"/proc/{rootPid}")) result.Add(rootPid);
        return [.. result];
    }

    private static (int Ppid, int Pgrp)? ReadProcessParentAndGroup(int pid)
    {
        try
        {
            var stat = File.ReadAllText($"/proc/{pid}/stat");
            var close = stat.LastIndexOf(')');
            if (close < 0 || close + 2 >= stat.Length) return null;
            // After ") ", fields are: state(0), ppid(1), pgrp(2), ...
            var parts = stat[(close + 2)..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 2
                && int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var ppid)
                && int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var pgrp))
                return (ppid, pgrp);
            return null;
        }
        catch
        {
            return null;
        }
    }

    private static ulong ReadProcessFootprintBytes(int pid)
    {
        try
        {
            var rollup = $"/proc/{pid}/smaps_rollup";
            if (File.Exists(rollup))
            {
                foreach (var line in File.ReadLines(rollup))
                {
                    if (line.StartsWith("Pss:", StringComparison.Ordinal))
                    {
                        var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 2 && ulong.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var kb))
                            return kb * 1024UL;
                    }
                }
            }
        }
        catch { }
        try
        {
            var statm = File.ReadAllText($"/proc/{pid}/statm");
            var parts = statm.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2 && ulong.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var pages))
                return pages * (ulong)Environment.SystemPageSize;
        }
        catch { }
        return 0;
    }
}
