import java.util.Arrays;

class Solution {
    private static final int NEG = -1000000000; // No route gets here with exactly this many tools used.

    public int maximumAmount(int[][] coins) {
        int m = coins.length, n = coins[0].length;
        // One entry for each column: the best totals with 0, 1 and 2 tools used.
        int[][] prev = new int[n][3];
        for (int[] totals : prev) Arrays.fill(totals, NEG);
        for (int i = 0; i < m; i++) {
            int[][] cur = new int[n][3];
            for (int j = 0; j < n; j++) {
                int v = coins[i][j];
                int[] above = prev[j];
                int[] left = j > 0 ? cur[j - 1] : new int[]{NEG, NEG, NEG};
                int[] arrive = new int[3];
                for (int k = 0; k < 3; k++) arrive[k] = Math.max(above[k], left[k]);
                if (i == 0 && j == 0) arrive[0] = 0;
                int[] best = cur[j];
                for (int k = 0; k < 3; k++) {
                    // Take the cell's number, and the count stays the same.
                    int take = arrive[k] == NEG ? NEG : arrive[k] + v;
                    // Or stop the robber: the total stays the same, and the count goes up by one.
                    int stop = v < 0 && k > 0 ? arrive[k - 1] : NEG;
                    best[k] = Math.max(take, stop);
                }
            }
            prev = cur;
        }
        return Math.max(prev[n - 1][0], Math.max(prev[n - 1][1], prev[n - 1][2]));
    }
}
