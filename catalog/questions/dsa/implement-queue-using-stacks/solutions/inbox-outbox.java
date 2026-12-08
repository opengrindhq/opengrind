class MyQueue {
    // New values land in inbox. The oldest value is on top of outbox.
    private final Stack<Integer> inbox = new Stack<>();
    private final Stack<Integer> outbox = new Stack<>();

    public MyQueue() {
    }

    public void push(int x) {
        inbox.push(x);
    }

    private void refill() {
        if (outbox.isEmpty()) {
            while (!inbox.isEmpty()) {
                outbox.push(inbox.pop());
            }
        }
    }

    public int pop() {
        refill();
        return outbox.pop();
    }

    public int peek() {
        refill();
        return outbox.peek();
    }

    public boolean empty() {
        return inbox.isEmpty() && outbox.isEmpty();
    }
}
