import java.util.ArrayList;
import java.util.List;

/**
 * Cost of goods: one item's shipments and returns in day order, each with its cost in cents: plus for goods out, minus
 * for goods back. totals.get(i) is the sum of the first i + 1 amounts, so any run of days costs two lookups.
 */
class CostHistory {
    final List<String> days = new ArrayList<>();
    final List<Long> totals = new ArrayList<>();

    void record(String day, long amount) {
        days.add(day);
        totals.add((totals.isEmpty() ? 0 : totals.get(totals.size() - 1)) + amount);
    }

    /** Forgets the latest amount, when the move that recorded it is undone. */
    void dropLast() {
        days.remove(days.size() - 1);
        totals.remove(totals.size() - 1);
    }

    /** The cost of goods from day start to day end, both days included. */
    long between(String start, String end) {
        if (start.compareTo(end) > 0) return 0;
        return before(Math.min(firstAfter(end, true) + 1, days.size())) - before(firstAfter(start, true));
    }

    private long before(int i) {
        return i == 0 ? 0 : totals.get(i - 1);
    }

    /** The position of the first entry after the day, or on or after it when onTheDay, or the number of entries. */
    private int firstAfter(String day, boolean onTheDay) {
        int lo = 0, hi = days.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            int c = days.get(mid).compareTo(day);
            if (c < 0 || (c == 0 && !onTheDay)) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
