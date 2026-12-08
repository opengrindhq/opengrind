class Solution {
    private static final long MOD = 1_000_000_007L;

    public int countTilings(long n) {
        long[][] result = {{1, 0}, {0, 1}};
        long[][] base = {{1, 1}, {1, 0}};
        while (n > 0) {
            if ((n & 1) == 1) {
                result = multiply(result, base);
            }
            base = multiply(base, base);
            n >>= 1;
        }
        return (int) result[0][0];
    }

    private long[][] multiply(long[][] x, long[][] y) {
        long[][] z = new long[2][2];
        for (int i = 0; i < 2; i++) {
            for (int j = 0; j < 2; j++) {
                for (int k = 0; k < 2; k++) {
                    z[i][j] = (z[i][j] + x[i][k] * y[k][j]) % MOD;
                }
            }
        }
        return z;
    }
}
