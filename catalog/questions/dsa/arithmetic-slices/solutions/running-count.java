class Solution {
    public int numberOfArithmeticSlices(int[] nums) {
        int total = 0;
        int run = 0;  // how many arithmetic parts end at the current value
        for (int i = 2; i < nums.length; i++) {
            int before = nums[i - 1] - nums[i - 2];
            int gap = nums[i] - nums[i - 1];
            if (gap == before) {
                // Every part that ended at the previous value takes in this one, and the last three values are a new part.
                run++;
                total += run;
            } else {
                run = 0;
            }
        }
        return total;
    }
}
