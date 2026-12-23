class Solution {
    public int[] getOrder(int[][] tasks) {
        int n = tasks.length;
        TreeSet<Integer> pending = new TreeSet<>();
        for (int i = 0; i < n; i++) pending.add(i);
        int[] result = new int[n];
        int filled = 0;
        long clock = 0;
        while (!pending.isEmpty()) {
            List<Integer> ready = new ArrayList<>();
            int nextRelease = Integer.MAX_VALUE;
            for (int i : pending) {
                if (tasks[i][0] <= clock) ready.add(i);
                nextRelease = Math.min(nextRelease, tasks[i][0]);
            }
            if (ready.isEmpty()) {
                // Nobody is waiting: jump to the next release.
                clock = nextRelease;
                continue;
            }
            // ready runs from the lowest number up, so a tie keeps the earlier one.
            int best = ready.get(0);
            for (int i : ready) {
                if (tasks[i][1] < tasks[best][1]) best = i;
            }
            pending.remove(best);
            result[filled++] = best;
            clock += tasks[best][1];
        }
        return result;
    }
}
