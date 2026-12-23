class Solution {
    public int numEnclaves(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        List<int[]> land = new ArrayList<>();
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1) land.add(new int[] {r, c});
            }
        }
        int[][] steps = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        int count = 0;
        for (int[] start : land) {
            int r = start[0], c = start[1];
            // Search outward through land from this cell until some land cell lies on the edge.
            boolean[][] seen = new boolean[m][n];
            seen[r][c] = true;
            ArrayDeque<int[]> queue = new ArrayDeque<>();
            queue.add(new int[] {r, c});
            boolean escaped = false;
            while (!queue.isEmpty()) {
                int[] cell = queue.poll();
                int y = cell[0], x = cell[1];
                if (y == 0 || y == m - 1 || x == 0 || x == n - 1) {
                    escaped = true;
                    break;
                }
                for (int[] step : steps) {
                    int ny = y + step[0], nx = x + step[1];
                    if (grid[ny][nx] == 1 && !seen[ny][nx]) {
                        seen[ny][nx] = true;
                        queue.add(new int[] {ny, nx});
                    }
                }
            }
            if (!escaped) count++;
        }
        return count;
    }
}
