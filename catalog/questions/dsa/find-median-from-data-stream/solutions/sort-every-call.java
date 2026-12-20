class MedianFinder {
    private final List<Integer> nums = new ArrayList<>();  // in the order they arrived

    public MedianFinder() {}

    public void addNum(int num) {
        nums.add(num);
    }

    public double findMedian() {
        List<Integer> ordered = new ArrayList<>(nums);
        Collections.sort(ordered);
        int mid = ordered.size() / 2;
        if (ordered.size() % 2 == 1) return ordered.get(mid);
        return (ordered.get(mid - 1) + ordered.get(mid)) / 2.0;
    }
}
