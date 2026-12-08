class Solution {
    public int minHours(int distance, int battery) {
        final int INF = Integer.MAX_VALUE / 2;
        int m = distance;
        // layer[r][c]: least total drop so far, with a walking run of r and c charges made.
        int[][] layer = new int[m + 1][m + 1];
        for (int[] row : layer) Arrays.fill(row, INF);
        layer[0][0] = 0;
        for (int step = 0; step < m; step++) {
            // A charge ends the run: move each state to run 0 with one more charge.
            for (int c = 0; c < m; c++) {
                int best = INF;
                for (int r = 0; r <= m; r++) best = Math.min(best, layer[r][c]);
                layer[0][c + 1] = Math.min(layer[0][c + 1], best);
            }
            int[][] nxt = new int[m + 1][m + 1];
            for (int[] row : nxt) Arrays.fill(row, INF);
            for (int r = 0; r <= m; r++)
                for (int c = 0; c <= m; c++) {
                    int s = layer[r][c];
                    // The next walk drops the battery by r; the battery must stay at 0 or more.
                    if (s < INF && battery + c - s >= r)
                        nxt[r + 1][c] = Math.min(nxt[r + 1][c], s + r);
                }
            layer = nxt;
        }
        int fewest = INF;
        for (int r = 0; r <= m; r++)
            for (int c = 0; c <= m; c++)
                if (layer[r][c] < INF) fewest = Math.min(fewest, c);
        return m + fewest;
    }
}
