class Solution {
    public int countGoodNumbers(long n) {
        long mod = 1_000_000_007L;
        // Even positions are 0, 2, 4, ...; there are (n + 1) / 2 of them.
        long evenPositions = (n + 1) / 2;
        long oddPositions = n / 2;
        return (int) (power(5, evenPositions, mod) * power(4, oddPositions, mod) % mod);
    }

    private long power(long base, long exp, long mod) {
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
