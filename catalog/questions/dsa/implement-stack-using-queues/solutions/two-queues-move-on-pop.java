import java.util.ArrayDeque;

class MyStack {
    private ArrayDeque<Integer> q1 = new ArrayDeque<>();  // holds every value, oldest at the front
    private ArrayDeque<Integer> q2 = new ArrayDeque<>();  // empty between calls; takes the older values out of the way

    public MyStack() {
    }

    public void push(int x) {
        q1.offer(x);
    }

    private void moveOlder() {
        // The last value left in q1 is the newest one.
        while (q1.size() > 1) {
            q2.offer(q1.poll());
        }
    }

    public int pop() {
        moveOlder();
        int value = q1.poll();
        swapQueues();
        return value;
    }

    public int top() {
        moveOlder();
        int value = q1.peek();
        // The newest value stays in the stack, so it goes behind the older ones again.
        q2.offer(q1.poll());
        swapQueues();
        return value;
    }

    public boolean empty() {
        return q1.isEmpty();
    }

    private void swapQueues() {
        ArrayDeque<Integer> held = q1;
        q1 = q2;
        q2 = held;
    }
}
