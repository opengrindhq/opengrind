class Solution {
    public int shortestSubarray(int[] nums, int k) {
        int n = nums.length;
        // Running totals. They can pass 32-bit limits, so use 64 bits.
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + nums[i];
        }
        int best = n + 1;
        // Indexes into prefix, with increasing prefix values from front to back.
        Deque<Integer> candidates = new ArrayDeque<>();
        for (int j = 0; j <= n; j++) {
            while (!candidates.isEmpty() && prefix[j] - prefix[candidates.peekFirst()] >= k) {
                best = Math.min(best, j - candidates.pollFirst());
            }
            while (!candidates.isEmpty() && prefix[candidates.peekLast()] >= prefix[j]) {
                candidates.pollLast();
            }
            candidates.addLast(j);
        }
        return best <= n ? best : -1;
    }
}
