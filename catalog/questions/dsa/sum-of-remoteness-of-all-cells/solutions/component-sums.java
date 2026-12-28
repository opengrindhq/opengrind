class Solution {
    public long sumRemoteness(int[][] grid) {
        int n = grid.length;
        long total = 0;
        for (int[] row : grid)
            for (int v : row)
                if (v != -1) total += v;
        boolean[][] seen = new boolean[n][n];
        int[] dx = {1, -1, 0, 0};
        int[] dy = {0, 0, 1, -1};
        long answer = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (grid[i][j] == -1 || seen[i][j]) continue;
                seen[i][j] = true;
                Deque<int[]> stack = new ArrayDeque<>();
                stack.push(new int[]{i, j});
                long size = 0, part = 0;
                while (!stack.isEmpty()) {
                    int[] cur = stack.pop();
                    size++;
                    part += grid[cur[0]][cur[1]];
                    for (int d = 0; d < 4; d++) {
                        int nx = cur[0] + dx[d], ny = cur[1] + dy[d];
                        if (nx >= 0 && nx < n && ny >= 0 && ny < n && grid[nx][ny] != -1 && !seen[nx][ny]) {
                            seen[nx][ny] = true;
                            stack.push(new int[]{nx, ny});
                        }
                    }
                }
                long outside = total - part; // what each cell of this group can't reach
                long adds = size * outside;
                answer += adds;
            }
        }
        return answer;
    }
}
