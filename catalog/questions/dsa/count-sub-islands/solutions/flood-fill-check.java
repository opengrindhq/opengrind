class Solution {
    public int countSubIslands(int[][] grid1, int[][] grid2) {
        int m = grid2.length, n = grid2[0].length;
        boolean[][] seen = new boolean[m][n];
        int count = 0;
        int[] dy = {1, -1, 0, 0};
        int[] dx = {0, 0, 1, -1};
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                boolean fresh = grid2[r][c] == 1 && !seen[r][c];
                if (!fresh) continue;
                // Walk the whole island with an explicit stack, so long islands don't exhaust the call stack.
                boolean isSub = true;
                seen[r][c] = true;
                Deque<int[]> stack = new ArrayDeque<>();
                stack.push(new int[] {r, c});
                while (!stack.isEmpty()) {
                    int[] cell = stack.pop();
                    int y = cell[0], x = cell[1];
                    if (grid1[y][x] == 0) isSub = false;  // keep walking: the rest of the island still has to be marked
                    for (int k = 0; k < 4; k++) {
                        int ny = y + dy[k], nx = x + dx[k];
                        if (ny >= 0 && ny < m && nx >= 0 && nx < n && grid2[ny][nx] == 1 && !seen[ny][nx]) {
                            seen[ny][nx] = true;
                            stack.push(new int[] {ny, nx});
                        }
                    }
                }
                if (isSub) count++;
            }
        }
        return count;
    }
}
