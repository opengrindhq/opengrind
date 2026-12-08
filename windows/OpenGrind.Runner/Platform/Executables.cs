using System.Collections.Concurrent;

namespace OpenGrind.Runner;

/// What a Windows program file decides that a Mac's `ulimit` decides there: its name, its main thread's stack, and where the DLLs it
/// loads are found.
internal static class Executables
{
    /// A program's file name on this system: `solution.exe`.
    public static string Name(string program) => OperatingSystem.IsWindows() ? program + ".exe" : program;

    /// The C++ build's link flags: the 64 MB main-thread stack the Mac gets from `ulimit -s`.
    public static List<string> LinkFlags(int stackKB) => OperatingSystem.IsWindows() ? [$"-Wl,--stack,{stackKB * 1024}"] : [];

    /// Flags every C++ compilation gets on Windows: libc++, libunwind and the threading library linked in, so the program needs no
    /// DLL from the toolchain's folder. It changes the predefined macros, so the precompiled runtime has it too.
    public static List<string> CompileFlags => OperatingSystem.IsWindows() ? ["-static"] : [];

    /// Environment the C++ program needs to start: the toolchain's runtime DLLs (UBSan's) on `PATH`.
    public static Dictionary<string, string> RunEnvironment(Toolchain toolchain)
    {
        if (!OperatingSystem.IsWindows()) return [];
        var root = Path.GetDirectoryName(Path.GetDirectoryName(toolchain.Executable));
        if (root is null || !Directory.Exists(root)) return [];
        var folders = Directory.EnumerateDirectories(root, "*-w64-mingw32").Select(d => Path.Combine(d, "bin")).Where(Directory.Exists).ToList();
        if (folders.Count == 0) return [];
        var system = Environment.GetEnvironmentVariable("SystemRoot") ?? @"C:\Windows";
        return new() { ["PATH"] = string.Join(';', [.. folders, $@"{system}\System32", system]) };
    }

    /// node-stack.js, which runs a script on a worker thread with a stack of the size asked for: Windows can't give node.exe's main
    /// thread more than its file names (8 MB). Null off Windows.
    public static string? NodeStackScript =>
        OperatingSystem.IsWindows() ? Path.Combine(AppContext.BaseDirectory, "Platform", "node-stack.js") : null;

    /// Node's flags on Windows: load modules by the path given, without resolving it, which would read every folder from C:\ down and
    /// the AppContainer may not read C:\ or C:\Users.
    public static List<string> NodeFlags => OperatingSystem.IsWindows() ? ["--preserve-symlinks", "--preserve-symlinks-main"] : [];

    private static readonly ConcurrentDictionary<string, int?> stacks = new(StringComparer.OrdinalIgnoreCase);

    /// The main-thread stack a Windows program reserves, in KB, from its PE header; null when it can't be read (or not on Windows).
    public static int? MainThreadStackKB(string executable)
    {
        if (!OperatingSystem.IsWindows()) return null;
        return stacks.GetOrAdd(executable, ReadStack);
    }

    private static int? ReadStack(string executable)
    {
        try
        {
            using var stream = File.OpenRead(executable);
            using var reader = new BinaryReader(stream);
            stream.Seek(0x3C, SeekOrigin.Begin);
            var pe = reader.ReadInt32();
            stream.Seek(pe, SeekOrigin.Begin);
            if (reader.ReadUInt32() != 0x00004550) return null;   // "PE\0\0"
            stream.Seek(pe + 24, SeekOrigin.Begin);
            var magic = reader.ReadUInt16();
            stream.Seek(pe + 24 + 72, SeekOrigin.Begin);
            ulong reserve = magic == 0x20B ? reader.ReadUInt64() : reader.ReadUInt32();
            return (int)(reserve / 1024);
        }
        catch (Exception)
        {
            return null;
        }
    }
}
