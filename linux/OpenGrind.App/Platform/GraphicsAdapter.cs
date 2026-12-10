namespace OpenGrind.App;

/// Whether Linux draws this machine's windows in software (Mesa `llvmpipe`/`softpipe`/`swrast`, forced software GL, or a
/// VM/container with no GPU render node). Matches Windows' `GraphicsAdapter.DrawsInSoftware()` so `AppModel.ReducesAnimations`
/// turns off idle background animations on CPU-rendered desktops.
internal static class GraphicsAdapter
{
    private static readonly string[] SoftwareTokens = ["llvmpipe", "softpipe", "swrast", "swiftshader", "lavapipe"];

    public static bool DrawsInSoftware()
    {
        try
        {
            var libgl = Environment.GetEnvironmentVariable("LIBGL_ALWAYS_SOFTWARE");
            var gallium = Environment.GetEnvironmentVariable("GALLIUM_DRIVER")
                ?? Environment.GetEnvironmentVariable("MESA_LOADER_DRIVER_OVERRIDE");
            var renderer = Environment.GetEnvironmentVariable("OPENGRIND_GL_RENDERER");
            return IsSoftwareRenderer(renderer, libgl, gallium, HasHardwareGpuNode());
        }
        catch (Exception e)
        {
            Log.Error($"Graphics adapter: {e.Message}");
            return false;
        }
    }

    internal static bool IsSoftwareRenderer(string? renderer, string? libglAlwaysSoftware, string? galliumDriver, bool hasGpuNode)
    {
        if (IsTruthy(libglAlwaysSoftware)) return true;
        if (!string.IsNullOrWhiteSpace(galliumDriver) && MatchesSoftware(galliumDriver)) return true;
        if (!string.IsNullOrWhiteSpace(renderer) && MatchesSoftware(renderer)) return true;
        return !hasGpuNode;
    }

    private static bool MatchesSoftware(string value)
    {
        foreach (var token in SoftwareTokens)
            if (value.Contains(token, StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    private static bool IsTruthy(string? value) =>
        value is not null && (value.Equals("1", StringComparison.Ordinal)
            || value.Equals("true", StringComparison.OrdinalIgnoreCase)
            || value.Equals("yes", StringComparison.OrdinalIgnoreCase));

    private static bool HasHardwareGpuNode()
    {
        try
        {
            if (Directory.Exists("/dev/dri") && Directory.EnumerateFiles("/dev/dri", "renderD*").Any())
                return true;
            if (File.Exists("/dev/nvidiactl") || File.Exists("/dev/nvidia0"))
                return true;
            return false;
        }
        catch { return true; }
    }
}
