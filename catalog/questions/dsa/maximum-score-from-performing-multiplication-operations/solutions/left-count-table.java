class Solution {
    public int maximumScore(int[] nums, int[] multipliers) {
        final long NEG = Long.MIN_VALUE / 4;
        int n = nums.length;
        int m = multipliers.length;
        // best[i] is the top score so far when i of the turns took from the front.
        long[] best = new long[] {0};
        for (int t = 0; t < m; t++) {
            long[] nxt = new long[t + 2];
            Arrays.fill(nxt, NEG);
            long mult = multipliers[t];
            for (int i = 0; i <= t; i++) {
                nxt[i + 1] = Math.max(nxt[i + 1], best[i] + mult * nums[i]);
                nxt[i] = Math.max(nxt[i], best[i] + mult * nums[n - 1 - (t - i)]);
            }
            best = nxt;
        }
        long top = NEG;
        for (long v : best) top = Math.max(top, v);
        return (int) top;
    }
}
