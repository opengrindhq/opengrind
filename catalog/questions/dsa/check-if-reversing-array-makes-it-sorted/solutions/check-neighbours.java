class Solution {
    public boolean canReverseSort(int[] nums) {
        for (int i = 0; i + 1 < nums.length; i++) {
            int left = nums[i];
            int right = nums[i + 1];
            if (left < right) return false;
        }
        return true;
    }
}
