class Solution {
    public int countTilings(long n) {
        final long MOD = 1_000_000_007L;
        // The counts for the two widths before `width`. A board with no columns has one covering: no dominoes.
        long twoBack = 1, oneBack = 1;
        for (long width = 2; width <= n; width++) {
            // The last column is a vertical domino (one column fewer) or ends a horizontal pair (two fewer).
            long ways = (oneBack + twoBack) % MOD;
            twoBack = oneBack;
            oneBack = ways;
        }
        return (int) oneBack;
    }
}
