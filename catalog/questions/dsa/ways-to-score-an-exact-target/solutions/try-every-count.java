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
                int fit = t / marks;  // how many questions of this kind fit in t points
                int most = Math.min(count, fit);
                long skip = before[t];  // solve none of this kind
                long some = 0;  // solve 1, 2, ... or `most` of this kind
                for (int used = 1; used <= most; used++) {
                    int left = t - used * marks;
                    some += before[left];
                }
                ways[t] = (skip + some) % MOD;
            }
        }
        return (int) ways[target];
    }
}
