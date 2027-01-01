class Solution {
    public int[] waveOrder(int[][] grid) {
        int n = grid.length, m = grid[0].length;
        int[] out = new int[n * m];
        int size = 0;
        for (int i = 0; i < n; i++) {
            int start = size; // where this row's values begin in out
            for (int j = 0; j < m; j++) {
                int value = grid[i][j];
                int at = i % 2 == 0 ? size : start;
                System.arraycopy(out, at, out, at + 1, size - at);
                out[at] = value;
                size++;
            }
        }
        return out;
    }
}
