class Solution {
    public int bestEndsMinusMiddle(int[] nums) {
        int n = nums.length;
        long[] prefix = new long[n + 1]; // prefix[j] is the sum of everything before position j
        for (int k = 0; k < n; k++) prefix[k + 1] = prefix[k] + nums[k];
        // The first element alone, which is also the first start to carry.
        long best = nums[0];
        long bestStart = nums[0] + prefix[1];
        for (int j = 1; j < n; j++) {
            long brings = bestStart - prefix[j]; // the carried start, minus the middle
            long value = Math.max(nums[j], brings + nums[j]); // alone, or with the carried start
            best = Math.max(best, value);
            long startValue = nums[j] + prefix[j + 1];
            bestStart = Math.max(bestStart, startValue); // only after scoring, so no element pairs with itself
        }
        return (int) best;
    }
}
