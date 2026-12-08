class Solution {
    private int[][] grid;
    private boolean[][] used;
    private int rows, cols, walkable, finishRow, finishCol;

    public int countWalks(int[][] grid) {
        this.grid = grid;
        rows = grid.length;
        cols = grid[0].length;
        used = new boolean[rows][cols];
        walkable = 0;
        int startRow = 0, startCol = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] != -1) walkable++;
                if (grid[r][c] == 1) {
                    startRow = r;
                    startCol = c;
                } else if (grid[r][c] == 2) {
                    finishRow = r;
                    finishCol = c;
                }
            }
        }
        return walk(startRow, startCol, 1);
    }

    // visited counts the cells this walk has entered so far, the current one included.
    private int walk(int r, int c, int visited) {
        if (r == finishRow && c == finishCol) return visited == walkable ? 1 : 0;
        int total = 0;
        used[r][c] = true;
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        for (int k = 0; k < 4; k++) {
            int nr = r + dr[k], nc = c + dc[k];
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] != -1 && !used[nr][nc]) {
                total += walk(nr, nc, visited + 1);
            }
        }
        used[r][c] = false;
        return total;
    }
}
