// The report-look tour's Learn samples: a whole lesson with its stages, talk, board, runs and each stage's board, and a
// lesson cut short with nothing drawn. Every line, shape and number is made up so the summary can be looked at; none of it is anyone's session.
// The Mac draws each board picture with NSImage; here `SampleStepPicture` and `SampleDesignPicture` rasterize it by hand and write the PNG
// themselves, so they need no WinUI.
using System.IO.Compression;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

public static partial class ReportLookTour
{
    public static List<(string Name, string Id)> SaveLearnSamples(SessionStore store)
    {
        var output = new List<(string, string)>();
        if (Lesson(store) is { } lesson) output.Add(("learn", lesson));
        if (ShortLesson(store) is { } shortLesson) output.Add(("learn-short", shortLesson));
        return output;
    }

    private static SessionRecord LearnRecord(DateTimeOffset started) =>
        new(Guid.NewGuid(), started, new SessionProblem(CodingDossier), false, CodeLanguage.Python, 45, Strictness.Standard, IOMode.Text, "Sam", null,
            new OpenGrindSettings(), null)
        {
            Kind = SessionKind.Learn,
        };

    /// Writes a lesson's folder: its input, transcript, events, the boards of the phases given, the summary and the outcome.
    private static string? SaveLesson(
        SessionStore store, DateTimeOffset started, double elapsed, List<(Phase, double)> marks, List<TranscriptEntry> transcript, List<double> code,
        List<TestRunRecord> runs, List<(SessionEvent.KindType, double[])> events, List<(Phase, int)> boards, LearnSummary summary)
    {
        SessionDirectory directory;
        try { directory = store.Create(LearnRecord(started)); } catch { return null; }
        var input = new ReportInput(
            new InterviewConfig(CodingDossier, durationMinutes: 45), transcript, code.Select((at, index) => new CodeSnapshot(at, $"line {index}")).ToList(), runs, [],
            null, marks.Select(m => new PhaseMark(m.Item1, m.Item2)).ToList(), hintLevelGiven: 0, EndReason.Completed, elapsed);
        try
        {
            directory.WriteTranscript(transcript);
            directory.WriteReportInput(input);
            var lines = events.SelectMany(e => e.Item2.Select(t => new SessionEvent(t, t, e.Item1))).OrderBy(e => e.T).Select(e => e.JsonLine());
            File.WriteAllText(directory.EventsURL, string.Join("\n", lines) + "\n");
            foreach (var (step, (phase, shapes)) in boards.Select((board, step) => (step, board)))
            {
                var png = SampleStepPicture(step);
                directory.WriteStageBoard(new BoardSnapshot(png, (int)SampleStepSize.Width, (int)SampleStepSize.Height, shapes), phase);
                File.WriteAllBytes(directory.BoardImageURL, png);
            }
            directory.WriteSummary(summary);
            directory.WriteOutcome(new SessionOutcome(
                started.AddSeconds(elapsed), EndReason.Completed, elapsed, marks.Count > 0 ? marks[^1].Item1 : Phase.Intro, null, null, null,
                CostSummary.Empty, LatencySummary.Empty));
        }
        catch { }
        return directory.Id;
    }

