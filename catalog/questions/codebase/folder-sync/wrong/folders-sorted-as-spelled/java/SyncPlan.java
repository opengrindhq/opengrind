import java.util.ArrayList;
import java.util.Comparator;
import java.util.HashSet;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.Set;

/**
 * Turns a comparison into the plan's lines, in the order the copier carries them out.
 *
 * <pre>
 * mkdir photos/2025
 * rename photos/img_0412.jpg photos/2025/beach.jpg
 * copy notes/todo.txt
 * delete drafts/old.txt
 * rmdir drafts
 * </pre>
 *
 * <p>Folders are made before anything is put in them, and removed after everything has left them.
 * Within each kind, lines are in order of their folded path; renames by their new path.
 */
final class SyncPlan {
    private SyncPlan() {}

    private static final Comparator<FileEntry> BY_KEY = Comparator.comparing(e -> e.key);
    private static final Comparator<String> FOLDED = Comparator.comparing(PathNames::fold);

    static List<String> lines(Snapshot source, Snapshot target, TreeDiff diff, List<Renames.Rename> renames) {
        List<List<String>> folders = folderChanges(source, target);
        Set<String> renamedOld = new HashSet<>();
        Set<String> renamedNew = new HashSet<>();
        for (Renames.Rename r : renames) {
            renamedOld.add(r.old.key);
            renamedNew.add(r.renamed.key);
        }

        List<FileEntry> copies = new ArrayList<>(diff.changed);
        for (FileEntry entry : diff.added) {
            if (!renamedNew.contains(entry.key)) {
                copies.add(entry);
            }
        }
        List<FileEntry> deletes = new ArrayList<>();
        for (FileEntry entry : diff.gone) {
            if (!renamedOld.contains(entry.key)) {
                deletes.add(entry);
            }
        }
        List<Renames.Rename> ordered = new ArrayList<>(renames);
        ordered.sort(Comparator.comparing(r -> r.renamed.key));
        copies.sort(BY_KEY);
        deletes.sort(BY_KEY);

        List<String> lines = new ArrayList<>();
        for (String path : folders.get(0)) {
            lines.add("mkdir " + path);
        }
        for (Renames.Rename r : ordered) {
            lines.add("rename " + r.old.path + " " + r.renamed.path);
        }
        for (FileEntry entry : copies) {
            lines.add("copy " + entry.path);
        }
        for (FileEntry entry : deletes) {
            lines.add("delete " + entry.path);
        }
        for (String path : folders.get(1)) {
            lines.add("rmdir " + path);
        }
        return lines;
    }

    /** The folders to make, outermost first, and the folders to remove, innermost first. */
    static List<List<String>> folderChanges(Snapshot source, Snapshot target) {
        Set<String> mine = new HashSet<>();
        for (String path : source.folders) {
            mine.add(PathNames.fold(path));
        }
        Set<String> theirs = new HashSet<>();
        for (String path : target.folders) {
            theirs.add(PathNames.fold(path));
        }
        List<String> made = new ArrayList<>();
        for (String path : source.folders) {
            if (!theirs.contains(PathNames.fold(path))) {
                made.add(path);
            }
        }
        List<String> removed = new ArrayList<>();
        for (String path : target.folders) {
            if (!mine.contains(PathNames.fold(path))) {
                removed.add(path);
            }
        }
        made.sort(Comparator.naturalOrder());
        removed.sort(Comparator.reverseOrder());
        return List.of(made, removed);
    }

    /** How many lines of each kind a plan has, for the summary the copier logs. */
    static Map<String, Integer> countKinds(List<String> lines) {
        Map<String, Integer> counts = new LinkedHashMap<>();
        for (String line : lines) {
            String kind = line.substring(0, line.indexOf(' '));
            counts.merge(kind, 1, Integer::sum);
        }
        return counts;
    }
}
