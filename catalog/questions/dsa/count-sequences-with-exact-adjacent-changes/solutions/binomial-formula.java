class Solution {
    public int countSequences(int length, int values, int changes) {
        final long MOD = 998244353L;
        int later = length - 1;
        if (changes > later) return 0;
        long top = 1, bottom = 1;
        for (int i = 0; i < changes; i++) {
            long free = later - i; // positions the next change can still go to
            top = top * free % MOD;
            long repeats = i + 1;
            bottom = bottom * repeats % MOD;
        }
        // Dividing by bottom, done as a multiplication because these are remainders.
        long chosen = top * power(bottom, MOD - 2, MOD) % MOD;
        long fills = values * power(values - 1, changes, MOD) % MOD;
        long total = chosen * fills % MOD;
        return (int) total;
    }

    private static long power(long base, long exp, long mod) {
        long result = 1;
        base %= mod;
        while (exp > 0) {
            if ((exp & 1) == 1) result = result * base % mod;
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }
}
