class Solution {
    public int minDifficulty(int[] jobDifficulty, int d) {
        int n = jobDifficulty.length;
        if (n < d) return -1;
        final int INF = 1000000000;
        // best[i]: lowest total for the first i jobs over the days handled so far.
        int[] best = new int[n + 1];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int day = 0; day < d; day++) {
            int[] next = new int[n + 1];
            Arrays.fill(next, INF);
            for (int i = 1; i <= n; i++) {
                int hardest = 0;
                for (int j = i - 1; j >= 0; j--) {
                    hardest = Math.max(hardest, jobDifficulty[j]);
                    next[i] = Math.min(next[i], best[j] + hardest);
                }
            }
            best = next;
        }
        return best[n];
    }
}
