class Solution {
    private static final long MOD = 1000000007L;

    public int countPositiveSubsets(int[] nums, int k) {
        return (int) choose(nums, 0, k, 1);
    }

    // left values are still to pick, all from position start onwards.
    private static long choose(int[] nums, int start, int left, int sign) {
        if (left == 0) return sign > 0 ? 1 : 0;
        int n = nums.length;
        long ways = 0;
        for (int i = start; i < n - left + 1; i++) { // leave enough values for the rest
            int value = nums[i];
            if (value == 0) continue; // the product would be zero whatever else is picked
            int nextSign = value > 0 ? sign : -sign;
            ways += choose(nums, i + 1, left - 1, nextSign);
        }
        return ways % MOD;
    }
}
