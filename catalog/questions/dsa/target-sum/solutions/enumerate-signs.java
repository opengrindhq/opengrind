class Solution {
    public int findTargetSumWays(int[] nums, int target) {
        return walk(nums, target, 0, 0);
    }

    private int walk(int[] nums, int target, int i, int running) {
        if (i == nums.length) return running == target ? 1 : 0;
        int plus = walk(nums, target, i + 1, running + nums[i]);
        int minus = walk(nums, target, i + 1, running - nums[i]);
        int count = plus + minus;
        return count;
    }
}
