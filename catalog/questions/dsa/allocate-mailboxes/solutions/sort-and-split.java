class Solution {
    public int minDistance(int[] houses, int k) {
        int[] h = houses.clone();
        Arrays.sort(h);
        int n = h.length;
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
        long[][] best = new long[k + 1][n + 1];
        for (long[] row : best) Arrays.fill(row, none);
        best[0][0] = 0;
        for (int j = 1; j <= k; j++) {
            for (int i = j; i <= n; i++) {
                for (int start = j - 1; start < i; start++) {
                    best[j][i] = Math.min(best[j][i], best[j - 1][start] + cost[start][i - 1]);
                }
            }
        }
        return (int) best[k][n];
    }
}
