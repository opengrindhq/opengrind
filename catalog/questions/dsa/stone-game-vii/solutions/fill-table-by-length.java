class Solution {
    public int stoneGameVii(int[] stones) {
        int n = stones.length;
        // prefix[i] is the total of the first i stones.
        long[] prefix = new long[n + 1];
        for (int k = 0; k < n; k++) prefix[k + 1] = prefix[k] + stones[k];
        // gap[i] is the best gap on the stretch that starts at i, for the length filled last. One stone alone gives 0.
        long[] gap = new long[n];
        for (int length = 2; length <= n; length++) {
            long[] filled = new long[n - length + 1];
            for (int i = 0; i + length <= n; i++) {
                int j = i + length - 1;
                // A turn scores what is left of the stretch. Then the other player moves first on that.
                long scoreLeft = prefix[j + 1] - prefix[i + 1];
                long scoreRight = prefix[j] - prefix[i];
                long afterLeft = gap[i + 1];
                long afterRight = gap[i];
                long takeLeft = scoreLeft - afterLeft;
                long takeRight = scoreRight - afterRight;
                filled[i] = Math.max(takeLeft, takeRight);
            }
            gap = filled;
        }
        return (int) gap[0];
    }
}
