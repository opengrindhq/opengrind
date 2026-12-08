namespace OpenGrind.Runner;

/// Starts commands inside a workspace with the runner's limits and sandbox: the Windows counterpart of the Mac's `Launcher.swift`,
/// which wraps every command in `/bin/sh -c 'ulimit …' … sandbox-exec`. Here the limits are the Job Object's and the sandbox is the
/// AppContainer, both set as the process is created, so no wrapper process sits between the runner and the code.
internal sealed record Launcher(bool Sandboxed, int StackKB)
{
    /// The main-thread stack the runner asks for, in KB: 64 MB, as on the Mac. Windows fixes a program's main stack in its file, so
    /// this is what the C++ build links in (`Executables.LinkFlags`); Python and Java run tests on threads of their own size, and
    /// Node's is read from node.exe (`Executables.MainThreadStackKB`).
    public static int AvailableStackKB() => 64 * 1024;

    public Dictionary<string, string> Environment(Command command, Workspace workspace)
    {
        // A clean environment: nothing from the app (API keys, NODE_OPTIONS, JAVA_TOOL_OPTIONS, PYTHONPATH) reaches the candidate's
        // process. HOME, TEMP and TMP point into the workspace, the one place the sandbox lets it write. SystemRoot is what every
        // runtime needs to start (Python's random, Node's crypto, the JVM's own DLLs).
        var root = System.Environment.GetEnvironmentVariable("SystemRoot") ?? @"C:\Windows";
        var environment = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["PATH"] = $@"{root}\System32;{root}",
            ["SystemRoot"] = root,
            ["windir"] = root,
            ["SystemDrive"] = System.Environment.GetEnvironmentVariable("SystemDrive") ?? "C:",
            ["HOME"] = workspace.Path,
            ["TEMP"] = workspace.Path,
            ["TMP"] = workspace.Path,
            ["LANG"] = "en_US.UTF-8",
            ["LC_ALL"] = "en_US.UTF-8",
            ["NUMBER_OF_PROCESSORS"] = System.Environment.ProcessorCount.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["PROCESSOR_ARCHITECTURE"] = System.Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE") ?? "AMD64",
            ["OS"] = "Windows_NT",
        };
        // Windows gives an AppContainer process its own LOCALAPPDATA, TEMP and TMP, and refuses to start one whose environment lacks
        // the user's to replace (ERROR_ENVVAR_NOT_FOUND).
        foreach (var name in new[] { "USERPROFILE", "LOCALAPPDATA", "APPDATA" })
            if (System.Environment.GetEnvironmentVariable(name) is { } value) environment[name] = value;
        foreach (var (key, value) in command.Environment) environment[key] = value;
        return environment;
    }

    public ChildProcess Launch(Command command, Workspace workspace, bool allowProcessCreation, int cpuSeconds, string stdout, string? stderr)
    {
        nint container = 0;
        // The C++ compiler can start neither in the container nor at low integrity (Sandbox.RunsOutsideTheContainer): it runs in its
        // job alone. It compiles the candidate's code and runs none of it; the program it builds runs in the container.
        if (Sandboxed && !Sandbox.RunsOutsideTheContainer(command.Executable) && !Sandbox.CompilesOutsideTheContainer(command))
        {
            container = Sandbox.ContainerSid;
            if (container == 0 || !Sandbox.GrantWrite(workspace.Path))
                throw new ChildProcess.SpawnError(command.Executable, "the sandbox could not be set up");
            // The container reads only what it is granted beyond Windows' own files: the runtime's folder, and the app's scripts it
            // is handed (node-stack.js, a recorder). Each folder is granted once; one Windows refuses (Program Files) is readable
            // to every app already.
            Sandbox.GrantRead(Sandbox.ToolchainHome(command.Executable));
            foreach (var argument in command.Arguments)
            {
                if (argument.Length < 4 || !Path.IsPathFullyQualified(argument) || argument.StartsWith(workspace.Path, StringComparison.OrdinalIgnoreCase)) continue;
                if (File.Exists(argument) && Path.GetDirectoryName(argument) is { } folder) Sandbox.GrantRead(folder);
            }
        }
        return ChildProcess.Spawn(new ChildProcess.Launch
        {
            Executable = command.Executable,
            Arguments = command.Arguments,
            Environment = Environment(command, workspace),
            Directory = workspace.Path,
            StdoutPath = workspace.File(stdout),
            StderrPath = stderr is null ? null : workspace.File(stderr),
            // A compiler starts the linker; the candidate's code starts nothing, which also stops a fork bomb.
            Limits = new ChildProcess.JobLimits { CpuSeconds = Math.Max(1, cpuSeconds), ActiveProcesses = allowProcessCreation ? 64 : 1 },
            AppContainerSid = container,
        });
    }

    /// Runs a command to completion with combined output in `log`.
    public async Task<Termination> RunToCompletion(Command command, Workspace workspace, bool allowProcessCreation, TimeSpan timeout, int memoryLimitMB,
        string log, CancellationToken cancellationToken = default)
    {
        ChildProcess child;
        try
        {
            child = Launch(command, workspace, allowProcessCreation, (int)timeout.TotalSeconds * 2 + 5, stdout: log, stderr: null);
        }
        catch (Exception error)
        {
            try { workspace.Write(log, error.Message); } catch { }
            return new Termination.Finished(new ChildProcess.Exit.Exited(127));
        }
        var watch = new Watch
        {
            Deadline = MonotonicClock.Now + timeout,
            MemoryLimit = (ulong)memoryLimitMB << 20,
            OutputFiles = [workspace.File(log)],
            OutputLimit = 16 << 20,
        };
        return await Supervision.Supervise(child, watch, cancellationToken: cancellationToken);
    }
}
