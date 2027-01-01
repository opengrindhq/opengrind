class Solution {
    public int idealArrays(int n, int maxValue) {
        final long MOD = 1000000007L;
        int gaps = n - 1;
        // Each rise at least doubles the value, so k rises need 2^k <= maxValue.
        int mostRises = 0;
        while (mostRises < gaps && (1L << (mostRises + 1)) <= maxValue) mostRises++;
        // choose[k] = C(gaps, k), built with Pascal's rule.
        long[] choose = new long[mostRises + 1];
        choose[0] = 1;
        for (int i = 0; i < gaps; i++) {
            for (int k = mostRises; k >= 1; k--) choose[k] = (choose[k] + choose[k - 1]) % MOD;
        }
        // chains[v]: chains with k rises that end at v.
        long[] chains = new long[maxValue + 1];
        Arrays.fill(chains, 1);
        chains[0] = 0;
        long total = 0;
        for (int k = 0; k <= mostRises; k++) {
            long found = 0;
            for (int v = 1; v <= maxValue; v++) found = (found + chains[v]) % MOD;
            long placings = choose[k];
            long arrays = found * placings % MOD;
            total = (total + arrays) % MOD;
            long[] nxt = new long[maxValue + 1];
            for (int d = 1; d <= maxValue; d++) {
                long c = chains[d];
                if (c == 0) continue;
                // Start at 2d: staying on d is a repeat, not a rise.
                for (int m = 2 * d; m <= maxValue; m += d) {
                    long grown = (nxt[m] + c) % MOD;
                    nxt[m] = grown;
                }
            }
            chains = nxt;
        }
        return (int) total;
    }
}
