class Solution {
    public long findMaximumScore(int[] nums) {
        long total = 0;
        int best = 0;
        for (int k = 0; k + 1 < nums.length; k++) {
            best = Math.max(best, nums[k]);
            total += best;
        }
        return total;
    }
}
