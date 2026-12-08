import java.util.ArrayList;
import java.util.List;
import java.util.Map;

/**
 * Works out how to bring the backup in step with the working folder. The scanners on the two
 * disks write a snapshot each; load them, then ask for the plan:
 *
 * <pre>
 * FolderSync tool = new FolderSync();
 * tool.loadSource(Files.readString(Path.of("work.snapshot")));
 * tool.loadTarget(Files.readString(Path.of("backup.snapshot")));
 * tool.plan();             // [mkdir photos/2025, copy notes/todo.txt, ...]
 * tool.fingerprintsRead(); // how many files the plan had to read
 * </pre>
 *
 * <p>The tool only plans. The copier carries the lines out, and the scanners send fresh snapshots
 * afterwards, so a snapshot may be loaded again at any time and the next plan uses it.
 */
public class FolderSync {
    private Snapshot source = new Snapshot();
    private Snapshot target = new Snapshot();
    private FingerprintReader reader = new FingerprintReader();
    private int reads = 0;

    /** Takes the whole text of the working folder's snapshot, in place of the last one. */
    public void loadSource(String text) {
        source = Snapshot.parse(text);
    }

    /** Takes the whole text of the backup's snapshot, in place of the last one. */
    public void loadTarget(String text) {
        target = Snapshot.parse(text);
    }

    public List<String> plan() {
        reader = new FingerprintReader();
        TreeDiff diff = TreeDiff.compare(source, target, reader);
        List<Renames.Rename> renames = Renames.findRenames(diff.added, diff.gone, reader);
        reads = reader.reads;
        return SyncPlan.lines(source, target, diff, renames);
    }

    /** How many fingerprints the last plan read; 0 before any plan. */
    public int fingerprintsRead() {
        return reads;
    }

    /** One line for the copier's log, such as "3 copy, 1 delete; 12 files read". */
    public String summary() {
        Map<String, Integer> counts = SyncPlan.countKinds(plan());
        List<String> kinds = new ArrayList<>();
        for (String kind : List.of("mkdir", "rename", "copy", "delete", "rmdir")) {
            if (counts.containsKey(kind)) {
                kinds.add(counts.get(kind) + " " + kind);
            }
        }
        return (kinds.isEmpty() ? "nothing to do" : String.join(", ", kinds)) + "; " + reads + " files read";
    }
}
