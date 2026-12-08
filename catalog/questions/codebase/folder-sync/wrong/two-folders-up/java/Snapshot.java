import java.util.HashSet;
import java.util.LinkedHashMap;
import java.util.Map;
import java.util.Set;
import java.util.regex.Pattern;

/**
 * A snapshot: what one folder holds, one line per file, written by the scanner on that disk.
 *
 * <pre>
 * photos/2024/beach.jpg 2483921 1730000000 9f3a12bc
 * photos/empty/
 * </pre>
 *
 * <p>A file's line has four fields split by spaces: its path, its size in bytes, when it was last
 * modified (whole seconds since 1970) and a fingerprint of its content. A line that ends in '/' is
 * a folder. The scanner writes one only for a folder that holds nothing, since a folder that holds
 * something shows in the paths inside it. Blank lines are skipped.
 */
final class Snapshot {
    private static final Pattern LINE_BREAK = Pattern.compile("\r?\n|\r");
    private static final Pattern SPACES = Pattern.compile("\\s+");

    static final class SnapshotFormatException extends IllegalArgumentException {
        final int number;

        SnapshotFormatException(int number, String line, String why) {
            super("line " + number + ": " + why + ": '" + line + "'");
            this.number = number;
        }
    }

    /** Folded path to file. */
    final Map<String, FileEntry> files = new LinkedHashMap<>();
    /** Every folder the snapshot has, as spelled. */
    final Set<String> folders = new HashSet<>();

    void addFile(FileEntry entry) {
        if (files.containsKey(entry.key)) {
            throw new IllegalArgumentException(entry.path + " is in the snapshot twice");
        }
        files.put(entry.key, entry);
        addFolder(PathNames.parent(entry.path));
    }

    void addFolder(String path) {
        if (!path.isEmpty()) {
            folders.add(path);
            if (!PathNames.parent(path).isEmpty()) {
                folders.add(PathNames.parent(path));
            }
        }
    }

    long totalSize() {
        long total = 0;
        for (FileEntry entry : files.values()) {
            total += entry.size;
        }
        return total;
    }

    int size() {
        return files.size();
    }

    /** The snapshot written as text, one line per file or empty folder. */
    static Snapshot parse(String text) {
        Snapshot snapshot = new Snapshot();
        int number = 0;
        for (String raw : LINE_BREAK.split(text)) {
            number++;
            String line = raw.strip();
            if (line.isEmpty()) {
                continue;
            }
            if (line.endsWith("/")) {
                String path = line.substring(0, line.length() - 1);
                String why = PathNames.problem(path);
                if (why != null) {
                    throw new SnapshotFormatException(number, line, why);
                }
                snapshot.addFolder(path);
                continue;
            }
            try {
                snapshot.addFile(parseFileLine(line));
            } catch (IllegalArgumentException e) {
                throw new SnapshotFormatException(number, line, e.getMessage());
            }
        }
        return snapshot;
    }

    static FileEntry parseFileLine(String line) {
        String[] fields = SPACES.split(line);
        if (fields.length != 4) {
            throw new IllegalArgumentException("expected 4 fields, found " + fields.length);
        }
        String why = PathNames.problem(fields[0]);
        if (why != null) {
            throw new IllegalArgumentException(why);
        }
        if (!isWholeNumber(fields[1]) || !isWholeNumber(fields[2])) {
            throw new IllegalArgumentException("size and time are whole numbers");
        }
        return new FileEntry(fields[0], Long.parseLong(fields[1]), Long.parseLong(fields[2]), fields[3]);
    }

    private static boolean isWholeNumber(String text) {
        if (text.isEmpty() || text.length() > 18) {
            return false;
        }
        for (int i = 0; i < text.length(); i++) {
            if (!Character.isDigit(text.charAt(i))) {
                return false;
            }
        }
        return true;
    }
}
