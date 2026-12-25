import java.util.ArrayList;
import java.util.List;

class CustomStack {
    private final int maxSize;
    private final List<Integer> items = new ArrayList<>();

    public CustomStack(int maxSize) {
        this.maxSize = maxSize;
    }

    public void push(int x) {
        if (items.size() < maxSize) items.add(x);
    }

    public int pop() {
        if (items.isEmpty()) return -1;
        return items.remove(items.size() - 1);
    }

    public void increment(int k, int val) {
        int count = Math.min(k, items.size());  // a short stack has fewer than k items
        for (int i = 0; i < count; i++) items.set(i, items.get(i) + val);
    }
}
