class Solution {
    public int shortestPathToFood(char[][] grid) {
        int m = grid.length, n = grid[0].length;
        int[][] dist = new int[m][n];
        for (int[] row : dist) java.util.Arrays.fill(row, -1);
        ArrayDeque<int[]> line = new ArrayDeque<>();
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == '*') {
                    dist[r][c] = 0;
                    line.add(new int[]{r, c});
                }
            }
        }
        int[][] dirs = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        while (!line.isEmpty()) {
            int[] cur = line.poll();
            int r = cur[0], c = cur[1];
            if (grid[r][c] == '#') return dist[r][c];
            for (int[] d : dirs) {
                int nr = r + d[0], nc = c + d[1];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && dist[nr][nc] == -1 && grid[nr][nc] != 'X') {
                    dist[nr][nc] = dist[r][c] + 1;
                    line.add(new int[]{nr, nc});
                }
            }
        }
        return -1;
    }
}
