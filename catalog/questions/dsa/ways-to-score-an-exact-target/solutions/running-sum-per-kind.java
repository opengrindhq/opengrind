class Solution {
    public int waysToReachTarget(int target, int[][] types) {
        final long MOD = 1_000_000_007L;
        long[] ways = new long[target + 1];  // ways[t]: ways to score exactly t using the kinds so far
        ways[0] = 1;
        for (int[] type : types) {
            int count = type[0], marks = type[1];
            long[] next = new long[target + 1];
            for (int t = 0; t <= target; t++) {
                long v = ways[t];
                if (t >= marks) v += next[t - marks];
                // Drop the old ways that would need more than `count` questions of this kind.
                if (t >= (count + 1) * marks) v -= ways[t - (count + 1) * marks];
                next[t] = ((v % MOD) + MOD) % MOD;
            }
            ways = next;
        }
        return (int) ways[target];
    }
}
