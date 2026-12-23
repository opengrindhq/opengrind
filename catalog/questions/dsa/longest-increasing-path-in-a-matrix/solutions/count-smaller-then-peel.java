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
            List<int[]> larger = new ArrayList<>();
            for (int[] d : dirs) {
                int a = i + d[0], b = j + d[1];
                if (a >= 0 && a < m && b >= 0 && b < n && matrix[a][b] > matrix[i][j]) larger.add(new int[]{a, b});
            }
            int offer = length[i][j] + 1;
            for (int[] next : larger) {
                int a = next[0], b = next[1];
                int had = length[a][b];
                length[a][b] = Math.max(had, offer);
                pending[a][b]--;
                if (pending[a][b] == 0) queue.add(new int[]{a, b});
            }
        }
        return best;
    }
}