    private static string? Lesson(SessionStore store)
    {
        List<(Phase, double)> marks =
            [(Phase.Intro, 0), (Phase.Clarify, 40), (Phase.Approach, 230), (Phase.Coding, 640), (Phase.Testing, 1_080), (Phase.FollowUps, 1_380), (Phase.WrapUp, 1_560)];
        var transcript = new List<TranscriptEntry>();
        var at = 4.0;
        for (var index = 0; index < 34; index++)
        {
            transcript.Add(new TranscriptEntry(Speaker.Interviewer, $"Sample explanation {index}.", at, end: at + 14));
            at += 18;
            transcript.Add(new TranscriptEntry(Speaker.Candidate, $"Sample answer {index}.", at, end: at + 9));
            at += 30;
        }
        double[] times = [905, 1_120, 1_290];
        (int, int)[] counts = [(3, 6), (5, 6), (6, 6)];
        var runs = times.Zip(counts, (time, count) => new TestRunRecord(time, "", new RunResult(
            count.Item1 == count.Item2 ? RunResult.StatusType.Passed : RunResult.StatusType.Failed, CodeLanguage.Python,
            Enumerable.Range(0, count.Item2).Select(i => new CaseResult($"t{i}", i < count.Item1, true, [], JSONValue.NullValue, JSONValue.NullValue)).ToList(), 30))).ToList();
        SessionEvent.KindType drawn = new SessionEvent.KindType.BoardChanged(900, 560, 4, "sample", true);
        SessionEvent.KindType teacher = new SessionEvent.KindType.InterviewerDrew("[BOARD sample]");
        var summary = new LearnSummary(
            "Sample summary for looking at the screen. You found the one-pass idea after trying every pair, and your first run missed the empty input.",
            new LearnSummary.PatternType("Running minimum", "Sample explanation of the pattern, long enough to run past two lines so the fold shows: keep the best value seen so far and compare each new item with it, which turns a search over pairs into one pass."),
            "Sample insight: the best day to buy is always the cheapest day before today.",
            "Sample text on how it works. Walk the list once. Keep the smallest value seen so far, and at each item compare the gain against the best gain. Each item is looked at once, so it takes linear time and constant space. This paragraph runs on so that it folds after three lines and the More button shows under it.",
            [
                new LearnSummary.MistakeType("Tried every pair of days first", "Sample lesson: the pairs repeat work, since each later day looks at the same earlier days again.", 5.5),
                new LearnSummary.MistakeType("Reset the minimum inside the loop", "Sample lesson: the minimum must carry across items, or it forgets the cheap day.", 13),
                new LearnSummary.MistakeType("Returned a negative gain for a falling list", "Sample lesson: when no gain is possible the answer is zero, so start the best gain at zero.", 19.5),
            ],
            ["Sample connection to another running-best problem.", "Sample connection to a sliding window."],
            [
                new LearnSummary.NextStep(LearnSummary.NextStep.KindType.Practise, "Sample step: solve it again from the starter, without help.", 1),
                new LearnSummary.NextStep(LearnSummary.NextStep.KindType.Interview, "Sample step: try it as a mock interview.", 3),
                new LearnSummary.NextStep(LearnSummary.NextStep.KindType.Variant, "Sample step: allow two buys and two sells.", null),
                new LearnSummary.NextStep(LearnSummary.NextStep.KindType.Related, "Sample step: a problem with the same pattern.", null),
            ],
            "def sample(values):\n    best, low = 0, float('inf')\n    for v in values:\n        low = min(low, v)\n        best = max(best, v - low)\n    return best\n");
        return SaveLesson(
            store, DateTimeOffset.Now.AddSeconds(-10_800), 1_680, marks, transcript, Enumerable.Range(0, 12).Select(i => 660 + i * 34.0).ToList(), runs,
            [(drawn, [120, 310, 420, 1_200]), (teacher, [60, 150, 260, 380, 520, 700, 1_150, 1_420])],
            [(Phase.Clarify, 3), (Phase.Approach, 7), (Phase.Testing, 9), (Phase.FollowUps, 12)], summary);
    }

    /// A lesson ended in its first minutes, before anything was drawn or run.
    private static string? ShortLesson(SessionStore store)
    {
        List<TranscriptEntry> transcript =
        [
            new(Speaker.Interviewer, "Sample opening line.", 3, end: 12),
            new(Speaker.Candidate, "Sample reply.", 16, end: 24),
            new(Speaker.Interviewer, "Sample question.", 27, end: 36),
            new(Speaker.Candidate, "Sample answer.", 52, end: 70),
        ];
        var summary = new LearnSummary(
            "Sample summary of a short session.", new LearnSummary.PatternType("Running minimum", "Sample explanation."), "Sample insight.",
            "Sample text on how it works.", [new LearnSummary.MistakeType("Sample wrong turn", "Sample lesson.", 1)], [],
            [new LearnSummary.NextStep(LearnSummary.NextStep.KindType.Practise, "Sample step.", null)], null);
        return SaveLesson(
            store, DateTimeOffset.Now.AddSeconds(-9_000), 150, [(Phase.Intro, 0), (Phase.Clarify, 30), (Phase.Approach, 110)], transcript, [], [], [], [], summary);
    }

