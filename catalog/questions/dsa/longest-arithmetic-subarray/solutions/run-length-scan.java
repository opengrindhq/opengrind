class Solution {
    public int longestArithmeticSubarray(int[] nums) {
        int best = 2, run = 2;
        int step = nums[1] - nums[0];
        for (int i = 2; i < nums.length; i++) {
            int newStep = nums[i] - nums[i - 1];
            if (newStep == step) {
                run++;
            } else {
                step = newStep;
                run = 2;
            }
            best = Math.max(best, run);
        }
        return best;
    }
}
