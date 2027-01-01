class Solution {
    public boolean checkXMatrix(int[][] grid) {
        int n = grid.length;
        // marked holds 1 where the X needs a non-zero value, and 0 where it needs a zero.
        int[][] marked = new int[n][n];
        for (int i = 0; i < n; i++) {
            int mirror = n - 1 - i;
            marked[i][i] = 1;
            marked[i][mirror] = 1;
        }
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                int filled = grid[i][j] != 0 ? 1 : 0;
                int wanted = marked[i][j];
                if (filled != wanted) return false;
            }
        }
        return true;
    }
}