    // A board picture, drawn by hand

    /// The made-up list a lesson's sample boards walk, and for each step the box holding the lowest value so far, the box being
    /// looked at and the line under the row.
    public static readonly int[] SampleStepValues = [7, 1, 5, 3, 6, 4];
    public static readonly (int Low, int At, string Line)[] SampleSteps =
        [(0, 0, "LOW = 7"), (1, 1, "LOW = 1"), (1, 2, "LOW = 1  BEST = 4"), (1, 4, "LOW = 1  BEST = 5")];
    /// A step picture's size in points: a row of six numbered boxes and a line under it, big enough to read on a small tile.
    public static readonly (double Width, double Height) SampleStepSize = (600, 280);

    /// Step `step` of the sample lesson as a board picture: the row of numbered boxes, the lowest so far and the one being looked at
    /// in blue, and the running values under them, dark on white as every board picture is, at twice its size in points, as a PNG.
    /// Every shape is a signed distance, so its edge is anti-aliased and the same bytes come out each time.
    public static byte[] SampleStepPicture(int step)
    {
        const double scale = 2;
        int width = (int)(SampleStepSize.Width * scale), height = (int)(SampleStepSize.Height * scale);
        var (low, current, line) = SampleSteps[Math.Clamp(step, 0, SampleSteps.Length - 1)];
        var pixels = new byte[width * height * 3];
        Array.Fill(pixels, (byte)255);
        double[] ink = [0.12, 0.13, 0.18], blue = [0.27, 0.33, 0.85];

        void Blend(int x, int y, double coverage, double[] colour)
        {
            if (x < 0 || y < 0 || x >= width || y >= height || coverage <= 0) return;
            coverage = Math.Min(1, coverage);
            var at = (y * width + x) * 3;
            for (var c = 0; c < 3; c++) pixels[at + c] = (byte)Math.Round(pixels[at + c] * (1 - coverage) + colour[c] * 255 * coverage);
        }

        for (var index = 0; index < SampleStepValues.Length; index++)
        {
            double boxX = (24 + index * 94) * scale, boxY = 50 * scale, boxW = 76 * scale, boxH = 76 * scale, radius = 8 * scale;
            double cx = boxX + boxW / 2, cy = boxY + boxH / 2;
            var picked = index == low || index == current;
            var colour = picked ? blue : ink;
            var line2 = (picked ? 4 : 3) * scale;
            double Distance(double x, double y)
            {
                double qx = Math.Abs(x - cx) - (boxW / 2 - radius), qy = Math.Abs(y - cy) - (boxH / 2 - radius);
                return Math.Sqrt(Math.Max(qx, 0) * Math.Max(qx, 0) + Math.Max(qy, 0) * Math.Max(qy, 0)) + Math.Min(Math.Max(qx, qy), 0) - radius;
            }
            for (var y = (int)Math.Floor(boxY - line2); y <= (int)Math.Ceiling(boxY + boxH + line2); y++)
            {
                for (var x = (int)Math.Floor(boxX - line2); x <= (int)Math.Ceiling(boxX + boxW + line2); x++)
                {
                    var d = Distance(x + 0.5, y + 0.5);
                    // A light wash inside a picked box, then its edge.
                    if (picked && d < 0) Blend(x, y, 0.12, blue);
                    Blend(x, y, line2 / 2 + 0.5 - Math.Abs(d), colour);
                }
            }
            // The number 10 pixels a dot: 50 by 70, in the box's middle.
            var text = SampleStepValues[index].ToString();
            var textWidth = (text.Length * 6 - 1) * 10;
            Label(text, (int)Math.Round(cx - textWidth / 2.0), (int)Math.Round(cy - 35), colour, Blend, 10);
        }
        Label(line, (int)(24 * scale), (int)(180 * scale), ink, Blend, 7);
        return Png(pixels, width, height);
    }

