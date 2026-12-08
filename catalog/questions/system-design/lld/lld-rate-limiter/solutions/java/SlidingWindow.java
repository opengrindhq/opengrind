import java.util.ArrayList;
import java.util.List;

class SlidingWindow implements WindowRule {
    public int used(List<Long> times, long at, long window) {
        return inside(times, at, window).size();
    }

    public long wait(List<Long> times, long at, long window, int limit) {
        List<Long> inside = inside(times, at, window);
        // The request that has to leave the look-back is the one that brings the count down to limit - 1.
        return inside.get(inside.size() - limit) + window - at;
    }

    private static List<Long> inside(List<Long> times, long at, long window) {
        List<Long> result = new ArrayList<>();
        for (long t : times) {
            if (t > at - window) {
                result.add(t);
            }
        }
        return result;
    }
}
