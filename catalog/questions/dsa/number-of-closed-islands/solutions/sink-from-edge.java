class Solution {
    private int[][] grid;
    private boolean[][] seen;
    private int rows;
    private int cols;

    public int closedIsland(int[][] grid) {
        this.grid = grid;
        rows = grid.length;
        cols = grid[0].length;
        seen = new boolean[rows][cols];
        int count = 0;

        // An island that touches the edge is never closed, so mark all of those first.
        for (int r = 0; r < rows; r++) {
            for (int c : new int[] {0, cols - 1}) {
                if (grid[r][c] == 0 && !seen[r][c]) flood(r, c);
            }
        }
        for (int c = 0; c < cols; c++) {
            for (int r : new int[] {0, rows - 1}) {
                if (grid[r][c] == 0 && !seen[r][c]) flood(r, c);
            }
        }

        // Whatever land is still unmarked is closed: one flood per island.
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 0 && !seen[r][c]) {
                    count++;
                    flood(r, c);
                }
            }
        }
        return count;
    }

    private void flood(int r0, int c0) {
        int[] dy = {-1, 1, 0, 0};
        int[] dx = {0, 0, -1, 1};
        seen[r0][c0] = true;
        Deque<int[]> stack = new ArrayDeque<>();
        stack.push(new int[] {r0, c0});
        while (!stack.isEmpty()) {
            int[] taken = stack.pop();
            int y = taken[0], x = taken[1];
            // Land on one of its four sides that has no mark yet is part of the same island.
            List<int[]> joined = new ArrayList<>();
            for (int k = 0; k < 4; k++) {
                int ny = y + dy[k], nx = x + dx[k];
                if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && grid[ny][nx] == 0 && !seen[ny][nx]) {
                    joined.add(new int[] {ny, nx});
                }
            }
            for (int[] cell : joined) {
                seen[cell[0]][cell[1]] = true;
                stack.push(cell);
            }
        }
    }
}
