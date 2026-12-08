class Solution {
    private int[][] grid;
    private int rows, cols;
    private int[] match;
    private boolean[] seen;

    public int minOperations(int[][] grid) {
        this.grid = grid;
        rows = grid.length;
        cols = grid[0].length;
        match = new int[rows * cols];
        Arrays.fill(match, -1);
        int pairs = 0;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                if (grid[r][c] == 1 && (r + c) % 2 == 0) {
                    seen = new boolean[rows * cols];
                    if (tryCell(r * cols + c)) pairs++;
                }
        return pairs;
    }

    private boolean tryCell(int cell) {
        int r = cell / cols, c = cell % cols;
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        for (int k = 0; k < 4; k++) {
            int nr = r + dr[k], nc = c + dc[k];
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] != 1) continue;
            int nb = nr * cols + nc;
            if (seen[nb]) continue;
            seen[nb] = true;
            if (match[nb] == -1 || tryCell(match[nb])) {
                match[nb] = cell;
                return true;
            }
        }
        return false;
    }
}
