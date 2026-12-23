class Solution {
    public int upperBound(int[] nums, int x) {
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            if (value > x) return i;
        }
        return nums.length;
    }
}
