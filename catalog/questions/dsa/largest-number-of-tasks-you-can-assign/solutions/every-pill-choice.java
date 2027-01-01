class Solution {
    public int maxTaskAssign(int[] tasks, int[] workers, int pills, int strength) {
        Arrays.sort(tasks);
        Arrays.sort(workers);
        int m = workers.length;
        int best = 0;
        for (long choice = 0; choice < (1L << m); choice++) {
            // Bit i of choice says whether worker i gets a pill.
            List<Integer> chosen = new ArrayList<>();
            for (int i = 0; i < m; i++) {
                if ((choice >> i & 1) == 1) chosen.add(i);
            }
            if (chosen.size() != pills) continue;
            long[] boosted = new long[m];
            for (int i = 0; i < m; i++) boosted[i] = workers[i];
            for (int i : chosen) boosted[i] += strength;
            Arrays.sort(boosted);
            int done = countDone(tasks, boosted);
            best = Math.max(best, done);
        }
        return best;
    }

    // No pills left to place: from the weakest worker up, each takes the easiest task left if they can.
    private int countDone(int[] tasks, long[] line) {
        int nextTask = 0;
        for (long w : line) {
            if (nextTask < tasks.length && tasks[nextTask] <= w) nextTask++;
        }
        return nextTask;
    }
}
