class Solution {
    public int islandPerimeter(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        int total = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] != 1) continue;
                for (int d = 0; d < 4; d++) {
                    int nr = r + dr[d], nc = c + dc[d];
                    // Off the grid counts as water.
                    boolean inside = nr >= 0 && nr < rows && nc >= 0 && nc < cols;
                    if (!inside || grid[nr][nc] == 0) total++;
                }
            }
        }
        return total;
    }
}
