class Solution {
    public long connectSticks(int[] sticks) {
        PriorityQueue<Long> heap = new PriorityQueue<>();
        for (int s : sticks) heap.add((long) s);
        long total = 0;
        while (heap.size() > 1) {
            long a = heap.poll();
            long b = heap.poll();
            total += a + b;
            heap.add(a + b);
        }
        return total;
    }
}