    /// A small made-up design as boxes and arrows, in points: a system design's (a client through a load balancer to an API, and on to a
    /// cache, a database and a queue with its workers) or a Build round's classes. Boxes are 56 tall and as wide as their label.
    public static ((double Width, double Height) Size, List<(string Label, double X, double Y, bool Blue)> Boxes,
        List<((double X, double Y) From, (double X, double Y) To)> Arrows) SampleDiagram(bool build)
    {
        if (build)
        {
            return ((530, 236),
                [("SAMPLE", 20, 20, false), ("STORE", 220, 20, false), ("RULES", 220, 160, true), ("ITEM", 410, 20, false)],
                [((128, 48), (220, 48)), ((128, 48), (220, 188)), ((316, 48), (410, 48))]);
        }
        return ((830, 336),
            [("CLIENT", 20, 140, false), ("LOAD BALANCER", 168, 140, false), ("API", 400, 140, false), ("CACHE", 550, 20, true),
                ("DATABASE", 550, 140, false), ("QUEUE", 550, 260, true), ("WORKERS", 690, 260, false)],
            [((128, 168), (168, 168)), ((360, 168), (400, 168)), ((472, 168), (550, 48)), ((472, 168), (550, 168)),
                ((472, 168), (550, 288)), ((646, 288), (690, 288))]);
    }

    /// A box's width for its label: 12 points a letter and 18 either side.
    public static double SampleBoxWidth(string label) => label.Length * 12 + 36;

    /// `SampleDiagram` drawn as a board picture: dark strokes on white, at twice its size in points as the board takes its pictures, as a PNG.
    public static byte[] SampleDesignPicture(bool build)
    {
        var diagram = SampleDiagram(build);
        const double scale = 2;
        int width = (int)(diagram.Size.Width * scale), height = (int)(diagram.Size.Height * scale);
        var pixels = new byte[width * height * 3];
        Array.Fill(pixels, (byte)255);
        double[] ink = [0.12, 0.13, 0.18], blue = [0.27, 0.33, 0.85];

        void Blend(int x, int y, double coverage, double[] colour)
        {
            if (x < 0 || y < 0 || x >= width || y >= height || coverage <= 0) return;
            coverage = Math.Min(1, coverage);
            var at = (y * width + x) * 3;
            for (var c = 0; c < 3; c++) pixels[at + c] = (byte)Math.Round(pixels[at + c] * (1 - coverage) + colour[c] * 255 * coverage);
        }

        void Stroke(double left, double top, double right, double bottom, Func<double, double, double> distance, double line, double[] colour)
        {
            for (var y = (int)Math.Floor(top - line); y <= (int)Math.Ceiling(bottom + line); y++)
            {
                for (var x = (int)Math.Floor(left - line); x <= (int)Math.Ceiling(right + line); x++)
                {
                    Blend(x, y, line / 2 + 0.5 - Math.Abs(distance(x + 0.5, y + 0.5)), colour);
                }
            }
        }

        // A line from one point to another, in pixels, as its distance from the segment.
        void Segment(double x0, double y0, double x1, double y1)
        {
            Stroke(Math.Min(x0, x1), Math.Min(y0, y1), Math.Max(x0, x1), Math.Max(y0, y1), (x, y) =>
            {
                double dx = x1 - x0, dy = y1 - y0;
                var t = Math.Clamp(((x - x0) * dx + (y - y0) * dy) / (dx * dx + dy * dy), 0, 1);
                double px = x0 + t * dx - x, py = y0 + t * dy - y;
                return Math.Sqrt(px * px + py * py);
            }, 2 * scale, ink);
        }

        foreach (var (from, to) in diagram.Arrows)
        {
            Segment(from.X * scale, from.Y * scale, to.X * scale, to.Y * scale);
            var angle = Math.Atan2(to.Y - from.Y, to.X - from.X);
            foreach (var turn in new[] { -0.45, 0.45 })
            {
                Segment(to.X * scale, to.Y * scale, (to.X - 11 * Math.Cos(angle + turn)) * scale, (to.Y - 11 * Math.Sin(angle + turn)) * scale);
            }
        }
        foreach (var box in diagram.Boxes)
        {
            double boxX = box.X * scale, boxY = box.Y * scale, boxW = SampleBoxWidth(box.Label) * scale, boxH = 56 * scale, radius = 8 * scale;
            double cx = boxX + boxW / 2, cy = boxY + boxH / 2;
            var colour = box.Blue ? blue : ink;
            Stroke(boxX, boxY, boxX + boxW, boxY + boxH, (x, y) =>
            {
                double qx = Math.Abs(x - cx) - (boxW / 2 - radius), qy = Math.Abs(y - cy) - (boxH / 2 - radius);
                return Math.Sqrt(Math.Max(qx, 0) * Math.Max(qx, 0) + Math.Max(qy, 0) * Math.Max(qy, 0)) + Math.Min(Math.Max(qx, qy), 0) - radius;
            }, 2 * scale, colour);
            // The letters 4 pixels a dot, 24 a letter: 12 points a letter as the box's width counts them.
            var textWidth = (box.Label.Length * 6 - 1) * 4;
            Label(box.Label, (int)Math.Round(cx - textWidth / 2.0), (int)Math.Round(cy - 14), colour, Blend, 4);
        }
        return Png(pixels, width, height);
    }

