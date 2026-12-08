class Solution {
    private boolean isFree(int[][] grid, int r, int c) {
        return r >= 0 && r < grid.length && c >= 0 && c < grid.length && grid[r][c] == 0;
    }

    public int minimumMoves(int[][] grid) {
        int n = grid.length;
        // dist[r][c][up] is the move count to reach that position, or -1 if not reached yet.
        int[][][] dist = new int[n][n][2];
        for (int[][] row : dist)
            for (int[] cell : row) Arrays.fill(cell, -1);
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        dist[0][0][0] = 0;
        queue.add(new int[]{0, 0, 0});
        while (!queue.isEmpty()) {
            int[] s = queue.poll();
            int r = s[0], c = s[1], up = s[2];
            int d = dist[r][c][up];
            if (r == n - 1 && c == n - 2 && up == 0) return d;
            List<int[]> next = new ArrayList<>();
            if (up == 1) {
                if (isFree(grid, r, c + 1) && isFree(grid, r + 1, c + 1)) {
                    next.add(new int[]{r, c + 1, 1});
                    next.add(new int[]{r, c, 0});
                }
                if (isFree(grid, r + 2, c)) next.add(new int[]{r + 1, c, 1});
            } else {
                if (isFree(grid, r, c + 2)) next.add(new int[]{r, c + 1, 0});
                if (isFree(grid, r + 1, c) && isFree(grid, r + 1, c + 1)) {
                    next.add(new int[]{r + 1, c, 0});
                    next.add(new int[]{r, c, 1});
                }
            }
            for (int[] t : next) {
                if (dist[t[0]][t[1]][t[2]] < 0) {
                    dist[t[0]][t[1]][t[2]] = d + 1;
                    queue.add(t);
                }
            }
        }
        return -1;
    }
}
