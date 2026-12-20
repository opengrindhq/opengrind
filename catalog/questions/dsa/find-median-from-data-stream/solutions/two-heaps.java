class MedianFinder {
    // The lower half, a max-heap: peek() is its largest.
    private final PriorityQueue<Integer> low = new PriorityQueue<>(Collections.reverseOrder());
    // The upper half, a min-heap: peek() is its smallest.
    private final PriorityQueue<Integer> high = new PriorityQueue<>();

    public MedianFinder() {}

    public void addNum(int num) {
        // Every number goes into the lower half, and the lower half's largest crosses to the upper half.
        low.offer(num);
        int moved = low.poll();
        high.offer(moved);
        // The lower half keeps the extra number when the count is odd.
        if (high.size() > low.size()) {
            int back = high.poll();
            low.offer(back);
        }
    }

    public double findMedian() {
        if (low.size() > high.size()) return low.peek();
        return (low.peek() + high.peek()) / 2.0;
    }
}
