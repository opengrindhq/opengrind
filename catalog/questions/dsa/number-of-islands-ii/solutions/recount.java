class Solution {
    public int[] countIslands(int n, int m, int[][] positions) {
        boolean[][] land = new boolean[n][m];
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        int[] answers = new int[positions.length];
        for (int k = 0; k < positions.length; k++) {
            int r = positions[k][0], c = positions[k][1];
            land[r][c] = true;
            int[][] label = new int[n][m]; // every count starts from nothing
            int islands = 0;
            for (int i = 0; i < n; i++) {
                for (int j = 0; j < m; j++) {
                    if (!land[i][j] || label[i][j] != 0) continue;
                    islands++;
                    label[i][j] = islands;
                    Deque<int[]> stack = new ArrayDeque<>();
                    stack.push(new int[]{i, j});
                    while (!stack.isEmpty()) {
                        int[] cell = stack.pop();
                        int x = cell[0], y = cell[1];
                        for (int d = 0; d < 4; d++) {
                            int nx = x + dr[d], ny = y + dc[d];
                            if (nx < 0 || nx >= n || ny < 0 || ny >= m) continue;
                            if (!land[nx][ny] || label[nx][ny] != 0) continue;
                            label[nx][ny] = islands;
                            stack.push(new int[]{nx, ny});
                        }
                    }
                }
            }
            answers[k] = islands;
        }
        return answers;
    }
}
