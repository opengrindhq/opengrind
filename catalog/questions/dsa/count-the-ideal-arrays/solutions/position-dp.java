class Solution {
    public int idealArrays(int n, int maxValue) {
        final long MOD = 1000000007L;
        // ways[v]: ideal arrays of the current length that end at v.
        long[] ways = new long[maxValue + 1];
        Arrays.fill(ways, 1);
        ways[0] = 0;
        for (int length = 2; length <= n; length++) {
            long[] nxt = new long[maxValue + 1];
            for (int d = 1; d <= maxValue; d++) {
                // Any multiple of d may come next, d itself included.
                for (int m = d; m <= maxValue; m += d) nxt[m] = (nxt[m] + ways[d]) % MOD;
            }
            ways = nxt;
        }
        long total = 0;
        for (int v = 1; v <= maxValue; v++) total = (total + ways[v]) % MOD;
        return (int) total;
    }
}
