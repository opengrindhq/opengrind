class Solution {
    public int[] findDiagonalOrder(int[][] mat) {
        int m = mat.length, n = mat[0].length;
        int[] out = new int[m * n];
        int k = 0;
        for (int d = 0; d < m + n - 1; d++) {
            // Diagonal d holds the cells with row + column = d that lie inside the matrix.
            int top = Math.max(0, d - (n - 1));
            int bottom = Math.min(m - 1, d);
            if (d % 2 == 1) {  // odd: from the top-right end down to the bottom-left end
                for (int r = top; r <= bottom; r++) out[k++] = mat[r][d - r];
            } else {  // even: from the bottom-left end up to the top-right end
                for (int r = bottom; r >= top; r--) out[k++] = mat[r][d - r];
            }
        }
        return out;
    }
}
