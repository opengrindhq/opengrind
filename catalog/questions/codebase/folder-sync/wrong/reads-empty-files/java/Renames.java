import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.HashMap;
import java.util.HashSet;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.Set;

/**
 * Finds the files that moved.
 *
 * <p>A file that left one path in the target and turned up at another in the source, with the same
 * content, was moved or renamed. Renaming it on the backup disk is instant, while deleting it and
 * copying it again means sending every byte, so the plan renames such files instead.
 */
final class Renames {
    private Renames() {}

    /** A target file {@code old} that becomes the source file {@code renamed}. */
    static final class Rename {
        final FileEntry old;
        final FileEntry renamed;

        Rename(FileEntry old, FileEntry renamed) {
            this.old = old;
            this.renamed = renamed;
        }
    }

    /** The gone and added files that hold one content. */
    private static final class Group {
        final List<FileEntry> olds = new ArrayList<>();
        final List<FileEntry> news = new ArrayList<>();
    }

    private static final Comparator<FileEntry> BY_KEY = Comparator.comparing(e -> e.key);

    /**
     * The renames that turn gone target files into added source files.
     *
     * <p>Each file is in one rename at most. Pairs whose files are in the same folder are taken
     * first, then the rest, each in order of the new path and then the old path, skipping a pair
     * once either of its files is taken. Empty files are left out: they cost nothing to copy, and
     * every empty file looks like every other.
     *
     * <p>Only a size found on both sides can make a rename, so only files of such a size are read.
     * Files are grouped by content, and within a group the rule above comes down to matching the
     * sorted lists in turn: first folder by folder, then whatever is left.
     */
    static List<Rename> findRenames(List<FileEntry> added, List<FileEntry> gone, FingerprintReader reader) {
        Set<Long> addedSizes = new HashSet<>();
        for (FileEntry entry : added) {
            if (entry.size > 0) {
                addedSizes.add(entry.size);
            }
        }
        Set<Long> shared = new HashSet<>();
        for (FileEntry old : gone) {
            if (old.size > 0 && addedSizes.contains(old.size)) {
                shared.add(old.size);
            }
        }

        Map<String, Group> groups = new LinkedHashMap<>();
        for (FileEntry old : gone) {
            if (shared.contains(old.size)) {
                String content = old.size + ":" + reader.read(FingerprintReader.TARGET, old);
                groups.computeIfAbsent(content, k -> new Group()).olds.add(old);
            }
        }
        for (FileEntry entry : added) {
            if (shared.contains(entry.size)) {
                Group group = groups.get(entry.size + ":" + reader.read(FingerprintReader.SOURCE, entry));
                if (group != null) {
                    group.news.add(entry);
                }
            }
        }

        List<Rename> renames = new ArrayList<>();
        for (Group group : groups.values()) {
            if (!group.news.isEmpty()) {
                matchGroup(group.olds, group.news, renames);
            }
        }
        return renames;
    }

    /** Pairs files that all hold the same content, by the rule in findRenames. */
    private static void matchGroup(List<FileEntry> olds, List<FileEntry> news, List<Rename> renames) {
        olds.sort(BY_KEY);
        news.sort(BY_KEY);
        Map<String, ArrayDeque<FileEntry>> byFolder = new HashMap<>();
        for (FileEntry old : olds) {
            byFolder.computeIfAbsent(PathNames.parent(old.key), k -> new ArrayDeque<>()).add(old);
        }
        Set<String> taken = new HashSet<>();
        List<FileEntry> left = new ArrayList<>();
        for (FileEntry entry : news) {
            ArrayDeque<FileEntry> pool = byFolder.get(PathNames.parent(entry.key));
            if (pool != null && !pool.isEmpty()) {
                FileEntry old = pool.poll();
                taken.add(old.key);
                renames.add(new Rename(old, entry));
            } else {
                left.add(entry);
            }
        }
        int next = 0;
        for (FileEntry old : olds) {
            if (next == left.size()) {
                break;
            }
            if (!taken.contains(old.key)) {
                renames.add(new Rename(old, left.get(next++)));
            }
        }
    }
}
