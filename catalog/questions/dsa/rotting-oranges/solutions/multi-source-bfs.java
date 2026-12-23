class Solution {
    public int orangesRotting(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        int[][] tray = new int[rows][cols];
        Deque<int[]> queue = new ArrayDeque<>();
        int fresh = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                tray[r][c] = grid[r][c];
                if (tray[r][c] == 2) queue.add(new int[]{r, c, 0});
                else if (tray[r][c] == 1) fresh++;
            }
        }
        int minutes = 0;
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            int r = cur[0], c = cur[1], t = cur[2];
            int nt = t + 1;
            minutes = Math.max(minutes, t);
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && tray[nr][nc] == 1) {
                    tray[nr][nc] = 2;
                    fresh--;
                    queue.add(new int[]{nr, nc, nt});
                }
            }
        }
        return fresh == 0 ? minutes : -1;
    }
}
