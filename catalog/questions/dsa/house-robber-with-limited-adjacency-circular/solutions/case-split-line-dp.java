class Solution {
    public int maxCircularSum(int[] nums) {
        int n = nums.length;
        long best = bestLine(nums, 1, n, 1);
        best = Math.max(best, nums[0] + bestLine(nums, 2, n - 1, 1));
        best = Math.max(best, nums[0] + nums[1] + bestLine(nums, 3, n - 1, 0));
        best = Math.max(best, nums[0] + nums[n - 1] + bestLine(nums, 2, n - 2, 0));
        return (int) best;
    }

    private long bestLine(int[] nums, int lo, int hi, int pairs) {
        final long NEG = Long.MIN_VALUE / 4;
        long[][] dp = new long[pairs + 1][3];
        for (long[] row : dp) Arrays.fill(row, NEG);
        dp[0][0] = 0;
        for (int i = lo; i < hi; i++) {
            long x = nums[i];
            long[][] nxt = new long[pairs + 1][3];
            for (long[] row : nxt) Arrays.fill(row, NEG);
            for (int k = 0; k <= pairs; k++) {
                for (int r = 0; r < 3; r++) {
                    long v = dp[k][r];
                    if (v == NEG) continue;
                    nxt[k][0] = Math.max(nxt[k][0], v);
                    if (r == 0) nxt[k][1] = Math.max(nxt[k][1], v + x);
                    else if (r == 1 && k < pairs) nxt[k + 1][2] = Math.max(nxt[k + 1][2], v + x);
                }
            }
            dp = nxt;
        }
        long best = 0;
        for (long[] row : dp) for (long v : row) best = Math.max(best, v);
        return best;
    }
}
