class Solution {
    public int countPaths(int[][] grid) {
        final long MOD = 1_000_000_007L;
        int m = grid.length, n = grid[0].length;
        int[][] cells = new int[m * n][3];
        int idx = 0;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) cells[idx++] = new int[] {grid[i][j], i, j};
        }
        Arrays.sort(cells, (a, b) -> b[0] - a[0]);
        int[][] steps = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        long[][] ways = new long[m][n];
        long total = 0;
        for (int[] c : cells) {
            int v = c[0], i = c[1], j = c[2];
            long count = 1;
            for (int[] s : steps) {
                int ni = i + s[0], nj = j + s[1];
                if (ni >= 0 && ni < m && nj >= 0 && nj < n && grid[ni][nj] > v) count += ways[ni][nj];
            }
            ways[i][j] = count % MOD;
            total = (total + ways[i][j]) % MOD;
        }
        return (int) total;
    }
}
