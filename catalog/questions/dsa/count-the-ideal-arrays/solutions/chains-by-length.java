class Solution {
    public int idealArrays(int n, int maxValue) {
        final long MOD = 1000000007L;
        // A chain of levels + 1 values needs 2^levels <= maxValue.
        int levels = 0;
        while ((1L << (levels + 1)) <= maxValue) levels++;
        // row[k] = C(n - 1, k), built with Pascal's rule.
        long[] row = new long[levels + 1];
        row[0] = 1;
        for (int i = 0; i < n - 1; i++) {
            for (int k = levels; k >= 1; k--) row[k] = (row[k] + row[k - 1]) % MOD;
        }
        // chains[v]: rising divisor chains of the current length that end at v.
        long[] chains = new long[maxValue + 1];
        Arrays.fill(chains, 1);
        chains[0] = 0;
        long total = 0;
        for (int k = 0; k <= levels && k <= n - 1; k++) {
            long sum = 0;
            for (int v = 1; v <= maxValue; v++) sum += chains[v];
            total = (total + row[k] * (sum % MOD)) % MOD;
            long[] next = new long[maxValue + 1];
            for (int d = 1; d <= maxValue; d++) {
                if (chains[d] == 0) continue;
                for (int m = 2 * d; m <= maxValue; m += d) next[m] = (next[m] + chains[d]) % MOD;
            }
            chains = next;
        }
        return (int) total;
    }
}
