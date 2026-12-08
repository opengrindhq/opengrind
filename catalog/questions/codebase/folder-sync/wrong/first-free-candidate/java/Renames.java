import java.util.ArrayList;
import java.util.Comparator;
import java.util.HashMap;
import java.util.HashSet;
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

    private static final class Pair {
        final boolean apart;
        final FileEntry old;
        final FileEntry renamed;

        Pair(boolean apart, FileEntry old, FileEntry renamed) {
            this.apart = apart;
            this.old = old;
            this.renamed = renamed;
        }
    }

    /**
     * The renames that turn gone target files into added source files.
     *
     * <p>Each file is in one rename at most. When files could pair up in more than one way, every
     * possible pair is ranked and the pairs are taken best first, skipping a pair once either of its
     * files is taken. Empty files are left out: they cost nothing to copy, and every empty file looks
     * like every other.
     */
    static List<Rename> findRenames(List<FileEntry> added, List<FileEntry> gone, FingerprintReader reader) {
        Map<String, List<FileEntry>> byContent = new HashMap<>();
        for (FileEntry old : gone) {
            if (old.size > 0) {
                String content = old.size + ":" + reader.read(FingerprintReader.TARGET, old);
                byContent.computeIfAbsent(content, k -> new ArrayList<>()).add(old);
            }
        }

        List<FileEntry> ordered = new ArrayList<>(added);
        ordered.sort(Comparator.comparing(e -> e.key));
        List<Rename> found = new ArrayList<>();
        Set<String> takenGone = new HashSet<>();
        for (FileEntry entry : ordered) {
            if (entry.size == 0) {
                continue;
            }
            FileEntry here = null;
            FileEntry any = null;
            for (FileEntry old : byContent.getOrDefault(entry.size + ":" + reader.read(FingerprintReader.SOURCE, entry), List.of())) {
                if (takenGone.contains(old.key)) {
                    continue;
                }
                if (any == null || old.key.compareTo(any.key) < 0) {
                    any = old;
                }
                if (PathNames.parent(old.key).equals(PathNames.parent(entry.key)) && (here == null || old.key.compareTo(here.key) < 0)) {
                    here = old;
                }
            }
            FileEntry old = here != null ? here : any;
            if (old != null) {
                takenGone.add(old.key);
                found.add(new Rename(old, entry));
            }
        }
        if (found != null) {
            return found;
        }

        List<Pair> pairs = new ArrayList<>();
        for (FileEntry entry : added) {
            if (entry.size == 0) {
                continue;
            }
            String content = entry.size + ":" + reader.read(FingerprintReader.SOURCE, entry);
            for (FileEntry old : byContent.getOrDefault(content, List.of())) {
                boolean apart = !PathNames.parent(old.key).equals(PathNames.parent(entry.key));
                pairs.add(new Pair(apart, old, entry));
            }
        }
        pairs.sort(Comparator.comparing((Pair p) -> p.apart)
                .thenComparing(p -> p.renamed.key)
                .thenComparing(p -> p.old.key));

        List<Rename> renames = new ArrayList<>();
        Set<String> takenOld = new HashSet<>();
        Set<String> takenNew = new HashSet<>();
        for (Pair pair : pairs) {
            if (takenOld.contains(pair.old.key) || takenNew.contains(pair.renamed.key)) {
                continue;
            }
            takenOld.add(pair.old.key);
            takenNew.add(pair.renamed.key);
            renames.add(new Rename(pair.old, pair.renamed));
        }
        return renames;
    }
}
