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
        // flips holds the water cells changed to reach a cell, or -1 before it is reached.
        int[][] flips = new int[n][n];
        for (int[] row : flips) Arrays.fill(row, -1);
        flips[sr][sc] = 0;
        List<int[]> queue = new ArrayList<>();
        queue.add(new int[]{sr, sc});
        // Collect the first island: every one of its cells joins the queue at 0.
        ArrayDeque<int[]> stack = new ArrayDeque<>();
        stack.push(new int[]{sr, sc});
        while (!stack.isEmpty()) {
            int[] cur = stack.pop();
            int r = cur[0], c = cur[1];
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && grid[nr][nc] == 1 && flips[nr][nc] < 0) {
                    flips[nr][nc] = 0;
                    queue.add(new int[]{nr, nc});
                    stack.push(new int[]{nr, nc});
                }
            }
        }
        // Grow outward from the whole island at once. Each water cell entered costs one flip.
        int head = 0;
        while (head < queue.size()) {
            int[] cur = queue.get(head);
            head++;
            int r = cur[0], c = cur[1];
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= n || nc < 0 || nc >= n || flips[nr][nc] >= 0) continue;
                if (grid[nr][nc] == 1) return flips[r][c];
                flips[nr][nc] = flips[r][c] + 1;
                queue.add(new int[]{nr, nc});
            }
        }
        return -1;
    }
}
