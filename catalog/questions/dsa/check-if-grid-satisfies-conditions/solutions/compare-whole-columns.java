class Solution {
    public boolean satisfiesConditions(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        for (int j = 0; j < n; j++) {
            for (int i = 0; i < m; i++) {
                int value = grid[i][j];
                for (int k = i + 1; k < m; k++) {
                    if (value != grid[k][j]) return false;
                }
                if (j + 1 < n && value == grid[i][j + 1]) return false;
            }
        }
        return true;
    }
}
