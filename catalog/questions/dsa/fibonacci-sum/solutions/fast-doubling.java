class Solution {
    private static final long MOD = 1000000007L;

    private static long[] fibPair(long k) {
        long a = 0, b = 1;
        for (int i = 31; i >= 0; i--) {
            long c = a * ((2 * b - a + MOD) % MOD) % MOD;
            long d = (a * a + b * b) % MOD;
            if (((k >> i) & 1L) == 1L) {
                a = d;
                b = (c + d) % MOD;
            } else {
                a = c;
                b = d;
            }
        }
        return new long[] {a, b};
    }

    public int fibRangeSum(int n, int m) {
        long fibM2 = fibPair(m + 1L)[1];
        long fibN1 = fibPair(n)[1];
        return (int) (((fibM2 - fibN1) % MOD + MOD) % MOD);
    }
}
