class NumberContainers {
    private Map<Integer, Integer> numberAt = new HashMap<>();
    private Map<Integer, PriorityQueue<Integer>> heaps = new HashMap<>();

    public NumberContainers() {}

    public void change(int index, int number) {
        numberAt.put(index, number);
        heaps.computeIfAbsent(number, k -> new PriorityQueue<>()).add(index);
    }

    public int find(int number) {
        PriorityQueue<Integer> heap = heaps.get(number);
        if (heap == null) return -1;
        // An index filled with something else is stale; drop it when it reaches the top.
        while (!heap.isEmpty() && numberAt.get(heap.peek()) != number) heap.poll();
        return heap.isEmpty() ? -1 : heap.peek();
    }
}
