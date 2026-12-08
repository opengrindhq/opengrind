using System.Text;

namespace OpenGrind.App;

/// A system design drawing on disk: the scene, written whole beside the others. Pure files and words, nothing of the screen.
public static class DrawingFile
{
    /// Writes the scene to the file, folder and all, so a crash half-way leaves the drawing before it, not half of this one.
    /// Returns null when it is kept, else the words for the person: the drawing would otherwise be gone at the next visit.
    public static string? Save(string scene, string file)
    {
        // A name of its own for each save: two saves in flight (the board's, then the room closing) never write the same temporary file.
        var temporary = $"{file}.{Guid.NewGuid():N}.tmp";
        try
        {
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(file)!);
            File.WriteAllText(temporary, scene, new UTF8Encoding(false));
            File.Move(temporary, file, overwrite: true);
            return null;
        }
        catch (Exception error)
        {
            try { File.Delete(temporary); } catch { }
            return $"Your drawing couldn't be saved on this PC ({error.Message}). It stays here while the app is open.";
        }
    }
}
