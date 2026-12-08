class Solution {
    public int countEdgeDeletions(int n, int k, int m) {
        long mod = m;
        long[][] binom = new long[n + 1][n + 1];
        for (int i = 0; i <= n; i++) {
            binom[i][0] = 1 % mod;
            for (int j = 1; j <= i; j++) {
                binom[i][j] = (binom[i - 1][j - 1] + binom[i - 1][j]) % mod;
            }
        }
        long[] graphs = new long[n + 1];
        for (int s = 0; s <= n; s++) {
            graphs[s] = powMod(2, (long) s * (s - 1) / 2, mod);
        }
        long[] conn = new long[n + 1];
        for (int s = 1; s <= n; s++) {
            long total = graphs[s];
            for (int t = 1; t < s; t++) {
                long term = binom[s - 1][t - 1] * conn[t] % mod * graphs[s - t] % mod;
                total = (total - term + mod) % mod;
            }
            conn[s] = total;
        }
        long[][] ways = new long[n + 1][k + 1];
        ways[0][0] = 1 % mod;
        for (int size = 1; size <= n; size++) {
            for (int comps = 1; comps <= Math.min(k, size); comps++) {
                long total = 0;
                for (int s = 1; s <= size; s++) {
                    long term = binom[size - 1][s - 1] * conn[s] % mod * ways[size - s][comps - 1] % mod;
                    total = (total + term) % mod;
                }
                ways[size][comps] = total;
            }
        }
        long answer = ways[n][k];
        if (k == 1) {
            answer = (answer - 1 + mod) % mod;
        }
        return (int) answer;
    }

    private static long powMod(long base, long exp, long mod) {
        long result = 1 % mod;
        base %= mod;
        while (exp > 0) {
            if ((exp & 1) == 1) {
                result = result * base % mod;
            }
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }
}
