import java.util.ArrayDeque;
import java.util.Deque;

/** Opens when too many of the last few results failed. */
class FailureRate implements TripRule {
    private final int window;
    private final int percent;
    private final Deque<Boolean> recent = new ArrayDeque<>();
    private int failures = 0;

    FailureRate(int window, int percent) {
        this.window = window;
        this.percent = percent;
    }

    /** The rule, or null when the window or the percent makes no sense. */
    static FailureRate of(int window, int percent) {
        if (window < 1 || percent < 1 || percent > 100) return null;
        return new FailureRate(window, percent);
    }

    public boolean record(boolean failed) {
        recent.addLast(failed);
        if (failed) failures++;
        if (recent.size() > window && recent.removeFirst()) failures--;
        return recent.size() == window && failures * 100L >= (long) percent * window;
    }

    public void reset() {
        recent.clear();
        failures = 0;
    }
}
