class Solution {
    public int[] runningSum(int[] nums) {
        int[] result = new int[nums.length];
        int total = 0;
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            total += value;
            result[i] = total;
        }
        return result;
    }
}
