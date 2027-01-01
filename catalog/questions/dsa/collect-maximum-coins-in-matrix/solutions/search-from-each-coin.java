class Solution {
    public int maxCoins(int[][] matrix) {
        int m = matrix.length, n = matrix[0].length;
        List<int[]> coins = new ArrayList<>();
        for (int r = 0; r < m; r++)
            for (int c = 0; c < n; c++)
                if (matrix[r][c] != 0) coins.add(new int[]{r, c});
        int[] dy = {1, -1, 0, 0};
        int[] dx = {0, 0, 1, -1};
        int count = 0;
        for (int[] start : coins) {
            int r = start[0], c = start[1];
            // Search outward through joined coins from this one until some coin lies on the edge.
            boolean[][] seen = new boolean[m][n];
            seen[r][c] = true;
            ArrayDeque<int[]> queue = new ArrayDeque<>();
            queue.add(new int[]{r, c});
            while (!queue.isEmpty()) {
                int[] coin = queue.poll();
                int y = coin[0], x = coin[1];
                if (y == 0 || x == 0 || y == m - 1 || x == n - 1) {
                    count++;
                    break;
                }
                for (int k = 0; k < 4; k++) {
                    int ny = y + dy[k], nx = x + dx[k];
                    if (matrix[ny][nx] != 0 && !seen[ny][nx]) {
                        seen[ny][nx] = true;
                        queue.add(new int[]{ny, nx});
                    }
                }
            }
        }
        return count;
    }
}
