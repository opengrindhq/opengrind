class Solution {
    public String smallestClosedWalk(int[][] grid, int startRow, int startCol, int k) {
        int n = grid.length, m = grid[0].length;
        int[] dr = {1, 0, 0, -1};
        int[] dc = {0, -1, 1, 0};
        char[] letters = {'D', 'L', 'R', 'U'};
        // can[left][r][c]: from (r, c), some walk of exactly `left` steps ends on the start.
        boolean[][][] can = new boolean[k + 1][n][m];
        can[0][startRow][startCol] = true;
        for (int left = 1; left <= k; left++) {
            for (int r = 0; r < n; r++) {
                for (int c = 0; c < m; c++) {
                    if (grid[r][c] == 1) continue;
                    for (int d = 0; d < 4; d++) {
                        int nr = r + dr[d], nc = c + dc[d];
                        if (nr >= 0 && nr < n && nc >= 0 && nc < m && can[left - 1][nr][nc]) {
                            can[left][r][c] = true;
                            break;
                        }
                    }
                }
            }
        }
        if (!can[k][startRow][startCol]) return "";
        StringBuilder out = new StringBuilder();
        int r = startRow, c = startCol;
        for (int left = k - 1; left >= 0; left--) {  // the steps left once this move is made
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && can[left][nr][nc]) {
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
