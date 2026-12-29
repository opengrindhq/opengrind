class Solution {
    public long maxSubarraySum(int[] nums, int k) {
        int n = nums.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        long best = Long.MIN_VALUE;
        for (int start = 0; start < n; start++) {
            for (int end = start + k; end <= n; end += k) {
                long total = prefix[end] - prefix[start];
                best = Math.max(best, total);
            }
        }
        return best;
    }
}
