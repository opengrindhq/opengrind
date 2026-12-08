class Solution {
    private static final long MOD = 1_000_000_007L;

    private static long modPow(long base, long exp) {
        long result = 1;
        base %= MOD;
        while (exp > 0) {
            if ((exp & 1) == 1) result = result * base % MOD;
            base = base * base % MOD;
            exp >>= 1;
        }
        return result;
    }

    public int countGoodArrays(int n, int m, int k) {
        long top = 1, bottom = 1;
        for (int i = 2; i < n; i++) top = top * i % MOD;
        for (int i = 2; i <= k; i++) bottom = bottom * i % MOD;
        for (int i = 2; i <= n - 1 - k; i++) bottom = bottom * i % MOD;
        long ways = top * modPow(bottom, MOD - 2) % MOD;
        long answer = ways * m % MOD * modPow(m - 1, n - 1 - k) % MOD;
        return (int) answer;
    }
}
