class Solution {
    public int numTilings(int n) {
        final long MOD = 1_000_000_007L;
        // The counts for the three widths before `width`. An empty board has one cover: no tiles.
        long threeBack = 0, twoBack = 0, oneBack = 1;
        for (int width = 1; width <= n; width++) {
            // One cover for one column, two covers for two.
            long count = width <= 2 ? width : (2 * oneBack + threeBack) % MOD;
            threeBack = twoBack;
            twoBack = oneBack;
            oneBack = count;
        }
        return (int) oneBack;
    }
}
