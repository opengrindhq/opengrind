class Solution {
    public String smallestClosedWalk(int[][] grid, int startRow, int startCol, int k) {
        int n = grid.length, m = grid[0].length;
        int[] dr = {1, 0, 0, -1};
        int[] dc = {0, -1, 1, 0};
        char[] letters = {'D', 'L', 'R', 'U'};
        // can[t][r][c]: at (r, c) after t steps, the walk can still return to the start in the k - t steps left.
        boolean[][][] can = new boolean[k + 1][n][m];
        can[k][startRow][startCol] = true;
        for (int t = k - 1; t >= 0; t--) {
            for (int r = 0; r < n; r++) {
                for (int c = 0; c < m; c++) {
                    if (grid[r][c] == 1) continue;
                    for (int d = 0; d < 4; d++) {
                        int nr = r + dr[d], nc = c + dc[d];
                        if (nr >= 0 && nr < n && nc >= 0 && nc < m && can[t + 1][nr][nc]) {
                            can[t][r][c] = true;
                            break;
                        }
                    }
                }
            }
        }
        if (!can[0][startRow][startCol]) return "";
        StringBuilder out = new StringBuilder();
        int r = startRow, c = startCol;
        for (int t = 0; t < k; t++) {
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && can[t + 1][nr][nc]) {
                    out.append(letters[d]);
                    r = nr;
                    c = nc;
                    break;
                }
            }
        }
        return out.toString();
    }
}
