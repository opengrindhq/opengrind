class Solution {
    private boolean isFree(int[][] grid, int r, int c) {
        return r >= 0 && r < grid.length && c >= 0 && c < grid.length && grid[r][c] == 0;
    }

    public int minimumMoves(int[][] grid) {
        int n = grid.length;
        // A position is the snake's upper-left cell (r, c), and up: 0 when it lies flat, 1 when it stands.
        // moves[up][r][c] is the number of moves to reach that position, or -1 if it is not reached yet.
        int[][][] moves = new int[2][n][n];
        for (int[][] layer : moves)
            for (int[] row : layer) Arrays.fill(row, -1);
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        moves[0][0][0] = 0;
        queue.add(new int[]{0, 0, 0});
        while (!queue.isEmpty()) {
            int[] position = queue.poll();
            int r = position[0], c = position[1], up = position[2];
            int count = moves[up][r][c];
            if (r == n - 1 && c == n - 2 && up == 0) return count;
            List<int[]> options = new ArrayList<>();
            if (up == 1) {
                if (isFree(grid, r, c + 1) && isFree(grid, r + 1, c + 1)) {
                    options.add(new int[]{r, c + 1, 1}); // slide right
                    options.add(new int[]{r, c, 0});     // turn flat
                }
                if (isFree(grid, r + 2, c)) options.add(new int[]{r + 1, c, 1}); // slide down
            } else {
                if (isFree(grid, r, c + 2)) options.add(new int[]{r, c + 1, 0}); // slide right
                if (isFree(grid, r + 1, c) && isFree(grid, r + 1, c + 1)) {
                    options.add(new int[]{r + 1, c, 0}); // slide down
                    options.add(new int[]{r, c, 1});     // turn upright
                }
            }
            for (int[] option : options) {
                int nr = option[0], nc = option[1], nup = option[2];
                if (moves[nup][nr][nc] < 0) {
                    moves[nup][nr][nc] = count + 1;
                    queue.add(option);
                }
            }
        }
        return -1;
    }
}
