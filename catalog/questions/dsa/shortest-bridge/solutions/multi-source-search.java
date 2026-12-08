class Solution {
    public int shortestBridge(int[][] grid) {
        int n = grid.length;
        int[][] dirs = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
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
        // Collect the first island; every one of its cells starts the search at distance zero.
        boolean[][] seen = new boolean[n][n];
        ArrayDeque<int[]> stack = new ArrayDeque<>();
        ArrayDeque<int[]> front = new ArrayDeque<>();
        stack.push(new int[]{sr, sc});
        seen[sr][sc] = true;
        while (!stack.isEmpty()) {
            int[] cur = stack.pop();
            front.add(new int[]{cur[0], cur[1], 0});
            for (int[] d : dirs) {
                int nr = cur[0] + d[0], nc = cur[1] + d[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && !seen[nr][nc] && grid[nr][nc] == 1) {
                    seen[nr][nc] = true;
                    stack.push(new int[]{nr, nc});
                }
            }
        }
        while (!front.isEmpty()) {
            int[] cur = front.poll();
            for (int[] d : dirs) {
                int nr = cur[0] + d[0], nc = cur[1] + d[1];
                if (nr < 0 || nr >= n || nc < 0 || nc >= n || seen[nr][nc]) continue;
                if (grid[nr][nc] == 1) return cur[2];
                seen[nr][nc] = true;
                front.add(new int[]{nr, nc, cur[2] + 1});
            }
        }
        return -1;
    }
}
