class Solution {
    public int findMinimumTime(int[][] tasks) {
        int[][] byEnd = tasks.clone();
        Arrays.sort(byEnd, (a, b) -> Integer.compare(a[1], b[1]));
        int lastSecond = byEnd[byEnd.length - 1][1];
        // on[t] is true when the computer is on during second t.
        boolean[] on = new boolean[lastSecond + 1];
        int total = 0;
        for (int[] task : byEnd) {
            int start = task[0], end = task[1], duration = task[2];
            int running = 0;
            for (int t = start; t <= end; t++) {
                if (on[t]) running++;
            }
            int need = Math.max(0, duration - running);
            // Later tasks end no sooner, so the latest seconds are the ones they are most likely to share.
            int added = 0;
            for (int t = end; added < need; t--) {
                if (!on[t]) {
                    on[t] = true;
                    added++;
                }
            }
            total += added;
        }
        return total;
    }
}
