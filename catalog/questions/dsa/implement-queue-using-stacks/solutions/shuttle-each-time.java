class MyQueue {
    private final Stack<Integer> items = new Stack<>();  // the newest value is on top

    public MyQueue() {
    }

    public void push(int x) {
        items.push(x);
    }

    private Stack<Integer> flip() {
        // Moving everything out reverses it, so the oldest value ends on top of the helper.
        Stack<Integer> helper = new Stack<>();
        while (!items.isEmpty()) {
            helper.push(items.pop());
        }
        return helper;
    }

    public int pop() {
        Stack<Integer> helper = flip();
        int value = helper.pop();
        while (!helper.isEmpty()) {
            items.push(helper.pop());
        }
        return value;
    }

    public int peek() {
        Stack<Integer> helper = flip();
        int value = helper.peek();
        while (!helper.isEmpty()) {
            items.push(helper.pop());
        }
        return value;
    }

    public boolean empty() {
        return items.isEmpty();
    }
}
