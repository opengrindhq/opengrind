class Solution {
    public int[][] construct2DArray(int[] original, int m, int n) {
        if (original.length != (long) m * n) {
            return new int[0][0];
        }
        int[][] grid = new int[m][n];
        for (int i = 0; i < m; i++) {
            int start = i * n;
            int end = start + n;
            for (int k = start; k < end; k++) {
                grid[i][k - start] = original[k];
            }
        }
        return grid;
    }
}
