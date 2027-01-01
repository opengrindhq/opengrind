class Solution {
    public int maxCoins(int[][] matrix) {
        int m = matrix.length, n = matrix[0].length;
        boolean[][] seen = new boolean[m][n];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        // Every coin on the edge can be collected first, so all of them start in the queue.
        for (int r = 0; r < m; r++)
            for (int c = 0; c < n; c++)
                if (matrix[r][c] == 1 && (r == 0 || c == 0 || r == m - 1 || c == n - 1)) {
                    seen[r][c] = true;
                    queue.add(new int[]{r, c});
                }
        int[] dy = {1, -1, 0, 0};
        int[] dx = {0, 0, 1, -1};
        int count = 0;
        while (!queue.isEmpty()) {
            int[] coin = queue.poll();
            int y = coin[0], x = coin[1];
            count++;
            // Coins on its four sides that aren't collected yet can be collected now.
            for (int k = 0; k < 4; k++) {
                int ny = y + dy[k], nx = x + dx[k];
                if (ny >= 0 && ny < m && nx >= 0 && nx < n && matrix[ny][nx] == 1 && !seen[ny][nx]) {
                    seen[ny][nx] = true;
                    queue.add(new int[]{ny, nx});
                }
            }
        }
        return count;
    }
}
