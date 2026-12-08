class Solution {
    public int maxSubarraySumCircular(int[] nums) {
        int total = nums[0];
        int curMax = nums[0], bestMax = nums[0];
        int curMin = nums[0], bestMin = nums[0];
        for (int i = 1; i < nums.length; i++) {
            int x = nums[i];
            total += x;
            curMax = Math.max(x, curMax + x);
            bestMax = Math.max(bestMax, curMax);
            curMin = Math.min(x, curMin + x);
            bestMin = Math.min(bestMin, curMin);
        }
        if (bestMax < 0) return bestMax;
        return Math.max(bestMax, total - bestMin);
    }
}
