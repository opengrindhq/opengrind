class Solution {
    public boolean findSafeWalk(int[][] grid, int health) {
        int m = grid.length, n = grid[0].length;
        int[][] best = new int[m][n];
        for (int[] row : best) Arrays.fill(row, Integer.MAX_VALUE);
        best[0][0] = grid[0][0];
        ArrayDeque<int[]> deque = new ArrayDeque<>();
        deque.addLast(new int[] {0, 0});
        int[] di = {1, -1, 0, 0};
        int[] dj = {0, 0, 1, -1};
        while (!deque.isEmpty()) {
            int[] cell = deque.pollFirst();
            int i = cell[0], j = cell[1];
            for (int k = 0; k < 4; k++) {
                int a = i + di[k], b = j + dj[k];
                if (a < 0 || a >= m || b < 0 || b >= n) continue;
                int cost = best[i][j] + grid[a][b];
                if (cost < best[a][b]) {
                    best[a][b] = cost;
                    if (grid[a][b] == 0) deque.addFirst(new int[] {a, b});
                    else deque.addLast(new int[] {a, b});
                }
            }
        }
        return best[m - 1][n - 1] < health;
    }
}
