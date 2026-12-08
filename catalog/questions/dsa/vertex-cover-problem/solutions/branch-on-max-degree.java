class Solution {
    private long[] adj;

    public int minimumVertexCover(int n, int[][] edges) {
        adj = new long[n];
        for (int[] e : edges) {
            adj[e[0] - 1] |= 1L << (e[1] - 1);
            adj[e[1] - 1] |= 1L << (e[0] - 1);
        }
        return solve((1L << n) - 1);
    }

    private int solve(long mask) {
        int bestV = -1, bestD = 0;
        for (int v = 0; v < adj.length; v++) {
            if (((mask >> v) & 1) == 0) continue;
            long nb = adj[v] & mask;
            int d = Long.bitCount(nb);
            if (d == 1) {
                return 1 + solve(mask & ~nb);
            }
            if (d > bestD) { bestD = d; bestV = v; }
        }
        if (bestD == 0) return 0;
        long nb = adj[bestV] & mask;
        int takeV = 1 + solve(mask & ~(1L << bestV));
        int takeN = Long.bitCount(nb) + solve(mask & ~nb & ~(1L << bestV));
        return Math.min(takeV, takeN);
    }
}
