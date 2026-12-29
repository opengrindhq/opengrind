class Solution {
    public int minClimbingAbility(char[][] grid, int startRow, int startCol, int endRow, int endCol) {
        int rows = grid.length;
        for (int k = 0; k < rows; k++) {
            boolean[][] reached = reach(grid, startRow, startCol, endRow, endCol, k);
            if (reached[endRow][endCol]) {
                return k;
            }
        }
        return -1;
    }

    // Marks the cells the climber can get to with ability k. It stops once it takes the end.
    private boolean[][] reach(char[][] grid, int startRow, int startCol, int endRow, int endCol, int k) {
        int rows = grid.length, cols = grid[0].length;
        boolean[][] reached = new boolean[rows][cols];
        ArrayDeque<int[]> waiting = new ArrayDeque<>();
        visit(grid, reached, waiting, startRow, startCol);
        while (!waiting.isEmpty()) {
            int[] cell = waiting.poll();
            int r = cell[0], c = cell[1];
            if (r == endRow && c == endCol) {
                break;
            }
            visit(grid, reached, waiting, r + 1, c);
            visit(grid, reached, waiting, r - 1, c);
            visit(grid, reached, waiting, r, c + 1);
            visit(grid, reached, waiting, r, c - 1);
            // A jump of 1 is the step up, so jumps land from row r - 2 up to row top.
            int top = Math.max(r - k, 0);
            for (int nr = top; nr < r - 1; nr++) {
                visit(grid, reached, waiting, nr, c);
            }
        }
        return reached;
    }

    private void visit(char[][] grid, boolean[][] reached, ArrayDeque<int[]> waiting, int nr, int nc) {
        if (nr < 0 || nr >= grid.length || nc < 0 || nc >= grid[0].length) {
            return;
        }
        if (grid[nr][nc] != '.' || reached[nr][nc]) {
            return;
        }
        reached[nr][nc] = true;
        waiting.add(new int[]{nr, nc});
    }
}
