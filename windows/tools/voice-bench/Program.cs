using System.Diagnostics;
using VoiceBench;

// One command per process, so each model's memory is its own:
//   dotnet run -c Release -- <vad|turn|tdt|eou|tts|audio|all> [--models dir] [--clips dir] [--ep cpu|dml] [--threads n] [--runs n]
var options = new Options(args);
var command = options.Positional.FirstOrDefault() ?? "help";
Console.WriteLine($"voice-bench {command}  ep={options.ExecutionProvider} threads={options.Threads}  {System.Runtime.InteropServices.RuntimeInformation.OSDescription} {System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture}, {Environment.ProcessorCount} cores");
var baseline = Mem.Now().Current;
Out.Row("empty process working set", $"{Out.F(baseline, 0)} MB");
var sw = Stopwatch.StartNew();
switch (command)
{
    case "vad": Commands.Vad(options, baseline); break;
    case "turn": Commands.Turn(options, baseline); break;
    case "tdt": Commands.Tdt(options, baseline); break;
    case "eou": Commands.Eou(options, baseline); break;
    case "tts": Commands.Tts(options, baseline); break;
    case "audio": Commands.Audio(options, baseline); break;
    case "tones": Commands.Tones(options, baseline); break;
    case "aec": Commands.Aec(options, baseline); break;
    case "inspect": Commands.Inspect(options); break;
    default:
        Console.WriteLine("commands: vad turn tdt eou tts audio aec inspect");
        return 1;
}
var (_, peak) = Mem.Now();
Out.Row("command took", $"{sw.Elapsed.TotalSeconds:F1} s, peak working set {peak:F0} MB");
return 0;
