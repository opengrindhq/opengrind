class MaxStack {
    private final List<Integer> values = new ArrayList<>();
    private final List<Boolean> gone = new ArrayList<>();
    private final List<Integer> order = new ArrayList<>();  // ids in push order
    // Each entry is {value, id}: largest value first; among equal values, the newer id.
    private final PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) ->
        a[0] != b[0] ? Integer.compare(b[0], a[0]) : Integer.compare(b[1], a[1]));

    public MaxStack() {}

    public void push(int x) {
        int i = values.size();
        values.add(x);
        gone.add(false);
        order.add(i);
        heap.add(new int[] {x, i});
    }

    public int pop() {
        trimTop();
        int i = order.remove(order.size() - 1);
        gone.set(i, true);
        return values.get(i);
    }

    public int top() {
        trimTop();
        return values.get(order.get(order.size() - 1));
    }

    public int peekMax() {
        trimHeap();
        return values.get(heap.peek()[1]);
    }

    public int popMax() {
        trimHeap();
        int i = heap.poll()[1];
        gone.set(i, true);
        return values.get(i);
    }

    private void trimTop() {
        while (gone.get(order.get(order.size() - 1))) order.remove(order.size() - 1);
    }

    private void trimHeap() {
        while (gone.get(heap.peek()[1])) heap.poll();
    }
}
