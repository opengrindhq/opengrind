class Solution {
    public int countTilings(int n) {
        final long MOD = 1000000007L;
        long[] f = new long[Math.max(n, 2) + 1];
        f[0] = 1;
        f[1] = 1;
        f[2] = 2;
        for (int i = 3; i <= n; i++) {
            f[i] = (f[i - 1] + f[i - 2] + 2 * f[i - 3]) % MOD;
        }
        return (int) f[n];
    }
}
