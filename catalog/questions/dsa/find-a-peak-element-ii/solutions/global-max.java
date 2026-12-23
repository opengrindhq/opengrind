class Solution {
    public int[] findPeakGrid(int[][] mat) {
        int m = mat.length;
        int n = mat[0].length;
        int bestRow = 0;
        int bestCol = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (mat[r][c] > mat[bestRow][bestCol]) {
                    bestRow = r;
                    bestCol = c;
                }
            }
        }
        return new int[]{bestRow, bestCol};
    }
}
