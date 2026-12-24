class Solution {
    private static final int INF = 1000000000;

    public int minDifficulty(int[] jobDifficulty, int d) {
        int n = jobDifficulty.length;
        if (n < d) return -1;
        return cheapest(jobDifficulty, 0, d);
    }

    // Lowest total for the jobs from start to the end, using exactly `days` days.
    private int cheapest(int[] jobDifficulty, int start, int days) {
        int n = jobDifficulty.length;
        if (start == n || days == 0) return start == n && days == 0 ? 0 : INF;
        int best = INF;
        int hardest = 0;
        for (int end = start; end < n; end++) {
            // Today does jobs start to end. Later days do the rest.
            hardest = Math.max(hardest, jobDifficulty[end]);
            best = Math.min(best, hardest + cheapest(jobDifficulty, end + 1, days - 1));
        }
        return best;
    }
}
