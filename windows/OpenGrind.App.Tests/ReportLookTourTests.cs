// The tour's sample sessions (the Mac's ReportLookTour): every sample is saved and read back by History, and the Learn boards are real PNGs.
using System.IO.Compression;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

public class ReportLookTourTests
{
    [Fact]
    public void SamplePictureIsAValidPng()
    {
        var png = ReportLookTour.SampleStepPicture(3);
        Assert.Equal([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A], png[..8]);
        Assert.Equal(1200, ReadInt(png, 16)); // at twice its 600 by 280 points
        Assert.Equal(560, ReadInt(png, 20));
        // Walk the chunks: every CRC holds, and the data inflates to one filtered scanline per row.
        var at = 8;
        var data = new MemoryStream();
        var types = new List<string>();
        while (at < png.Length)
        {
            var length = ReadInt(png, at);
            var type = System.Text.Encoding.ASCII.GetString(png, at + 4, 4);
            types.Add(type);
            var body = png[(at + 4)..(at + 8 + length)];
            Assert.Equal(ReadInt(png, at + 8 + length), unchecked((int)Crc32(body)));
            if (type == "IDAT") data.Write(png, at + 8, length);
            at += 12 + length;
        }
        Assert.Equal(["IHDR", "IDAT", "IEND"], types);
        data.Position = 0;
        using var inflated = new MemoryStream();
        using (var zlib = new ZLibStream(data, CompressionMode.Decompress)) zlib.CopyTo(inflated);
        Assert.Equal((1200 * 3 + 1) * 560, inflated.Length);
        // White paper, with ink on it, and the same bytes every time.
        var rows = inflated.ToArray();
        Assert.Equal(255, rows[1]);
        Assert.Contains(rows, b => b < 100);
        Assert.Equal(png, ReportLookTour.SampleStepPicture(3));
    }

    [Fact]
    public void TheSampleDesignIsADrawingAtTwiceItsSize()
    {
        foreach (var build in new[] { false, true })
        {
            var diagram = ReportLookTour.SampleDiagram(build);
            var png = ReportLookTour.SampleDesignPicture(build);
            Assert.Equal(diagram.Size.Width * 2, ReadInt(png, 16));
            Assert.Equal(diagram.Size.Height * 2, ReadInt(png, 20));
            foreach (var box in diagram.Boxes)
            {
                Assert.True(box.X + ReportLookTour.SampleBoxWidth(box.Label) <= diagram.Size.Width && box.Y + 56 <= diagram.Size.Height, $"{box.Label} is on the board");
            }
        }
    }

    [Fact]
    public void EverySampleIsSavedAndHistoryReadsIt()
    {
        var root = Path.Combine(Path.GetTempPath(), "og-report-look-" + Guid.NewGuid().ToString("N"));
        try
        {
            var store = new SessionStore(root);
            var ids = ReportLookTour.SaveAllSamples(store);
            Assert.Equal(
                ["assessment-run", "build-interview", "build-practice", "codebase", "codebase-own", "codebase-review", "coding", "design", "design-ml", "learn",
                 "learn-short", "practice", "practice-help", "progress"],
                ids.Keys.Order(StringComparer.Ordinal).ToList());
            Assert.All(ids.Values, id => Assert.NotEqual("", id));
            var history = store.History();
            foreach (var (_, id) in ids)
            {
                // A page's token names something History has; every other name is a session.
                if (HistoryPage.FromToken(id) is { } page) Assert.True(page.Exists(history));
                else Assert.Contains(history, entry => entry.Id == id);
            }
            Assert.Equal(HistoryPage.ProgressToken, ids["progress"]);
            var runID = HistoryPage.FromToken(ids["assessment-run"])?.Run;
            Assert.NotNull(runID);
            Assert.Equal([1, 2], history.Where(e => e.Record.Run?.Id == runID).Select(e => e.Record.Run!.Part).Order()); // one run with its two parts
            Assert.True(history.First(e => e.Id == ids["learn"]).IsLearn);
            Assert.True(history.First(e => e.Id == ids["practice"]).IsPractice);
            Assert.NotNull(history.First(e => e.Id == ids["coding"]).Overall);
            // A Codebase Interview is kept as an attempt but counts as an interview; the review has its report beside it.
            Assert.Equal(SessionKind.Interview, history.First(e => e.Id == ids["codebase"]).Kind);
            Assert.NotNull(Directory(root, ids["codebase-review"]).ReadCodebaseReport());
            Assert.NotNull(Directory(root, ids["codebase-own"]).ReadCodebase());
            Assert.Null(Directory(root, ids["codebase-own"]).ReadCodebaseReport());
        }
        finally
        {
            try { System.IO.Directory.Delete(root, recursive: true); } catch { }
        }
    }

    private static SessionDirectory Directory(string root, string id) => new(System.IO.Directory.GetDirectories(root).First(d => Path.GetFileName(d) == id));

    private static int ReadInt(byte[] data, int at) => data[at] << 24 | data[at + 1] << 16 | data[at + 2] << 8 | data[at + 3];

    private static uint Crc32(byte[] data)
    {
        var crc = 0xFFFFFFFFu;
        foreach (var b in data)
        {
            crc ^= b;
            for (var k = 0; k < 8; k++) crc = (crc & 1) != 0 ? 0xEDB88320 ^ (crc >> 1) : crc >> 1;
        }
        return crc ^ 0xFFFFFFFFu;
    }
}
