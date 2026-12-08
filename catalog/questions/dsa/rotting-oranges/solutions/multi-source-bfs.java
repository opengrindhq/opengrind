class Solution {
    public int orangesRotting(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        int[][] g = new int[rows][cols];
        Deque<int[]> queue = new ArrayDeque<>();
        int fresh = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                g[r][c] = grid[r][c];
                if (g[r][c] == 2) queue.add(new int[]{r, c, 0});
                else if (g[r][c] == 1) fresh++;
            }
        }
        int minutes = 0;
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            minutes = Math.max(minutes, cur[2]);
            for (int d = 0; d < 4; d++) {
                int nr = cur[0] + dr[d], nc = cur[1] + dc[d];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && g[nr][nc] == 1) {
                    g[nr][nc] = 2;
                    fresh--;
                    queue.add(new int[]{nr, nc, cur[2] + 1});
                }
            }
        }
        return fresh == 0 ? minutes : -1;
    }
}
