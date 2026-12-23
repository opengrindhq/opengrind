class Solution {
    public int maxEvents(int[][] events) {
        boolean[] used = new boolean[events.length];
        int lastDay = 0;
        for (int[] event : events) lastDay = Math.max(lastDay, event[1]);
        int attended = 0;
        for (int day = 1; day <= lastDay; day++) {
            int best = -1;
            for (int i = 0; i < events.length; i++) {
                int start = events[i][0], end = events[i][1];
                if (!used[i] && start <= day && day <= end && (best == -1 || end < events[best][1])) best = i;
            }
            if (best != -1) {
                used[best] = true;
                attended++;
            }
        }
        return attended;
    }
}
