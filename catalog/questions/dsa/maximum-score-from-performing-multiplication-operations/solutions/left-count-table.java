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
                int frontValue = nums[i];
                int back = n - 1 - (t - i); // t - i values are gone from the back.
                int backValue = nums[back];
                long afterFront = best[i] + mult * frontValue;
                nxt[i + 1] = Math.max(nxt[i + 1], afterFront);
                long afterBack = best[i] + mult * backValue;
                // The front way into nxt[i], if there is one, was written by the pass before.
                long kept = Math.max(nxt[i], afterBack);
                nxt[i] = kept;
            }
            best = nxt;
        }
        long top = NEG;
        for (long v : best) top = Math.max(top, v);
        return (int) top;
    }
}
