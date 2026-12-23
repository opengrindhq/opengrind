class Solution {
    public long connectSticks(int[] sticks) {
        PriorityQueue<Long> heap = new PriorityQueue<>();
        for (int s : sticks) heap.add((long) s);
        long total = 0;
        while (heap.size() > 1) {
            long shorter = heap.poll();
            long longer = heap.poll();
            long joined = shorter + longer;
            total += joined;
            heap.add(joined);
        }
        return total;
    }
}
