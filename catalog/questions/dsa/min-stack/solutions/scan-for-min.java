import java.util.ArrayDeque;
import java.util.Collections;
import java.util.Deque;

class MinStack {
    private final Deque<Integer> values = new ArrayDeque<>();

    public void push(int val) {
        values.push(val);
    }

    public void pop() {
        values.pop();
    }

    public int top() {
        return values.peek();
    }

    public int getMin() {
        return Collections.min(values);
    }
}
