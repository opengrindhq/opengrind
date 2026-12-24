import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class FreqStack {
    private final List<Integer> items = new ArrayList<>();

    public FreqStack() {}

    public void push(int val) {
        items.add(val);
    }

    public int pop() {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int v : items) counts.merge(v, 1, Integer::sum);
        int[] copies = new int[items.size()];  // copies[i]: how many times items[i] is in the stack
        int best = 0;
        for (int i = 0; i < copies.length; i++) {
            copies[i] = counts.get(items.get(i));
            best = Math.max(best, copies[i]);
        }
        // The last position holding a most frequent value is the one nearest the top.
        int i = items.size() - 1;
        while (copies[i] != best) i--;
        return items.remove(i);
    }
}
