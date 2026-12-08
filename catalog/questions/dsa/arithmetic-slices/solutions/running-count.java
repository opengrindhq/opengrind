class Solution {
    public int numberOfArithmeticSlices(int[] nums) {
        int total = 0;
        int run = 0;
        for (int i = 2; i < nums.length; i++) {
            if (nums[i] - nums[i - 1] == nums[i - 1] - nums[i - 2]) {
                run++;
                total += run;
            } else {
                run = 0;
            }
        }
        return total;
    }
}
