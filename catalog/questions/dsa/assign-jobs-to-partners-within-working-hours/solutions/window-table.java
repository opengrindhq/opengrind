class Solution {
    public int[] assignJobs(int[][] partners, int[][] jobs) {
        int hours = 24;
        int none = partners.length; // larger than every partner number, so any partner beats it
        // best[s][e]: the lowest-numbered partner who covers a job from s to e.
        int[][] best = new int[hours + 1][hours + 2];
        for (int[] row : best) {
            Arrays.fill(row, none);
        }
        int first = hours; // the hour the earliest partner starts
        for (int i = 0; i < partners.length; i++) {
            int start = partners[i][0], end = partners[i][1];
            if (i < best[start][end]) best[start][end] = i;
            first = Math.min(first, start);
        }
        for (int s = first; s <= hours; s++) { // nobody covers a job that starts before first
            for (int e = hours; e > s; e--) { // a job ends after it starts
                int above = s > 0 ? best[s - 1][e] : none; // covers the job that starts an hour earlier
                if (above < best[s][e]) best[s][e] = above;
                int right = best[s][e + 1]; // covers the job that ends an hour later
                if (right < best[s][e]) best[s][e] = right;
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
