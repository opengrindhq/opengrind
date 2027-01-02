class Solution {
    public long maximumOr(int[] nums, int k) {
        int n = nums.length;
        long[] suffix = new long[n + 1];
        for (int i = n - 1; i >= 0; i--) {
            suffix[i] = suffix[i + 1] | nums[i];
        }
        long best = 0, prefix = 0;
        for (int i = 0; i < n; i++) {
            long after = suffix[i + 1];
            long others = prefix | after;
            long doubled = (long) nums[i] << k;
            long candidate = others | doubled;
            best = Math.max(best, candidate);
            prefix |= nums[i];
        }
        return best;
    }
}
