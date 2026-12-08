class Solution {
    public int minSpaceWastedKResizing(int[] nums, int k) {
        int n = nums.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        long[][] cost = new long[n + 1][n + 1];
        for (int s = 0; s < n; s++) {
            long largest = 0;
            for (int e = s + 1; e <= n; e++) {
                largest = Math.max(largest, nums[e - 1]);
                cost[s][e] = largest * (e - s) - (prefix[e] - prefix[s]);
            }
        }
        final long INF = 1000000000000000000L;
        long[] best = new long[n + 1];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int round = 0; round < Math.min(k + 1, n); round++) {
            long[] next = best.clone();
            for (int e = 1; e <= n; e++) {
                for (int s = 0; s < e; s++) {
                    next[e] = Math.min(next[e], best[s] + cost[s][e]);
                }
            }
            best = next;
        }
        return (int) best[n];
    }
}
