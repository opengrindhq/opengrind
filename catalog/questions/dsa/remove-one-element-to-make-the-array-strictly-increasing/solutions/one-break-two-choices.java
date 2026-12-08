class Solution {
    public boolean canBeIncreasing(int[] nums) {
        for (int i = 1; i < nums.length; i++) {
            if (nums[i - 1] >= nums[i]) {
                return strictlyIncreasingWithout(nums, i - 1) || strictlyIncreasingWithout(nums, i);
            }
        }
        return true;
    }

    private boolean strictlyIncreasingWithout(int[] nums, int skip) {
        boolean hasPrev = false;
        int prev = 0;
        for (int i = 0; i < nums.length; i++) {
            if (i == skip) {
                continue;
            }
            if (hasPrev && prev >= nums[i]) {
                return false;
            }
            prev = nums[i];
            hasPrev = true;
        }
        return true;
    }
}
