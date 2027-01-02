class Solution {
    public int bestEndsMinusMiddle(int[] nums) {
        long best = nums[0];
        for (int x : nums) best = Math.max(best, x); // one element alone
        int n = nums.length;
        for (int i = 0; i < n; i++) {
            long middle = 0;
            for (int j = i + 1; j < n; j++) {
                long value = nums[i] + nums[j] - middle;
                best = Math.max(best, value);
                middle += nums[j]; // only after scoring: nums[j] is in the middle for the next end
            }
        }
        return (int) best;
    }
}
