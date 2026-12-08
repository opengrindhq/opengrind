class Solution {
    public int maxProfitAssignment(int[] difficulty, int[] profit, int[] worker) {
        int n = difficulty.length;
        int[][] jobs = new int[n][2];
        for (int i = 0; i < n; i++) jobs[i] = new int[] {difficulty[i], profit[i]};
        Arrays.sort(jobs, (a, b) -> a[0] - b[0]);
        // best[i] is the highest profit among the jobs at positions 0 through i.
        int[] best = new int[n];
        int top = 0;
        for (int i = 0; i < n; i++) {
            top = Math.max(top, jobs[i][1]);
            best[i] = top;
        }
        long total = 0;
        for (int ability : worker) {
            // Find the first position whose difficulty is above the ability.
            int lo = 0, hi = n;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (jobs[mid][0] <= ability) lo = mid + 1;
                else hi = mid;
            }
            if (lo > 0) total += best[lo - 1];
        }
        return (int) total;
    }
}
