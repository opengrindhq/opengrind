class Solution {
    public int maxAdjacentDistance(int[] nums) {
        int n = nums.length;
        int best = 0;
        for (int i = 0; i < n; i++) {
            best = Math.max(best, Math.abs(nums[i] - nums[(i + 1) % n]));
        }
        return best;
    }
}
