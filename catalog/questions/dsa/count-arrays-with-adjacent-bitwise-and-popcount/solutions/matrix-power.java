class Solution {
    private static final long MOD = 1000000007L;

    public int countGreatArrays(int n, int m, int k) {
        int size = m + 1;
        long[][] c = new long[size + 1][size + 1];
        for (int i = 0; i <= size; i++) {
            c[i][0] = 1;
            for (int j = 1; j <= i; j++) c[i][j] = (c[i - 1][j - 1] + c[i - 1][j]) % MOD;
        }
        long[][] base = new long[size][size];
        for (int r = 0; r < size; r++)
            for (int q = 0; q < size; q++)
                base[r][q] = binom(c, r, k) * binom(c, m - r, q - k) % MOD;
        long[] ways = new long[size];
        Arrays.fill(ways, 1L);
        for (int steps = n - 1; steps > 0; steps >>= 1) {
            if ((steps & 1) == 1) ways = matVec(base, ways, size);
            base = matMul(base, base, size);
        }
        long ans = 0;
        for (int p = 0; p < size; p++) ans = (ans + binom(c, m, p) * ways[p]) % MOD;
        return (int) ans;
    }

    private static long binom(long[][] c, int a, int b) {
        return (b < 0 || b > a) ? 0 : c[a][b];
    }

    private static long[][] matMul(long[][] a, long[][] b, int size) {
        long[][] res = new long[size][size];
        for (int i = 0; i < size; i++)
            for (int mid = 0; mid < size; mid++)
                for (int j = 0; j < size; j++)
                    res[i][j] = (res[i][j] + a[i][mid] * b[mid][j]) % MOD;
        return res;
    }

    private static long[] matVec(long[][] a, long[] v, int size) {
        long[] out = new long[size];
        for (int i = 0; i < size; i++)
            for (int j = 0; j < size; j++)
                out[i] = (out[i] + a[i][j] * v[j]) % MOD;
        return out;
    }
}
