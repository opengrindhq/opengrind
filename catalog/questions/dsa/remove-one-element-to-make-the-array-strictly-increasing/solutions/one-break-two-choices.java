class Solution {
    public boolean canBeIncreasing(int[] nums) {
        for (int i = 1; i < nums.length; i++) {
            int before = nums[i - 1];
            int after = nums[i];
            if (before >= after) {
                return strictlyIncreasingWithout(nums, i - 1) || strictlyIncreasingWithout(nums, i);
            }
        }
        return true;
    }

    private boolean strictlyIncreasingWithout(int[] nums, int skip) {
        boolean hasPrev = false;
        int prev = 0;
        for (int j = 0; j < nums.length; j++) {
            if (j == skip) {
                continue;
            }
            int value = nums[j];
            if (hasPrev && prev >= value) {
                return false;
            }
            prev = value;
            hasPrev = true;
        }
        return true;
    }
}
