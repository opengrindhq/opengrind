class Solution {
    private static final int NEG = -1000000000;

    public int maximumAmount(int[][] coins) {
        int m = coins.length, n = coins[0].length;
        int[][] prev = new int[n][3];
        int[][] cur = new int[n][3];
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                int v = coins[i][j];
                int[] best = {NEG, NEG, NEG};
                if (i == 0 && j == 0) relax(best, new int[]{0, NEG, NEG}, v);
                if (i > 0) relax(best, prev[j], v);
                if (j > 0) relax(best, cur[j - 1], v);
                cur[j] = best;
            }
            prev = cur;
            cur = new int[n][3];
        }
        return Math.max(prev[n - 1][0], Math.max(prev[n - 1][1], prev[n - 1][2]));
    }

    private void relax(int[] best, int[] src, int v) {
        for (int k = 0; k < 3; k++) {
            if (src[k] == NEG) continue;
            best[k] = Math.max(best[k], src[k] + v);
            if (v < 0 && k < 2) best[k + 1] = Math.max(best[k + 1], src[k]);
        }
    }
}
