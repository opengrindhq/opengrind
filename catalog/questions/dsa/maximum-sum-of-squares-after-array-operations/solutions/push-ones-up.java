class Solution {
    public int maxSum(int[] nums, int k) {
        final long MOD = 1000000007L;
        int n = nums.length;
        int[] values = nums.clone();
        // Make values[i] as large as any moves can, then leave it alone and go on to the next.
        for (int i = 0; i < k; i++) {
            for (int j = i + 1; j < n; j++) {
                int upper = values[i], lower = values[j];
                // One move: values[i] takes every 1 of the pair, values[j] keeps the 1s that both had.
                values[i] = upper | lower;
                values[j] = upper & lower;
            }
        }
        long total = 0;
        for (int i = 0; i < k; i++) {
            long square = (long) values[i] * values[i];
            total = (total + square) % MOD;
        }
        return (int) total;
    }
}
