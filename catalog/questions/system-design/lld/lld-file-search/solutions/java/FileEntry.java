import java.util.Locale;

/** One file: its name, full path and size in bytes. */
class FileEntry {
    final String name;
    final String path;
    final long size;

    FileEntry(String name, String path, long size) {
        this.name = name;
        this.path = path;
        this.size = size;
    }

    String extension() {
        int dot = name.lastIndexOf('.');
        if (dot <= 0 || dot == name.length() - 1) {
            return "";
        }
        return name.substring(dot + 1).toLowerCase(Locale.ROOT);
    }
}