    /// The label's letters in a 5 by 7 pixel font, each pixel `scale` points square (3: as much of the Mac's 22 point medium text as it needs).
    private static void Label(string text, int left, int top, double[] colour, Action<int, int, double, double[]> blend, int scale = 3)
    {
        var advance = 6 * scale;
        for (var i = 0; i < text.Length; i++)
        {
            if (!Glyphs.TryGetValue(text[i], out var rows)) continue;
            for (var r = 0; r < 7; r++)
            {
                for (var c = 0; c < 5; c++)
                {
                    if ((rows[r] >> (4 - c) & 1) == 0) continue;
                    for (var y = 0; y < scale; y++)
                    {
                        for (var x = 0; x < scale; x++) blend(left + i * advance + c * scale + x, top + r * scale + y, 1, colour);
                    }
                }
            }
        }
    }

    private static readonly Dictionary<char, byte[]> Glyphs = new()
    {
        ['S'] = [0b01111, 0b10000, 0b10000, 0b01110, 0b00001, 0b00001, 0b11110],
        ['A'] = [0b01110, 0b10001, 0b10001, 0b11111, 0b10001, 0b10001, 0b10001],
        ['B'] = [0b11110, 0b10001, 0b10001, 0b11110, 0b10001, 0b10001, 0b11110],
        ['C'] = [0b01110, 0b10001, 0b10000, 0b10000, 0b10000, 0b10001, 0b01110],
        ['D'] = [0b11110, 0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b11110],
        ['E'] = [0b11111, 0b10000, 0b10000, 0b11110, 0b10000, 0b10000, 0b11111],
        ['H'] = [0b10001, 0b10001, 0b10001, 0b11111, 0b10001, 0b10001, 0b10001],
        ['I'] = [0b01110, 0b00100, 0b00100, 0b00100, 0b00100, 0b00100, 0b01110],
        ['K'] = [0b10001, 0b10010, 0b10100, 0b11000, 0b10100, 0b10010, 0b10001],
        ['L'] = [0b10000, 0b10000, 0b10000, 0b10000, 0b10000, 0b10000, 0b11111],
        ['M'] = [0b10001, 0b11011, 0b10101, 0b10101, 0b10001, 0b10001, 0b10001],
        ['N'] = [0b10001, 0b11001, 0b10101, 0b10011, 0b10001, 0b10001, 0b10001],
        ['O'] = [0b01110, 0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b01110],
        ['P'] = [0b11110, 0b10001, 0b10001, 0b11110, 0b10000, 0b10000, 0b10000],
        ['Q'] = [0b01110, 0b10001, 0b10001, 0b10001, 0b10101, 0b10010, 0b01101],
        ['R'] = [0b11110, 0b10001, 0b10001, 0b11110, 0b10100, 0b10010, 0b10001],
        ['T'] = [0b11111, 0b00100, 0b00100, 0b00100, 0b00100, 0b00100, 0b00100],
        ['U'] = [0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b10001, 0b01110],
        ['W'] = [0b10001, 0b10001, 0b10001, 0b10101, 0b10101, 0b10101, 0b01010],
        ['0'] = [0b01110, 0b10001, 0b10011, 0b10101, 0b11001, 0b10001, 0b01110],
        ['1'] = [0b00100, 0b01100, 0b00100, 0b00100, 0b00100, 0b00100, 0b01110],
        ['2'] = [0b01110, 0b10001, 0b00001, 0b00010, 0b00100, 0b01000, 0b11111],
        ['3'] = [0b11110, 0b00001, 0b00001, 0b01110, 0b00001, 0b00001, 0b11110],
        ['4'] = [0b00010, 0b00110, 0b01010, 0b10010, 0b11111, 0b00010, 0b00010],
        ['5'] = [0b11111, 0b10000, 0b11110, 0b00001, 0b00001, 0b10001, 0b01110],
        ['6'] = [0b00110, 0b01000, 0b10000, 0b11110, 0b10001, 0b10001, 0b01110],
        ['7'] = [0b11111, 0b00001, 0b00010, 0b00100, 0b01000, 0b01000, 0b01000],
        ['8'] = [0b01110, 0b10001, 0b10001, 0b01110, 0b10001, 0b10001, 0b01110],
        ['='] = [0b00000, 0b00000, 0b11111, 0b00000, 0b11111, 0b00000, 0b00000],
        ['9'] = [0b01110, 0b10001, 0b10001, 0b01111, 0b00001, 0b00010, 0b01100],
    };

