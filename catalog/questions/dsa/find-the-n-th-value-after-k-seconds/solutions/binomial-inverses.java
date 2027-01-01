class Solution {
    public int valueAfterKSeconds(int n, int k) {
        final long MOD = 1000000007L;
        long result = 1;
        for (long i = 1; i <= k; i++) {
            long places = n - 1 + i;
            // Inverse of i modulo MOD, by fast exponentiation (MOD is prime).
            long inverse = 1;
            long base = i;
            long exponent = MOD - 2;
            while (exponent > 0) {
                if ((exponent & 1) == 1) inverse = inverse * base % MOD;
                base = base * base % MOD;
                exponent >>= 1;
            }
            result = result * places % MOD * inverse % MOD;
        }
        return (int) result;
    }
}
