class Solution {
    public boolean satisfiesConditions(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                int value = grid[i][j];
                if (i + 1 < m) {
                    int below = grid[i + 1][j];
                    if (value != below) return false;
                }
                if (j + 1 < n) {
                    int right = grid[i][j + 1];
                    if (value == right) return false;
                }
            }
        }
        return true;
    }
}
