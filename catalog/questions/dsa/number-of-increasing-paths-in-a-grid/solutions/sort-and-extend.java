class Solution {
    public int countPaths(int[][] grid) {
        final long MOD = 1_000_000_007L;
        int m = grid.length, n = grid[0].length;
        int[][] cells = new int[m * n][3];
        int idx = 0;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) cells[idx++] = new int[] {grid[i][j], i, j};
        }
        // Biggest values first, so every strictly bigger neighbour is finished before its smaller neighbour.
        Arrays.sort(cells, (p, q) -> q[0] - p[0]);
        int[][] steps = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        long[][] ways = new long[m][n]; // paths that start at each cell
        long total = 0;
        for (int[] c : cells) {
            int v = c[0], i = c[1], j = c[2];
            // Every increasing path that goes on into a bigger neighbour.
            long onward = 0;
            for (int[] s : steps) {
                int a = i + s[0], b = j + s[1];
                if (a >= 0 && a < m && b >= 0 && b < n && grid[a][b] > v) onward += ways[a][b];
            }
            // The cell alone, plus all of those.
            ways[i][j] = (1 + onward) % MOD;
            total = (total + ways[i][j]) % MOD;
        }
        return (int) total;
    }
}
