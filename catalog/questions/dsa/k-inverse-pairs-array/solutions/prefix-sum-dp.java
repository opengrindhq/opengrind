class Solution {
    public int kInversePairs(int n, int k) {
        final long MOD = 1_000_000_007L;
        // ways[j] counts the arrangements so far with j inverse pairs.
        long[] ways = new long[k + 1];
        ways[0] = 1;
        for (int size = 2; size <= n; size++) {
            // Adding `size` at the end creates t pairs, t from 0 to size - 1: sum the window of old counts.
            long[] running = new long[k + 2];
            for (int j = 0; j <= k; j++) {
                running[j + 1] = running[j] + ways[j];
            }
            long[] next = new long[k + 1];
            for (int j = 0; j <= k; j++) {
                int low = Math.max(0, j - (size - 1));
                next[j] = ((running[j + 1] - running[low]) % MOD + MOD) % MOD;
            }
            ways = next;
        }
        return (int) ways[k];
    }
}
