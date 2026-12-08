import java.util.List;

class FixedWindow implements WindowRule {
    public int used(List<Long> times, long at, long window) {
        long start = at - at % window;
        int count = 0;
        for (long t : times) {
            if (t >= start) {
                count++;
            }
        }
        return count;
    }

    public long wait(List<Long> times, long at, long window, int limit) {
        return at - at % window + window - at;
    }
}
