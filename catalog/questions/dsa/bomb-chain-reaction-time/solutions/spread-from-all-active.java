class Solution {
    public int detonationTime(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        boolean[][] seen = new boolean[rows][cols];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        int bombs = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] != 0) bombs++;
                if (grid[r][c] == 2) {
                    seen[r][c] = true;
                    queue.add(new int[]{r, c, 1});
                }
            }
        }
        if (bombs == 0) return 0;
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        int last = 0, exploded = 0;
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            exploded++;
            last = cur[2];
            for (int k = 0; k < 4; k++) {
                int nr = cur[0] + dr[k], nc = cur[1] + dc[k];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc] && grid[nr][nc] == 1) {
                    seen[nr][nc] = true;
                    queue.add(new int[]{nr, nc, cur[2] + 1});
                }
            }
        }
        return exploded == bombs ? last : -1;
    }
}
