class Solution {
    public int diagonalSum(int[][] mat) {
        int n = mat.length;
        int total = 0;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                int value = mat[r][c];
                boolean onFirst = r == c;
                boolean onSecond = r + c == n - 1;
                // One test for both diagonals, so a cell on both is still added once.
                if (onFirst || onSecond) {
                    total += value;
                }
            }
        }
        return total;
    }
}
