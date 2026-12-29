class Solution {
    public int numberOfWays(int startPos, int endPos, int k) {
        final long MOD = 1_000_000_007L;
        int gap = Math.abs(endPos - startPos);
        if (gap > k || (k - gap) % 2 != 0) return 0;
        // Steps towards the end: their count minus the steps away from the end equals the gap.
        int towards = (k + gap) / 2;
        long num = 1, den = 1;
        for (int i = 0; i < towards; i++) {
            int slots = k - i;  // steps still free for this one
            num = num * slots % MOD;
            den = den * (i + 1) % MOD;
        }
        return (int) (num * power(den, MOD - 2, MOD) % MOD);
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
