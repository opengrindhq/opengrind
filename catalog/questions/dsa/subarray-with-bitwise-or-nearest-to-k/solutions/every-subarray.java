class Solution {
    public int minimumDifference(int[] nums, int k) {
        int best = Integer.MAX_VALUE;
        int n = nums.length;
        for (int left = 0; left < n; left++) {
            int cur = 0;
            for (int right = left; right < n; right++) {
                cur |= nums[right];  // the OR of the part from left to right
                int gap = Math.abs(k - cur);
                best = Math.min(best, gap);
            }
        }
        return best;
    }
}
