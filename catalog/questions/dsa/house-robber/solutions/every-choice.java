class Solution {
    public int rob(int[] nums) {
        return bestFrom(nums, 0);
    }

    // The most coins from shop i and every shop after it.
    private int bestFrom(int[] nums, int i) {
        if (i >= nums.length) {
            return 0;
        }
        int rest = bestFrom(nums, i + 2);  // robbing shop i rules out shop i + 1
        int take = nums[i] + rest;
        int skip = bestFrom(nums, i + 1);
        int best = Math.max(take, skip);
        return best;
    }
}
