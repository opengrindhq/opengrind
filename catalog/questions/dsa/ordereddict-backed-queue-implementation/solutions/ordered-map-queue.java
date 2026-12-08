class OrderedQueue {
    private final LinkedHashSet<Integer> items = new LinkedHashSet<>();

    public boolean enqueue(int value) {
        return items.add(value);
    }

    public int dequeue() {
        if (items.isEmpty()) return -1;
        int front = items.iterator().next();
        items.remove(front);
        return front;
    }

    public boolean contains(int value) {
        return items.contains(value);
    }
}
