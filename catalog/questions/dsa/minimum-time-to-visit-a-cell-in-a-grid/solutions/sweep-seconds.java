import java.util.*;

class Solution {
    public int minimumTime(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        int limit = 0;
        for (int[] row : grid) for (int value : row) limit = Math.max(limit, value);
        limit += 2 * m * n + 2;
        int[] dr = {1, -1, 0, 0}, dc = {0, 0, 1, -1};
        // reach: every cell you could be standing on at second t.
        List<int[]> reach = new ArrayList<>();
        reach.add(new int[]{0, 0});
        // added[r][c]: the last second the cell was put in a set, so it goes in once.
        int[][] added = new int[m][n];
        for (int[] row : added) Arrays.fill(row, -1);
        added[0][0] = 0;
        for (int t = 0; t < limit; t++) {
            if (added[m - 1][n - 1] == t) return t;
            int step = t + 1; // every move lands one second later
            List<int[]> nxt = new ArrayList<>();
            for (int[] cell : reach) {
                int r = cell[0], c = cell[1];
                for (int d = 0; d < 4; d++) {
                    int nr = r + dr[d], nc = c + dc[d];
                    if (nr < 0 || nr >= m || nc < 0 || nc >= n) continue;
                    if (grid[nr][nc] <= step && added[nr][nc] != step) {
                        added[nr][nc] = step;
                        nxt.add(new int[]{nr, nc});
                    }
                }
            }
            if (nxt.isEmpty()) return -1; // nowhere to step, and you can't stay
            reach = nxt;
        }
        return -1;
    }
}
