class Solution {
    public int numWays(int steps, int arrLen) {
        final long MOD = 1_000_000_007L;
        int reach = steps / 2; // a walk that goes past this cell has no time to come back
        int cells = Math.min(arrLen, reach + 1);
        long[] ways = new long[cells];
        ways[0] = 1;
        for (int left = steps - 1; left >= 0; left--) { // the steps still to make after this one
            long[] before = ways;
            ways = new long[cells];
            for (int pos = 0; pos < cells; pos++) {
                long count = before[pos];
                if (count == 0) continue;
                ways[pos] = (ways[pos] + count) % MOD;
                if (pos > 0) ways[pos - 1] = (ways[pos - 1] + count) % MOD;
                if (pos + 1 < cells) ways[pos + 1] = (ways[pos + 1] + count) % MOD;
            }
        }
        long answer = ways[0];
        return (int) answer;
    }
}
