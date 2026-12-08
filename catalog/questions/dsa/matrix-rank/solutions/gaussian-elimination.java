class Solution {
    public int matrixRank(int[][] matrix) {
        return Math.max(rankMod(matrix, 1000000007L), rankMod(matrix, 998244353L));
    }

    private static long modPow(long b, long e, long m) {
        long result = 1;
        b %= m;
        while (e > 0) {
            if ((e & 1) == 1) result = result * b % m;
            b = b * b % m;
            e >>= 1;
        }
        return result;
    }

    private static int rankMod(int[][] matrix, long P) {
        int n = matrix.length, m = matrix[0].length;
        long[][] a = new long[n][m];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                a[i][j] = ((matrix[i][j] % P) + P) % P;
        int rank = 0;
        for (int col = 0; col < m && rank < n; col++) {
            int pivot = -1;
            for (int r = rank; r < n; r++)
                if (a[r][col] != 0) { pivot = r; break; }
            if (pivot < 0) continue;
            long[] tmp = a[rank];
            a[rank] = a[pivot];
            a[pivot] = tmp;
            long inv = modPow(a[rank][col], P - 2, P);
            for (int r = rank + 1; r < n; r++) {
                if (a[r][col] == 0) continue;
                long f = a[r][col] * inv % P;
                for (int c = col; c < m; c++)
                    a[r][c] = ((a[r][c] - f * a[rank][c]) % P + P) % P;
            }
            rank++;
        }
        return rank;
    }
}
