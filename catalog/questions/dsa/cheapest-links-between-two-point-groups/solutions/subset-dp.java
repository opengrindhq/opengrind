class Solution {
    public int connectTwoGroups(int[][] cost) {
        int cols = cost[0].length;
        int size = 1 << cols;
        final int INF = 1000000000;
        int[] best = new int[size];
        java.util.Arrays.fill(best, INF);
        best[0] = 0;
        for (int[] row : cost) {
            int cheapest = Integer.MAX_VALUE;
            for (int c : row) cheapest = Math.min(cheapest, c);
            int[] linked = new int[size];
            java.util.Arrays.fill(linked, INF);
            for (int j = 0; j < cols; j++) {
                int bit = 1 << j;
                for (int mask = 0; mask < size; mask++) {
                    if ((mask & bit) != 0) continue;
                    int start = Math.min(best[mask], linked[mask]);
                    if (start >= INF) continue;
                    if (start + row[j] < linked[mask | bit]) linked[mask | bit] = start + row[j];
                }
            }
            int[] next = new int[size];
            for (int mask = 0; mask < size; mask++) {
                next[mask] = Math.min(best[mask] + cheapest, linked[mask]);
            }
            best = next;
        }
        return best[size - 1];
    }
}
