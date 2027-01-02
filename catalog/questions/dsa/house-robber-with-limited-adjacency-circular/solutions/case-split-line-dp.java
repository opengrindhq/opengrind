class Solution {
    public int maxCircularSum(int[] nums) {
        int last = nums.length - 1;
        // Each case settles position 0 and its neighbours: what is taken, the row still free, the pairs left for it.
        int[][] cases = {
            {0, 1, last + 1, 1},                    // 0 left out
            {nums[0], 2, last, 1},                  // 0 alone: 1 and last left out
            {nums[0] + nums[1], 3, last, 0},        // 0 and 1 are the pair: 2 and last left out
            {nums[0] + nums[last], 2, last - 1, 0}, // last and 0 are the pair: 1 and last - 1 left out
        };
        long best = 0;
        for (int[] c : cases) {
            int taken = c[0], lo = c[1], hi = c[2], pairs = c[3];
            long rowBest = bestLine(nums, lo, hi, pairs);
            long total = taken + rowBest;
            best = Math.max(best, total);
        }
        return (int) best;
    }

    // The best total on the straight row lo..hi-1, with at most `pairs` runs of two.
    // dp[k][r]: k pairs used so far, and the run that ends here has r positions.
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
