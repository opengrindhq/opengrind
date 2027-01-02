class Solution {
    public int[][] kroneckerProduct(int[][] a, int[][] b) {
        int n = a.length, m = a[0].length;
        int p = b.length, q = b[0].length;
        int[][] c = new int[n * p][m * q];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++) {
                // The block for a[i][j] starts below i blocks and to the right of j blocks.
                int top = i * p, left = j * q;
                for (int k = 0; k < p; k++)
                    for (int l = 0; l < q; l++)
                        c[top + k][left + l] = a[i][j] * b[k][l];
            }
        return c;
    }
}
