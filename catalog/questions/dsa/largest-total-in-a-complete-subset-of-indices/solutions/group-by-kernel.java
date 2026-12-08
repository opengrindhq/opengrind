class Solution {
    public long maximumSum(int[] nums) {
        int n = nums.length;
        int[] kernel = new int[n + 1];
        for (int i = 0; i <= n; i++) kernel[i] = i;
        for (int d = 2; d * d <= n; d++) {
            int sq = d * d;
            for (int m = sq; m <= n; m += sq) {
                while (kernel[m] % sq == 0) kernel[m] /= sq;
            }
        }
        long[] sums = new long[n + 1];
        for (int i = 1; i <= n; i++) sums[kernel[i]] += nums[i - 1];
        long best = 0;
        for (long s : sums) best = Math.max(best, s);
        return best;
    }
}
