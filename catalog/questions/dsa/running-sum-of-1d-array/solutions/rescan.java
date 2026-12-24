class Solution {
    public int[] runningSum(int[] nums) {
        int[] result = new int[nums.length];
        for (int i = 0; i < nums.length; i++) {
            int total = 0;  // start again from position 0
            for (int j = 0; j <= i; j++) {
                total += nums[j];
            }
            result[i] = total;
        }
        return result;
    }
}
