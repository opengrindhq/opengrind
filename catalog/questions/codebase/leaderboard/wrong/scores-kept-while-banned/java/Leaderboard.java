import java.util.ArrayList;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/**
 * The leaderboard service: players submit scores, and the game asks where they stand.
 *
 * <pre>
 * Leaderboard board = new Leaderboard();
 * board.submit("ana", 120);
 * board.submit("ben", 90);
 * board.rank("ben");        // 2
 * board.top(10);            // [ana 120, ben 90]
 * </pre>
 */
public class Leaderboard {
    private final Standings standings = new Standings();
    private SubmissionLog log = new SubmissionLog();
    private final Map<String, Entry> banned = new HashMap<>(); // player id -> their entry when banned, or null if they had none

    /** A board as a backup left it. Throws Snapshot.SnapshotException for a damaged backup. */
    public static Leaderboard restore(String text) {
        Snapshot saved = Snapshot.read(text);
        Leaderboard board = new Leaderboard();
        board.log = new SubmissionLog(20, saved.submissions);
        for (Entry entry : saved.entries) board.standings.add(entry);
        return board;
    }

    /** Takes the score of one finished game. The board keeps each player's best. */
    public void submit(String player, int score) {
        if (!Names.isValid(player) || !Entry.isValidScore(score)) return;
        SubmissionLog.Submission submission = log.record(player, score);
        if (banned.containsKey(player)) {
            Entry held = banned.get(player);
            if (held == null) {
                banned.put(player, new Entry(player, score, submission.number));
            } else if (score > held.score) {
                held.score = score;
                held.reached = submission.number;
            }
            return;
        }
        Entry entry = standings.get(player);
        if (entry != null && score <= entry.score) return;
        if (entry == null) {
            standings.add(new Entry(player, score, submission.number));
        } else {
            standings.raiseScore(entry, score, submission.number);
        }
        log.markKept(submission);
    }

    /** Takes a player off the board and ignores their scores until unban. Works on ids not seen yet too. */
    public void ban(String player) {
        if (!Names.isValid(player) || banned.containsKey(player)) return;
        Entry entry = standings.get(player);
        if (entry != null) standings.remove(entry);
        banned.put(player, entry);
    }

    /** Puts a banned player back with the score they had, reached when it was first reached. */
    public void unban(String player) {
        if (!banned.containsKey(player)) return;
        Entry entry = banned.remove(player);
        if (entry != null) standings.add(entry);
    }

    /** 1 for the leader, 2 for the next, and so on; 0 for a player who isn't on the board. */
    public int rank(String player) {
        return standings.indexOf(player) + 1;
    }

    public List<String> top(int k) {
        return Window.first(standings.ordered(), k);
    }

    public List<String> around(String player, int distance) {
        int index = standings.indexOf(player);
        if (index < 0) return new ArrayList<>();
        return Window.around(standings.ordered(), index, distance);
    }

    /** One page of the full board, for the game's standings screen. */
    public List<String> page(int number, int size) {
        return Window.page(standings.ordered(), number, size);
    }

    // The support console and the nightly backup.

    /** The top k as a table. */
    public String describe(int k) {
        List<Entry> order = standings.ordered();
        return Report.table(order.subList(0, Math.min(k, order.size())), 1);
    }

    /** The players near one player as a table, with their real places. */
    public String describePlayer(String player, int distance) {
        int index = standings.indexOf(player);
        if (index < 0) return player + " is not on the board";
        List<Entry> order = standings.ordered();
        int start = Math.max(0, index - distance);
        return Report.table(order.subList(start, Math.min(order.size(), index + distance + 1)), start + 1);
    }

    /** Ids on the board that start with prefix, best placed first. */
    public List<String> find(String prefix, int limit) {
        List<String> found = new ArrayList<>();
        for (Entry entry : standings.ordered()) {
            if (found.size() == limit) break;
            if (entry.name.startsWith(prefix)) found.add(entry.name);
        }
        return found;
    }

    public String history(String player, int n) {
        return Report.history(player, log.recent(player, n));
    }

    public String backup() {
        return Snapshot.write(standings.ordered(), log.count());
    }

    public Map<String, Long> stats() {
        Map<String, Long> stats = new LinkedHashMap<>();
        stats.put("players", (long) standings.size());
        stats.put("submissions", log.count());
        stats.put("kept", log.kept());
        return stats;
    }
}
