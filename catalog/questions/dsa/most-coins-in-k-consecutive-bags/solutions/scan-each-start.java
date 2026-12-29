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
            long[] held = new long[n];  // held[j]: the coins this run takes from stretch j
            for (int j = 0; j < n; j++) {
                long start = coins[j][0], end = coins[j][1], count = coins[j][2];
                long shared = Math.min(right, end) - Math.max(left, start) + 1;
                held[j] = count * Math.max(0, shared);
            }
            long total = Arrays.stream(held).sum();
            best = Math.max(best, total);
        }
        return best;
    }
}
