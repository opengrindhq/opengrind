class Solution {
    public int minDifficulty(int[] jobDifficulty, int d) {
        int n = jobDifficulty.length;
        if (n < d) return -1;
        final int INF = 1000000000;
        // best[i]: lowest total for the first i jobs over the days handled so far.
        int[] best = new int[n + 1];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int day = 1; day <= d; day++) {
            int[] fewer = best;  // the same totals with one day fewer
            best = new int[n + 1];
            Arrays.fill(best, INF);
            for (int i = 1; i <= n; i++) {
                // The newest day does jobs p to i - 1. Walk p back, keeping the hardest job seen.
                int hardest = 0;
                for (int p = i - 1; p >= 0; p--) {
                    hardest = Math.max(hardest, jobDifficulty[p]);
                    int total = fewer[p] + hardest;
                    best[i] = Math.min(best[i], total);
                }
            }
        }
        return best[n];
    }
}
