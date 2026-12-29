class Solution {
    public int minHours(int distance, int battery) {
        final int INF = 1_000_000_000;
        int m = distance;
        // Every charge adds one unit, so c charges leave budget[c] units to spend in all.
        int[] budget = new int[m + 1];
        for (int c = 0; c <= m; c++) budget[c] = battery + c;
        // layer[r][c]: least total drop so far, when the current run has r walks and c charges were made.
        int[][] layer = new int[m + 1][m + 1];
        for (int[] row : layer) Arrays.fill(row, INF);
        layer[0][0] = 0;
        for (int mile = 1; mile <= m; mile++) {
            // A charge ends the run: the least drop of each column goes to run 0, one column on.
            int[] rested = layer[0].clone();
            for (int c = 0; c < m; c++) {
                int least = INF;
                for (int r = 0; r <= m; r++) least = Math.min(least, layer[r][c]);
                rested[c + 1] = Math.min(rested[c + 1], Math.min(rested[c], least));
            }
            layer[0] = rested;
            // Walk the mile: a run of r drops the battery by r, and becomes a run of r + 1.
            int[][] nxt = new int[m + 1][m + 1];
            for (int[] row : nxt) Arrays.fill(row, INF);
            for (int r = 0; r < m; r++) {
                for (int c = 0; c <= m; c++) {
                    int total = layer[r][c] + r;
                    if (total <= budget[c]) nxt[r + 1][c] = total;
                }
            }
            layer = nxt;
        }
        int fewest = m;
        for (int r = 0; r <= m; r++) {
            for (int c = 0; c <= m; c++) {
                if (layer[r][c] < INF) fewest = Math.min(fewest, c);
            }
        }
        return m + fewest;
    }
}
