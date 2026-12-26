class Solution {
    public int[] reverseArray(int[] nums) {
        int[] result = new int[nums.length];
        for (int i = nums.length - 1; i >= 0; i--) {
            result[nums.length - 1 - i] = nums[i];
        }
        return result;
    }
}
