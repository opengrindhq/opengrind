class Solution {
    public int minOperations(int[] nums, int k) {
        PriorityQueue<Long> heap = new PriorityQueue<>();
        for (int v : nums) heap.add((long) v);
        int ops = 0;
        while (heap.peek() < k) {
            long x = heap.poll();
            long y = heap.poll();
            long merged = 2 * x + y;
            heap.add(merged);
            ops++;
        }
        return ops;
    }
}
