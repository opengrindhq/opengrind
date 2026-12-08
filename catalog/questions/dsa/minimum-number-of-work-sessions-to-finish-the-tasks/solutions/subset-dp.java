class Solution {
    public int minSessions(int[] tasks, int sessionTime) {
        int n = tasks.length;
        int full = (1 << n) - 1;
        // sessions[mask] and used[mask]: the fewest sessions for the tasks in mask, then the hours in the latest one.
        int[] sessions = new int[1 << n];
        int[] used = new int[1 << n];
        boolean[] reached = new boolean[1 << n];
        reached[0] = true;
        sessions[0] = 1;
        for (int mask = 0; mask <= full; mask++) {
            if (!reached[mask]) continue;
            for (int j = 0; j < n; j++) {
                if (((mask >> j) & 1) != 0) continue;
                int nextSessions, nextUsed;
                if (used[mask] + tasks[j] <= sessionTime) {
                    nextSessions = sessions[mask];
                    nextUsed = used[mask] + tasks[j];
                } else {
                    nextSessions = sessions[mask] + 1;
                    nextUsed = tasks[j];
                }
                int target = mask | (1 << j);
                if (!reached[target] || nextSessions < sessions[target]
                        || (nextSessions == sessions[target] && nextUsed < used[target])) {
                    reached[target] = true;
                    sessions[target] = nextSessions;
                    used[target] = nextUsed;
                }
            }
        }
        return sessions[full];
    }
}
