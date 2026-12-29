class Solution {
    public long maximumCoins(int[][] coins, int k) {
        int n = coins.length;
        long[] lefts = new long[2 * n + 1];
        lefts[0] = 1;
        for (int i = 0; i < n; i++) {
            lefts[2 * i + 1] = coins[i][0];
            lefts[2 * i + 2] = Math.max(1, coins[i][1] - k + 1);
        }

        long best = 0;
        for (long left : lefts) {
            long right = left + k - 1;
            long total = 0;
            for (int[] stretch : coins) {
                long start = stretch[0], end = stretch[1], count = stretch[2];
                long shared = Math.min(right, end) - Math.max(left, start) + 1;
                if (shared > 0) total += count * shared;
            }
            best = Math.max(best, total);
        }
        return best;
    }
}
