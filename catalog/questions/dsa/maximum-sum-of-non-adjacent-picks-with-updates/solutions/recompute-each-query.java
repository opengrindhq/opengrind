class Solution {
    public int bestPicksSumAfterUpdates(int[] nums, int[][] queries) {
        final long MOD = 1000000007L;
        final long NEG = -1000000000000000L;  // stands in for "no such choice"
        long total = 0;
        for (int[] q : queries) {
            nums[q[0]] = q[1];
            // Walk the whole array again after each update. take: best sum that picks the last element seen;
            // skip: best sum that does not (the empty choice gives 0).
            long take = NEG, skip = 0;
            for (int v : nums) {
                long picked = skip + v;
                skip = Math.max(take, skip);
                take = picked;
            }
            long best = Math.max(take, skip);
            total = (total + best) % MOD;
        }
        return (int) total;
    }
}
