import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Deque;
import java.util.HashMap;
import java.util.Iterator;
import java.util.List;
import java.util.Map;

/**
 * Every submission the board receives, numbered in the order it arrived.
 *
 * <p>Support reads the log when a player disputes a score. The board uses the numbers to tell which of
 * two players reached a score first.
 */
final class SubmissionLog {
    static final class Submission {
        final long number;
        final String player;
        final int score;
        boolean kept;

        Submission(long number, String player, int score) {
            this.number = number;
            this.player = player;
            this.score = score;
        }

        String describe() {
            return "#" + number + " " + player + " " + score + " (" + (kept ? "kept" : "not kept") + ")";
        }
    }

    private final int perPlayer;
    private long count;
    private long kept;
    private final Map<String, Deque<Submission>> recent = new HashMap<>(); // player -> latest submissions, oldest first

    SubmissionLog() {
        this(20, 0);
    }

    /** numbered: a restored board carries on from the snapshot's count. */
    SubmissionLog(int perPlayer, long numbered) {
        this.perPlayer = perPlayer;
        this.count = numbered;
    }

    /** Numbers a submission and remembers it. It counts as not kept until markKept says so. */
    Submission record(String player, int score) {
        count++;
        Submission submission = new Submission(count, player, score);
        Deque<Submission> mine = recent.computeIfAbsent(player, p -> new ArrayDeque<>());
        mine.addLast(submission);
        if (mine.size() > perPlayer) mine.removeFirst();
        return submission;
    }

    void markKept(Submission submission) {
        if (!submission.kept) {
            submission.kept = true;
            kept++;
        }
    }

    /** The player's latest n submissions, newest first. */
    List<Submission> recent(String player, int n) {
        List<Submission> found = new ArrayList<>();
        Deque<Submission> mine = recent.get(player);
        if (mine == null) return found;
        for (Iterator<Submission> it = mine.descendingIterator(); it.hasNext() && found.size() < n; ) {
            found.add(it.next());
        }
        return found;
    }

    long count() {
        return count;
    }

    long kept() {
        return kept;
    }
}
