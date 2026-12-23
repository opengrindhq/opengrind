import java.util.ArrayDeque;
import java.util.HashMap;
import java.util.Map;

class FirstUnique {
    // Every value in arrival order; a repeated value is dropped from the front when it gets there.
    private final ArrayDeque<Integer> line = new ArrayDeque<>();
    private final Map<Integer, Integer> count = new HashMap<>();

    public FirstUnique(int[] nums) {
        for (int value : nums) add(value);
    }

    public int showFirstUnique() {
        while (!line.isEmpty() && count.get(line.peekFirst()) > 1) {
            line.pollFirst();  // a repeat never becomes unique again
        }
        return line.isEmpty() ? -1 : line.peekFirst();
    }

    public void add(int value) {
        count.merge(value, 1, Integer::sum);
        line.offerLast(value);
    }
}
