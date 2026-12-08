class Solution {
    public int minLength(String s, int numOps) {
        int n = s.length();
        // mismatch[p][x] counts the characters among the first x that differ from p.
        int[][] mismatch = new int[2][n + 1];
        for (int x = 0; x < n; x++) {
            mismatch[0][x + 1] = mismatch[0][x] + (s.charAt(x) == '1' ? 1 : 0);
            mismatch[1][x + 1] = mismatch[1][x] + (s.charAt(x) == '0' ? 1 : 0);
        }
        int lo = 1, hi = n;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (fewestFlips(mismatch, n, mid) <= numOps) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return lo;
    }

    private int fewestFlips(int[][] mismatch, int n, int limit) {
        // score[p][j] is the best cost for the first j characters, ending in a piece of 1 - p, minus mismatch[p][j].
        int[][] score = new int[2][n + 1];
        int[] cost = new int[2];
        for (int x = 1; x <= n; x++) {
            int lo = Math.max(0, x - limit);
            int[] best = new int[2];
            for (int p = 0; p < 2; p++) {
                best[p] = Integer.MAX_VALUE;
                for (int j = lo; j < x; j++) {
                    best[p] = Math.min(best[p], score[p][j]);
                }
                cost[p] = best[p] + mismatch[p][x];
            }
            score[0][x] = cost[1] - mismatch[0][x];
            score[1][x] = cost[0] - mismatch[1][x];
        }
        return Math.min(cost[0], cost[1]);
    }
}
