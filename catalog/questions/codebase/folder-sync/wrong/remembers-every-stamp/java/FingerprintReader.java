import java.util.HashMap;
import java.util.Map;

/**
 * Fingerprints of file content, and what reading them costs.
 *
 * <p>A snapshot carries each file's fingerprint, but on a real disk working one out means reading
 * the whole file, which is what makes a sync slow. So the tool never takes a fingerprint straight
 * from a FileEntry: it asks a FingerprintReader, which counts each file it reads. A reader serves
 * every plan of one tool and remembers what it read: a file is read again only when its line in a
 * newer snapshot has a new size, time or fingerprint, and a file looked at twice in one plan is
 * read once.
 */
final class FingerprintReader {
    static final String SOURCE = "source";
    static final String TARGET = "target";

    private static final class Seen {
        final long size;
        final long mtime;
        final String fingerprint;

        Seen(FileEntry entry) {
            size = entry.size;
            mtime = entry.mtime;
            fingerprint = entry.fingerprint;
        }

        boolean same(FileEntry entry) {
            return size == entry.size && mtime == entry.mtime && fingerprint.equals(entry.fingerprint);
        }
    }

    /** "side:folded path" to what was read. */
    private final Map<String, Seen> known = new HashMap<>();
    int reads = 0;

    void startPlan() {
        reads = 0;
    }

    String read(String side, FileEntry entry) {
        String key = side + ":" + entry.key + ":" + entry.size + ":" + entry.mtime + ":" + entry.fingerprint;
        Seen seen = known.get(key);
        if (seen != null && seen.same(entry)) {
            return seen.fingerprint;
        }
        known.put(key, new Seen(entry));
        reads++;
        return entry.fingerprint;
    }

    /** Whether a source file and a target file hold the same bytes. Two empty files always do. */
    boolean sameContent(FileEntry mine, FileEntry theirs) {
        if (mine.size != theirs.size) {
            return false;
        }
        if (mine.size == 0) {
            return true;
        }
        return read(SOURCE, mine).equals(read(TARGET, theirs));
    }
}
