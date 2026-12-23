class MaxStack {
    private final List<Integer> items = new ArrayList<>();

    public MaxStack() {}

    public void push(int x) {
        items.add(x);
    }

    public int pop() {
        return items.remove(items.size() - 1);
    }

    public int top() {
        return items.get(items.size() - 1);
    }

    public int peekMax() {
        return Collections.max(items);
    }

    public int popMax() {
        int best = Collections.max(items);
        int at = items.size() - 1;
        while (items.get(at) != best) at--;  // from the top down, so the copy nearest the top is found first
        return items.remove(at);
    }
}
