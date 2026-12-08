namespace OpenGrind.Data;

/// The format files the app carries, embedded from `formats/` itself (OpenGrind.Data.csproj).
internal static class DataResources
{
    /// `Resources/formats/<name>`: an embedded resource, so a missing one is an error the launch can report.
    public static string Format(string name)
    {
        using var stream = typeof(DataResources).Assembly.GetManifestResourceStream($"formats/{name}") ?? throw new DataError.ResourceMissing(name);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    /// The folder with the bundled shard set (`Shards` beside the app), when the app was built with one.
    public static string? ShardsFolder()
    {
        foreach (var candidate in new[] { System.IO.Path.Combine(AppContext.BaseDirectory, "Resources", "Shards"), System.IO.Path.Combine(AppContext.BaseDirectory, "Shards") })
        {
            if (Directory.Exists(candidate)) return candidate;
        }
        return null;
    }
}

public abstract class DataError(string message) : Exception(message)
{
    public sealed class ResourcesMissing() : DataError("The app's data files are missing from this copy of OpenGrind.");
    public sealed class ResourceMissing(string name) : DataError($"{name} is missing from this copy of OpenGrind.")
    {
        public string Name { get; } = name;
    }
    public sealed class SchemaUnreadable(string why) : DataError($"A schema file couldn't be read: {why}")
    {
        public string Why { get; } = why;
    }
}
