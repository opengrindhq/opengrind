class Solution {
    public long minIncrementOperations(int[] nums, int k) {
        int n = nums.length;
        // best[i]: the least cost when entry i is raised to k and every run of three ending before it is covered.
        long[] best = new long[n];
        for (int i = 0; i < n; i++) {
            long cost = Math.max(0, k - nums[i]);
            if (i <= 2) {
                best[i] = cost;
            } else {
                best[i] = cost + Math.min(best[i - 1], Math.min(best[i - 2], best[i - 3]));
            }
        }
        return Math.min(best[n - 3], Math.min(best[n - 2], best[n - 1]));
    }
}
