class Solution {
    private long product(long a, long b) {
        final long MOD = 1000000007L;
        if (b == 0) return 0;
        long rest = product(a * 2 % MOD, b >> 1);
        return (b & 1) == 1 ? (rest + a) % MOD : rest;
    }

    public int multiplyMod(int m, int n) {
        return (int) product(m % 1000000007L, n);
    }
}
