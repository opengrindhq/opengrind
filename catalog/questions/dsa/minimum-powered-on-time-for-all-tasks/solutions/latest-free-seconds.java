class Solution {
    public int findMinimumTime(int[][] tasks) {
        Arrays.sort(tasks, (a, b) -> Integer.compare(a[1], b[1]));
        boolean[] on = new boolean[2002];
        int total = 0;
        for (int[] task : tasks) {
            int running = 0;
            for (int t = task[0]; t <= task[1]; t++) {
                if (on[t]) running++;
            }
            int need = task[2] - running;
            // Later tasks end no sooner, so the latest seconds are the ones they are most likely to share.
            for (int t = task[1]; need > 0; t--) {
                if (!on[t]) {
                    on[t] = true;
                    total++;
                    need--;
                }
            }
        }
        return total;
    }
}
