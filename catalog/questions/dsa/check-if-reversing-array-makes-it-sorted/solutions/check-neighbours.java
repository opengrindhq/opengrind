class Solution {
    public boolean canReverseSort(int[] nums) {
        for (int i = 0; i + 1 < nums.length; i++) {
            if (nums[i] < nums[i + 1]) return false;
        }
        return true;
    }
}
