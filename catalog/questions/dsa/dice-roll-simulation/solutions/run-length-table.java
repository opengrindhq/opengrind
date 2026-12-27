class Solution {
    public int dieSimulator(int n, int[] rollMax) {
        final long MOD = 1000000007L;
        // now[f][r] counts the sequences so far that end in face f + 1, rolled exactly r times in a row.
        long[][] now = new long[6][];
        for (int f = 0; f < 6; f++) {
            now[f] = new long[rollMax[f] + 1];
            now[f][1] = 1;
        }
        for (int roll = 2; roll <= n; roll++) {
            long[][] before = now;
            long total = 0;
            for (long[] row : before)
                for (long v : row) total += v;
            total %= MOD;
            now = new long[6][];
            for (int face = 1; face <= 6; face++) {
                int limit = rollMax[face - 1];
                long[] old = before[face - 1];
                long own = 0;
                for (long v : old) own += v;
                long[] row = new long[limit + 1];
                row[1] = ((total - own) % MOD + MOD) % MOD;  // a new run, after any other face
                for (int r = 2; r <= limit; r++) row[r] = old[r - 1];  // the same face again: its run is one longer
                now[face - 1] = row;
            }
        }
        long result = 0;
        for (long[] row : now)
            for (long v : row) result += v;
        return (int) (result % MOD);
    }
}
