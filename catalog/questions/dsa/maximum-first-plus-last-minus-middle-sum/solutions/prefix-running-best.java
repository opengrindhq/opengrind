class Solution {
    public int bestEndsMinusMiddle(int[] nums) {
        int n = nums.length;
        long[] prefix = new long[n + 1];
        for (int k = 0; k < n; k++) prefix[k + 1] = prefix[k] + nums[k];
        long best = Long.MIN_VALUE;
        long bestStart = Long.MIN_VALUE / 4;
        for (int j = 0; j < n; j++) {
            long candidate = Math.max(nums[j], nums[j] - prefix[j] + bestStart);
            best = Math.max(best, candidate);
            bestStart = Math.max(bestStart, nums[j] + prefix[j + 1]);
        }
        return (int) best;
    }
}
