class Solution {
    public int[] assignJobs(int[][] partners, int[][] jobs) {
        int hours = 24;
        int none = partners.length;
        // best[s][e]: lowest index of a partner who starts at or before s and ends at or after e.
        int[][] best = new int[hours + 1][hours + 2];
        for (int[] row : best) {
            Arrays.fill(row, none);
        }
        for (int i = 0; i < partners.length; i++) {
            int start = partners[i][0], end = partners[i][1];
            best[start][end] = Math.min(best[start][end], i);
        }
        for (int s = 0; s <= hours; s++) {
            for (int e = hours; e >= 0; e--) {
                if (s > 0) {
                    best[s][e] = Math.min(best[s][e], best[s - 1][e]);
                }
                best[s][e] = Math.min(best[s][e], best[s][e + 1]);
            }
        }
        int[] result = new int[jobs.length];
        for (int j = 0; j < jobs.length; j++) {
            int found = best[jobs[j][0]][jobs[j][1]];
            result[j] = found < none ? found : -1;
        }
        return result;
    }
}
