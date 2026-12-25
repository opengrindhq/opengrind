class Solution {
    public int minimumObstacles(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        int cells = rows * cols;
        int[] cost = new int[cells];
        Arrays.fill(cost, Integer.MAX_VALUE);
        cost[0] = 0;
        boolean[] done = new boolean[cells];
        int[][] dirs = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        for (int turn = 1; turn <= cells; turn++) {
            // Find the unfinished cell that is cheapest to reach, by looking at every cell.
            int best = Integer.MAX_VALUE, at = -1;
            for (int i = 0; i < cells; i++) {
                if (!done[i] && cost[i] < best) {
                    best = cost[i];
                    at = i;
                }
            }
            if (at == -1) break;
            done[at] = true;
            int r = at / cols, c = at % cols;
            for (int[] d : dirs) {
                int nr = r + d[0], nc = c + d[1];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                int nxt = nr * cols + nc;
                if (!done[nxt] && best + grid[nr][nc] < cost[nxt]) cost[nxt] = best + grid[nr][nc];
            }
        }
        return cost[cells - 1];
    }
}
