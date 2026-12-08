import java.util.*;

class Solution {
    public int cherryPickup(int[][] grid) {
        int n = grid.length;
        if (grid[0][0] == -1 || grid[n - 1][n - 1] == -1) return 0;
        final int NEG = -1000000000;
        int[][] best = new int[n][n];
        for (int[] row : best) Arrays.fill(row, NEG);
        best[0][0] = grid[0][0];
        for (int t = 1; t <= 2 * n - 2; t++) {
            int[][] nxt = new int[n][n];
            for (int[] row : nxt) Arrays.fill(row, NEG);
            int lo = Math.max(0, t - n + 1), hi = Math.min(n - 1, t);
            for (int r1 = lo; r1 <= hi; r1++) {
                int c1 = t - r1;
                if (grid[r1][c1] == -1) continue;
                for (int r2 = r1; r2 <= hi; r2++) {
                    int c2 = t - r2;
                    if (grid[r2][c2] == -1) continue;
                    int prev = NEG;
                    for (int p1 : new int[]{r1, r1 - 1})
                        for (int p2 : new int[]{r2, r2 - 1})
                            if (p1 >= 0 && p2 >= 0) prev = Math.max(prev, best[p1][p2]);
                    if (prev == NEG) continue;
                    nxt[r1][r2] = prev + grid[r1][c1] + (r1 != r2 ? grid[r2][c2] : 0);
                }
            }
            best = nxt;
        }
        return Math.max(best[n - 1][n - 1], 0);
    }
}
