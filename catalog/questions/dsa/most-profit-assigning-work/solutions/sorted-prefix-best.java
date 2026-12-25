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
        int total = 0;
        for (int ability : worker) {
            // Find the first position whose difficulty is above the ability.
            int lo = 0, hi = n;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                int level = jobs[mid][0];
                if (level <= ability) lo = mid + 1;
                else hi = mid;
            }
            // The hardest job this worker can do, or -1 when even the easiest is too hard.
            int last = lo - 1;
            int earned = last >= 0 ? best[last] : 0;
            total += earned;
        }
        return total;
    }
}