    /// An 8-bit RGB PNG of `pixels`, one scanline after the other.
    private static byte[] Png(byte[] pixels, int width, int height)
    {
        var raw = new byte[(width * 3 + 1) * height];
        for (var y = 0; y < height; y++) Buffer.BlockCopy(pixels, y * width * 3, raw, y * (width * 3 + 1) + 1, width * 3);
        using var compressed = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.Optimal, leaveOpen: true)) zlib.Write(raw);

        using var png = new MemoryStream();
        png.Write([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);
        var header = new byte[13];
        WriteInt(header, 0, width);
        WriteInt(header, 4, height);
        header[8] = 8; // bits per channel
        header[9] = 2; // truecolour
        Chunk(png, "IHDR", header);
        Chunk(png, "IDAT", compressed.ToArray());
        Chunk(png, "IEND", []);
        return png.ToArray();
    }

    private static void WriteInt(byte[] into, int at, int value)
    {
        into[at] = (byte)(value >> 24);
        into[at + 1] = (byte)(value >> 16);
        into[at + 2] = (byte)(value >> 8);
        into[at + 3] = (byte)value;
    }

    private static void Chunk(Stream to, string type, byte[] data)
    {
        var length = new byte[4];
        WriteInt(length, 0, data.Length);
        to.Write(length);
        var body = new byte[4 + data.Length];
        for (var i = 0; i < 4; i++) body[i] = (byte)type[i];
        data.CopyTo(body, 4);
        to.Write(body);
        var crc = new byte[4];
        WriteInt(crc, 0, unchecked((int)Crc32(body)));
        to.Write(crc);
    }

    private static readonly uint[] CrcTable = Enumerable.Range(0, 256).Select(n =>
    {
        var c = (uint)n;
        for (var k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1;
        return c;
    }).ToArray();

    private static uint Crc32(byte[] data)
    {
        var crc = 0xFFFFFFFFu;
        foreach (var b in data) crc = CrcTable[(crc ^ b) & 0xFF] ^ (crc >> 8);
        return crc ^ 0xFFFFFFFFu;
    }
}
