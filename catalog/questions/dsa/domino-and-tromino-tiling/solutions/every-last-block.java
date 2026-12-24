class Solution {
    public int numTilings(int n) {
        final long MOD = 1_000_000_007L;
        // counts[w] is how many covers a board w columns wide has. An empty board has one: no tiles.
        long[] counts = new long[n + 1];
        counts[0] = 1;
        for (int width = 1; width <= n; width++) {
            // shares[left] is how many covers have their last block starting after `left` columns.
            long[] shares = new long[width];
            long total = 0;
            for (int left = 0; left < width; left++) {
                int block = width - left;
                int ways = block <= 2 ? 1 : 2;
                shares[left] = ways * counts[left];
                total = (total + shares[left]) % MOD;
            }
            counts[width] = total;
        }
        return (int) counts[n];
    }
}
