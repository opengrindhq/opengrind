class Solution {
    public int maxAbsoluteSum(int[] nums) {
        int best = 0;
        int n = nums.length;
        for (int left = 0; left < n; left++) {
            int total = 0;
            for (int right = left; right < n; right++) {
                total += nums[right];
                best = Math.max(best, Math.abs(total));
            }
        }
        return best;
    }
}
