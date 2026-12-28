class Solution {
    public int minSessions(int[] tasks, int sessionTime) {
        int n = tasks.length;
        int full = (1 << n) - 1;
        // For the tasks in mask: the fewest sessions, then the hours in the latest one. 0 sessions means not reached yet.
        int[] bestSessions = new int[1 << n];
        int[] bestUsed = new int[1 << n];
        bestSessions[0] = 1;
        for (int mask = 0; mask < full; mask++) {
            int sessions = bestSessions[mask], used = bestUsed[mask];
            for (int j = 0; j < n; j++) {
                if (((mask >> j) & 1) != 0) continue;
                int filled = used + tasks[j];  // the latest session if task j joins it
                int nextSessions = sessions, nextUsed = filled;
                if (filled > sessionTime) {
                    nextSessions = sessions + 1;
                    nextUsed = tasks[j];
                }
                int target = mask | (1 << j);
                int oldSessions = bestSessions[target], oldUsed = bestUsed[target];
                if (oldSessions == 0 || nextSessions < oldSessions
                        || (nextSessions == oldSessions && nextUsed < oldUsed)) {
                    bestSessions[target] = nextSessions;
                    bestUsed[target] = nextUsed;
                }
            }
        }
        return bestSessions[full];
    }
}
