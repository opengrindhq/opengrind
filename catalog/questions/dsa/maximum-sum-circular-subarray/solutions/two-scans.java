class Solution {
    public int maxSubarraySumCircular(int[] nums) {
        int total = nums[0];
        int curMax = nums[0], bestMax = nums[0];  // largest total of a run ending at number i, and the largest so far
        int curMin = nums[0], bestMin = nums[0];  // the same for the smallest
        for (int i = 1; i < nums.length; i++) {
            total += nums[i];
            int grownMax = curMax + nums[i];
            curMax = Math.max(nums[i], grownMax);
            bestMax = Math.max(bestMax, curMax);
            int grownMin = curMin + nums[i];
            curMin = Math.min(nums[i], grownMin);
            bestMin = Math.min(bestMin, curMin);
        }
        // Every number negative: the smallest run is the whole ring, and taking it out leaves no numbers.
        if (bestMax < 0) return bestMax;
        int rest = total - bestMin;  // what is left of the ring without its smallest run
        return Math.max(bestMax, rest);
    }
}
