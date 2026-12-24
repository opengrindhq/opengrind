class Solution {
    public int numRollsToTarget(int n, int k, int target) {
        final long MOD = 1_000_000_007L;
        // cur[s] is the number of ways the dice so far can show a total of s. With no dice, only 0 is possible.
        long[] cur = new long[target + 1];
        cur[0] = 1;
        for (int d = 1; d <= n; d++) {
            long[] prev = cur;
            // prefix[i] is the sum of the first i entries of prev.
            long[] prefix = new long[target + 2];
            for (int s = 0; s <= target; s++) {
                prefix[s + 1] = (prefix[s] + prev[s]) % MOD;
            }
            cur = new long[target + 1];
            for (int s = 0; s <= target; s++) {
                // The last die shows 1 to k, so the dice before it made a total from low to s - 1.
                int low = Math.max(0, s - k);
                cur[s] = (prefix[s] - prefix[low] + MOD) % MOD;
            }
        }
        return (int) cur[target];
    }
}
