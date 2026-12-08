import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

/**
 * Saving the board as text and reading it back, for the nightly backup.
 *
 * <p>The first line names the format and holds how many submissions the log had numbered, so numbering
 * carries on after a restore. Then one line per player, best first: id, best score, and the number of
 * the submission that set it.
 */
final class Snapshot {
    static final String HEADER = "leaderboard-v1";

    static final class SnapshotException extends IllegalArgumentException {
        SnapshotException(String message) {
            super(message);
        }
    }

    final List<Entry> entries;
    final long submissions;

    private Snapshot(List<Entry> entries, long submissions) {
        this.entries = entries;
        this.submissions = submissions;
    }

    static String write(List<Entry> entries, long submissions) {
        StringBuilder out = new StringBuilder(HEADER).append(' ').append(submissions).append('\n');
        for (Entry entry : entries) out.append(entry.name).append(' ').append(entry.score).append(' ').append(entry.reached).append('\n');
        return out.toString();
    }

    /** The entries and count of a snapshot. Throws SnapshotException on anything it doesn't recognise. */
    static Snapshot read(String text) {
        String[] lines = text.split("\r?\n");
        String[] head = lines.length > 0 ? lines[0].trim().split("\\s+") : new String[0];
        if (head.length != 2 || !head[0].equals(HEADER) || !head[1].matches("[0-9]+")) {
            throw new SnapshotException("not a leaderboard snapshot");
        }
        long submissions = Long.parseLong(head[1]);
        List<Entry> entries = new ArrayList<>();
        Set<String> seen = new HashSet<>();
        for (int i = 1; i < lines.length; i++) {
            int number = i + 1;
            if (lines[i].isBlank()) continue;
            String[] parts = lines[i].trim().split("\\s+");
            if (parts.length != 3) throw new SnapshotException("line " + number + ": expected an id, a score and a number");
            String name = parts[0];
            if (!Names.isValid(name) || !seen.add(name)) throw new SnapshotException("line " + number + ": bad or repeated id " + name);
            long score, reached;
            try {
                score = Long.parseLong(parts[1]);
                reached = Long.parseLong(parts[2]);
            } catch (NumberFormatException e) {
                throw new SnapshotException("line " + number + ": the score and number must be integers");
            }
            if (score < Entry.MIN_SCORE || score > Entry.MAX_SCORE || reached <= 0 || reached > submissions) {
                throw new SnapshotException("line " + number + ": score or number out of range");
            }
            entries.add(new Entry(name, (int) score, reached));
        }
        return new Snapshot(entries, submissions);
    }
}
