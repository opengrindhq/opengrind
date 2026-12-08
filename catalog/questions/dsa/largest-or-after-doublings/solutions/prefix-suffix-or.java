class Solution {
    public long maximumOr(int[] nums, int k) {
        int n = nums.length;
        long[] suffix = new long[n + 1];
        for (int i = n - 1; i >= 0; i--) {
            suffix[i] = suffix[i + 1] | nums[i];
        }
        long best = 0, prefix = 0;
        for (int i = 0; i < n; i++) {
            best = Math.max(best, prefix | suffix[i + 1] | ((long) nums[i] << k));
            prefix |= nums[i];
        }
        return best;
    }
}
