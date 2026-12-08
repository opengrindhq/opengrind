class Solution {
    public long maxScore(int[] a, int[] b) {
        final long NONE = Long.MIN_VALUE / 4;
        long[] best = {0, NONE, NONE, NONE, NONE};
        for (int y : b) {
            for (int k = 4; k >= 1; k--) {
                if (best[k - 1] != NONE) {
                    best[k] = Math.max(best[k], best[k - 1] + (long) a[k - 1] * y);
                }
            }
        }
        return best[4];
    }
}
