class Solution {
    public int[] waveOrder(int[][] grid) {
        int n = grid.length, m = grid[0].length;
        int[] out = new int[n * m];
        int k = 0;
        for (int i = 0; i < n; i++) {
            for (int t = 0; t < m; t++) {
                int j = i % 2 == 0 ? t : m - 1 - t;
                out[k++] = grid[i][j];
            }
        }
        return out;
    }
}
