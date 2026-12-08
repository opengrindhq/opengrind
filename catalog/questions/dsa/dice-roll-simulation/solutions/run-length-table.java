class Solution {
    public int dieSimulator(int n, int[] rollMax) {
        final long MOD = 1000000007L;
        // ways[f][r]: sequences so far that end in face f, rolled exactly r times in a row.
        long[][] ways = new long[6][];
        for (int f = 0; f < 6; f++) {
            ways[f] = new long[rollMax[f] + 1];
            ways[f][1] = 1;
        }
        for (int step = 1; step < n; step++) {
            long total = 0;
            for (long[] row : ways)
                for (long v : row) total += v;
            total %= MOD;
            long[][] next = new long[6][];
            for (int f = 0; f < 6; f++) {
                int cap = rollMax[f];
                long[] row = new long[cap + 1];
                long own = 0;
                for (long v : ways[f]) own += v;
                row[1] = ((total - own) % MOD + MOD) % MOD;
                for (int r = 2; r <= cap; r++) row[r] = ways[f][r - 1];
                next[f] = row;
            }
            ways = next;
        }
        long result = 0;
        for (long[] row : ways)
            for (long v : row) result += v;
        return (int) (result % MOD);
    }
}
