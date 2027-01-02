class Solution {
    public int minSpaceWastedKResizing(int[] nums, int k) {
        int n = nums.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        // cost[s][e]: waste when the times s to e - 1 share one size, the largest need among them.
        long[][] cost = new long[n + 1][n + 1];
        for (int s = 0; s < n; s++) {
            long largest = 0;
            for (int e = s + 1; e <= n; e++) {
                largest = Math.max(largest, nums[e - 1]);
                cost[s][e] = largest * (e - s) - (prefix[e] - prefix[s]);
            }
        }
        final long INF = 1000000000000000000L;
        // best[e]: least waste for the first e times, with one resize fewer than this row allows.
        long[] best = new long[n + 1];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int resizes = 0; resizes < Math.min(k + 1, n); resizes++) {
            long[] row = new long[n + 1];
            for (int e = 1; e <= n; e++) {
                // The last stretch runs from time s to time e - 1. Try every start, and keep the best as cut.
                long[] totals = new long[e];
                int cut = 0;
                for (int s = 0; s < e; s++) {
                    totals[s] = best[s] < INF ? best[s] + cost[s][e] : INF;
                    if (totals[s] < totals[cut]) cut = s;
                }
                row[e] = totals[cut];
            }
            best = row;
        }
        return (int) best[n];
    }
}
