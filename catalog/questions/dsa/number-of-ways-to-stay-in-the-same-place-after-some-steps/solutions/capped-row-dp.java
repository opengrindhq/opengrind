class Solution {
    public int numWays(int steps, int arrLen) {
        final long MOD = 1_000_000_007L;
        int cells = Math.min(arrLen, steps / 2 + 1);
        long[] ways = new long[cells];
        ways[0] = 1;
        for (int s = 0; s < steps; s++) {
            long[] nxt = new long[cells];
            for (int pos = 0; pos < cells; pos++) {
                long c = ways[pos];
                if (c == 0) continue;
                nxt[pos] = (nxt[pos] + c) % MOD;
                if (pos > 0) nxt[pos - 1] = (nxt[pos - 1] + c) % MOD;
                if (pos + 1 < cells) nxt[pos + 1] = (nxt[pos + 1] + c) % MOD;
            }
            ways = nxt;
        }
        return (int) ways[0];
    }
}
