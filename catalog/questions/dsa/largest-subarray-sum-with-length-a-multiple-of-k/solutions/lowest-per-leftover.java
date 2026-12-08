class Solution {
    public long maxSubarraySum(int[] nums, int k) {
        long[] lowest = new long[k];
        Arrays.fill(lowest, Long.MAX_VALUE);  // Long.MAX_VALUE marks a leftover not seen yet
        lowest[0] = 0;
        long prefix = 0, best = Long.MIN_VALUE;
        for (int position = 1; position <= nums.length; position++) {
            prefix += nums[position - 1];
            int leftover = position % k;
            if (lowest[leftover] != Long.MAX_VALUE) {
                best = Math.max(best, prefix - lowest[leftover]);
            }
            lowest[leftover] = Math.min(lowest[leftover], prefix);
        }
        return best;
    }
}
