class MedianFinder {
    // The smaller half; peek() is its largest value.
    private final PriorityQueue<Integer> low = new PriorityQueue<>(Collections.reverseOrder());
    // The larger half; peek() is its smallest value.
    private final PriorityQueue<Integer> high = new PriorityQueue<>();

    public MedianFinder() {}

    public void addNum(int num) {
        low.offer(num);
        high.offer(low.poll());
        if (high.size() > low.size()) {
            low.offer(high.poll());
        }
    }

    public double findMedian() {
        if (low.size() > high.size()) return low.peek();
        return (low.peek() + high.peek()) / 2.0;
    }
}
