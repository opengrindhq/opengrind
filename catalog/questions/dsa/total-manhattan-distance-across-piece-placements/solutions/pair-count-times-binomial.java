class Solution {
    public int distanceSum(int m, int n, int k) {
        final long mod = 1_000_000_007L;
        long bigM = m, bigN = n;
        long cells = bigM * bigN;
        long ordered = bigN * bigN * (bigM * (bigM * bigM - 1) / 3) + bigM * bigM * (bigN * (bigN * bigN - 1) / 3);
        long pairTotal = ordered / 2;

        long num = 1, den = 1;
        for (long i = 0; i < (long) k - 2; i++) {
            num = num * ((cells - 2 - i) % mod) % mod;
            den = den * (i + 1) % mod;
        }
        long inv = 1, base = den, e = mod - 2;
        while (e > 0) {
            if ((e & 1) == 1) inv = inv * base % mod;
            base = base * base % mod;
            e >>= 1;
        }
        long ways = num * inv % mod;
        return (int) (pairTotal % mod * ways % mod);
    }
}
