class Solution {
    public int numRollsToTarget(int n, int k, int target) {
        final long MOD = 1_000_000_007L;
        long[] prev = new long[target + 1];
        prev[0] = 1;
        for (int d = 0; d < n; d++) {
            long[] prefix = new long[target + 2];
            for (int s = 0; s <= target; s++) {
                prefix[s + 1] = (prefix[s] + prev[s]) % MOD;
            }
            long[] cur = new long[target + 1];
            for (int s = 0; s <= target; s++) {
                int low = Math.max(0, s - k);
                cur[s] = ((prefix[s] - prefix[low]) % MOD + MOD) % MOD;
            }
            prev = cur;
        }
        return (int) prev[target];
    }
}
