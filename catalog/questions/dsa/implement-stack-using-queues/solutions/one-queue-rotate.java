import java.util.ArrayDeque;

class MyStack {
    private final ArrayDeque<Integer> queue = new ArrayDeque<>();  // the newest value is at the front

    public MyStack() {
    }

    public void push(int x) {
        queue.offer(x);
        // Move the older values behind the new one, so the front is always the newest.
        for (int i = 1; i < queue.size(); i++) {
            queue.offer(queue.poll());
        }
    }

    public int pop() {
        return queue.poll();
    }

    public int top() {
        return queue.peek();
    }

    public boolean empty() {
        return queue.isEmpty();
    }
}
