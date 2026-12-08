import java.util.ArrayDeque;
import java.util.Deque;
import java.util.HashMap;
import java.util.Map;

class FreqStack {
    // How many times each value is in the stack now.
    private final Map<Integer, Integer> count = new HashMap<>();
    // groups.get(f): the values whose count reached f, newest on top.
    private final Map<Integer, Deque<Integer>> groups = new HashMap<>();
    private int maxCount = 0;

    public FreqStack() {}

    public void push(int val) {
        int f = count.getOrDefault(val, 0) + 1;
        count.put(val, f);
        groups.computeIfAbsent(f, k -> new ArrayDeque<>()).push(val);
        maxCount = Math.max(maxCount, f);
    }

    public int pop() {
        Deque<Integer> top = groups.get(maxCount);
        int val = top.pop();
        count.put(val, count.get(val) - 1);
        if (top.isEmpty()) maxCount--;
        return val;
    }
}
