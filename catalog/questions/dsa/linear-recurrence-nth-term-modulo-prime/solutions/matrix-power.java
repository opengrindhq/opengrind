class Solution {
    private static final long MOD = 1000000007L;

    private long[][] mul(long[][] x, long[][] y) {
        long[][] r = new long[2][2];
        for (int i = 0; i < 2; i++)
            for (int j = 0; j < 2; j++)
                r[i][j] = (x[i][0] * y[0][j] + x[i][1] * y[1][j]) % MOD;
        return r;
    }

    public int nthTerm(int n) {
        long[][] result = {{1, 0}, {0, 1}};
        long[][] base = {{2, 3}, {1, 0}};
        long e = n - 1;
        while (e > 0) {
            if (e % 2 == 1) result = mul(result, base);
            base = mul(base, base);
            e /= 2;
        }
        return (int) ((result[0][0] + result[0][1]) % MOD);
    }
}
