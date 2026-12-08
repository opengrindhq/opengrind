import java.util.ArrayList;
import java.util.List;
import java.util.Map;

/**
 * Compares the source's snapshot with the target's, file by file. Every file lands in one of four
 * lists:
 *
 * <ul>
 *   <li>same: at the same path on both sides, with the same content; nothing to do;
 *   <li>changed: at the same path on both sides, with different content; the source's copy goes over;
 *   <li>added: only in the source;
 *   <li>gone: only in the target.
 * </ul>
 *
 * <p>Added and gone files are what renames are made from (Renames). Paths are matched by their
 * folded form, so a file whose path differs only in case is at the same path on both sides.
 */
final class TreeDiff {
    final List<FileEntry> same = new ArrayList<>();
    final List<FileEntry> changed = new ArrayList<>();
    final List<FileEntry> added = new ArrayList<>();
    final List<FileEntry> gone = new ArrayList<>();

    static TreeDiff compare(Snapshot source, Snapshot target, FingerprintReader reader) {
        TreeDiff diff = new TreeDiff();
        for (FileEntry mine : source.files.values()) {
            FileEntry theirs = target.files.get(mine.key);
            if (theirs == null) {
                diff.added.add(mine);
            } else if (differs(mine, theirs, reader)) {
                diff.changed.add(mine);
            } else {
                diff.same.add(mine);
            }
        }
        for (Map.Entry<String, FileEntry> e : target.files.entrySet()) {
            if (!source.files.containsKey(e.getKey())) {
                diff.gone.add(e.getValue());
            }
        }
        return diff;
    }

    /** Whether the source's file must be copied over the target's file at the same path. */
    static boolean differs(FileEntry mine, FileEntry theirs, FingerprintReader reader) {
        if (mine.size != theirs.size) {
            return true;
        }
        if (mine.mtime == theirs.mtime) {
            return false;
        }
        return !reader.sameContent(mine, theirs);
    }
}
