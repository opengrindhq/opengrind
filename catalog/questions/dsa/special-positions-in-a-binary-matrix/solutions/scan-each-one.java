class Solution {
    // Read along row i, then down column j, for a 1 other than this one.
    private boolean isSpecial(int[][] mat, int i, int j) {
        for (int c = 0; c < mat[0].length; c++)
            if (c != j && mat[i][c] == 1) return false;
        for (int r = 0; r < mat.length; r++)
            if (r != i && mat[r][j] == 1) return false;
        return true;
    }

    public int numSpecial(int[][] mat) {
        int m = mat.length, n = mat[0].length;
        int count = 0;
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (mat[i][j] == 1 && isSpecial(mat, i, j)) count++;
        return count;
    }
}
