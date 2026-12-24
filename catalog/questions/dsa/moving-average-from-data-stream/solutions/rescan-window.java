import java.util.ArrayList;
import java.util.List;

class MovingAverage {
    private final int size;
    private final List<Integer> values = new ArrayList<>();  // every value ever added

    public MovingAverage(int size) {
        this.size = size;
    }

    public double next(int val) {
        values.add(val);
        int start = Math.max(0, values.size() - size);
        List<Integer> window = values.subList(start, values.size());
        long total = 0;
        for (int v : window) {
            total += v;
        }
        int held = window.size();
        return (double) total / held;
    }
}
