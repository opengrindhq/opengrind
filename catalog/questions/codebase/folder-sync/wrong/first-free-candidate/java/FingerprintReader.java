import java.util.HashMap;
import java.util.Map;

/**
 * Fingerprints of file content, and what reading them costs.
 *
 * <p>A snapshot carries each file's fingerprint, but on a real disk working one out means reading
 * the whole file, which is what makes a sync slow. So the tool never takes a fingerprint straight
 * from a FileEntry: it asks a FingerprintReader, which counts each file it reads. A reader serves
 * one plan, and a file looked at twice is read once.
 */
final class FingerprintReader {
    static final String SOURCE = "source";
    static final String TARGET = "target";

    /** "side:folded path" to fingerprint. */
    private final Map<String, String> known = new HashMap<>();
    int reads = 0;

    String read(String side, FileEntry entry) {
        String key = side + ":" + entry.key;
        String fingerprint = known.get(key);
        if (fingerprint == null) {
            fingerprint = entry.fingerprint;
            known.put(key, fingerprint);
            reads++;
        }
        return fingerprint;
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
