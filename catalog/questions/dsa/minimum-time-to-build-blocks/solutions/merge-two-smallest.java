class Solution {
    public int minTime(int[] blocks, int split) {
        PriorityQueue<Long> heap = new PriorityQueue<>();
        for (int b : blocks) heap.add((long) b);
        while (heap.size() > 1) {
            long a = heap.poll();
            long b = heap.poll();
            heap.add(Math.max(a, b) + split);
        }
        return heap.peek().intValue();
    }
}
