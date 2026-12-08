class Solution {
    public boolean canSplitArray(int[] nums, int m) {
        if (nums.length <= 2) {
            return true;
        }
        for (int i = 0; i + 1 < nums.length; i++) {
            if (nums[i] + nums[i + 1] >= m) {
                return true;
            }
        }
        return false;
    }
}
