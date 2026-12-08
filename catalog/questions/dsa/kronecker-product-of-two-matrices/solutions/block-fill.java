class Solution {
    public int[][] kroneckerProduct(int[][] a, int[][] b) {
        int n = a.length, m = a[0].length;
        int p = b.length, q = b[0].length;
        int[][] c = new int[n * p][m * q];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                for (int k = 0; k < p; k++)
                    for (int l = 0; l < q; l++)
                        c[i * p + k][j * q + l] = a[i][j] * b[k][l];
        return c;
    }
}
