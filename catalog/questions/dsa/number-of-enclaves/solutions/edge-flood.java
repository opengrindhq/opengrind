class Solution {
    public int numEnclaves(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        boolean[][] reached = new boolean[m][n];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                boolean onEdge = i == 0 || i == m - 1 || j == 0 || j == n - 1;
                if (onEdge && grid[i][j] == 1) {
                    reached[i][j] = true;
                    queue.add(new int[] {i, j});
                }
            }
        }
        int[][] steps = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        while (!queue.isEmpty()) {
            int[] cell = queue.poll();
            for (int[] step : steps) {
                int a = cell[0] + step[0], b = cell[1] + step[1];
                if (a >= 0 && a < m && b >= 0 && b < n && grid[a][b] == 1 && !reached[a][b]) {
                    reached[a][b] = true;
                    queue.add(new int[] {a, b});
                }
            }
        }
        int count = 0;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if (grid[i][j] == 1 && !reached[i][j]) count++;
            }
        }
        return count;
    }
}
