import Foundation

/// A system design drawing on disk: the scene, written whole beside the others. Pure files and words, nothing of the screen.
enum DrawingFile {
    /// Writes the scene to the file, folder and all, so a crash half-way leaves the drawing before it, not half of this one.
    /// Returns nil when it is kept, else the words for the person: the drawing would otherwise be gone at the next visit.
    nonisolated static func save(_ scene: String, to file: URL) -> String? {
        do {
            try FileManager.default.createDirectory(at: file.deletingLastPathComponent(), withIntermediateDirectories: true)
            try Data(scene.utf8).write(to: file, options: .atomic)
            return nil
        } catch {
            return "Your drawing couldn't be saved on this Mac (\(error.localizedDescription)). It stays here while the app is open."
        }
    }
}
