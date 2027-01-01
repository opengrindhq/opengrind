class Solution {
    public int connectTwoGroups(int[][] cost) {
        int size = 1 << cost[0].length;
        final int INF = 1000000000;
        // best[mask]: least total so far, with every second-group point in mask linked (others may be too)
        int[] best = new int[size];
        java.util.Arrays.fill(best, INF);
        best[0] = 0;
        for (int[] row : cost) {
            // linked[mask]: the same, once this first-group point has a link of its own
            int[] linked = new int[size];
            java.util.Arrays.fill(linked, INF);
            int price = row[0];
            for (int j = 0; j < row.length; j++) {
                price = Math.min(price, row[j]);
                for (int mask = 0; mask < size; mask++) {
                    int start = Math.min(best[mask], linked[mask]);
                    if ((mask >> j & 1) == 1 || start == INF) continue;
                    int into = mask | 1 << j;
                    int total = start + row[j];
                    linked[into] = Math.min(linked[into], total);
                }
            }
            // a point that adds no new link to the mask still pays for its cheapest link
            for (int mask = 0; mask < size; mask++) {
                if (best[mask] == INF) continue;
                linked[mask] = Math.min(linked[mask], best[mask] + price);
            }
            best = linked;
        }
        return best[size - 1];
    }
}
