class Solution {
    public int maxSmallestPairSum(int[] nums) {
        int best = 0;
        for (int i = 0; i + 1 < nums.length; i++) {
            best = Math.max(best, nums[i] + nums[i + 1]);
        }
        return best;
    }
}
