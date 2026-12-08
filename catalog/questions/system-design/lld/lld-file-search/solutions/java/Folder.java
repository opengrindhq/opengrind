import java.util.HashMap;
import java.util.Map;

/** One folder: its files and sub-folders by name, and whether it can be read. */
class Folder {
    final String name;
    final String path;
    final Map<String, FileEntry> files = new HashMap<>();
    final Map<String, Folder> folders = new HashMap<>();
    boolean readable = true;

    Folder(String name, String path) {
        this.name = name;
        this.path = path;
    }
}
