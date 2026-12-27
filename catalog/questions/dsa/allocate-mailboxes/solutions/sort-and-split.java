class Solution {
    public int minDistance(int[] houses, int k) {
        int[] h = houses.clone();
        Arrays.sort(h);
        int n = h.length;
        // cost[l][r] is the total walk when houses l through r share one mailbox at their middle house.
        long[][] cost = new long[n][n];
        for (int l = 0; l < n; l++) {
            for (int r = l; r < n; r++) {
                int mid = h[(l + r) / 2];
                long total = 0;
                for (int t = l; t <= r; t++) total += Math.abs(h[t] - mid);
                cost[l][r] = total;
            }
        }
        long none = Long.MAX_VALUE / 4;
        // best[j][i] is the least total walk for the first i houses using j mailboxes.
        long[][] best = new long[k + 1][n + 1];
        for (long[] row : best) Arrays.fill(row, none);
        best[0][0] = 0;
        for (int j = 1; j <= k; j++) {
            for (int i = j; i <= n; i++) {
                for (int start = j - 1; start < i; start++) {
                    // The last block is houses start through i - 1. The houses before it use one mailbox fewer.
                    long before = best[j - 1][start];
                    long walk = cost[start][i - 1];
                    long total = before + walk;
                    if (total < best[j][i]) best[j][i] = total;
                }
            }
        }
        return (int) best[k][n];
    }
}
