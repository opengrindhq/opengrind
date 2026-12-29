class Solution {
    public int minTime(int[] blocks, int split) {
        PriorityQueue<Long> heap = new PriorityQueue<>();
        for (int b : blocks) heap.add((long) b);
        while (heap.size() > 1) {
            long a = heap.poll();
            long b = heap.poll();
            long joined = Math.max(a, b) + split;  // one split, then the slower of the two
            heap.add(joined);
        }
        return heap.peek().intValue();
    }
}
