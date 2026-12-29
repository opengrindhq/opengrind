class Solution {
    public int minClimbingAbility(char[][] grid, int startRow, int startCol, int endRow, int endCol) {
        int rows = grid.length;
        // No jump in this grid can be longer than rows - 1. If that fails, every ability does.
        boolean[][] reached = reach(grid, startRow, startCol, endRow, endCol, rows - 1);
        if (!reached[endRow][endCol]) {
            return -1;
        }
        int low = 0, high = rows - 1;
        while (low < high) {
            int mid = (low + high) / 2;
            reached = reach(grid, startRow, startCol, endRow, endCol, mid);
            boolean works = reached[endRow][endCol];
            if (works) {
                high = mid; // every larger ability works too
            } else {
                low = mid + 1; // every smaller ability fails too
            }
        }
        return low;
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
