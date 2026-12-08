class Solution {
    public int maxAscendingSum(int[] nums) {
        int best = nums[0], current = nums[0];
        for (int i = 1; i < nums.length; i++) {
            current = nums[i] > nums[i - 1] ? current + nums[i] : nums[i];
            best = Math.max(best, current);
        }
        return best;
    }
}
