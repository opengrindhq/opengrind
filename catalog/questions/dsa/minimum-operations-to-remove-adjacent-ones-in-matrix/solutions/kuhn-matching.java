class Solution {
    private int[][] grid;
    private int rows, cols;
    // match[light] is the dark cell that shares a domino with this light cell, or -1.
    private int[] match;

    public int minOperations(int[][] grid) {
        this.grid = grid;
        rows = grid.length;
        cols = grid[0].length;
        match = new int[rows * cols];
        Arrays.fill(match, -1);
        int dominoes = 0;
        for (int row = 0; row < rows; row++)
            for (int col = 0; col < cols; col++)
                if (grid[row][col] == 1 && (row + col) % 2 == 0 && takeTurn(row * cols + col)) dominoes++;
        return dominoes;
    }

    private boolean takeTurn(int newcomer) {
        boolean placed = tryCell(newcomer, new boolean[rows * cols]);
        return placed;
    }

    // Can this dark cell get a domino, moving the dominoes of other dark cells if needed?
    private boolean tryCell(int dark, boolean[] seen) {
        int r = dark / cols, c = dark % cols;
        int[] dr = {1, -1, 0, 0}, dc = {0, 0, 1, -1};
        for (int k = 0; k < 4; k++) {
            int nr = r + dr[k], nc = c + dc[k];
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] != 1) continue;
            int light = nr * cols + nc;
            if (seen[light]) continue;
            seen[light] = true;
            int holder = match[light];
            if (holder == -1 || tryCell(holder, seen)) {
                match[light] = dark;
                return true;
            }
        }
        return false;
    }
}
