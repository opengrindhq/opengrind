class Solution {
    public int[] waveOrder(int[][] grid) {
        int n = grid.length, last = grid[0].length - 1;
        int[] out = new int[n * (last + 1)];
        int size = 0;
        for (int i = 0; i < n; i++) {
            for (int t = 0; t <= last; t++) {
                // t counts the cells read in this row; j is the column to read.
                int j = i % 2 == 0 ? t : last - t;
                out[size++] = grid[i][j];
            }
        }
        return out;
    }
}
