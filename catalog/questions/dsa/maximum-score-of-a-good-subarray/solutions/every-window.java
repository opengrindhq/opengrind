class Solution {
    public int maximumScore(int[] nums, int k) {
        int n = nums.length;
        long best = 0;
        for (int left = 0; left <= k; left++) {
            long low = nums[left];
            for (int i = left; i < k; i++) {
                low = Math.min(low, nums[i]);
            }
            for (int right = k; right < n; right++) {
                low = Math.min(low, nums[right]);
                long width = right - left + 1;
                long score = low * width;
                best = Math.max(best, score);
            }
        }
        return (int) best;
    }
}
