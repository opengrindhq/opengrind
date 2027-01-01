class Solution {
    public int maxAdjacentDistance(int[] nums) {
        int n = nums.length;
        int best = 0;
        for (int i = 0; i < n; i++) {
            int j = (i + 1) % n; // the last position wraps around to the first
            int gap = Math.abs(nums[i] - nums[j]);
            best = Math.max(best, gap);
        }
        return best;
    }
}
