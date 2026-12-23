class Solution {
    public boolean search(int[] nums, int target) {
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            if (value == target) return true;
        }
        return false;
    }
}
