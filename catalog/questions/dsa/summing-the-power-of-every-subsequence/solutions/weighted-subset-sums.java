class Solution {
    public int sumOfPower(int[] nums, int k) {
        final long MOD = 1_000_000_007L;
        // ways[s] counts the ways to pick a group that adds up to s, and a subsequence that holds the group.
        long[] ways = new long[k + 1];
        ways[0] = 1;
        for (int x : nums) {
            // High to low, so ways[rest] still holds the count from before this x.
            for (int s = k; s >= 0; s--) {
                long leftOut = 2 * ways[s]; // x is not in the group: it is in the subsequence, or in neither
                int rest = s - x; // what the group added up to before x joined it
                long taken = rest >= 0 ? ways[rest] : 0; // x is in the group, so it is in the subsequence too
                ways[s] = (leftOut + taken) % MOD;
            }
        }
        return (int) ways[k];
    }
}
