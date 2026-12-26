class Solution {
    public int numSpecial(int[][] mat) {
        int m = mat.length, n = mat[0].length;
        int[] rowOnes = new int[m];
        int[] colOnes = new int[n];
        // First pass: each 1 adds one to its row's count and one to its column's.
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++) {
                rowOnes[i] += mat[i][j];
                colOnes[j] += mat[i][j];
            }
        // Second pass: a 1 is special when both of its counts are only itself.
        int count = 0;
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (mat[i][j] == 1) {
                    int inRow = rowOnes[i], inCol = colOnes[j];
                    if (inRow == 1 && inCol == 1) count++;
                }
        return count;
    }
}
