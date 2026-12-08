class Solution {
    public int minOperations(int[] nums, int k) {
        PriorityQueue<Long> heap = new PriorityQueue<>();
        for (int v : nums) heap.add((long) v);
        int ops = 0;
        while (heap.peek() < k) {
            long x = heap.poll();
            long y = heap.poll();
            heap.add(2 * x + y);
            ops++;
        }
        return ops;
    }
}
