class Solution {
    public int minimumObstacles(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        int[][] cost = new int[rows][cols];
        for (int[] row : cost) Arrays.fill(row, Integer.MAX_VALUE);
        cost[0][0] = 0;
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        queue.addLast(new int[]{0, 0, 0}); // walls knocked down so far, row, column
        int[][] dirs = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        while (!queue.isEmpty()) {
            int[] at = queue.pollFirst();
            int walls = at[0], r = at[1], c = at[2];
            for (int[] d : dirs) {
                int nr = r + d[0], nc = c + d[1];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                int step = grid[nr][nc];
                if (walls + step < cost[nr][nc]) {
                    cost[nr][nc] = walls + step;
                    // Open ground costs nothing, so it goes to the front; a wall costs one, so it waits at the back.
                    if (step == 0) queue.addFirst(new int[]{walls + step, nr, nc});
                    else queue.addLast(new int[]{walls + step, nr, nc});
                }
            }
        }
        return cost[rows - 1][cols - 1];
    }
}
