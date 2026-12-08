class Solution {
    public int maxTasks(int[][] tasks, int totalTime) {
        int n = tasks.length;
        Integer[] byTime = new Integer[n];
        Integer[] byPos = new Integer[n];
        for (int i = 0; i < n; i++) {
            byTime[i] = i;
            byPos[i] = i;
        }
        Arrays.sort(byTime, (a, b) -> tasks[a][1] - tasks[b][1]);
        Arrays.sort(byPos, (a, b) -> tasks[a][0] - tasks[b][0]);
        int[] rank = new int[n];
        for (int r = 0; r < n; r++) rank[byTime[r]] = r + 1;
        int[] countTree = new int[n + 1];
        long[] timeTree = new long[n + 1];
        int top = 1;
        while (top * 2 <= n) top *= 2;
        int best = 0;
        for (int i : byPos) {
            long duration = tasks[i][1];
            for (int j = rank[i]; j <= n; j += j & -j) {
                countTree[j]++;
                timeTree[j] += duration;
            }
            long budget = (long) totalTime - 2L * tasks[i][0];
            int idx = 0, got = 0;
            long used = 0;
            for (int step = top; step > 0; step >>= 1) {
                int nxt = idx + step;
                if (nxt <= n && used + timeTree[nxt] <= budget) {
                    idx = nxt;
                    used += timeTree[nxt];
                    got += countTree[nxt];
                }
            }
            best = Math.max(best, got);
        }
        return best;
    }
}
