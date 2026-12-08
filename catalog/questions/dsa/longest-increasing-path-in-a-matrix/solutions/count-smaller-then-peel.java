class Solution {
    public int longestIncreasingPath(int[][] matrix) {
        int m = matrix.length, n = matrix[0].length;
        int[][] dirs = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        // pending[i][j] counts the smaller neighbours that are not yet done with cell (i, j).
        int[][] pending = new int[m][n];
        // length[i][j] is the longest path that ends at (i, j), counting the cell itself.
        int[][] length = new int[m][n];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++) {
                length[i][j] = 1;
                for (int[] d : dirs) {
                    int a = i + d[0], b = j + d[1];
                    if (a >= 0 && a < m && b >= 0 && b < n && matrix[a][b] < matrix[i][j]) pending[i][j]++;
                }
                if (pending[i][j] == 0) queue.add(new int[]{i, j});
            }
        int best = 1;
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            int i = cur[0], j = cur[1];
            best = Math.max(best, length[i][j]);
            for (int[] d : dirs) {
                int a = i + d[0], b = j + d[1];
                if (a >= 0 && a < m && b >= 0 && b < n && matrix[a][b] > matrix[i][j]) {
                    length[a][b] = Math.max(length[a][b], length[i][j] + 1);
                    if (--pending[a][b] == 0) queue.add(new int[]{a, b});
                }
            }
        }
        return best;
    }
}
