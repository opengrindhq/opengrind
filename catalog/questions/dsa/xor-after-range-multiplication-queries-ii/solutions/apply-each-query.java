class Solution {
    public int xorAfterQueries(int[] nums, int[][] queries) {
        final long MOD = 1000000007L;
        long[] vals = new long[nums.length];
        for (int i = 0; i < nums.length; i++) {
            vals[i] = nums[i];
        }
        for (int[] q : queries) {
            int l = q[0], r = q[1], k = q[2];
            long v = q[3];
            int idx = l;
            while (idx <= r) {
                vals[idx] = vals[idx] * v % MOD;
                idx += k;
            }
        }
        long result = 0;
        for (long x : vals) {
            result ^= x;
        }
        return (int) result;
    }
}
