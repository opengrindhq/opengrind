class Solution {
    public int minNonZeroProduct(int p) {
        final long MOD = 1_000_000_007L;
        long largest = (1L << p) - 1;
        long pairs = (1L << (p - 1)) - 1;
        long base = (largest - 1) % MOD, result = 1;
        for (long e = pairs; e > 0; e >>= 1) {
            if ((e & 1) == 1) result = result * base % MOD;
            base = base * base % MOD;
        }
        return (int) (largest % MOD * result % MOD);
    }
}
