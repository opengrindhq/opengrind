class Solution {
    public int countTilings(int n) {
        final long MOD = 1_000_000_007L;
        // f[w] is how many tilings a strip w columns wide has. An empty strip has one: no pieces.
        long[] f = new long[n + 1];
        f[0] = 1;
        for (int width = 1; width <= n; width++) {
            // Sort the tilings by how they start. A start wider than the strip adds none.
            long domino = f[width - 1];
            long square = width >= 2 ? f[width - 2] : 0;
            long lPair = width >= 3 ? 2 * f[width - 3] : 0; // two locked L-trominoes, either way up
            long total = (domino + square + lPair) % MOD;
            f[width] = total;
        }
        return (int) f[n];
    }
}
