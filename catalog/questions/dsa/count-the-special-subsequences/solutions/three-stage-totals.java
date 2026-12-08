class Solution {
    public int countSpecialSubsequences(int[] nums) {
        final long MOD = 1_000_000_007L;
        // zeros: ways to pick only 0s so far; ones: 0s then 1s; twos: 0s, then 1s, then 2s.
        long zeros = 0, ones = 0, twos = 0;
        for (int x : nums) {
            if (x == 0) {
                zeros = (2 * zeros + 1) % MOD;
            } else if (x == 1) {
                ones = (2 * ones + zeros) % MOD;
            } else {
                twos = (2 * twos + ones) % MOD;
            }
        }
        return (int) twos;
    }
}
