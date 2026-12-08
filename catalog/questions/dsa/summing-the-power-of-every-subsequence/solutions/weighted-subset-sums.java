class Solution {
    public int sumOfPower(int[] nums, int k) {
        final long MOD = 1_000_000_007L;
        long[] ways = new long[k + 1];
        ways[0] = 1;
        for (int x : nums) {
            for (int s = k; s >= 0; s--) {
                long taken = s >= x ? ways[s - x] : 0;
                ways[s] = (2 * ways[s] + taken) % MOD;
            }
        }
        return (int) ways[k];
    }
}
