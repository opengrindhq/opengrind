import java.util.ArrayDeque;

class MovingAverage {
    // The last `size` values, oldest first, and their total.
    private final int size;
    private final ArrayDeque<Integer> window = new ArrayDeque<>();
    private long total = 0;

    public MovingAverage(int size) {
        this.size = size;
    }

    public double next(int val) {
        window.addLast(val);
        total += val;
        if (window.size() > size) total -= window.pollFirst();
        int held = window.size();
        return (double) total / held;
    }
}
