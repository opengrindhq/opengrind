class Solution {
    public int maximumDifference(int[] nums) {
        int minVal = nums[0];
        int best = -1;
        for (int i = 1; i < nums.length; i++) {
            if (nums[i] > minVal) {
                best = Math.max(best, nums[i] - minVal);
            } else {
                minVal = nums[i];
            }
        }
        return best;
    }
}
