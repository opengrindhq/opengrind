class Solution {
    public int shortestPathToFood(char[][] grid) {
        int m = grid.length, n = grid[0].length;
        int[][] dist = new int[m][n];
        for (int[] row : dist) java.util.Arrays.fill(row, -1);
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == '*') {
                    dist[r][c] = 0;
                    queue.add(new int[]{r, c});
                }
            }
        }
        int[][] dirs = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            int r = cur[0], c = cur[1];
            int steps = dist[r][c];
            if (grid[r][c] == '#') return steps;
            int nextSteps = steps + 1;
            for (int[] d : dirs) {
                int nr = r + d[0], nc = c + d[1];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && dist[nr][nc] == -1 && grid[nr][nc] != 'X') {
                    dist[nr][nc] = nextSteps;
                    queue.add(new int[]{nr, nc});
                }
            }
        }
        return -1;
    }
}
