class Solution {
    public boolean checkXMatrix(int[][] grid) {
        int n = grid.length;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                int value = grid[i][j];
                boolean onFirst = i == j;
                boolean onSecond = i + j == n - 1;
                boolean onDiagonal = onFirst || onSecond;
                if (onDiagonal && value == 0) return false;
                if (!onDiagonal && value != 0) return false;
            }
        }
        return true;
    }
}
