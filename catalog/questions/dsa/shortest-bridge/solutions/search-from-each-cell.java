class Solution {
    public int shortestBridge(int[][] grid) {
        int n = grid.length;
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        int sr = -1, sc = -1;
        for (int r = 0; r < n && sr < 0; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1) {
                    sr = r;
                    sc = c;
                    break;
                }
            }
        }
        // Collect the first island.
        boolean[][] mine = new boolean[n][n];
        mine[sr][sc] = true;
        List<int[]> island = new ArrayList<>();
        island.add(new int[]{sr, sc});
        ArrayDeque<int[]> stack = new ArrayDeque<>();
        stack.push(new int[]{sr, sc});
        while (!stack.isEmpty()) {
            int[] cur = stack.pop();
            int r = cur[0], c = cur[1];
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && grid[nr][nc] == 1 && !mine[nr][nc]) {
                    mine[nr][nc] = true;
                    island.add(new int[]{nr, nc});
                    stack.push(new int[]{nr, nc});
                }
            }
        }
        int best = -1;
        for (int[] origin : island) {
            // A separate search from this one cell, through water only, stopping at the first step onto the other island.
            boolean[][] seen = new boolean[n][n];
            seen[origin[0]][origin[1]] = true;
            ArrayDeque<int[]> queue = new ArrayDeque<>();
            queue.add(new int[]{origin[0], origin[1], 0});
            int found = -1;
            while (!queue.isEmpty() && found < 0) {
                int[] cur = queue.poll();
                int r = cur[0], c = cur[1], flips = cur[2];
                for (int k = 0; k < 4; k++) {
                    int nr = r + dr[k], nc = c + dc[k];
                    if (nr < 0 || nr >= n || nc < 0 || nc >= n || mine[nr][nc] || seen[nr][nc]) continue;
                    if (grid[nr][nc] == 1) {
                        found = flips;
                        break;
                    }
                    seen[nr][nc] = true;
                    queue.add(new int[]{nr, nc, flips + 1});
                }
            }
            if (found >= 0 && (best < 0 || found < best)) best = found;
        }
        return best;
    }
}
