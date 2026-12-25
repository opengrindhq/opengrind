class Solution {
    public int numWays(int steps, int arrLen) {
        final long MOD = 1_000_000_007L;
        long[] ways = new long[arrLen];
        ways[0] = 1;
        for (int left = steps - 1; left >= 0; left--) { // the steps still to make after this one
            long[] before = ways;
            ways = new long[arrLen];
            for (int pos = 0; pos < arrLen; pos++) {
                long count = before[pos];
                if (count == 0) continue;
                ways[pos] = (ways[pos] + count) % MOD;
                if (pos > 0) ways[pos - 1] = (ways[pos - 1] + count) % MOD;
                if (pos + 1 < arrLen) ways[pos + 1] = (ways[pos + 1] + count) % MOD;
            }
        }
        long answer = ways[0];
        return (int) answer;
    }
}
