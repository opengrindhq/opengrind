using System.Text;
using OpenGrind.Core;

namespace OpenGrind.Runner;

/// A private directory for one run: candidate code, harness, spec, results, binaries. `Path` is the real path: the sandbox grants
/// by real path (`realpath` on the Mac, the full path with links resolved here).
internal sealed record Workspace(string Path)
{
    internal abstract class Failure : Exception
    {
        private Failure(string message) : base(message) { }

        internal sealed class CannotCreate(string path) : Failure($"could not create a run directory at {path}");
        internal sealed class UnsafePath(string problem) : Failure($"refused to write outside the run directory: {problem}");
    }

    public static Workspace Create(string root)
    {
        var directory = System.IO.Path.Combine(root, $"opengrind-run-{Guid.NewGuid().ToString().ToUpperInvariant()}");
        try
        {
            Directory.CreateDirectory(directory);
        }
        catch (Exception)
        {
            throw new Failure.CannotCreate(directory);
        }
        return new Workspace(RealPath(directory) ?? throw new Failure.CannotCreate(directory));
    }

    /// The full path with every link on the way resolved, or null when it doesn't exist.
    internal static string? RealPath(string path)
    {
        try
        {
            if (OperatingSystem.IsLinux()) return Posix.RealPath(path);
            var full = System.IO.Path.GetFullPath(path);
            if (!Directory.Exists(full) && !System.IO.File.Exists(full)) return null;
            var info = new DirectoryInfo(full);
            var target = info.ResolveLinkTarget(returnFinalTarget: true);
            return System.IO.Path.TrimEndingDirectorySeparator(target?.FullName ?? info.FullName);
        }
        catch (Exception)
        {
            return null;
        }
    }

    public string File(string name) => System.IO.Path.Combine(Path, name.Replace('/', System.IO.Path.DirectorySeparatorChar));

    /// Writes a file at a relative path, making its folders. The path is checked here and not only by the caller, because every
    /// file in a run directory goes through this.
    public void Write(string name, string text)
    {
        var segments = name.Split('/');
        // On Windows a backslash or a colon (a drive, a stream) in a segment would leave the folder too.
        if (segments.Any(s => s.Length == 0 || s == "." || s == ".." || s.Contains('\0') || s.Contains('\\') || s.Contains(':')))
            throw new Failure.UnsafePath(name);
        var target = File(name);
        var parent = System.IO.Path.GetDirectoryName(target)!;
        if (segments.Length > 1) Directory.CreateDirectory(parent);
        var resolved = RealPath(parent) ?? throw new Failure.UnsafePath(name);
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (!string.Equals(resolved, Path, comparison) && !resolved.StartsWith(Path + System.IO.Path.DirectorySeparatorChar, comparison))
            throw new Failure.UnsafePath(name);
        System.IO.File.WriteAllBytes(target, Encoding.UTF8.GetBytes(text));
    }

    /// Writes a file of the candidate's project, under the project's own path rules.
    public void Write(string projectFile, string text, BuildProject project)
    {
        if (BuildProject.PathProblem(projectFile, project.Language, project.Entry, project.Rules) is { } problem) throw new Failure.UnsafePath(problem);
        Write(projectFile, text);
    }

    /// Up to `limit` bytes of a file, decoded leniently. Null if the file doesn't exist.
    public string? Read(string name, int limit = 1 << 20)
    {
        try
        {
            using var stream = new FileStream(File(name), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            var buffer = new byte[(int)Math.Min(limit, stream.Length)];
            var read = stream.ReadAtLeast(buffer, buffer.Length, throwOnEndOfStream: false);
            return Encoding.UTF8.GetString(buffer, 0, read);
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// The last `limit` bytes of a file: crash messages are at the end of stderr.
    public string Tail(string name, int limit = 8192)
    {
        try
        {
            using var stream = new FileStream(File(name), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            var size = stream.Length;
            stream.Seek(size > limit ? size - limit : 0, SeekOrigin.Begin);
            using var memory = new MemoryStream();
            stream.CopyTo(memory);
            return Encoding.UTF8.GetString(memory.ToArray());
        }
        catch (Exception)
        {
            return "";
        }
    }

    public void Remove()
    {
        // A file the code left open is held a moment after the job is killed: try again briefly.
        for (var attempt = 0; attempt < 5; attempt++)
        {
            try
            {
                if (Directory.Exists(Path)) Directory.Delete(Path, recursive: true);
                return;
            }
            catch (Exception)
            {
                Thread.Sleep(20);
            }
        }
    }
}
