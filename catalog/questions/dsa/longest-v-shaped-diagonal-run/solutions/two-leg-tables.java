class Solution {
    public int lenOfVDiagonal(int[][] grid) {
        // Directions in clockwise order on the screen: down-right, down-left, up-left, up-right.
        int[] di = {1, 1, -1, -1};
        int[] dj = {1, -1, -1, 1};
        int n = grid.length, m = grid[0].length;
        // arrive[k][i * m + j]: longest valid run ending at (i, j) after moving in direction k from a 1.
        // leave[k][i * m + j]: longest valid run starting at (i, j) and moving in direction k.
        int[][] arrive = new int[4][n * m];
        int[][] leave = new int[4][n * m];
        for (int k = 0; k < 4; k++) {
            for (int step = 0; step < n; step++) {
                int i = di[k] == 1 ? step : n - 1 - step;
                for (int j = 0; j < m; j++) {
                    int v = grid[i][j];
                    if (v == 1) {
                        arrive[k][i * m + j] = 1;
                        continue;
                    }
                    int pi = i - di[k], pj = j - dj[k];
                    if (pi >= 0 && pi < n && pj >= 0 && pj < m && arrive[k][pi * m + pj] > 0
                            && v == next(grid[pi][pj])) {
                        arrive[k][i * m + j] = arrive[k][pi * m + pj] + 1;
                    }
                }
            }
        }
        for (int k = 0; k < 4; k++) {
            for (int step = 0; step < n; step++) {
                int i = di[k] == 1 ? n - 1 - step : step;
                for (int j = 0; j < m; j++) {
                    int si = i + di[k], sj = j + dj[k];
                    if (si >= 0 && si < n && sj >= 0 && sj < m && grid[si][sj] == next(grid[i][j])) {
                        leave[k][i * m + j] = 1 + leave[k][si * m + sj];
                    } else {
                        leave[k][i * m + j] = 1;
                    }
                }
            }
        }
        int ans = 0;
        for (int k = 0; k < 4; k++) {
            int k2 = (k + 1) % 4;
            for (int i = 0; i < n; i++) {
                for (int j = 0; j < m; j++) {
                    int a = arrive[k][i * m + j];
                    if (a == 0) continue;
                    ans = Math.max(ans, a);
                    int ti = i + di[k2], tj = j + dj[k2];
                    if (ti >= 0 && ti < n && tj >= 0 && tj < m && grid[ti][tj] == next(grid[i][j])) {
                        ans = Math.max(ans, a + leave[k2][ti * m + tj]);
                    }
                }
            }
        }
        return ans;
    }

    private static int next(int v) {
        return v == 2 ? 0 : 2;
    }
}
