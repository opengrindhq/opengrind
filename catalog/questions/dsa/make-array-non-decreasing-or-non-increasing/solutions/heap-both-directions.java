class Solution {
    public long minOperations(int[] nums) {
        return Math.min(cost(nums, 1), cost(nums, -1));
    }

    private long cost(int[] nums, int sign) {
        PriorityQueue<Long> pq = new PriorityQueue<>(Collections.reverseOrder());
        long total = 0;
        for (int x : nums) {
            long y = (long) sign * x;
            pq.add(y);
            if (pq.peek() > y) {
                total += pq.peek() - y;
                pq.poll();
                pq.add(y);
            }
        }
        return total;
    }
}
