class Solution {
    public int[] findPermutation(int[] nums) {
        int n = nums.length;
        int full = (1 << n) - 1;
        final int INF = 1000000000;
        // best[placed][j]: the cheapest cost to finish the loop when the set `placed` is used and j was placed last.
        int[][] best = new int[1 << n][n];
        for (int[] row : best) Arrays.fill(row, INF);
        for (int j = 0; j < n; j++) best[full][j] = Math.abs(j - nums[0]);
        for (int placed = full - 1; placed > 0; placed--) {
            if ((placed & 1) == 0) continue;
            for (int j = 0; j < n; j++) {
                if (((placed >> j) & 1) == 0) continue;
                for (int k = 0; k < n; k++) {
                    if (((placed >> k) & 1) != 0) continue;
                    int cost = Math.abs(j - nums[k]) + best[placed | (1 << k)][k];
                    best[placed][j] = Math.min(best[placed][j], cost);
                }
            }
        }
        int[] perm = new int[n];
        int count = 1, placed = 1, cur = 0;
        perm[0] = 0;
        while (placed != full) {
            for (int k = 0; k < n; k++) {
                if (((placed >> k) & 1) == 0 && Math.abs(cur - nums[k]) + best[placed | (1 << k)][k] == best[placed][cur]) {
                    perm[count++] = k;
                    placed |= 1 << k;
                    cur = k;
                    break;
                }
            }
        }
        return perm;
    }
}
