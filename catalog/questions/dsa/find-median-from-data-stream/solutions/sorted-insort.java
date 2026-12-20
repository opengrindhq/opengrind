class MedianFinder {
    private final List<Integer> nums = new ArrayList<>();  // kept in ascending order

    public MedianFinder() {}

    public void addNum(int num) {
        // Binary search finds the place; every number after it shifts one right.
        int lo = 0, hi = nums.size();
        while (lo < hi) {
            int m = (lo + hi) >>> 1;
            if (nums.get(m) <= num) lo = m + 1;
            else hi = m;
        }
        int at = lo;
        nums.add(at, num);
    }

    public double findMedian() {
        int mid = nums.size() / 2;
        if (nums.size() % 2 == 1) return nums.get(mid);
        return (nums.get(mid - 1) + nums.get(mid)) / 2.0;
    }
}
