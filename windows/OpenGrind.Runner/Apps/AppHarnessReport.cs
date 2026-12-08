using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Runner;

/// What the Django and Node runners write: the report's first three fields.
internal sealed record AppHarnessReport
{
    [JsonRequired] public bool Compiled { get; set; }
    [JsonRequired] public List<AppReport.CompileError> CompileErrors { get; set; } = [];
    [JsonRequired] public List<AppReport.TestResult> Tests { get; set; } = [];
}
