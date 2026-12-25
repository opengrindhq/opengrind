class Solution {
    public int maximumDifference(int[] nums) {
        int minVal = nums[0];
        int best = -1;
        for (int j = 1; j < nums.length; j++) {
            if (nums[j] > minVal) {
                int difference = nums[j] - minVal;  // the best pair that ends at j
                best = Math.max(best, difference);
            } else {
                minVal = nums[j];
            }
        }
        return best;
    }
}
