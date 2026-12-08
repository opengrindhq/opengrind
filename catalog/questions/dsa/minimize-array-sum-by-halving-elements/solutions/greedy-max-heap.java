class Solution {
    public long minSumAfterHalving(int[] nums, int k) {
        PriorityQueue<Integer> pq = new PriorityQueue<>(Collections.reverseOrder());
        for (int x : nums) pq.add(x);
        for (int i = 0; i < k; i++) {
            int largest = pq.peek();
            if (largest == 0) break;
            pq.poll();
            pq.add(largest / 2);
        }
        long total = 0;
        for (int x : pq) total += x;
        return total;
    }
}
