import java.util.ArrayList;
import java.util.List;

class CustomStack {
    private final int maxSize;
    // items.get(i) is the value at position i. extra.get(i) is owed to position i and to every position below it.
    private final List<Integer> items = new ArrayList<>();
    private final List<Integer> extra = new ArrayList<>();

    public CustomStack(int maxSize) {
        this.maxSize = maxSize;
    }

    public void push(int x) {
        if (items.size() < maxSize) {
            items.add(x);
            extra.add(0);
        }
    }

    public int pop() {
        if (items.isEmpty()) return -1;
        int last = items.size() - 1;
        int amount = extra.get(last);
        int value = items.get(last) + amount;
        items.remove(last);
        extra.remove(last);
        // The items below are still owed the amount.
        if (last > 0) extra.set(last - 1, extra.get(last - 1) + amount);
        return value;
    }

    public void increment(int k, int val) {
        if (items.isEmpty()) return;
        int spot = Math.min(k, items.size()) - 1;  // the highest item this increment reaches
        extra.set(spot, extra.get(spot) + val);
    }
}
