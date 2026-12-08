class Solution {
    public boolean checkPossibility(int[] nums) {
        boolean changed = false;
        for (int i = 0; i + 1 < nums.length; i++) {
            if (nums[i] <= nums[i + 1]) {
                continue;
            }
            if (changed) {
                return false;
            }
            changed = true;
            if (i > 0 && nums[i - 1] > nums[i + 1] && i + 2 < nums.length && nums[i + 2] < nums[i]) {
                return false;
            }
        }
        return true;
    }
}
