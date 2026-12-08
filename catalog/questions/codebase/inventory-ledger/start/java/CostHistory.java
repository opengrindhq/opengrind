import java.util.ArrayList;
import java.util.List;

/**
 * Cost of goods: one item's shipments and returns in day order, each with its cost in cents: plus for goods out, minus
 * for goods back.
 */
class CostHistory {
    final List<String> days = new ArrayList<>();
    final List<Long> amounts = new ArrayList<>();

    void record(String day, long amount) {
        days.add(day);
        amounts.add(amount);
    }

    /** The cost of goods from day start to day end. */
    long between(String start, String end) {
        if (start.compareTo(end) > 0) return 0;
        int first = firstOnOrAfter(start);
        int last = firstOnOrAfter(end);
        long total = 0;
        for (int i = first; i < last; i++) total += amounts.get(i);
        return total;
    }

    /** The position of the first entry on or after the day, or the number of entries if there is none. */
    private int firstOnOrAfter(String day) {
        int lo = 0, hi = days.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (days.get(mid).compareTo(day) < 0) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
