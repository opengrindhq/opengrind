class Solution {
    public int maxTwoEvents(int[][] events) {
        int n = events.length;
        int best = 0;
        for (int[] e : events) best = Math.max(best, e[2]);
        for (int i = 0; i < n; i++) {
            int end = events[i][1], value = events[i][2];
            for (int j = 0; j < n; j++) {
                if (i != j && end < events[j][0]) {
                    best = Math.max(best, value + events[j][2]);
                }
            }
        }
        return best;
    }
}
