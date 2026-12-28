class Solution {
    public int waysToReachTarget(int target, int[][] types) {
        final long MOD = 1_000_000_007L;
        long[] start = new long[target + 1];  // before any kind: one way to score 0, by solving nothing
        start[0] = 1;
        long[] ways = start;
        for (int[] type : types) {
            int count = type[0], marks = type[1];
            long[] before = ways;  // before[t]: ways to score exactly t with the kinds already handled
            ways = new long[target + 1];  // ways[t]: the same, with this kind as well
            for (int t = 0; t <= target; t++) {
                long skip = before[t];  // solve none of this kind
                int back = t - marks;
                long ready = back >= 0 ? ways[back] : 0;  // solve one more on top of every way to score `back`
                // Drop the old ways that would need more than `count` questions of this kind.
                int far = t - (count + 1) * marks;
                long over = far >= 0 ? before[far] : 0;
                ways[t] = (skip + ready - over + MOD) % MOD;  // + MOD: the difference can be below zero
            }
        }
        return (int) ways[target];
    }
}
