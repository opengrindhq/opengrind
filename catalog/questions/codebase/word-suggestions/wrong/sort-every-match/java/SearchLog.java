import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Deque;
import java.util.HashMap;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/**
 * The latest searches, for the support console. Suggestions never read it.
 *
 * <p>Support opens it when someone asks why a word is, or isn't, suggested.
 */
final class SearchLog {
    private final int keep;
    private final Deque<Match> latest = new ArrayDeque<>(); // oldest first
    private long searches;
    private long ignored;

    SearchLog() {
        this(200);
    }

    SearchLog(int keep) {
        this.keep = keep;
    }

    void record(String word, int count) {
        if (latest.size() == keep) latest.removeFirst();
        latest.addLast(new Match(word, count));
        searches += count;
    }

    /** Counts a search the service turned away: a word or count it doesn't take. */
    void ignored() {
        ignored++;
    }

    /** The latest n searches, newest first. */
    List<Match> latest(int n) {
        List<Match> found = new ArrayList<>();
        Iterator<Match> newestFirst = latest.descendingIterator();
        while (newestFirst.hasNext() && found.size() < n) found.add(newestFirst.next());
        return found;
    }

    /** The words searched most among the latest searches, with their searches, most first. */
    List<Match> busiest(int n) {
        Map<String, Integer> tally = new HashMap<>();
        for (Match search : latest) tally.merge(search.word, search.count, Integer::sum);
        List<Match> order = new ArrayList<>();
        for (Map.Entry<String, Integer> entry : tally.entrySet()) order.add(new Match(entry.getKey(), entry.getValue()));
        order.sort((a, b) -> a.count != b.count ? Integer.compare(b.count, a.count) : a.word.compareTo(b.word));
        return order.subList(0, Math.min(n, order.size()));
    }

    Map<String, Long> totals() {
        Map<String, Long> totals = new LinkedHashMap<>();
        totals.put("searches", searches);
        totals.put("ignored", ignored);
        return totals;
    }
}
