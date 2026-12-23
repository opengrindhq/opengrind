import java.util.ArrayDeque;
import java.util.Deque;

class MinStack {
    private final Deque<Integer> values = new ArrayDeque<>();
    // mins holds the smallest value at or below each position.
    private final Deque<Integer> mins = new ArrayDeque<>();

    public void push(int val) {
        int smallest = mins.isEmpty() ? val : Math.min(val, mins.peek());
        values.push(val);
        mins.push(smallest);
    }

    public void pop() {
        values.pop();
        mins.pop();
    }

    public int top() {
        return values.peek();
    }

    public int getMin() {
        return mins.peek();
    }
}
