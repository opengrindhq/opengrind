class NumberContainers {
    private Map<Integer, Integer> numberAt = new HashMap<>();  // index -> the number it holds now
    // number -> min-heap of indices that held it (some may be stale)
    private Map<Integer, PriorityQueue<Integer>> heaps = new HashMap<>();

    public NumberContainers() {}

    public void change(int index, int number) {
        numberAt.put(index, number);
        heaps.computeIfAbsent(number, k -> new PriorityQueue<>()).add(index);
    }

    public int find(int number) {
        PriorityQueue<Integer> heap = heaps.get(number);
        if (heap == null) return -1;
        while (!heap.isEmpty()) {
            int top = heap.peek();
            int now = numberAt.get(top);
            if (now == number) return top;
            heap.poll();  // stale: this index holds something else now
        }
        return -1;
    }
}
